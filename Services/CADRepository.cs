using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using C3DTechRibbon.Extensions;
using C3DTechRibbon.GeneralServices;
using C3DTechRibbon.Models;
using C3DTechRibbon.Services.Eventing;
using C3DTechRibbon.Services.Factories;
using CAD = Autodesk.AutoCAD.DatabaseServices;

namespace C3DTechRibbon.Services
{

	public class CADRepository : ICADRepository, IDisposable

	{
		private CAD.Database _db => Application.DocumentManager.MdiActiveDocument?.Database
		?? throw new InvalidOperationException("No active AutoCAD document is available.");
		private readonly ModelFactory _factory;
		private readonly CADMapper _mapper;
		private readonly AutodeskObjectCreator _autodeskObjectCreator;
		private readonly ICADTypeRegistry _typeRegistry;
		private readonly IOwnerResolver _ownerResolver;
		private bool _suppressEvents = false;
		public event EventHandler<ModelChangedEventArgs>? ObjectChanged;
		private readonly Dictionary<ObjectId, ICADModel> _cache = new Dictionary<ObjectId, ICADModel>();
		public CADRepository(
			Database db,
			ModelFactory factory,
			CADMapper mapperRegistry,
			ICADTypeRegistry typeRegistry,
			IOwnerResolver ownerResolver,
			AutodeskObjectCreator autodeskObjectCreator)
		{

			_factory = factory;
			_mapper = mapperRegistry;
			_typeRegistry = typeRegistry;
			_ownerResolver = ownerResolver;
			_autodeskObjectCreator = autodeskObjectCreator;

			db.ObjectAppended += Db_ObjectAppended;
			db.ObjectErased += Db_ObjectErased;
			db.ObjectModified += Db_ObjectModified;
		}


		// ------------------------------------------------------------
		// CAD EVENT RELAY
		// ------------------------------------------------------------



		public static readonly HashSet<string> InterestingRx = new()
{
    // AutoCAD
    "AcDbLine",
	"AcDbPolyline",
	"AcDbLayerTableRecord",
	"AcDbBlockReference",
	"AcDbText",
	"AcDbMText",

    // Civil 3D
    "AeccDbAlignment",
	"AeccDbProfile",
	"AeccDbTinSurface",
	"AeccDbCorridor",
	"AeccDbFeatureLine",
	"AeccDbCogoPoint",
	"AeccDbParcel",
	"AeccDbPipe",
	"AeccDbStructure",
	"AeccDbPressurePipe",
	"AeccDbPressureFitting",
	"AeccDbPressureAppurtenance",
};

		private void Db_ObjectModified(object sender, ObjectEventArgs e)
		{
			if (_suppressEvents) return;
			var name = e.DBObject.GetRXClass().Name;
			if (InterestingRx.Contains(name))
			{
				DBObject dbObject = e.DBObject;
				if (!_cache.TryGetValue(dbObject.ObjectId, out ICADModel? model))return;
				Sync(dbObject);

				ObjectChanged?.Invoke(this, new ModelChangedEventArgs(ChangeType.Modified, model));
			}

		}

		private void Sync(DBObject dbObject)
		{
			// 1. Get the existing instance from cache
			if (_cache.TryGetValue(dbObject.Id, out var model))
			{
				
					// 3. Map the fresh DB data onto the existing model instance
					_mapper.Map(dbObject, model);

		}
			else
			{
				using (var tr = _db.TransactionManager.StartTransaction())
				{
					var mdl=Get(dbObject.Id);

					tr.Commit();
				}
			}
		}

		private void Db_ObjectErased(object sender, ObjectErasedEventArgs e)
		{
			if (_suppressEvents) return;
			var name = e.DBObject.GetRXClass().Name;
			if (InterestingRx.Contains(name))
			{
				
				if(!_cache.TryGetValue(e.DBObject.Id,out var model)) throw new InvalidOperationException();
				// 2. Remove from cache
				_cache.Remove(model.Id);

				// 3. Now you have a safe local reference to pass to the event
				ObjectChanged?.Invoke(this, new ModelChangedEventArgs(ChangeType.Removed, model));
			}
		}


		private void Db_ObjectAppended(object sender, ObjectEventArgs e)
		{
			if (_suppressEvents) return;
			var name = e.DBObject.GetRXClass().Name;
			if (InterestingRx.Contains(name))
			{
				if (_cache.TryGetValue(e.DBObject.Id, out ICADModel? model)) return;
				model = Get(e.DBObject.Id);
				if (model is not null)
				{
					_cache[model.Id] = model;
				}
			// Ensure model is not null before invoking
			if (model is not null)
			{
				ObjectChanged?.Invoke(this, new ModelChangedEventArgs(ChangeType.Appended, model));
			}
			}

		}




		// ------------------------------------------------------------
		// READ
		// ------------------------------------------------------------

		public ICADModel Get(ObjectId id)
		{
			if (_cache.TryGetValue(id, out ICADModel? cachedModel))
			{
				return cachedModel;
			}

			using (var tr = _db.TransactionManager.StartTransaction())
			{

				var dbObj = tr.GetObject(id, OpenMode.ForRead);
				var model = _factory.CreateModel(dbObj);

				_mapper.Map(dbObj, model);

				_cache.Add(id, model);

				tr.Commit();
				return model;
			}

		}

		public IEnumerable<ICADModel> GetAllOfType<T>() where T : ICADModel
		{
			var dbType = _typeRegistry.Resolve(typeof(T));
			var results = new List<ICADModel>(); // Materialize into a list

			using (var tr = _db.TransactionManager.StartTransaction())
			{
				foreach (var id in _db.GetAllOfType(dbType))
				{
					if (_cache.TryGetValue(id, out var cachedModel))
					{
						results.Add(cachedModel);
					}
					else
					{
						var dbObj = tr.GetObject(id, OpenMode.ForRead);
						var model = _factory.CreateModel(dbObj);
						_mapper.Map(dbObj, model);

						_cache.Add(id, model);
						results.Add(model);
					}
				}
				tr.Commit(); // Always commit when reading is finished
			}
			return results; // Return the materialized list
		}

		// ------------------------------------------------------------
		// SAFE READ
		// ------------------------------------------------------------

		public bool TryGet(ObjectId id, out ICADModel? model)
		{
			model = null;

			if (!id.IsValid || id.IsNull)
				return false;

			try
			{
				model = Get(id);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public bool Exists(ObjectId id)
		{
			return id.IsValid && !id.IsNull && !_db.TransactionManager.IsDisposed;
		}

		public ICADModel Reload(ICADModel model)
		{
			return Get(model.Id);
		}

		// ------------------------------------------------------------
		// QUERY
		// ------------------------------------------------------------

		public IEnumerable<ICADModel> Query(Func<ICADModel, bool> predicate)
		{
			var results = new List<ICADModel>();

			using (var tr = _db.TransactionManager.StartTransaction())
			{
				foreach (var id in _db.GetAllIds())
				{
					// 1. Get from cache or fetch/create via factory
					var model = Get(id);

					// 2. Apply predicate
					if (predicate(model))
					{
						results.Add(model);
					}
				}
				tr.Commit();
			}

			return results; // Return the materialized list
		}

		// ------------------------------------------------------------
		// COPY
		// ------------------------------------------------------------

		public TModel GetCopy<TModel>(ObjectId id) where TModel : ICADModel
		{
			using var tr = _db.TransactionManager.StartTransaction();

			var original = tr.GetObject(id, OpenMode.ForRead);
			var clone = _autodeskObjectCreator.Create(original.GetType(), tr, _db);

			var ownerId = _ownerResolver.ResolveOwner(clone.GetType());
			var owner = (DBObject)tr.GetObject(ownerId, OpenMode.ForWrite);

			AddToOwner(owner, clone);
			tr.AddNewlyCreatedDBObject(clone, true);

			var model = (TModel)_factory.CreateModel(clone);
			_mapper.Map(model, clone);

			// Explicitly add the new model to the cache so subsequent reads find it
			_cache[clone.ObjectId] = model;

			tr.Commit();
			return model;
		}

		public IEnumerable<TModel> GetCopies<TModel>(IEnumerable<ObjectId> ids) where TModel : ICADModel
		{
			var results = new List<TModel>();

			foreach (var id in ids)
			{
				// Each copy is a distinct write operation, so calling 
				// GetCopy directly is appropriate here.
				results.Add(GetCopy<TModel>(id));
			}

			return results;
		}

		// ------------------------------------------------------------
		// CREATE
		// ------------------------------------------------------------

		public TModel CreateNew<TModel>(Action<TModel>? configure = null)
		where TModel : ICADModel
		{
			_suppressEvents = true;

			TModel model;
			try
			{
				using var tr = _db.TransactionManager.StartTransaction();

				// 1. Resolve the Database type from your Model type
				var dbType = _typeRegistry.Resolve(typeof(TModel));

				// 2. Use your Creator instead of Activator (ensures CAD-specific init)
				var newObj = _autodeskObjectCreator.Create(dbType, tr, _db);

				// 3. Resolve owner and Add to Database
				var ownerId = _ownerResolver.ResolveOwner(dbType);
				var owner = (DBObject)tr.GetObject(ownerId, OpenMode.ForWrite);

				AddToOwner(owner, newObj);
				tr.AddNewlyCreatedDBObject(newObj, true);

				// 4. Create the Model and apply configuration
				model = (TModel)_factory.CreateModel(newObj);
				_mapper.Map(newObj, model);
				configure?.Invoke(model);

				// 5. Final sync: Map the configured model properties to the database object
				_mapper.Map(model, newObj);

				_cache[newObj.ObjectId] = model;

				tr.Commit();
			}
			finally
			{
				_suppressEvents = false;
			}

			if (model is not null)
				return (TModel)model;

			throw new NullReferenceException($"New could not be created, Null object {nameof(CADRepository)}");
		}

		// ------------------------------------------------------------
		// UPDATE
		// ------------------------------------------------------------

		public void Update(ICADModel model)
		{
			_suppressEvents = true; // Block event
			try
			{
				using var tr = _db.TransactionManager.StartTransaction();
				var dbObj = tr.GetObject(model.Id, OpenMode.ForWrite);
				_mapper.Map(model, dbObj);
				tr.Commit();
			}
			finally
			{
				_suppressEvents = false; // Always re-enable
			}
		}

		public void UpdateRange(IEnumerable<ICADModel> models)
		{
			_suppressEvents = true; // Block the validator

			try
			{
				using var tr = _db.TransactionManager.StartTransaction();
				foreach (var model in models)
				{
					var dbObj = tr.GetObject(model.Id, OpenMode.ForWrite);
					_mapper.Map(model, dbObj);
				}
				tr.Commit();
			}
			finally
			{
				_suppressEvents = false; // Always re-enable, even if an error occurs
			}
		}

		// ------------------------------------------------------------
		// DELETE
		// ------------------------------------------------------------

		public bool Remove(ObjectId id)
		{
			if (id.IsNull || !id.IsValid) return false;

			using var tr = _db.TransactionManager.StartTransaction();

			// Wrap in try-catch to handle potential AutoCAD exceptions
			try
			{
				var dbObj = tr.GetObject(id, OpenMode.ForWrite);
				dbObj.Erase();
				_cache.Remove(id);
				tr.Commit();
				return true;
			}
			catch (Exception)
			{
				// Log the error if necessary
				return false;
			}
		}

		public int RemoveRange(IEnumerable<ObjectId> ids)
		{
			int count = 0;
			using var tr = _db.TransactionManager.StartTransaction();

			foreach (var id in ids)
			{
				// Check for validity before attempting to open
				if (id.IsValid && !id.IsErased)
				{
					var dbObj = tr.GetObject(id, OpenMode.ForWrite);
					dbObj.Erase();
					_cache.Remove(id);
					count++;
				}
			}

			tr.Commit();
			return count;
		}



		// ------------------------------------------------------------
		// HELPERS
		// ------------------------------------------------------------
		private void AddToOwner(DBObject owner, DBObject child)
		{
			switch (owner)
			{
				case LayerTable lt:
					lt.Add((LayerTableRecord)child);
					break;

				case BlockTable bt:
					bt.Add((BlockTableRecord)child);
					break;

				case BlockTableRecord btr:
					btr.AppendEntity((Entity)child);
					break;

				case DBDictionary dict:
					dict.SetAt(child.Handle.ToString(), child);
					break;

				default:
					throw new InvalidOperationException(
						$"Owner type {owner.GetType().Name} cannot contain {child.GetType().Name}");
			}
		}

		public void Dispose()
		{
			Dispose(true);
			GC.SuppressFinalize(this);
		}
		private bool _disposed = false;
		protected virtual void Dispose(bool disposing)
		{
			if (!_disposed)
			{
				if (disposing)
				{
					// Unhook events to prevent memory leaks and crashes
					_db.ObjectAppended -= Db_ObjectAppended;
					_db.ObjectModified -= Db_ObjectModified;
					_db.ObjectErased -= Db_ObjectErased;

					// Clear the cache to release model references
					_cache.Clear();
				}

				_disposed = true;
			}
		}
		// ------------------------------------------------------------
		// UI Interactions
		// ------------------------------------------------------------

		public void SelectItems(IEnumerable<ObjectId> ids)
		{
			var doc = Application.DocumentManager.MdiActiveDocument;
			if (doc is null) return;

			// Filter out invalid IDs
			var validIds = ids.Where(id => !id.IsNull && id.IsValid).ToArray();

			// Set the selection in the Editor
			doc.Editor.SetImpliedSelection(validIds);
		}

		public void ZoomTo(ObjectId id)
		{
			using (var tr = _db.TransactionManager.StartTransaction())
			{
				var dbObj = tr.GetObject(id, OpenMode.ForRead) as Entity;
				if (dbObj is not null)
				{
					var extents = dbObj.GeometricExtents;
					var doc = Application.DocumentManager.MdiActiveDocument;
					var ed = doc.Editor;

					// Define the view
					using (var view = ed.GetCurrentView())
					{
						// Calculate center and zoom level
						var min = extents.MinPoint;
						var max = extents.MaxPoint;

						view.CenterPoint = new Point2d((min.X + max.X) / 2.0, (min.Y + max.Y) / 2.0);
						view.Width = (max.X - min.X) * 1.5; // Add padding
						view.Height = (max.Y - min.Y) * 1.5;

						ed.SetCurrentView(view);
					}
				}
				tr.Commit();
			}
		}

	}


}

