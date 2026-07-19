using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.Civil.ApplicationServices;
using C3DTechRibbon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.Services.Factories
{
	public class AutodeskObjectCreator
	{
		public DBObject Create(Type modelType, Transaction tr, Database db, params object[] args)
		{

			switch (modelType)
			{
				case Type t when t == typeof(LayerModel):
					return CreateLayer(tr, db, args);

				case Type t when t == typeof(CogoPointModel):
					return CreateCogoPoint(tr, db, args);

				default:
					throw new NotSupportedException($"Creation logic for {modelType.Name} not implemented.");
			}
		}

		private static DBObject CreateLayer(Transaction tr, Database db, object[] args)
		{
			// AutoCAD/Civil 3D standard base name
			const string baseName = "Layer";

			var table = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForWrite);

			// Start with the base name first
			string finalName = baseName;
			int counter = 1;

			// Check if "Layer" exists; if so, iterate to "Layer_1", "Layer_2", etc.
			while (table.Has(finalName))
			{
				finalName = $"{baseName}_{counter}";
				counter++;
			}

			// Create, name, and add the record
			var ltr = new LayerTableRecord();
			ltr.Name = finalName;

			tr.Commit();

			return ltr;
		}

		private DBObject CreateCogoPoint(Transaction tr, Database db, object[] args)
		{
			var pos = (Point3d)args[0];
			var desc = (string)args[1];
			var civDoc = CivilDocument.GetCivilDocument(db);

			var id = civDoc.CogoPoints.Add(pos, desc, true);
			return tr.GetObject(id, OpenMode.ForWrite);
		}
	}
}
