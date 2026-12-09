using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.Windows.Media;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Controls;

namespace SunEyeVision.Controls.Winform.Release.ExportControl;

public class MethodButton : UserControl, IBaseControl
{
	private bool m_bIsInit;

	private bool _fitSize = true;

	private string _font;

	private string _cornerRadius;

	private string _text = "Button";

	private string _background;

	private string _borderBrush;

	private string _foreground;

	private string _clickColor;

	private string _stretch;

	private string _dataPathA = "";

	private string _funcParameterA = "";

	private string _methodTypeA = "";

	private string _moduleFullNameA = "";

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.FrontendUI.Design.Controls.MethodButton methodButton;

	public FitSizeInfo IsFitSize { get; set; } = new FitSizeInfo(x: true, y: true);

	private bool InitSized { get; set; } = false;

	public ControlInfo BaseInfo { get; set; }

	public bool FitSize
	{
		get
		{
			return _fitSize;
		}
		set
		{
			_fitSize = value;
			if (m_bIsInit)
			{
				methodButton.FitSize = value;
				if (!value)
				{
					IsFitSize = new FitSizeInfo(x: false, y: false);
				}
				else
				{
					IsFitSize = new FitSizeInfo(x: true, y: true);
				}
			}
		}
	}

	public new string Font
	{
		get
		{
			return _font;
		}
		set
		{
			_font = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_font))
			{
				methodButton.Font = new FontConverter().ConvertFromString(_font) as Font;
			}
		}
	}

	public string CornerRadius
	{
		get
		{
			return _cornerRadius;
		}
		set
		{
			_cornerRadius = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_cornerRadius))
			{
				methodButton.CornerRadius = uint.Parse(value);
			}
		}
	}

	public new string Text
	{
		get
		{
			return _text;
		}
		set
		{
			_text = value;
			if (m_bIsInit)
			{
				methodButton.Text = value;
			}
		}
	}

	public string Background
	{
		get
		{
			return _background;
		}
		set
		{
			_background = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_background))
			{
				methodButton.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string BorderBrush
	{
		get
		{
			return _borderBrush;
		}
		set
		{
			_borderBrush = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_borderBrush))
			{
				methodButton.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string Foreground
	{
		get
		{
			return _foreground;
		}
		set
		{
			_foreground = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_foreground))
			{
				methodButton.Foreground = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string ClickColor
	{
		get
		{
			return _clickColor;
		}
		set
		{
			_clickColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_clickColor))
			{
				methodButton.ClickColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string Stretch
	{
		get
		{
			return _stretch;
		}
		set
		{
			_stretch = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_stretch))
			{
				methodButton.Stretch = (Stretch)Enum.Parse(typeof(Stretch), value);
			}
		}
	}

	public object ImageDataSource
	{
		set
		{
			object imageDataSource;
			if (m_bIsInit && (imageDataSource = value) != null)
			{
				methodButton.ImageDataSource = imageDataSource;
			}
		}
	}

	public string DataPathA
	{
		get
		{
			return _dataPathA;
		}
		set
		{
			_dataPathA = value;
			if (m_bIsInit)
			{
				methodButton.DataPathA = value;
			}
		}
	}

	public string FuncParameterA
	{
		get
		{
			return _funcParameterA;
		}
		set
		{
			_funcParameterA = value;
			if (m_bIsInit)
			{
				methodButton.FuncParameterA = value;
			}
		}
	}

	public string MethodTypeA
	{
		get
		{
			return _methodTypeA;
		}
		set
		{
			_methodTypeA = value;
			if (m_bIsInit)
			{
				methodButton.MethodTypeA = value;
			}
		}
	}

	public string ModuleFullNameA
	{
		get
		{
			return _moduleFullNameA;
		}
		set
		{
			_moduleFullNameA = value;
			if (m_bIsInit)
			{
				methodButton.ModuleFullNameA = value;
			}
		}
	}

	public MethodButton()
	{
		InitializeComponent();
		m_bIsInit = false;
		if (!SunEyeVision.UIHelper.Extern.UIHelper.IsDesignMode())
		{
			if (!m_bIsInit)
			{
				LoadChildControl();
				m_bIsInit = true;
			}
		}
		else
		{
			elementHost1.BackColor = System.Drawing.Color.Black;
		}
		SizeChanged += MethodButton_SizeChanged;
	}

	private void MethodButton_SizeChanged(object sender, EventArgs e)
	{
		if (!InitSized)
		{
			ControlInfo baseInfo = default;
			baseInfo.Left = Left;
			baseInfo.Top = Top;
			baseInfo.Width = Width;
			baseInfo.Height = Height;
			BaseInfo = baseInfo;
			InitSized = true;
		}
	}

	/// <summary> 
	/// 清理所有正在使用的资源。
	/// </summary>
	/// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	/// <summary> 
	/// 设计器支持所需的方法 - 不要修改
	/// 使用代码编辑器修改此方法的内容。
	/// </summary>
	private void InitializeComponent()
	{
		this.elementHost1 = new System.Windows.Forms.Integration.ElementHost();
		base.SuspendLayout();
		this.elementHost1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.elementHost1.Location = new System.Drawing.Point(0, 0);
		this.elementHost1.Name = "elementHost1";
		this.elementHost1.Size = new System.Drawing.Size(150, 150);
		this.elementHost1.TabIndex = 0;
		this.elementHost1.Text = "elementHost1";
		this.elementHost1.Child = null;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this.elementHost1);
		base.Name = "MethodButton";
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		methodButton = new SunEyeVision.FrontendUI.Design.Controls.MethodButton();
		elementHost1.Child = methodButton;
	}
}
