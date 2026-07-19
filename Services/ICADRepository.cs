using Autodesk.AutoCAD.DatabaseServices;
using C3DTechRibbon.Models;
using C3DTechRibbon.Services.Eventing;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace C3DTechRibbon.Services
{

	
	public interface ICADRepository
	{
		// READ
		ICADModel Get(ObjectId id);
		IEnumerable<ICADModel> GetAllOfType<T>() where T : ICADModel;

		// READ - Safe variants
		bool TryGet(ObjectId id, out ICADModel? model);
		bool Exists(ObjectId id);
		ICADModel Reload(ICADModel model);

		// READ - Query
		IEnumerable<ICADModel> Query(Func<ICADModel, bool> predicate);

		// READ - Copies
		TModel GetCopy<TModel>(ObjectId id) where TModel : ICADModel;

		IEnumerable<TModel> GetCopies<TModel>(IEnumerable<ObjectId> ids) where TModel : ICADModel;

		// CREATE
		TModel CreateNew<TModel>(Action<TModel>? configure = null)
			where TModel : ICADModel;

		// UPDATE
		void Update(ICADModel model);
		void UpdateRange(IEnumerable<ICADModel> models);

		// DELETE
		bool Remove(ObjectId id);
		int RemoveRange(IEnumerable<ObjectId> ids);

		// EVENTS (unified)
		public event EventHandler<ModelChangedEventArgs>? ObjectChanged;
	}
}
