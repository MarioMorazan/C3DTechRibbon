using C3D = Autodesk.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using C3DTechRibbon.Buttons;
using Autodesk.Windows;

namespace C3DTechRibbon.Views
{
	public class CustomTab:Autodesk.Windows.RibbonTab
	{
		public CustomTab()
		{
			//Tab Name//
			this.Title = "PME_CAD Manager";
			this.Id = "Mario Morazan tab";
			this.IsActive = true;
			this.UID = "8b23e1d1-f31e-4aaf-aa81-1911c623961d";


			#region Panel Points
			C3D.RibbonPanelSource pointPanelSource = new C3D.RibbonPanelSource()
			{
				Title = "Point Utilities"
			};

			ControlsService.AddControls(pointPanelSource, new PointControlCollection());


			RibbonPanel pointPanel = new RibbonPanel()
			{
				Source = pointPanelSource,
				UID= "f3be645e-0d63-4f3d-bd9e-21e81a4034ee"
			};

			#endregion




			#region Layers

			C3D.RibbonPanelSource layersPanelSource = new C3D.RibbonPanelSource()
			{
				Title = "Layer Utilities"
			};

			ControlsService.AddControls(layersPanelSource, new LayerControlCollection());


			RibbonPanel layersPanel = new RibbonPanel()
			{
				Source = layersPanelSource,
				UID = "b66c1218-776b-493c-b9a7-4ccc08468a9a"
			};


			#endregion




			#region Add Panels to Tab

			this.Panels.Add(pointPanel);
			this.Panels.Add(layersPanel);




			#endregion


		}








	}
}
