using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.Windows.Media;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Winform.Release.ExportControl;

public class OKNGControl : UserControl, IBaseControl
{
	private bool m_bIsInit;

	private string _cornerRadius;

	private string _ngBorderThickness;

	private string _ngFont;

	private string _okFont;

	private string _okBorderThickness;

	private string _ngBackColor;

	private string _okForeColor;

	private string _ngForeColor;

	private string _okBackColor;

	private string _okBorderColor;

	private string _ngBorderColor;

	private bool _fitSize = true;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.FrontendUI.Design.Controls.OKNGControl oKNGControl;

	public FitSizeInfo IsFitSize { get; set; } = new FitSizeInfo(x: true, y: true);

	private bool InitSized { get; set; } = false;

	public ControlInfo BaseInfo { get; set; }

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
				oKNGControl.CornerRadius = uint.Parse(value);
			}
		}
	}

	public string NGBorderThickness
	{
		get
		{
			return _ngBorderThickness;
		}
		set
		{
			_ngBorderThickness = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_ngBorderThickness))
			{
				oKNGControl.NGBorderThickness = uint.Parse(value);
			}
		}
	}

	public string NGFont
	{
		get
		{
			return _ngFont;
		}
		set
		{
			_ngFont = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_ngFont))
			{
				oKNGControl.NGFont = new FontConverter().ConvertFromString(value) as Font;
			}
		}
	}

	public string OKFont
	{
		get
		{
			return _okFont;
		}
		set
		{
			_okFont = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_okFont))
			{
				oKNGControl.OKFont = new FontConverter().ConvertFromString(value) as Font;
			}
		}
	}

	public string OKBorderThickness
	{
		get
		{
			return _okBorderThickness;
		}
		set
		{
			_okBorderThickness = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_okBorderThickness))
			{
				oKNGControl.OKBorderThickness = uint.Parse(value);
			}
		}
	}

	public string NGBackColor
	{
		get
		{
			return _ngBackColor;
		}
		set
		{
			_ngBackColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_ngBackColor))
			{
				oKNGControl.NGBackColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string OKForeColor
	{
		get
		{
			return _okForeColor;
		}
		set
		{
			_okForeColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_okForeColor))
			{
				oKNGControl.OKForeColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string NGForeColor
	{
		get
		{
			return _ngForeColor;
		}
		set
		{
			_ngForeColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_ngForeColor))
			{
				oKNGControl.NGForeColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string OKBackColor
	{
		get
		{
			return _okBackColor;
		}
		set
		{
			_okBackColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_okBackColor))
			{
				oKNGControl.OKBackColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string OKBorderColor
	{
		get
		{
			return _okBorderColor;
		}
		set
		{
			_okBorderColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_okBorderColor))
			{
				oKNGControl.OKBorderColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string NGBorderColor
	{
		get
		{
			return _ngBorderColor;
		}
		set
		{
			_ngBorderColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_ngBorderColor))
			{
				oKNGControl.NGBorderColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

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
				oKNGControl.FitSize = value;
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

	public object DataSource
	{
		set
		{
			if (m_bIsInit && value is ISevIO dataSource)
			{
				oKNGControl.DataSource = dataSource;
			}
		}
	}

	public object OKContentSource
	{
		set
		{
			if (m_bIsInit)
			{
				object oKContentSource;
				if ((oKContentSource = value) == null)
				{
					throw new ArgumentException("OKContentSource Type Error!");
				}
				oKNGControl.OKContentSource = oKContentSource;
			}
		}
	}

	public object NGContentSource
	{
		set
		{
			if (m_bIsInit)
			{
				object nGContentSource;
				if ((nGContentSource = value) == null)
				{
					throw new ArgumentException("NGContentSource Type Error!");
				}
				oKNGControl.NGContentSource = nGContentSource;
			}
		}
	}

	public OKNGControl()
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
		SizeChanged += OKNGControl_SizeChanged;
	}

	private void OKNGControl_SizeChanged(object sender, EventArgs e)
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
		this.elementHost1.Margin = new System.Windows.Forms.Padding(2);
		this.elementHost1.Name = "elementHost1";
		this.elementHost1.TabIndex = 0;
		this.elementHost1.Text = "elementHost1";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this.elementHost1);
		base.Margin = new System.Windows.Forms.Padding(2);
		base.Name = "OKNGControl";
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		oKNGControl = new SunEyeVision.FrontendUI.Design.Controls.OKNGControl();
		elementHost1.Child = oKNGControl;
	}
}
