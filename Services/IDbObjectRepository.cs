using Autodesk.AutoCAD.DatabaseServices;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace C3DTechRibbon.Services
{

	//TODO: Complete CRUD operations for this repository interface
	public interface IDbObjectRepository
	{

		Database Db { get; }

		// Sync retrieval
		T Get<T>(ObjectId id) where T : DBObject;
		T GetForWrite<T>(ObjectId id) where T : DBObject;
		T GetCopy<T>(ObjectId id, string newName) where T : DBObject;
		T Get<T>(string name) where T : DBObject;
		ObjectId Add<T>(T dbObject, ObjectId ownerId) where T : DBObject;
		ObjectId[] AddRange<T>(IEnumerable<T> dbObjects, ObjectId ownerId) where T : DBObject;


		IEnumerable<ObjectId> GetAllOfType<T>() where T : DBObject;

		// Async retrieval
		Task<T> GetAsync<T>(ObjectId id) where T : DBObject;
		Task<T> GetForWriteAsync<T>(ObjectId id) where T : DBObject;

		Task<IEnumerable<ObjectId>> GetAllOfTypeAsync<T>() where T : DBObject;

		// Transactions
		void Transaction(System.Action<Transaction> action);
		TResult Transaction<TResult>(System.Func<Transaction, TResult> func);

		Task TransactionAsync(System.Func<Transaction, Task> action);
		Task<TResult> TransactionAsync<TResult>(System.Func<Transaction, Task<TResult>> func);
		bool Remove(ObjectId objectId);
		void SelectedObject(List<ObjectId> objectIds);
		T New<T>() where T : DBObject;
	}
}
