using Autodesk.AutoCAD.Internal.Render.RapidRT;
using Autodesk.Windows;
using C3DTechRibbon.Buttons.Layering;
using System.Collections;

namespace C3DTechRibbon.Views
{
	internal class LayerControlCollection : IEnumerable<RibbonItem>
	{
		List<Autodesk.Windows.RibbonItem> _controls = new List<Autodesk.Windows.RibbonItem>();


		public LayerControlCollection()
		{
			_controls.Add(new PMLayerManager());
		}

		public IEnumerator<RibbonItem> GetEnumerator()
		{
			return _controls.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return _controls.GetEnumerator();
		}
	}
}