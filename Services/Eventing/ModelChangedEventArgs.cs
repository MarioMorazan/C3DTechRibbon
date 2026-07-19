using Autodesk.AutoCAD.DatabaseServices;
using C3DTechRibbon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.Services.Eventing
{
	public class ModelChangedEventArgs:EventArgs
	{
		public ICADModel Model { get; }
		public ChangeType Change { get;  }

		public ModelChangedEventArgs(ChangeType change, ICADModel model)
		{
			Change = change;
			Model = model;
		}

	}

	public enum ChangeType
	{
		Appended, Modified, Removed
	}

}
