using Autodesk.AutoCAD.DatabaseServices;
using C3DTechRibbon.GeneralServices;
using C3DTechRibbon.Models;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace C3DTechRibbon.Services
{
	public class LayerService : ILayerService
	{
		private readonly IDbObjectRepository _repo;

		public LayerService(IDbObjectRepository repo)
		{
			_repo = repo;
		}

		// ---------------------------------------------------------
		// LOAD ALL LAYERS FROM DWG
		// ---------------------------------------------------------
		public IEnumerable<LayerModel> LoadLayers()
		{
			var layers = new List<LayerModel>();

			// Retrieve all layer ObjectIds
			var layerIds = _repo.GetAllOfType<LayerTableRecord>();

			foreach (var id in layerIds)
			{
				LayerTableRecord data = _repo.Get<LayerTableRecord>(id);

				// Resolve linetype name
				string linetypeName = string.Empty;
				if (!data.LinetypeObjectId.IsNull)
				{
					var lt = _repo.Get<LinetypeTableRecord>(data.LinetypeObjectId);
					linetypeName = lt?.Name ?? "Continuous";
				}

				var layerModel = new LayerModel();

				PM_Mapper.Map(data, layerModel);

				layers.Add(layerModel);
			}

			return layers;
		}

		// ---------------------------------------------------------
		// ADD NEW LAYER
		// ---------------------------------------------------------
		public LayerModel AddLayer(string name)
		{
			LayerTableRecord data = _repo.New<LayerTableRecord>();
			data.Name = name;

			var layerModel = new LayerModel();
			PM_Mapper.Map(data, layerModel);

			return layerModel;
		}



		// ---------------------------------------------------------
		// COPY LAYER
		// ---------------------------------------------------------
		public LayerModel CopyLayer(LayerModel source, string newName)
		{
			var lyr=_repo.Get<LayerTableRecord>(newName);
			if(lyr is not null) throw new DuplicateNameException($"A layer with the name '{newName}' already exists.");

			var newLayerTableRecord = _repo.GetCopy<LayerTableRecord>(source.ObjectId, newName);
			if (newLayerTableRecord is null) throw new NullReferenceException($"Failed to copy layer '{source.Name}' to '{newName}'.");
			var layerModel = new LayerModel();

			PM_Mapper.Map(newLayerTableRecord, layerModel);

			_repo.Add(newLayerTableRecord, newLayerTableRecord.OwnerId);

			return layerModel;
		}

		// ---------------------------------------------------------
		// DELETE LAYER
		// ---------------------------------------------------------
		public bool DeleteLayer(LayerModel layer)
		{
			return _repo.Remove(layer.ObjectId);
		}

		// ---------------------------------------------------------
		// SELECT OBJECTS ON LAYER
		// ---------------------------------------------------------
		public void SelectLayerObjects(LayerModel layer)
		{
			_repo.SelectedObject(new List<ObjectId> { layer.ObjectId });
		}

		// ---------------------------------------------------------
		// UPDATE LAYER PROPERTIES
		// ---------------------------------------------------------
		public void UpdateLayer(LayerModel layer)
		{
			//TODO: Implement the logic to update the layer properties in the database using _repo.
		}
	}
}
