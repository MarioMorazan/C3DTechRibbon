using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace C3DTechRibbon.Services
{
	public class DbObjectRepository : IDbObjectRepository
	{
		public Database Db => Application.DocumentManager.MdiActiveDocument?.Database
			?? throw new InvalidOperationException("No active AutoCAD document is available.");

		public T Get<T>(ObjectId id) where T : DBObject
		{
			if (id == ObjectId.Null)
				throw new ArgumentNullException(nameof(id), "ObjectId cannot be null.");

			try
			{
				using (var tr = Db.TransactionManager.StartTransaction())
				{
					var obj = tr.GetObject(id, OpenMode.ForRead) as T;

					if (obj == null)
						throw new KeyNotFoundException($"DBObject of type {typeof(T).Name} not found for ObjectId {id}.");

					return obj;
				}
			}
			catch (Autodesk.AutoCAD.Runtime.Exception ex)
			{
				throw new InvalidOperationException($"AutoCAD error retrieving DBObject {id}.", ex);
			}
		}

		public T GetForWrite<T>(ObjectId id) where T : DBObject
		{
			if (id == ObjectId.Null)
				throw new ArgumentNullException(nameof(id), "ObjectId cannot be null.");

			try
			{
				using (var tr = Db.TransactionManager.StartTransaction())
				{
					var obj = tr.GetObject(id, OpenMode.ForWrite) as T;

					if (obj == null)
						throw new KeyNotFoundException($"DBObject of type {typeof(T).Name} not found for ObjectId {id}.");

					tr.Commit();
					return obj;
				}
			}
			catch (Autodesk.AutoCAD.Runtime.Exception ex)
			{
				throw new InvalidOperationException($"AutoCAD error writing DBObject {id}.", ex);
			}
		}

		public IEnumerable<ObjectId> GetAllOfType<T>() where T : DBObject
		{
			try
			{
				using (var tr = Db.TransactionManager.StartTransaction())
				{
					var bt = (BlockTable)tr.GetObject(Db.BlockTableId, OpenMode.ForRead);
					var ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

					return ms
						.Cast<ObjectId>()
						.Where(id => tr.GetObject(id, OpenMode.ForRead) is T)
						.ToList();
				}
			}
			catch (Autodesk.AutoCAD.Runtime.Exception ex)
			{
				throw new InvalidOperationException($"AutoCAD error retrieving objects of type {typeof(T).Name}.", ex);
			}
		}

		// Async wrappers
		public Task<T> GetAsync<T>(ObjectId id) where T : DBObject =>
			Task.Run(() => Get<T>(id));

		public Task<T> GetForWriteAsync<T>(ObjectId id) where T : DBObject =>
			Task.Run(() => GetForWrite<T>(id));

		public Task<IEnumerable<ObjectId>> GetAllOfTypeAsync<T>() where T : DBObject =>
			Task.Run(() => GetAllOfType<T>());

		// Transactions
		public void Transaction(Action<Transaction> action)
		{
			if (action == null)
				throw new ArgumentNullException(nameof(action));

			try
			{
				using (var tr = Db.TransactionManager.StartTransaction())
				{
					action(tr);
					tr.Commit();
				}
			}
			catch (Autodesk.AutoCAD.Runtime.Exception ex)
			{
				throw new InvalidOperationException("AutoCAD transaction failed.", ex);
			}
		}

		public TResult Transaction<TResult>(Func<Transaction, TResult> func)
		{
			if (func == null)
				throw new ArgumentNullException(nameof(func));

			try
			{
				using (var tr = Db.TransactionManager.StartTransaction())
				{
					var result = func(tr);
					tr.Commit();
					return result;
				}
			}
			catch (Autodesk.AutoCAD.Runtime.Exception ex)
			{
				throw new InvalidOperationException("AutoCAD transaction failed.", ex);
			}
		}

		// Async transactions
		public Task TransactionAsync(Func<Transaction, Task> action)
		{
			if (action == null)
				throw new ArgumentNullException(nameof(action));

			return Task.Run(async () =>
			{
				try
				{
					using (var tr = Db.TransactionManager.StartTransaction())
					{
						await action(tr);
						tr.Commit();
					}
				}
				catch (Autodesk.AutoCAD.Runtime.Exception ex)
				{
					throw new InvalidOperationException("AutoCAD async transaction failed.", ex);
				}
			});
		}

		public Task<TResult> TransactionAsync<TResult>(Func<Transaction, Task<TResult>> func)
		{
			if (func == null)
				throw new ArgumentNullException(nameof(func));

			return Task.Run(async () =>
			{
				try
				{
					using (var tr = Db.TransactionManager.StartTransaction())
					{
						var result = await func(tr);
						tr.Commit();
						return result;
					}
				}
				catch (Autodesk.AutoCAD.Runtime.Exception ex)
				{
					throw new InvalidOperationException("AutoCAD async transaction failed.", ex);
				}
			});
		}

		// ---------------------------------------------------------
		// Additional Repository Operations (Implemented)
		// ---------------------------------------------------------

		// Clone a DBObject and assign a new name (for named objects)
		public T GetCopy<T>(ObjectId id, string newName) where T : DBObject
		{
			ValidateId(id);

			return Execute(db =>
			{
				using (var tr = db.TransactionManager.StartTransaction())
				{
					var original = tr.GetObject(id, OpenMode.ForRead) as T
						?? throw new KeyNotFoundException($"Cannot copy: {typeof(T).Name} not found for {id}.");

					// Clone
					var clone = (T)original.Clone();

					// If the object has a Name property, assign it
					SetNameIfPossible(clone, newName);

					tr.Commit();
					return clone;
				}
			});
		}

		// Get object by name (LayerTable, LinetypeTable, BlockTable, etc.)
		public T Get<T>(string name) where T : DBObject
		{
			if (string.IsNullOrWhiteSpace(name))
				throw new ArgumentNullException(nameof(name));

			return Execute(db =>
			{
				using (var tr = db.TransactionManager.StartTransaction())
				{
					ObjectId tableId = ResolveTableId<T>(db);

					var table = (SymbolTable)tr.GetObject(tableId, OpenMode.ForRead);

					if (!table.Has(name))
						throw new KeyNotFoundException($"{typeof(T).Name} named '{name}' not found.");

					var obj = tr.GetObject(table[name], OpenMode.ForRead) as T;
					return obj!;
				}
			});
		}

		// Add a DBObject to an owner table (LayerTable, BlockTable, etc.)
		public ObjectId Add<T>(T dbObject, ObjectId ownerId) where T : DBObject
		{
			if (dbObject == null)
				throw new ArgumentNullException(nameof(dbObject));

			ValidateId(ownerId);

			return Execute(db =>
			{
				using (var tr = db.TransactionManager.StartTransaction())
				{
					var owner = tr.GetObject(ownerId, OpenMode.ForWrite) as SymbolTable
						?? throw new InvalidOperationException($"Owner {ownerId} is not a SymbolTable.");

					ObjectId id = owner.Add(dbObject as SymbolTableRecord);
					tr.AddNewlyCreatedDBObject(dbObject, true);

					tr.Commit();
					return id;
				}
			});
		}

		// Add multiple DBObjects to the same owner table
		public ObjectId[] AddRange<T>(IEnumerable<T> dbObjects, ObjectId ownerId) where T : DBObject
		{
			if (dbObjects == null)
				throw new ArgumentNullException(nameof(dbObjects));

			ValidateId(ownerId);

			return Execute(db =>
			{
				using (var tr = db.TransactionManager.StartTransaction())
				{
					var owner = tr.GetObject(ownerId, OpenMode.ForWrite) as SymbolTable
						?? throw new InvalidOperationException($"Owner {ownerId} is not a SymbolTable.");

					var ids = new List<ObjectId>();

					foreach (var obj in dbObjects)
					{
						if(obj is not null)
						{
							var id = owner.Add(obj as SymbolTableRecord);
							tr.AddNewlyCreatedDBObject(obj, true);
							ids.Add(id);
						}
					}

					tr.Commit();
					return ids.ToArray();
				}
			});
		}

		// Erase a DBObject
		public bool Remove(ObjectId objectId)
		{
			ValidateId(objectId);

			return Execute(db =>
			{
				using (var tr = db.TransactionManager.StartTransaction())
				{
					var obj = tr.GetObject(objectId, OpenMode.ForWrite);

					obj.Erase();
					tr.Commit();

					return true;
				}
			});
		}

		// Return selected objects as typed DBObjects
		public void SelectedObject(List<ObjectId> objectIds)
		{
			if (objectIds == null)
				throw new ArgumentNullException(nameof(objectIds));

			Execute(db =>
			{
				using (var tr = db.TransactionManager.StartTransaction())
				{
					foreach (var id in objectIds)
					{
						if (id == ObjectId.Null) continue;

						tr.GetObject(id, OpenMode.ForRead); // caller decides what to do
					}

					tr.Commit();
					return true;
				}
			});
		}

		// Create a new named DBObject (LayerTableRecord, LinetypeTableRecord, etc.)
		public T New<T>() where T : DBObject
		{
			return Execute(db =>
			{
				using (var tr = db.TransactionManager.StartTransaction())
				{
					// Create instance using AutoCAD's internal constructor
					var obj = (T)Activator.CreateInstance(typeof(T));

					tr.Commit();
					return obj;
				}
			});
		}



		private static void ValidateId(ObjectId id)
		{
			if (id == ObjectId.Null)
				throw new ArgumentNullException(nameof(id), "ObjectId cannot be null.");
		}

		private T Execute<T>(Func<Database, T> func)
		{
			try
			{
				return func(Db);
			}
			catch (Autodesk.AutoCAD.Runtime.Exception ex)
			{
				throw new InvalidOperationException("AutoCAD database operation failed.", ex);
			}
		}

		private async Task<T> ExecuteAsync<T>(Func<Database, Task<T>> func)
		{
			try
			{
				return await func(Db);
			}
			catch (Autodesk.AutoCAD.Runtime.Exception ex)
			{
				throw new InvalidOperationException("AutoCAD async database operation failed.", ex);
			}
		}

		private static void SetNameIfPossible(DBObject obj, string name)
		{
			var prop = obj.GetType().GetProperty("Name");
			if (prop != null && prop.CanWrite)
				prop.SetValue(obj, name);
		}

		private static ObjectId ResolveTableId<T>(Database db)
		{
			if (typeof(T) == typeof(LayerTableRecord))
				return db.LayerTableId;

			if (typeof(T) == typeof(LinetypeTableRecord))
				return db.LinetypeTableId;

			if (typeof(T) == typeof(BlockTableRecord))
				return db.BlockTableId;

			throw new NotSupportedException(
				$"Cannot resolve table for type {typeof(T).Name}. Add support in ResolveTableId().");
		}

	}
}
