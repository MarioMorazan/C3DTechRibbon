using Autodesk.AutoCAD.DatabaseServices;
using C3DTechRibbon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.Services.Factories
{


	public interface IModelFactory<T>:IModelFactory where T : ICADModel
	{
		T Create(DBObject dbObj);
	}

	public interface IModelFactory
	{
		ICADModel Create(DBObject dbObj);
	}
}
