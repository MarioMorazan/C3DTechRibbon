using Autodesk.AutoCAD.Colors;
using CAD=Autodesk.AutoCAD.DatabaseServices;
using C3DTechRibbon.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C3DTechRibbon.ViewModels
{
	public class LayerViewModel : BaseViewModel, IEquatable<LayerViewModel>
	{
		public LayerModel Model { get; }

		public LayerViewModel(LayerModel model)
		{
			Model = model;
		}

		// -------------------------
		// Equality Implementation
		// -------------------------

		public bool Equals(LayerViewModel? other)
		{
			if (other is null) return false;

			var a = Model;
			var b = other.Model;

			return a.Id == b.Id &&
				   a.OwnerId == b.OwnerId &&
				   a.Name == b.Name &&
				   a.IsOn == b.IsOn &&
				   a.IsFrozen == b.IsFrozen &&
				   a.IsLocked == b.IsLocked &&
				   Equals(a.Color, b.Color) &&
				   Equals(a.Linetype, b.Linetype) &&
				   a.Lineweight == b.Lineweight &&
				   a.Transparency == b.Transparency &&
				   a.Plot == b.Plot &&
				   a.PlotStyleNameId == b.PlotStyleNameId &&
				   a.MaterialId == b.MaterialId &&
				   a.ViewportVisibilityDefault == b.ViewportVisibilityDefault &&
				   a.Description == b.Description;
		}

		public override bool Equals(object? obj)
			=> Equals(obj as LayerViewModel);

		public override int GetHashCode()
		{
			// Use stable identifiers
			return HashCode.Combine(Model.Id, Model.Name);
		}


		// -------------------------
		// ViewModel Properties
		// -------------------------

		public CAD.ObjectId ObjectId => Model.Id;

		public CAD.ObjectId OwnerId => Model.OwnerId;

		public string Name
		{
			get => Model.Name;
			set => OnPropertyChanged(value, Model.Name, (v, o) => Model.Name = v);
		}

		public bool IsOn
		{
			get => Model.IsOn;
			set => OnPropertyChanged(value, Model.IsOn, (v, o) => Model.IsOn = v);
		}

		public bool IsFrozen
		{
			get => Model.IsFrozen;
			set => OnPropertyChanged(value, Model.IsFrozen, (v, o) => Model.IsFrozen = v);
		}

		public bool IsLocked
		{
			get => Model.IsLocked;
			set => OnPropertyChanged(value, Model.IsLocked, (v, o) => Model.IsLocked = v);
		}

		public Color? Color
		{
			get => Model.Color;
			set => OnPropertyChanged(value, Model.Color, (v, o) => Model.Color = v);
		}

		public object? Linetype
		{
			get => Model.Linetype;
			set => OnPropertyChanged(value, Model.Linetype, (v, o) => Model.Linetype = v);
		}

		public CAD.LineWeight Lineweight
		{
			get => Model.Lineweight;
			set => OnPropertyChanged(value, Model.Lineweight, (v, o) => Model.Lineweight = v);
		}

		public Transparency Transparency
		{
			get => Model.Transparency;
			set => OnPropertyChanged(value, Model.Transparency, (v, o) => Model.Transparency = v);
		}

		public bool Plot
		{
			get => Model.Plot;
			set => OnPropertyChanged(value, Model.Plot, (v, o) => Model.Plot = v);
		}

		public CAD.ObjectId PlotStyleNameId
		{
			get => Model.PlotStyleNameId;
			set => OnPropertyChanged(value, Model.PlotStyleNameId, (v, o) => Model.PlotStyleNameId = v);
		}

		public CAD.ObjectId MaterialId
		{
			get => Model.MaterialId;
			set => OnPropertyChanged(value, Model.MaterialId, (v, o) => Model.MaterialId = v);
		}

		public bool ViewportVisibilityDefault
		{
			get => Model.ViewportVisibilityDefault;
			set => OnPropertyChanged(value, Model.ViewportVisibilityDefault, (v, o) => Model.ViewportVisibilityDefault = v);
		}

		public string Description
		{
			get => Model.Description;
			set => OnPropertyChanged(value, Model.Description, (v, o) => Model.Description = v);
		}
	}

}
