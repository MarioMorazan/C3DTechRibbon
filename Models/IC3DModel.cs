using Autodesk.AutoCAD.DatabaseServices;
using C3DTechRibbon.Models;

namespace C3DTechRibbon.Services.Factories
{
	public interface IC3DModel:ICADModel
	{
         
		static string ClassName { get; }       
		Database Database { get; }      

	}
}