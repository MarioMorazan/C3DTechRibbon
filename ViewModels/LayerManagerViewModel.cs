using Autodesk.AutoCAD.DatabaseServices;
using C3DTechRibbon.Models;
using C3DTechRibbon.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace C3DTechRibbon.ViewModels
{

	//TODO: WORK ON LOADING LAYERS FOR TESTING AND ON THE COMMANDS.
	public class LayerManagerViewModel : INotifyPropertyChanged, INotifyPropertyChanging
	{
		public event PropertyChangedEventHandler PropertyChanged;
		public event PropertyChangingEventHandler PropertyChanging;


		public LayerManagerViewModel(ICADRepository dbObjectRepository)
		{
				_repo=dbObjectRepository;
			_repo.ObjectChanged += Repository_ModelChanged;

		}

		private void Repository_ModelChanged(object? sender, Services.Eventing.ModelChangedEventArgs e)
		{
			switch (e.Change)
			{
				case Services.Eventing.ChangeType.Appended:
					if (e.Model is LayerModel lyr && !Layers.Any(lyrs=>lyrs.Model.Id.Equals(e.Model.Id)))
					{
						var vm = new LayerViewModel(lyr);
						Layers.Add(vm);
					}


						break;
					
				case Services.Eventing.ChangeType.Modified:
					var obj = Layers.FirstOrDefault(lyr => lyr.ObjectId.Equals(e.Model.Id));
					if (obj is not null)
					{
						obj.Refresh();
					}

						break;
				case Services.Eventing.ChangeType.Removed:

					var obj2 = Layers.FirstOrDefault(lyr => lyr.ObjectId.Equals(e.Model.Id));
					if(obj2 is not null)
					Layers.Remove(obj2);

					break;
				default:
					break;
			}
		}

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
		public ObservableCollection<LayerViewModel> Layers { get; set; }
			= new ObservableCollection<LayerViewModel>();

		public ObservableCollection<LayerViewModel> Groups { get; set; }
			= new ObservableCollection<LayerViewModel>();
		
		
		public bool IsInitialized { get; set; } = false;


		// Filtering logic
		private ObservableCollection<LayerViewModel> _allLayers
			= new ObservableCollection<LayerViewModel>();
		private ICADRepository _repo;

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
