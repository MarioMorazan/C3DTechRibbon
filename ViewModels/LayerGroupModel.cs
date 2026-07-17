using System.Collections.ObjectModel;
using System.ComponentModel;

namespace C3DTechRibbon.ViewModels
{
	public class LayerGroupModel: INotifyPropertyChanged
	{
		public string Name { get; set; }
		internal ObservableCollection<LayerGroupModel> Children;

		public event PropertyChangedEventHandler? PropertyChanged;
	}
}