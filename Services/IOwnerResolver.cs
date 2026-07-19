using Autodesk.AutoCAD.DatabaseServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.Services
{
	public interface IOwnerResolver
	{
		ObjectId ResolveOwner(Type entityType);
	}
}
