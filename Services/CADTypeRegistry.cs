using Autodesk.AutoCAD.Runtime;
using Autodesk.Civil.DatabaseServices;
using C3DTechRibbon.Models;
using CAD = Autodesk.AutoCAD.DatabaseServices;

namespace C3DTechRibbon.Services
{
	public class CADTypeRegistry:ICADTypeRegistry
	{
		private static readonly Dictionary<Type, Type> _typeMap = new();

		static CADTypeRegistry()
		{
			_typeMap = new Dictionary<Type, Type>
		{
			{ typeof(LayerModel), typeof(CAD.LayerTableRecord) },
			{ typeof(CogoPointModel), typeof(CogoPoint) },

		};
		}

		public void Register(Type modelType, Type cadType)
		{
			// Validate that modelType implements ICADModel
			if (!typeof(ICADModel).IsAssignableFrom(modelType))
			{
				throw new ArgumentException($"Type {modelType.Name} must implement ICADModel.");
			}

			// Validate that cadType is a DBObject (the base for all AutoCAD entities)
			if (!typeof(CAD.DBObject).IsAssignableFrom(cadType))
			{
				throw new ArgumentException($"Type {cadType.Name} must be a DBObject.");
			}

			_typeMap[modelType] = cadType;
		}

		public Type Resolve(Type modelType)
		{
			if (_typeMap.TryGetValue(modelType, out var cadType))
			{
				return cadType;
			}

			throw new ArgumentException($"No CAD type mapped for model: {modelType.Name}");
		}

		// Helper to get RXClass directly
		public RXClass ResolveRXClass(Type modelType)
		{
			Type cadType = Resolve(modelType);
			return RXObject.GetClass(cadType);
		}
	}
}
