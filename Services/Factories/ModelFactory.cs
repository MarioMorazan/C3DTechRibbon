using CAD=Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;
using C3D=Autodesk.Civil.DatabaseServices;
using C3DTechRibbon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.Services.Factories
{

	public class ModelFactory
	{
		private static readonly Dictionary<RXClass, IModelFactory> _factories;

		static ModelFactory()
		{
			_factories = new Dictionary<RXClass, IModelFactory>
		{

			//---- AutoCAD ----//
			{ RXClass.GetClass(typeof(CAD.LayerTableRecord)), new LayerModelFactory() },
			//{ RXClass.GetClass(typeof(BlockTableRecord)), new BlockModelFactory() },
			

            //---- Civil 3D ----//
            //{ RXClass.GetClass(typeof(Alignment)), new AlignmentModelFactory() },
			
		};
		}


		public ICADModel CreateModel(CAD.DBObject dbObj)
		{
			if (dbObj == null)
				throw new ArgumentNullException(nameof(dbObj));


			var rxClass = dbObj.GetRXClass();
			if (_factories.TryGetValue(rxClass, out var factory))
			{
				return factory.Create(dbObj);
			}
			else
			{
				throw new NotSupportedException($"No model factory registered for RXClass '{rxClass.Name}'.");
			}
		}
		

	}
}
