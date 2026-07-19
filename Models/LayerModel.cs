using CAD=Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.GraphicsSystem;
using Autodesk.Aec.DatabaseServices;
using Autodesk.AutoCAD.DatabaseServices;
using C3DTechRibbon.GeneralServices;

namespace C3DTechRibbon.Models
{
	public class LayerModel:ICADModel
	{

		// AutoCAD DB reference
	

		public CAD.ObjectId Id { get; init; }
		public CAD.ObjectId OwnerId { get; init; }

		// Core properties
		public string Name { get; set; }  = string.Empty;
		public bool IsOn { get; set; }               // derived from !IsOff
		public bool IsFrozen { get; set; }
		public bool IsLocked { get; set; }

		// Visual properties
		public Color? Color { get; set; }            // ACI or TrueColor
		public object? Linetype { get; set; }         // resolved from LinetypeObjectId
		public CAD.LineWeight Lineweight { get; set; }
		public Transparency Transparency { get; set; }

		// Plotting
		public bool Plot { get; set; }               // derived from IsPlottable
		public CAD.ObjectId PlotStyleNameId { get; set; }

		// Material
		public CAD.ObjectId MaterialId { get; set; }

		// Viewport-specific
		public bool ViewportVisibilityDefault { get; set; }


		// Metadata
		public string Description { get; set; }=string.Empty;
		public string TypeName => "LayerTableRecord";
	}

}
