using C3DTechRibbon.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace C3DTechRibbon.ViewModels
{
	public class LayerManagerViewModel : INotifyPropertyChanged, INotifyPropertyChanging
	{
		public event PropertyChangedEventHandler PropertyChanged;
		public event PropertyChangingEventHandler PropertyChanging;

		private string _searchText;
		public string SearchText
		{
			get => _searchText;
			set
			{
				// Notify BEFORE change
				PropertyChanging?.Invoke(this, new PropertyChangingEventArgs(nameof(SearchText)));

				_searchText = value;

				// Notify AFTER change
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SearchText)));

				ApplySearchFilter();
			}
		}

		// Collections
		public ObservableCollection<LayerModel> Layers { get; set; }
			= new ObservableCollection<LayerModel>();

		public ObservableCollection<LayerGroupModel> Groups { get; set; }
			= new ObservableCollection<LayerGroupModel>();

		// Filtering logic
		private ObservableCollection<LayerModel> _allLayers
			= new ObservableCollection<LayerModel>();

		private void ApplySearchFilter()
		{
			Layers.Clear();

			if (string.IsNullOrWhiteSpace(SearchText))
			{
				foreach (var layer in _allLayers)
					Layers.Add(layer);
				return;
			}

			string filter = SearchText.ToLower();

			foreach (var layer in _allLayers)
			{
				if (layer.Name.ToLower().Contains(filter) ||
					layer.Description?.ToLower().Contains(filter) == true )
				{
					Layers.Add(layer);
				}
			}
		}
	}
}
