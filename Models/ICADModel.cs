using Autodesk.AutoCAD.DatabaseServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.Models
{
	public interface ICADModel
	{
		public ObjectId Id { get; init; }
		public ObjectId OwnerId { get; init; }
		public string TypeName { get;}
	}
}
