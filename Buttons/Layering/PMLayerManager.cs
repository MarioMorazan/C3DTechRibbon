using Autodesk.AutoCAD.Runtime;
using Autodesk.Windows;
using C3DTechRibbon.Buttons.Points;
using C3DTechRibbon.Extensions;
using C3DTechRibbon.Services;
using C3DTechRibbon.Views.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using AppServices = Autodesk.AutoCAD.ApplicationServices;
using C3D = Autodesk.Civil.ApplicationServices;
using CAD = Autodesk.AutoCAD.ApplicationServices;

namespace C3DTechRibbon.Buttons.Layering
{
	public class PMLayerManager : RibbonButton
	{
		public PMLayerManager()
		{
			this.Name = "Import Points with Layer";
			this.Size = RibbonItemSize.Large;
			ShowText = true;
			this.UID = "382206cd-7dc9-4a98-b82c-3184a8dd56d0";
			CommandHandler = new LaunchLayerPalleteHandler();
			CommandParameter = nameof(LaunchLayerPalleteCommand.Launch);
			Image = ImageHelperExtensions.LoadImageFromResource("Resources/LayerManager_32x32.png");
		}
	}

	public class LaunchLayerPalleteHandler : ICommand
	{
		public event EventHandler? CanExecuteChanged;

		public bool CanExecute(object? parameter)
		{
			return true;
		}

		public void Execute(object? parameter)
		{
			AppServices.Document doc = CAD.Application.DocumentManager.MdiActiveDocument;
			if (doc != null)
			{
				// Send the command string followed by a newline (\n acts as pressing "Enter")
				doc.SendStringToExecute($"{nameof(LaunchLayerPalleteCommand.Launch)}\n", true, false, false);
			}

		}
	}

	public class LaunchLayerPalleteCommand
	{
		[CommandMethod(nameof(Launch))]
		public void Launch()
		{
			LayerManagerPalette.Show();
		}
	}
}
