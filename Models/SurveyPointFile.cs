using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.Models
{
	public class SurveyPointFile : INotifyPropertyChanged
	{
		private string _filePath=string.Empty;
		private string _statusIcon = "❌"; // Default status is unvalidated/failed
		private string _statusColor = "Red";
		private string _validationMessage = "Pending validation...";

		public string FilePath
		{
			get => _filePath;
			set
			{
				_filePath = value;
				OnPropertyChanged();
				// Helper to display just the file name in the UI list
				OnPropertyChanged(nameof(FileNameOnly));
			}
		}

		public string FileNameOnly => System.IO.Path.GetFileName(FilePath);

		public string StatusIcon
		{
			get => _statusIcon;
			set { _statusIcon = value; OnPropertyChanged(); }
		}

		public string StatusColor
		{
			get => _statusColor;
			set { _statusColor = value; OnPropertyChanged(); }
		}

		public string ValidationMessage
		{
			get => _validationMessage;
			set { _validationMessage = value; OnPropertyChanged(); }
		}

		public event PropertyChangedEventHandler? PropertyChanged;
		protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
