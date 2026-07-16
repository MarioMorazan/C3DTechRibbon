using Autodesk.Windows;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.Buttons
{
	internal class PointControlCollection:IEnumerable<Autodesk.Windows.RibbonItem>
	{
		List<Autodesk.Windows.RibbonItem> _controls = new List<Autodesk.Windows.RibbonItem>();

		public PointControlCollection()
		{
			
			_controls.Add(new Points.ImportPointsWithLayerPrompt());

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
