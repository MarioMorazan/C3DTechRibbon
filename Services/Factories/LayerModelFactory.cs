using Autodesk.AutoCAD.DatabaseServices;
using C3DTechRibbon.GeneralServices;
using C3DTechRibbon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.Services.Factories
{
	internal class LayerModelFactory : IModelFactory<LayerModel>
	{
		
		public LayerModel Create(DBObject record)
		{

			if(record is not LayerTableRecord layerRecord)
			{
				throw new ArgumentException("The provided DBObject is not a LayerTableRecord.", nameof(record));
			}
			var model = new LayerModel
			{
				Id = layerRecord.ObjectId,          
				OwnerId = layerRecord.OwnerId,      
			};
				return model;
		
		}

		ICADModel IModelFactory.Create(DBObject dbObj)
		{
			return Create(dbObj);
		}
	}
}
