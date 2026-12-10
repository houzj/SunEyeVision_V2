using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class SubBorder : Border, ISubBorder, IXamlObjectOwner, ISetPropertyBehaviorObj, IAutoStretchBehavior, IUnSelectable
{
	private SetPropertyBehavior _bhObjA;

	private int _nRowSpan = 1;

	private int _nColSpan = 1;

	private bool _bAutoStrech = true;

	SetPropertyBehavior ISetPropertyBehaviorObj.BhObjA
	{
		get
		{
			return _bhObjA;
		}
		set
		{
			_bhObjA = value;
		}
	}

	public int RowSpan
	{
		get
		{
			return _nRowSpan;
		}
		set
		{
			if (_nRowSpan != value && _bhObjA != null && _bhObjA.SetRowSpan(value))
			{
				_nRowSpan = value;
			}
		}
	}

	public int ColumnSpan
	{
		get
		{
			return _nColSpan;
		}
		set
		{
			if (_nColSpan != value && _bhObjA.SetColSpan(value))
			{
				_nColSpan = value;
			}
		}
	}

	bool IAutoStretchBehavior.AutoStrechA
	{
		get
		{
			return _bAutoStrech;
		}
		set
		{
			if (_bAutoStrech != value)
			{
				_bAutoStrech = value;
			}
		}
	}

	XamlObject IXamlObjectOwner.XamlObject { get; set; }

	public SubBorder()
	{
		_bhObjA = new SetPropertyBehavior((IXamlObjectOwner)(object)this);
		IsHitTestVisible = false;
	}

	void IAutoStretchBehavior.AutoStrech(int nColSpan, int nRowSpan)
	{
		_bhObjA?.AutoStrech(nColSpan, nRowSpan);
		RowSpan = nRowSpan;
		ColumnSpan = nColSpan;
	}

	void IAutoStretchBehavior.CancelAutoStrech()
	{
		_bhObjA?.CancelAutoStrech();
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == DesignerProperties.IsInDesignModeProperty && (bool)e.NewValue)
		{
			SetValue(ICSharpCode.WpfDesign.Extensions.Extension.DisabledExtensionsProperty, string.Format("{0};{1};{2};{3};{4}", "ResizeThumbExtension", "TopLeftContainerDragHandle", "SelectedElementRectangleExtension", "BorderForMouseOver", "PanelMove"));
		}
	}
}
