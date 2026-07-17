using Autodesk.AutoCAD.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.Views.Managers
{
	public class LayerManagerPalette
	{
		private static PaletteSet _palette;

		public static void Show()
		{
			if (_palette == null)
			{
				_palette = new PaletteSet("Layer Manager")
				{
					Style = PaletteSetStyles.ShowCloseButton |
							PaletteSetStyles.ShowAutoHideButton |
							PaletteSetStyles.SingleColDock,
							
					DockEnabled = DockSides.Left | DockSides.Right 
				};

				var control = new LayerManagerControl();
				if (control is not null)
				{
				_palette.AddVisual("PME Layer Manager", control);

				}
			}

			_palette.Visible = true;
		}
	}
}
