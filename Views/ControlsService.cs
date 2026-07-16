using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C3D = Autodesk.Windows;

namespace C3DTechRibbon.Views
{
	internal class ControlsService
	{
		internal static void AddControls(C3D.RibbonPanelSource panelSource, IEnumerable<C3D.RibbonItem> controls)
		{
			foreach (var control in controls)
			{
				panelSource.Items.Add(control);
			}
		}
	}
}
