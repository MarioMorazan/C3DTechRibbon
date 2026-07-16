using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace C3DTechRibbon.Extensions
{
	public static class ImageHelperExtensions
	{
		public static BitmapImage LoadImageFromResource(string resourcePath)
		{
			try
			{
				// Dynamically gets the name of your compiled DLL (assembly)
				string? assemblyName = Assembly.GetExecutingAssembly().GetName().Name;

				// Builds the WPF Pack URI: pack://application:,,,/YourAssemblyName;component/YourFolder/YourImage.png
				Uri uri = new Uri($"pack://application:,,,/{assemblyName};component/{resourcePath}", UriKind.Absolute);

				BitmapImage bitmap = new BitmapImage();
				bitmap.BeginInit();
				bitmap.UriSource = uri;
				bitmap.EndInit();
				return bitmap;
			}
			catch (Exception ex)
			{
				// If the path is wrong or the build action isn't 'Resource', it returns null instead of crashing Civil 3D
				return null;
			}
		}
	}
}