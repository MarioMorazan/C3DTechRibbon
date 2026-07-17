using System;
using System.IO;
using RT=Autodesk.AutoCAD.Runtime;
using AD=Autodesk.Windows;
using C3DTechRibbon.Views;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.Windows;
using Autodesk.AutoCAD.GraphicsInterface;
using C3DTechRibbon.GeneralServices;

// Tells Civil 3D to instantiate this class automatically on startup
[assembly: RT.ExtensionApplication(typeof(C3DTechRibbbon.RibbonLoader))]

namespace C3DTechRibbbon
{
	public class RibbonLoader : RT.IExtensionApplication
	{
		public void Initialize()
		{
			try
			{
				// If Civil 3D's ribbon control isn't built yet, wait for it
				if (AD.ComponentManager.Ribbon == null)
				{
					AD.ComponentManager.ItemInitialized += ComponentManager_ItemInitialized;
				}
				else
				{
					PM_Mapper.RegisterMappings();
					var tab=InitializeCustomRibbonTabs.InitializeRibbon(AD.ComponentManager.Ribbon);
					
					tab.IsVisible = false;
					tab.IsVisible = true;
					tab.IsActive = false; // Optionally set the active tab to the first one
					tab.IsActive = true;
					AD.ComponentManager.Ribbon.UpdateLayout();
				}
			}
			catch (RT.Exception ex)
			{
				// Try to report to the active document editor if present, otherwise write a temp log
				var doc = Application.DocumentManager.MdiActiveDocument;
				if (doc != null && doc.Editor != null)
				{
					doc.Editor.WriteMessage($"\n[C3DTechRibbon] Initialize error: {ex.Message}");
				}
				else
				{
					try
					{
						var path = Path.Combine(Path.GetTempPath(), "C3DTechRibbon_Init.log");
						File.AppendAllText(path, DateTime.UtcNow + " - " + ex.ToString() + Environment.NewLine);
					}
					catch
					{
						// suppressed - diagnostics best-effort only
					}
				}
			}
		}

		private void ComponentManager_ItemInitialized(object? sender, RibbonItemEventArgs e)
		{
			// Once the global Ribbon interface exists, build your custom tab
			if (AD.ComponentManager.Ribbon != null)
			{
				AD.ComponentManager.ItemInitialized -= ComponentManager_ItemInitialized;
				PM_Mapper.RegisterMappings();
				var tab = InitializeCustomRibbonTabs.InitializeRibbon(AD.ComponentManager.Ribbon);
				tab.IsVisible = false;
				tab.IsVisible = true;
				tab.IsActive = false; // Optionally set the active tab to the first one
				tab.IsActive = true;
				AD.ComponentManager.Ribbon.UpdateLayout();

			}
		}


		public void Terminate()
		{
			// Cleanup logic if needed when plugin unloads
		}
	}
}
