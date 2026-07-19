using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Windows;
using C3DTechRibbon.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.Views.Managers
{
	public class LoaderLayerManager
	{
		private static PaletteSet _palette;

		public static void Load()
		{

			//TODO:LOAD LOGIC IN HERE MEANING DATA CONTEXT SET AND LAYER LOAD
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
				
				
				
				var vm = new ViewModels.LayerManagerViewModel
					(
					new CADRepository
					(
						HostApplicationServices.WorkingDatabase,
						new Services.Factories.ModelFactory(),
						new GeneralServices.CADMapper(),
						new CADTypeRegistry(),
						new CADOwnerResolver(HostApplicationServices.WorkingDatabase),
						new Services.Factories.AutodeskObjectCreator()
						)
					);
				
				
				
				
				control.DataContext = vm;




				if (control is not null)
				{
					_palette.AddVisual("PME Layer Manager", control);

				}
			}

			_palette.Visible = true;
		}
	}
}
