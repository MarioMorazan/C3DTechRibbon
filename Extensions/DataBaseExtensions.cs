// Alias AutoCAD DB namespace
// AutoCAD namespaces
using Autodesk.Aec.DatabaseServices;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
// Civil 3D namespaces
using Autodesk.Civil;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;
// Your project namespaces
using C3DTechRibbon.Models;
// Collections & LINQ
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Runtime.Versioning;
using System.Windows.Documents;
using System.Windows.Media;
using C3D=Autodesk.Civil.DatabaseServices;
using CAD = Autodesk.AutoCAD.DatabaseServices;

namespace C3DTechRibbon.Extensions
{
	public static class DatabaseExtensions
	{

		public static List<CAD.ObjectId> GetAllOfType(this CAD.Database db, Type dbObjectType)
		{
			List<CAD.ObjectId> results = new List<CAD.ObjectId>();

			using (CAD.Transaction tr = db.TransactionManager.StartTransaction())
			{
				var civDoc = CivilDocument.GetCivilDocument(db);

				// -----------------------------
				// Civil 3D: Corridors
				// -----------------------------
				if (dbObjectType == typeof(Corridor))
				{
					foreach (CAD.ObjectId id in civDoc.CorridorCollection) results.Add(id);
				}
				// -----------------------------
				// Civil 3D: Assemblies
				// -----------------------------
				else if (dbObjectType == typeof(Assembly))
				{
					foreach (CAD.ObjectId id in civDoc.AssemblyCollection) results.Add(id);
				}
				// -----------------------------
				// Civil 3D: Subassemblies
				// -----------------------------
				else if (dbObjectType == typeof(Subassembly))
				{
					foreach (CAD.ObjectId id in civDoc.SubassemblyCollection) results.Add(id);
				}
				// -----------------------------
				// Civil 3D: Surfaces
				// -----------------------------
				else if (typeof(C3D.Surface).IsAssignableFrom(dbObjectType))
				{
					foreach (CAD.ObjectId id in civDoc.GetSurfaceIds()) results.Add(id);
				}
				// -----------------------------
				// Civil 3D: Alignments
				// -----------------------------
				else if (dbObjectType == typeof(Alignment))
				{
					foreach (CAD.ObjectId id in civDoc.GetAlignmentIds()) results.Add(id);
				}
				// -----------------------------
				// Civil 3D: Profiles
				// -----------------------------
				else if (dbObjectType == typeof(Profile))
				{
					foreach (CAD.ObjectId alId in civDoc.GetAlignmentIds())
					{
						var al = (C3D.Alignment)tr.GetObject(alId, CAD.OpenMode.ForRead);
						foreach (CAD.ObjectId id in al.GetProfileIds()) results.Add(id);
					}
				}
				// -----------------------------
				// Civil 3D: Profile Views
				// -----------------------------
				else if (dbObjectType == typeof(ProfileView))
				{
					foreach (CAD.ObjectId alId in civDoc.GetAlignmentIds())
					{
						var al = (C3D.Alignment)tr.GetObject(alId, CAD.OpenMode.ForRead);
						foreach (CAD.ObjectId id in al.GetProfileViewIds()) results.Add(id);
					}
				}
				// -----------------------------
				// Civil 3D: Sample Line Groups
				// -----------------------------
				else if (dbObjectType == typeof(SampleLineGroup))
				{
					foreach (CAD.ObjectId alId in civDoc.GetAlignmentIds())
					{
						var al = (C3D.Alignment)tr.GetObject(alId, CAD.OpenMode.ForRead);
						foreach (CAD.ObjectId slgId in al.GetSampleLineGroupIds()) results.Add(slgId);
					}
				}
				// -----------------------------
				// Civil 3D: Section Views
				// -----------------------------
				else if (dbObjectType == typeof(SectionView))
				{
					foreach (CAD.ObjectId alId in civDoc.GetAlignmentIds())
					{
						var al = (C3D.Alignment)tr.GetObject(alId, CAD.OpenMode.ForRead);
						foreach (CAD.ObjectId slgId in al.GetSampleLineGroupIds())
						{
							var slg = (C3D.SampleLineGroup)tr.GetObject(slgId, CAD.OpenMode.ForRead);
							foreach (C3D.SectionViewGroup svg in slg.SectionViewGroups)
							{
								foreach (CAD.ObjectId id in svg.GetSectionViewIds()) results.Add(id);
							}
						}
					}
				}
				// -----------------------------
				// Civil 3D: Intersections
				// -----------------------------
				else if (dbObjectType == typeof(Intersection))
				{
					foreach (CAD.ObjectId id in civDoc.GetIntersectionIds()) results.Add(id);
				}
				// -----------------------------
				// Civil 3D: Feature Lines
				// -----------------------------
				else if (dbObjectType == typeof(FeatureLine))
				{
					foreach (CAD.ObjectId id in civDoc.GetSitelessFeatureLineIds()) results.Add(id);
					foreach (CAD.ObjectId siteId in civDoc.GetSiteIds())
					{
						var site = (C3D.Site)tr.GetObject(siteId, CAD.OpenMode.ForRead);
						foreach (CAD.ObjectId id in site.GetFeatureLineIds()) results.Add(id);
					}
				}
				// -----------------------------
				// Civil 3D: Sites
				// -----------------------------
				else if (dbObjectType == typeof(Site))
				{
					foreach (CAD.ObjectId id in civDoc.GetSiteIds()) results.Add(id);
				}
				// -----------------------------
				// Civil 3D: Parcels
				// -----------------------------
				else if (dbObjectType == typeof(Parcel))
				{
					foreach (CAD.ObjectId siteId in civDoc.GetSiteIds())
					{
						var site = (C3D.Site)tr.GetObject(siteId, CAD.OpenMode.ForRead);
						foreach (CAD.ObjectId id in site.GetParcelIds()) results.Add(id);
					}
				}
				// -----------------------------
				// Civil 3D: COGO Points
				// -----------------------------
				else if (dbObjectType == typeof(CogoPoint))
				{
					foreach (CAD.ObjectId pt in civDoc.CogoPoints) results.Add(pt);
				}
				// -----------------------------
				// Civil 3D: Pipe/Pressure Networks
				// -----------------------------
				else if (dbObjectType == typeof(C3D.Network))
				{
					foreach (CAD.ObjectId id in civDoc.GetPipeNetworkIds()) results.Add(id);
				}
				else if (dbObjectType == typeof(C3D.PressurePipeNetwork))
				{
					foreach (CAD.ObjectId id in civDoc.GetPressurePipeNetworkIds()) results.Add(id);
				}
				// -----------------------------
				// AutoCAD: Tables/Entities
				// -----------------------------
				else if (dbObjectType == typeof(CAD.LayerTableRecord))
				{
					var table = (CAD.LayerTable)tr.GetObject(db.LayerTableId, CAD.OpenMode.ForRead);
					foreach (CAD.ObjectId id in table) results.Add(id);
				}
				else if (dbObjectType == typeof(CAD.BlockTableRecord))
				{
					var table = (CAD.BlockTable)tr.GetObject(db.BlockTableId, CAD.OpenMode.ForRead);
					foreach (CAD.ObjectId id in table) results.Add(id);
				}
				else if (typeof(CAD.Entity).IsAssignableFrom(dbObjectType))
				{
					var space = (CAD.BlockTableRecord)tr.GetObject(db.CurrentSpaceId, CAD.OpenMode.ForRead);
					foreach (CAD.ObjectId id in space) results.Add(id);
				}
				else
				{
					throw new InvalidOperationException($"Unsupported DBObject type: {dbObjectType.Name}");
				}

				tr.Commit();
			}

			return results;
		}


		public static List<CAD.ObjectId> GetAllIds(this CAD.Database db)
		{
			List<CAD.ObjectId> results = new List<CAD.ObjectId>();

			using (CAD.Transaction tr = db.TransactionManager.StartTransaction())
			{
				var civDoc = CivilDocument.GetCivilDocument(db);

				// 1. Corridors
				foreach (CAD.ObjectId id in civDoc.CorridorCollection) results.Add(id);

				// 2. Assemblies
				foreach (CAD.ObjectId id in civDoc.AssemblyCollection) results.Add(id);

				// 3. Subassemblies
				foreach (CAD.ObjectId id in civDoc.SubassemblyCollection) results.Add(id);

				// 4. Surfaces
				foreach (CAD.ObjectId id in civDoc.GetSurfaceIds()) results.Add(id);

				// 5. Alignments
				foreach (CAD.ObjectId id in civDoc.GetAlignmentIds()) results.Add(id);

				// 6. Profiles
				foreach (CAD.ObjectId alId in civDoc.GetAlignmentIds())
				{
					var al = (C3D.Alignment)tr.GetObject(alId, CAD.OpenMode.ForRead);
					foreach (CAD.ObjectId id in al.GetProfileIds()) results.Add(id);
				}

				// 7. Profile Views
				foreach (CAD.ObjectId alId in civDoc.GetAlignmentIds())
				{
					var al = (C3D.Alignment)tr.GetObject(alId, CAD.OpenMode.ForRead);
					foreach (CAD.ObjectId id in al.GetProfileViewIds()) results.Add(id);
				}

				// 8. Sample Line Groups
				foreach (CAD.ObjectId alId in civDoc.GetAlignmentIds())
				{
					var al = (C3D.Alignment)tr.GetObject(alId, CAD.OpenMode.ForRead);
					foreach (CAD.ObjectId slgId in al.GetSampleLineGroupIds()) results.Add(slgId);
				}

				// 9. Section Views
				foreach (CAD.ObjectId alId in civDoc.GetAlignmentIds())
				{
					var al = (C3D.Alignment)tr.GetObject(alId, CAD.OpenMode.ForRead);
					foreach (CAD.ObjectId slgId in al.GetSampleLineGroupIds())
					{
						var slg = (C3D.SampleLineGroup)tr.GetObject(slgId, CAD.OpenMode.ForRead);
						foreach (C3D.SectionViewGroup svg in slg.SectionViewGroups)
						{
							foreach (CAD.ObjectId id in svg.GetSectionViewIds()) results.Add(id);
						}
					}
				}

				// 10. Intersections
				foreach (CAD.ObjectId id in civDoc.GetIntersectionIds()) results.Add(id);

				// 11. Feature Lines
				foreach (CAD.ObjectId id in civDoc.GetSitelessFeatureLineIds()) results.Add(id);
				foreach (CAD.ObjectId siteId in civDoc.GetSiteIds())
				{
					var site = (C3D.Site)tr.GetObject(siteId, CAD.OpenMode.ForRead);
					foreach (CAD.ObjectId id in site.GetFeatureLineIds()) results.Add(id);
				}

				// 12. Sites
				foreach (CAD.ObjectId id in civDoc.GetSiteIds()) results.Add(id);

				// 13. Parcels
				foreach (CAD.ObjectId siteId in civDoc.GetSiteIds())
				{
					var site = (C3D.Site)tr.GetObject(siteId, CAD.OpenMode.ForRead);
					foreach (CAD.ObjectId id in site.GetParcelIds()) results.Add(id);
				}

				// 14. COGO Points
				foreach (CAD.ObjectId pt in civDoc.CogoPoints) results.Add(pt);

				// 15. Pipe/Pressure Networks
				foreach (CAD.ObjectId id in civDoc.GetPipeNetworkIds()) results.Add(id);
				foreach (CAD.ObjectId id in civDoc.GetPressurePipeNetworkIds()) results.Add(id);

				// 16. Layers
				var layerTable = (CAD.LayerTable)tr.GetObject(db.LayerTableId, CAD.OpenMode.ForRead);
				foreach (CAD.ObjectId id in layerTable) results.Add(id);

				// 17. Blocks
				var blockTable = (CAD.BlockTable)tr.GetObject(db.BlockTableId, CAD.OpenMode.ForRead);
				foreach (CAD.ObjectId id in blockTable) results.Add(id);

				// 18. Entities
				var space = (CAD.BlockTableRecord)tr.GetObject(db.CurrentSpaceId, CAD.OpenMode.ForRead);
				foreach (CAD.ObjectId id in space) results.Add(id);

				tr.Commit();
			}

			return results;
		}

	}
}
