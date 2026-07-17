using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;
using C3DTechRibbon.Models;
using C3DTechRibbon.Views.Dialogs;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace C3DTechRibbon.Views.Dialogs
{

	//Todo: Fix Graphics and icons.
	//Todo: Check the import validation for issues with different formats and delimiters. Found one with space and comma delimiters already.
	//Todo: Copy Layer instead of brand new layer. If the layer exists, use it. If not, create it. Same for Point Group.
	//Todo: Cheack if its possible to do a point group to layer mapping so point groups have their own layer. This would be a nice feature to have.
	//Todo: Refactor the Method PopulateData by adding services to interact with the database and civil document. This will make the code more modular and easier to maintain.
	public partial class ImportDialog : Window
	{
		// Bind the list directly to the updated SurveyPointFile model
		public ObservableCollection<SurveyPointFile> SelectedFiles { get; set; } = new ObservableCollection<SurveyPointFile>();

		// Properties passed back to the Command Execution
		public string SelectedFormat { get; private set; }
		public string SelectedPointGroup { get; private set; }
		public string SelectedLayer { get; private set; }

		private ObservableCollection<string> _layersList = new ObservableCollection<string>();
		private ObservableCollection<string> _pointGroupsList = new ObservableCollection<string>();

		public ImportDialog(Database db, CivilDocument civilDoc)
		{
			InitializeComponent();
			FileListView.ItemsSource = SelectedFiles;
			PopulateData(db, civilDoc);
		}

		private void PopulateData(Database db, CivilDocument civilDoc)
		{
			using (Transaction tr = db.TransactionManager.StartTransaction())
			{
				try
				{
					// 1. Populate Layers Dropdown
					var lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
					var sortedLayers = new List<string>();
					foreach (ObjectId id in lt)
					{
						var ltr = (LayerTableRecord)tr.GetObject(id, OpenMode.ForRead);
						if (!ltr.IsErased) sortedLayers.Add(ltr.Name);
					}
					sortedLayers.Sort();
					_layersList = new ObservableCollection<string>(sortedLayers);
					cmbLayers.ItemsSource = _layersList;

					string defaultLayer = "V-NODE";
					if (!_layersList.Contains(defaultLayer)) _layersList.Add(defaultLayer);
					cmbLayers.SelectedItem = defaultLayer;

					// 2. Populate Point Groups (Filter out the system "_All Points")
					var sortedGroups = new List<string>();
					foreach (ObjectId pgId in civilDoc.PointGroups)
					{
						var pg = tr.GetObject(pgId, OpenMode.ForRead) as PointGroup;
						if (pg != null && !pg.IsErased)
						{
							if (pg.Name.Equals("_All Points", StringComparison.OrdinalIgnoreCase)) continue;
							sortedGroups.Add(pg.Name);
						}
					}
					sortedGroups.Sort();
					_pointGroupsList = new ObservableCollection<string>(sortedGroups);
					cmbPointGroups.ItemsSource = _pointGroupsList;

					string defaultGroup = "ImportedPoints_Group";
					if (!_pointGroupsList.Contains(defaultGroup)) _pointGroupsList.Add(defaultGroup);
					cmbPointGroups.SelectedItem = defaultGroup;

					// 3. Populate Formats ListBox
					var formats = new List<string>();
					PointFileFormatCollection formatCollection = PointFileFormatCollection.GetPointFileFormats(db);
					foreach (PointFileFormat format in formatCollection)
					{
						if (format != null) formats.Add(format.Name);
					}
					formats.Sort();
					lstFormats.ItemsSource = formats;

					string defaultFormat = "PNEZD (comma delimited)";
					if (formats.Contains(defaultFormat)) lstFormats.SelectedItem = defaultFormat;
					else if (formats.Count > 0) lstFormats.SelectedIndex = 0;

					tr.Commit();
				}
				catch (Exception ex)
				{
					tr.Abort();
					MessageBox.Show($"Error loading CAD data: {ex.Message}");
				}
			}
		}

		private void BtnAddFiles_Click(object sender, RoutedEventArgs e)
		{
			OpenFileDialog fileDialog = new OpenFileDialog
			{
				Filter = "Point Files (*.txt;*.csv;*.xyz;*.pnezd)|*.txt;*.csv;*.xyz;*.pnezd|All Files (*.*)|*.*",
				Title = "Select Point Files",
				Multiselect = true
			};

			if (fileDialog.ShowDialog() == true)
			{
				foreach (string path in fileDialog.FileNames)
				{
					// Prevent duplicate files from being added to the list
					bool alreadyAdded = SelectedFiles.Any(f => f.FilePath.Equals(path, StringComparison.OrdinalIgnoreCase));
					if (!alreadyAdded)
					{
						SelectedFiles.Add(new SurveyPointFile { FilePath = path });
					}
				}
				ValidateAllFiles();
			}
		}

		private void BtnRemoveFiles_Click(object sender, RoutedEventArgs e)
		{
			var selectedItems = FileListView.SelectedItems.Cast<SurveyPointFile>().ToList();
			foreach (var item in selectedItems)
			{
				SelectedFiles.Remove(item);
			}
			ValidateAllFiles();
		}

		private void FileListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			// Enable the remove button only if an item in the list is selected
			btnRemoveFiles.IsEnabled = FileListView.SelectedItems.Count > 0;
		}

		private void BtnNewPointGroup_Click(object sender, RoutedEventArgs e)
		{
			NewNameDialog inputDlg = new NewNameDialog("point group") { Owner = this };
			if (inputDlg.ShowDialog() == true)
			{
				string newGroupName = inputDlg.EnteredName;
				if (!_pointGroupsList.Contains(newGroupName)) _pointGroupsList.Add(newGroupName);
				cmbPointGroups.SelectedItem = newGroupName;
				ValidateOverallInputs();
			}
		}

		private void BtnNewLayer_Click(object sender, RoutedEventArgs e)
		{
			NewNameDialog inputDlg = new NewNameDialog("layer") { Owner = this };
			if (inputDlg.ShowDialog() == true)
			{
				string newLayerName = inputDlg.EnteredName;
				if (!_layersList.Contains(newLayerName)) _layersList.Add(newLayerName);
				cmbLayers.SelectedItem = newLayerName;
				ValidateOverallInputs();
			}
		}

		private void LstFormats_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			ValidateAllFiles();
		}

		private void ValidateAllFiles()
		{
			string selectedFormat = lstFormats.SelectedItem?.ToString();
			if (string.IsNullOrEmpty(selectedFormat)) return;

			foreach (var file in SelectedFiles)
			{
				ValidateFileFormat(file, selectedFormat);
			}

			ValidateOverallInputs();
		}

		private void ValidateFileFormat(SurveyPointFile file, string format)
		{
			if (!File.Exists(file.FilePath))
			{
				file.StatusIcon = "❌";
				file.StatusColor = "Red";
				file.ValidationMessage = "File does not exist.";
				return;
			}

			try
			{
				// Read up to 3 non-empty rows to verify formatting
				var testLines = File.ReadLines(file.FilePath)
									.Where(line => !string.IsNullOrWhiteSpace(line))
									.Take(3)
									.ToList();

				if (!testLines.Any())
				{
					file.StatusIcon = "❌";
					file.StatusColor = "Red";
					file.ValidationMessage = "The file is empty.";
					return;
				}

				int expectedColumns = 0;
				char delimiter = format.IndexOf("space", StringComparison.OrdinalIgnoreCase) >= 0 ? ' ' : ',';

				// Establish expected column count based on standard formats
				if (format.Contains("PNEZD") || format.Contains("PENZD")) expectedColumns = 5;
				else if (format.Contains("PNE")) expectedColumns = 3;

				foreach (var line in testLines)
				{
					var columns = line.Split(delimiter);

					if (expectedColumns > 0 && columns.Length < expectedColumns)
					{
						file.StatusIcon = "❌";
						file.StatusColor = "Red";
						file.ValidationMessage = $"Parsing error: Expected at least {expectedColumns} columns, found {columns.Length}.";
						return;
					}

					// Strict coordinate validation for PNEZD and PENZD formats
					if (format.Contains("PNEZD") || format.Contains("PENZD"))
					{
						int northIndex = format.StartsWith("PENZD") ? 2 : 1;
						int eastIndex = format.StartsWith("PENZD") ? 1 : 2;

						if (!double.TryParse(columns[northIndex], out _) || !double.TryParse(columns[eastIndex], out _))
						{
							file.StatusIcon = "❌";
							file.StatusColor = "Red";
							file.ValidationMessage = "Parsing error: Northing or Easting coordinates are not valid numbers.";
							return;
						}

						if (expectedColumns >= 4 && !double.TryParse(columns[3], out _))
						{
							file.StatusIcon = "❌";
							file.StatusColor = "Red";
							file.ValidationMessage = "Parsing error: Elevation value is not a valid number.";
							return;
						}
					}
				}

				file.StatusIcon = "✔️";
				file.StatusColor = "Green";
				file.ValidationMessage = "Format verified successfully! Ready to import.";
			}
			catch (Exception ex)
			{
				file.StatusIcon = "⚠️";
				file.StatusColor = "Orange";
				file.ValidationMessage = $"Could not parse file: {ex.Message}";
			}
		}

		private void ValidateOverallInputs()
		{
			bool hasFiles = SelectedFiles.Count > 0;
			// The Import button will only enable if ALL selected files pass formatting checks
			bool allFilesValid = hasFiles && SelectedFiles.All(f => f.StatusIcon == "✔️");

			btnImport.IsEnabled = allFilesValid &&
								  lstFormats.SelectedItem != null &&
								  cmbPointGroups.SelectedItem != null &&
								  cmbLayers.SelectedItem != null;
		}

		private void BtnImport_Click(object sender, RoutedEventArgs e)
		{
			SelectedFormat = lstFormats.SelectedItem?.ToString();
			SelectedPointGroup = cmbPointGroups.SelectedItem?.ToString();
			SelectedLayer = cmbLayers.SelectedItem?.ToString();

			this.DialogResult = true;
			this.Close();
		}

		private void BtnCancel_Click(object sender, RoutedEventArgs e)
		{
			this.DialogResult = false;
			this.Close();
		}
	}
}