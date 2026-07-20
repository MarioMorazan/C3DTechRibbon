using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Windows;
using Autodesk.Civil.DatabaseServices;
using C3DTechRibbon.GeneralServices;
using C3DTechRibbon.Models;
using C3DTechRibbon.Services;
using C3DTechRibbon.ViewModels;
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
				var control = new LayerManagerControl();
				Initialize(control);

				_palette = new PaletteSet("Layer Manager")
				{
					Style = PaletteSetStyles.ShowCloseButton |
							PaletteSetStyles.ShowAutoHideButton |
							PaletteSetStyles.SingleColDock,

					DockEnabled = DockSides.Left | DockSides.Right,

				};


				if (control is not null)
				{
					Initialize(control);
					_palette.AddVisual("PME Layer Manager", control);

				}
			}

			_palette.Visible = true;
		}



		private static void Initialize(LayerManagerControl control)
		{

			var repo = new CADRepository
				(
					HostApplicationServices.WorkingDatabase,
					new Services.Factories.ModelFactory(),
					new GeneralServices.CADMapper(),
					new CADTypeRegistry(),
					new CADOwnerResolver(HostApplicationServices.WorkingDatabase),
					new Services.Factories.AutodeskObjectCreator()
					);


			var vm = new ViewModels.LayerManagerViewModel(repo);

			var layers = repo.GetAllOfType<LayerModel>();
			foreach (var lyr in layers)
			{
				if (lyr is not LayerModel) throw new InvalidOperationException($"{lyr.TypeName}  is not a layer and cant be loaded");
				LayerViewModel model = new LayerViewModel((LayerModel)lyr);

				vm.Layers.Add(model);
			}

			vm.IsInitialized = true;
			control.DataContext = vm;

		}
	}
}
