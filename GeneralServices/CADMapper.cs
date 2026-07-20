using Autodesk.Aec.DatabaseServices;
using CAD=Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.GraphicsInterface;
using C3DTechRibbon.Models;
using C3DTechRibbon.Services;
using System.CodeDom;

namespace C3DTechRibbon.GeneralServices
{
	public class CADMapper
	{
		private static readonly Dictionary<(Type Source, Type Target), Delegate> _mappings
			= new Dictionary<(Type, Type), Delegate>();


		static CADMapper()
		{
			RegisterMappings();
		}

		public static void Register<TSource, TTarget>(Action<TSource, TTarget> mapAction)
		{
			_mappings[(typeof(TSource), typeof(TTarget))] = mapAction;
		}

		public void Map<TSource, TTarget>(TSource source, TTarget target)
		{
			if(source is null || target is null) throw new ArgumentNullException("source or target is null");
			var test = target.GetType();
			if (_mappings.TryGetValue((source.GetType(), target.GetType()), out var del))
			{
				del?.DynamicInvoke(source, target);
				
				return;
						
			}

			throw new InvalidOperationException(
				$"No mapper registered for {typeof(TSource).Name} → {typeof(TTarget).Name}");
		}

		

		// ---------------------------------------------------------
		// ⭐ This is the method you call once at startup
		// ---------------------------------------------------------
		public static void RegisterMappings()
		{
			Register<CAD.LayerTableRecord, LayerModel>((ltr, model) =>
			{

				// Core properties
				model.Name = ltr.Name;
				model.IsOn = !ltr.IsOff;
				model.IsFrozen = ltr.IsFrozen;
				model.IsLocked = ltr.IsLocked;

				// Visual properties
				model.Color = ltr.Color;
				model.Lineweight = ltr.LineWeight;
				model.Transparency = ltr.Transparency;

				// Linetype (resolve name)
				using (var tr = ltr.Database.TransactionManager.StartOpenCloseTransaction())
				{
					var lt = tr.GetObject(ltr.LinetypeObjectId, CAD.OpenMode.ForRead) as CAD.LinetypeTableRecord;
					model.Linetype = lt?.Name ?? string.Empty;
				}

				// Plotting
				model.Plot = ltr.IsPlottable;
				model.PlotStyleNameId = ltr.PlotStyleNameId;

				// Material
				model.MaterialId = ltr.MaterialId;

				// Viewport behavior (only the simple flag)
				model.ViewportVisibilityDefault = ltr.ViewportVisibilityDefault;

				// Metadata
				model.Description = ltr.Description;
			});


			// LayerModel → LayerTableRecord
			Register<LayerModel, CAD.LayerTableRecord>((model, ltr) =>
			{
				// Core properties
				ltr.Name = model.Name;
				ltr.IsOff = !model.IsOn;
				ltr.IsFrozen = model.IsFrozen;
				ltr.IsLocked = model.IsLocked;

				// Visual properties
				ltr.Color = model.Color;
				ltr.LineWeight = model.Lineweight;
				ltr.Transparency = model.Transparency;
				ltr.ViewportVisibilityDefault = model.ViewportVisibilityDefault;

				// Linetype (resolve name → Id)
				var db = ltr.Database;
				using (var tr = db.TransactionManager.StartOpenCloseTransaction())
				{
					var ltTable = (CAD.LinetypeTable)tr.GetObject(db.LinetypeTableId, CAD.OpenMode.ForRead);

					if (model.Linetype is CAD.ObjectId id)
					{
							if (ltTable.Has(id))
							{
								ltr.LinetypeObjectId = id;
							}
					}
					

					tr.Commit();
				}

				// Plotting
				ltr.IsPlottable = model.Plot;
				ltr.PlotStyleNameId = model.PlotStyleNameId;

				// Material
				ltr.MaterialId = model.MaterialId;

				
				// Metadata
				ltr.Description = model.Description;
			});


			Register<LayerModel, LayerModel>((source, target) =>
			{

				target.Name = source.Name;
				target.IsOn = source.IsOn;
				target.IsFrozen = source.IsFrozen;
				target.IsLocked = source.IsLocked;

				target.Color = source.Color;
				target.Lineweight = source.Lineweight;
				target.Transparency = source.Transparency;

				target.Linetype = source.Linetype;

				target.Plot = source.Plot;
				target.PlotStyleNameId = source.PlotStyleNameId;
				target.ViewportVisibilityDefault = source.ViewportVisibilityDefault;
				target.MaterialId = source.MaterialId;

				target.Description = source.Description;
			});
			// LayerTableRecord → LayerTableRecord
			Register<CAD.LayerTableRecord, CAD.LayerTableRecord>((source, target) =>
			{
				target.Name = source.Name;
				target.IsOff = source.IsOff;
				target.IsFrozen = source.IsFrozen;
				target.IsLocked = source.IsLocked;

				target.Color = source.Color;
				target.LineWeight = source.LineWeight;
				target.Transparency = source.Transparency;

				target.LinetypeObjectId = source.LinetypeObjectId;

				target.IsPlottable = source.IsPlottable;
				target.PlotStyleNameId = source.PlotStyleNameId;

				target.MaterialId = source.MaterialId;
				target.ViewportVisibilityDefault = source.ViewportVisibilityDefault;

				target.Description = source.Description;
			});



			// Future mappers go here:
			// Register<Alignment, AlignmentModel>(...);
			// Register<Surface, SurfaceModel>(...);
			// Register<CogoPoint, CogoPointModel>(...);
		}
	}
}
