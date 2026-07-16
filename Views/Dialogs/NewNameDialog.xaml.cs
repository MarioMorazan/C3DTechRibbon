using System.Windows;

namespace C3DTechRibbon.Views.Dialogs
{
	public partial class NewNameDialog : Window
	{
		public string EnteredName { get; private set; }

		public NewNameDialog(string entityType)
		{
			InitializeComponent();
			lblPrompt.Text = $"Enter new {entityType} name:";
			txtInput.Focus();
		}

		private void BtnOk_Click(object sender, RoutedEventArgs e)
		{
			string input = txtInput.Text.Trim();
			if (string.IsNullOrWhiteSpace(input))
			{
				MessageBox.Show("Name cannot be empty.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}
			EnteredName = input;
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