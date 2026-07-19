using CAD=Autodesk.AutoCAD.DatabaseServices;
using C3D=Autodesk.Civil.DatabaseServices;
using C3DTechRibbon.Services.Factories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using System.Windows.Media.Media3D;

namespace C3DTechRibbon.Models
{
	public class CogoPointModel : IC3DModel
	{
		public static string ClassName => "AeccDbCogoPoint";
		public CAD.Database Database { get; }
		public CAD.ObjectId Id { get; init; }
		public CAD.ObjectId OwnerId { get; init; }
		public string TypeName => "CogoPoint";

		public double Northing { get; set; }
		public double Easting { get; set; }
		public double Elevation { get; set; }
		public Point3D	Location { get; set; }
		public string RawDescription { get; set; } = string.Empty;
		public string FullDescription { get; set; }=string.Empty;
		public CAD.ObjectId LabelStyleId { get; set; }
		public CAD.ObjectId MarkerStyleId { get; set; }
		public bool IsSurveyPoint { get; set; }
		public Dictionary<string, object> UserDefinedProperties { get; } = new();


	}
}
