using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using C3DTechRibbon.Models;
using C3DTechRibbon.ViewModels;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace C3DTechRibbon.Views.Managers
{
	public partial class LayerManagerControl : UserControl
	{
		public LayerManagerViewModel ViewModel { get; set; }

		public LayerManagerControl()
		{
			InitializeComponent();

			// ViewModel
			ViewModel = new LayerManagerViewModel();
			DataContext = ViewModel;
		}

		// ---------------------------------------------------------
		// COLLAPSE LEFT PANEL
		// ---------------------------------------------------------
		private void CollapseLeftPanelButton_Click(object sender, RoutedEventArgs e)
		{
			if (LeftPanel.Visibility == System.Windows.Visibility.Visible)
			{
				LeftPanel.Visibility = System.Windows.Visibility.Collapsed;
				LeftPanelColumn.Width = new GridLength(0);
				CollapseLeftPanelButton.Content = "▶";
			}
			else
			{
				LeftPanel.Visibility = System.Windows.Visibility.Visible;
				LeftPanelColumn.Width = new GridLength(250);
				CollapseLeftPanelButton.Content = "◀";
			}
		}

		// ---------------------------------------------------------
		// LAYER CONTEXT MENU: ADD
		// ---------------------------------------------------------
		private void CtxAddLayer_Click(object sender, RoutedEventArgs e)
		{
			// Simple stub: add a new layer to the collection
			var newLayer = new LayerModel
			{
				Name = "NewLayer",
				IsOn = true,
				Color = Autodesk.AutoCAD.Colors.Color.FromDictionaryName("White"),
				Linetype = "Continuous",
				Lineweight = LineWeight.ByLayer,
				Transparency = new Transparency(),
				Plot = true,
				
				Description = string.Empty
			};

			ViewModel.Layers.Add(newLayer);

			MessageBox.Show("Add Layer clicked. Implement AutoCAD layer creation here.");
		}

		// ---------------------------------------------------------
		// LAYER CONTEXT MENU: COPY
		// ---------------------------------------------------------
		private void CtxCopyLayer_Click(object sender, RoutedEventArgs e)
		{
			if (LayerGrid.SelectedItem is LayerModel selected)
			{
				var copy = new LayerModel
				{
					Name = selected.Name + "_Copy",
					IsFrozen = selected.IsFrozen,
					IsLocked = selected.IsLocked,
					IsOn = selected.IsOn,
					Color = selected.Color,
					Linetype = selected.Linetype,
					Lineweight = selected.Lineweight,
					Transparency = selected.Transparency,
					Plot = selected.Plot,
					Description = selected.Description
				};

				ViewModel.Layers.Add(copy);

				MessageBox.Show("Copy Layer clicked. Implement layer duplication in AutoCAD here.");
			}
			else
			{
				MessageBox.Show("No layer selected.");
			}
		}

		// ---------------------------------------------------------
		// LAYER CONTEXT MENU: DELETE
		// ---------------------------------------------------------
		private void CtxDeleteLayer_Click(object sender, RoutedEventArgs e)
		{
			if (LayerGrid.SelectedItem is LayerModel selected)
			{
				ViewModel.Layers.Remove(selected);
				MessageBox.Show("Remove Layer clicked. Implement AutoCAD layer deletion here.");
			}
			else
			{
				MessageBox.Show("No layer selected.");
			}
		}

		// ---------------------------------------------------------
		// LAYER CONTEXT MENU: SELECT OBJECTS ON LAYER
		// ---------------------------------------------------------
		private void CtxSelectLayer_Click(object sender, RoutedEventArgs e)
		{
			if (LayerGrid.SelectedItem is LayerModel selected)
			{
				MessageBox.Show($"Select objects on layer: {selected.Name}. Implement selection filter here.");
			}
			else
			{
				MessageBox.Show("No layer selected.");
			}
		}

		// ---------------------------------------------------------
		// OPTIONAL: HANDLE ROW DOUBLE CLICK
		// ---------------------------------------------------------
		private void LayerGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			if (LayerGrid.SelectedItem is LayerModel selected)
			{
				MessageBox.Show("Double‑clicked layer: " + selected.Name);
			}
		}

		// ---------------------------------------------------------
		// GROUP CONTEXT MENU: ADD
		// ---------------------------------------------------------
		private void Group_Add_Click(object sender, RoutedEventArgs e)
		{
			if (LayerGroupsTree.SelectedItem is LayerGroupModel group)
			{
				var newGroup = new LayerGroupModel { Name = "New Group" };
				group.Children.Add(newGroup);
			}
			else
			{
				// Add at root if nothing selected
				var newGroup = new LayerGroupModel { Name = "New Group" };
				ViewModel.Groups.Add(newGroup);
			}
		}

		// ---------------------------------------------------------
		// GROUP CONTEXT MENU: EDIT (RENAME)
		// ---------------------------------------------------------
		private void Group_Edit_Click(object sender, RoutedEventArgs e)
		{
			if (LayerGroupsTree.SelectedItem is LayerGroupModel group)
			{
				var input = Microsoft.VisualBasic.Interaction.InputBox(
					"Rename group:", "Edit Group", group.Name);

				if (!string.IsNullOrWhiteSpace(input))
					group.Name = input;
			}
			else
			{
				MessageBox.Show("Select a group first.");
			}
		}

		// ---------------------------------------------------------
		// GROUP CONTEXT MENU: DELETE
		// ---------------------------------------------------------
		private void Group_Delete_Click(object sender, RoutedEventArgs e)
		{
			if (LayerGroupsTree.SelectedItem is LayerGroupModel group)
			{
				var parent = FindParentGroup(ViewModel.Groups, group);

				if (parent != null)
				{
					parent.Children.Remove(group);
				}
				else
				{
					ViewModel.Groups.Remove(group);
				}
			}
			else
			{
				MessageBox.Show("Select a group first.");
			}
		}

		// ---------------------------------------------------------
		// HELPER: FIND PARENT GROUP
		// ---------------------------------------------------------
		private LayerGroupModel FindParentGroup(
			IEnumerable<LayerGroupModel> groups, LayerGroupModel target)
		{
			foreach (var g in groups)
			{
				if (g.Children.Contains(target))
					return g;

				var parent = FindParentGroup(g.Children, target);
				if (parent != null)
					return parent;
			}

			return null;
		}

		private void MenuItem_Click(object sender, RoutedEventArgs e)
		{

		}
	}
}