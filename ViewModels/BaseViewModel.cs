using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.ViewModels
{
	public abstract class BaseViewModel : INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler? PropertyChanged;
		protected bool OnPropertyChanged<T>(T value, T oldValue, Action<T, T>? propertyChangedAction = null, [CallerMemberName] string? propertyName = null)
		{
			if (propertyName is null) return false;
			if (!value.Equals(oldValue))
			{
				propertyChangedAction?.Invoke(value, oldValue);
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
				return true;
			}
			return false;
		}

		public void Refresh()
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
		}
	}
}
