using AD=Autodesk.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Ribbon;

namespace C3DTechRibbon.Views
{
	internal class InitializeCustomRibbonTabs
	{
		public static Autodesk.Windows.RibbonTab InitializeRibbon(AD.RibbonControl masterRibbon)
		{
			CustomTab customTab = new CustomTab();
			masterRibbon.Tabs.Add(customTab);

			// Tell the tab it needs to render its layout
			customTab.IsEnabled = true;
			customTab.IsVisible = true;

			// Force the ribbon control itself to update its visual layout
			masterRibbon.UpdateLayout();
			return customTab;
		}
	}
}
