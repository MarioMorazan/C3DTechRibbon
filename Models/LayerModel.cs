using CAD=Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.GraphicsSystem;
using Autodesk.Aec.DatabaseServices;

namespace C3DTechRibbon.Models
{
	public class LayerModel
	{
		// AutoCAD DB reference
		public CAD.ObjectId ObjectId { get; set; }
		public CAD.ObjectId OwnerId { get; set; }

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
	}

}
