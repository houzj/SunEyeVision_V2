using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace VMControls.WPF.Release.Front;

/// <summary>
/// MethodButton.xaml 的交互逻辑
/// </summary>
/// <summary>
/// MethodButton
/// </summary>
public partial class MethodButton : ContentControl, IComponentConnector
{
	public bool AutoStrechA
	{
		get
		{
			return PART_Control.AutoStrechA;
		}
		set
		{
			PART_Control.AutoStrechA = value;
		}
	}

	public Font Font
	{
		get
		{
			return PART_Control.Font;
		}
		set
		{
			PART_Control.Font = value;
		}
	}

	public bool FitSize
	{
		get
		{
			return PART_Control.FitSize;
		}
		set
		{
			PART_Control.FitSize = value;
		}
	}

	public System.Windows.Size Size
	{
		get
		{
			return PART_Control.Size;
		}
		set
		{
			PART_Control.Size = value;
		}
	}

	public uint CornerRadius
	{
		get
		{
			return PART_Control.CornerRadius;
		}
		set
		{
			PART_Control.CornerRadius = value;
		}
	}

	/// <summary>
	/// 点击背景色
	/// </summary>
	public System.Windows.Media.Brush ClickColor
	{
		get
		{
			return PART_Control.ClickColor;
		}
		set
		{
			PART_Control.ClickColor = value;
		}
	}

	public Stretch Stretch
	{
		get
		{
			return PART_Control.Stretch;
		}
		set
		{
			PART_Control.Stretch = value;
		}
	}

	public object ImageDataSource
	{
		get
		{
			return PART_Control.ImageDataSource;
		}
		set
		{
			PART_Control.ImageDataSource = value;
		}
	}

	public string Text
	{
		get
		{
			return PART_Control.Text;
		}
		set
		{
			PART_Control.Text = value;
		}
	}

	public string CellAlign
	{
		get
		{
			return PART_Control.CellAlign;
		}
		set
		{
			PART_Control.CellAlign = value;
		}
	}

	public string DataPathA
	{
		get
		{
			return PART_Control.DataPathA;
		}
		set
		{
			PART_Control.DataPathA = value;
		}
	}

	public string FuncParameterA
	{
		get
		{
			return PART_Control.FuncParameterA;
		}
		set
		{
			PART_Control.FuncParameterA = value;
		}
	}

	public string MethodTypeA
	{
		get
		{
			return PART_Control.MethodTypeA;
		}
		set
		{
			PART_Control.MethodTypeA = value;
		}
	}

	public string ModuleFullNameA
	{
		get
		{
			return PART_Control.ModuleFullNameA;
		}
		set
		{
			PART_Control.ModuleFullNameA = value;
		}
	}

	public string ModuleCommandA
	{
		get
		{
			return PART_Control.ModuleCommandA;
		}
		set
		{
			PART_Control.ModuleCommandA = value;
		}
	}

	public MethodButton()
	{
		InitializeComponent();
	}
}
