using System.Collections.Generic;
using C3DTechRibbon.Models;

namespace C3DTechRibbon.Services
{
	public interface ILayerService
	{
		IEnumerable<LayerModel> LoadLayers();
		LayerModel AddLayer(string name);
		public LayerModel CopyLayer(LayerModel source, string newName);
		bool DeleteLayer(LayerModel layer);
		void SelectLayerObjects(LayerModel layer);
		void UpdateLayer(LayerModel layer);
	}
}

