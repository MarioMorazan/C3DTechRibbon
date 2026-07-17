using Autodesk.AutoCAD.DatabaseServices;
using C3DTechRibbon.GeneralServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.Helpers
{
	public class LayerManager
	{
		public static LayerTableRecord CopyLayer(LayerTableRecord layerTableRecord, string newName)
		{
			if (layerTableRecord == null) throw new ArgumentNullException(nameof(layerTableRecord));
			if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("newName required", nameof(newName));

			var newLayer = new LayerTableRecord();
			PM_Mapper.Map(layerTableRecord, newLayer);
			newLayer.Name = newName;
			return newLayer;
		}
	}
}
