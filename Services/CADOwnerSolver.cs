using Autodesk.AutoCAD.DatabaseServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.Services
{
	public class CADOwnerResolver : IOwnerResolver
	{
		private readonly Database _db;

		public CADOwnerResolver(Database workingDatabase)
		{
			_db = workingDatabase;
		}

		public ObjectId ResolveOwner(Type entityType)
		{
			// Define where specific types belong
			if (entityType == typeof(LayerTableRecord))
				return _db.LayerTableId;

			if (entityType == typeof(BlockTableRecord))
				return _db.BlockTableId;

			// Default to Model Space for most drawable entities
			return SymbolUtilityServices.GetBlockModelSpaceId(_db);
		}
	}
}
