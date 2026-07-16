using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;
using Autodesk.Windows;
using C3DTechRibbon.Extensions;
using C3DTechRibbon.Models;
using C3DTechRibbon.Views.Dialogs;
using System.IO;
using System.Windows.Input;
using AppServices = Autodesk.AutoCAD.ApplicationServices;
using C3D = Autodesk.Civil.ApplicationServices;
using CAD = Autodesk.AutoCAD.ApplicationServices;

namespace C3DTechRibbon.Buttons.Points
{
	public class ImportPointsWithLayerPrompt : RibbonButton
	{

		public ImportPointsWithLayerPrompt()
		{
			this.Name = "Import Points with Layer";
			this.Size = RibbonItemSize.Standard;
			ShowText = false;
			this.UID = "ccd3954f-f938-429e-9114-d2a9f60740d5";
			CommandHandler = new ImportPointsWithLayerPromptCommandHandler();
			CommandParameter = nameof(ImportPointsWithLayerPromptCommand.ImportPoints);
			Image = ImageHelperExtensions.LoadImageFromResource("Resources/Import_16x16.png");
		}

	}


	public class ImportPointsWithLayerPromptCommandHandler : ICommand
	{
		public event EventHandler? CanExecuteChanged;

		public bool CanExecute(object? parameter)
		{
			return true;
		}

		public void Execute(object? parameter)
		{

			AppServices.Document doc = CAD.Application.DocumentManager.MdiActiveDocument;
			if (doc != null)
			{
				// Send the command string followed by a newline (\n acts as pressing "Enter")
				doc.SendStringToExecute($"{nameof(ImportPointsWithLayerPromptCommand.ImportPoints)}\n", true, false, false);
			}


		}
	}

	public class ImportPointsWithLayerPromptCommand
	{
		[CommandMethod(nameof(ImportPoints))]
		public void ImportPoints()
		{
			Document acDoc = Application.DocumentManager.MdiActiveDocument;
			if (acDoc == null) return;

			Database acDb = acDoc.Database;
			Editor ed = acDoc.Editor;
			CivilDocument civilDoc = CivilApplication.ActiveDocument;

			if (civilDoc == null)
			{
				ed.WriteMessage("\nThis command can only be run in a Civil 3D drawing context.");
				return;
			}

			try
			{
				ImportDialog dialog = new ImportDialog(acDb, civilDoc);
				bool? result = Application.ShowModalWindow(Application.MainWindow.Handle, dialog);

				if (result == true)
				{
					string formatName = dialog.SelectedFormat;
					string pointGroupName = dialog.SelectedPointGroup;
					string layerName = dialog.SelectedLayer;

					using (DocumentLock docLock = acDoc.LockDocument())
					{
						using (Transaction tr = acDb.TransactionManager.StartTransaction())
						{
							try
							{
								ObjectId layerId = GetOrCreateLayer(acDb, tr, layerName);
								ObjectId pointGroupId = GetOrCreatePointGroup(civilDoc, pointGroupName);

								ObjectId originalClayer = acDb.Clayer;
								acDb.Clayer = layerId;

								PointFileFormat pointFormat = PointFileFormatCollection.GetPointFileFormats(acDb)[formatName];
								if (pointFormat == null)
								{
									ed.WriteMessage($"\nError: Selected format '{formatName}' was not found.");
									tr.Abort();
									return;
								}

								uint totalImported = 0;

								// Loop targeting the updated DataFile model type
								foreach (SurveyPointFile fileItem in dialog.SelectedFiles)
								{
									if (!File.Exists(fileItem.FilePath))
									{
										ed.WriteMessage($"\nWarning: Skipping file '{fileItem.FileNameOnly}'. File path not found.");
										continue;
									}

									ed.WriteMessage($"\nImporting points from '{fileItem.FileNameOnly}' using '{formatName}'...");

									uint fileImportedCount = CogoPointCollection.ImportPoints(
										fileItem.FilePath,
										pointFormat,
										false,
										false,
										false,
										pointGroupId
									);

									totalImported += fileImportedCount;
								}

								if (totalImported > 0)
								{
									using (var pg = tr.GetObject(pointGroupId, OpenMode.ForRead) as PointGroup)
									{
										if (pg != null)
										{
											foreach (uint pointNum in pg.GetPointNumbers())
											{
												ObjectId pointId = civilDoc.CogoPoints.GetPointByPointNumber(pointNum);
												if (pointId.IsValid && !pointId.IsErased)
												{
													var cogoPt = tr.GetObject(pointId, OpenMode.ForWrite) as CogoPoint;
													if (cogoPt != null)
													{
														cogoPt.LayerId = layerId;
													}
												}
											}
										}
									}
								}

								acDb.Clayer = originalClayer;
								tr.Commit();
								ed.WriteMessage($"\nSuccess: {totalImported} total points imported into group '{pointGroupName}' on layer '{layerName}'.");
							}
							catch (System.Exception ex)
							{
								tr.Abort();
								ed.WriteMessage($"\nError during database transaction execution: {ex.Message}");
							}
						}
					}
				}
				else
				{
					ed.WriteMessage("\nImport process canceled.");
				}
			}
			catch (System.Exception ex)
			{
				ed.WriteMessage($"\nFatal Error: {ex.Message}");
			}
		}

		private ObjectId GetOrCreateLayer(Database db, Transaction tr, string layerName)
		{
			var lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);

			if (lt.Has(layerName))
			{
				return lt[layerName];
			}

			lt.UpgradeOpen();
			using (var ltr = new LayerTableRecord())
			{
				ltr.Name = layerName;
				ObjectId newLayerId = lt.Add(ltr);
				tr.AddNewlyCreatedDBObject(ltr, true);
				return newLayerId;
			}
		}

		private ObjectId GetOrCreatePointGroup(CivilDocument civilDoc, string groupName)
		{
			if (civilDoc.PointGroups.Contains(groupName))
			{
				return civilDoc.PointGroups[groupName];
			}
			return civilDoc.PointGroups.Add(groupName);
		}

	}
}


