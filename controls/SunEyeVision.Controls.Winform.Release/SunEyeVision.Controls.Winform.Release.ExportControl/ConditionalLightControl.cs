using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.Windows.Media;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Controls;

namespace SunEyeVision.Controls.Winform.Release.ExportControl;

public class ConditionalLightControl : UserControl, IBaseControl
{
	private bool m_bIsInit;

	private bool _fitSize = true;

	private string _cornerRadius;

	private string _greaterThanTheValueColor;

	private string _lessThanTheValueColor;

	private string _defaultValueColor;

	private string _greaterThanTheValueBorderColor;

	private string _lessThanTheValueBorderColor;

	private string _defaultValueBorderColor;

	private string _greaterThanTheValueThreshold;

	private string _lessThanTheValueThreshold;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.FrontendUI.Design.Controls.ConditionalLightControl lightControl;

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
				lightControl.FitSize = value;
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
				lightControl.CornerRadius = uint.Parse(value);
			}
		}
	}

	public object DataSource
	{
		set
		{
			if (m_bIsInit)
			{
				object dataSource;
				if ((dataSource = value) == null)
				{
					throw new ArgumentException("DataSource Type Error!");
				}
				lightControl.DataSource = dataSource;
			}
		}
	}

	public object ParamTypeSource
	{
		set
		{
			if (m_bIsInit)
			{
				object paramTypeSource;
				if ((paramTypeSource = value) == null)
				{
					throw new ArgumentException("ParamTypeSource Type Error!");
				}
				lightControl.ParamTypeSource = paramTypeSource;
			}
		}
	}

	public string GreaterThanTheValueColor
	{
		get
		{
			return _greaterThanTheValueColor;
		}
		set
		{
			_greaterThanTheValueColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_greaterThanTheValueColor))
			{
				lightControl.GreaterThanTheValueColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string LessThanTheValueColor
	{
		get
		{
			return _lessThanTheValueColor;
		}
		set
		{
			_lessThanTheValueColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_lessThanTheValueColor))
			{
				lightControl.LessThanTheValueColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string DefaultValueColor
	{
		get
		{
			return _defaultValueColor;
		}
		set
		{
			_defaultValueColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_defaultValueColor))
			{
				lightControl.DefaultValueColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string GreaterThanTheValueBorderColor
	{
		get
		{
			return _greaterThanTheValueBorderColor;
		}
		set
		{
			_greaterThanTheValueBorderColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_greaterThanTheValueBorderColor))
			{
				lightControl.GreaterThanTheValueBorderColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string LessThanTheValueBorderColor
	{
		get
		{
			return _lessThanTheValueBorderColor;
		}
		set
		{
			_lessThanTheValueBorderColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_lessThanTheValueBorderColor))
			{
				lightControl.LessThanTheValueBorderColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string DefaultValueBorderColor
	{
		get
		{
			return _defaultValueBorderColor;
		}
		set
		{
			_defaultValueBorderColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_defaultValueBorderColor))
			{
				lightControl.DefaultValueBorderColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string GreaterThanTheValueThreshold
	{
		get
		{
			return _greaterThanTheValueThreshold;
		}
		set
		{
			_greaterThanTheValueThreshold = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_greaterThanTheValueThreshold))
			{
				lightControl.GreaterThanTheValueThreshold = double.Parse(value);
			}
		}
	}

	public string LessThanTheValueThreshold
	{
		get
		{
			return _lessThanTheValueThreshold;
		}
		set
		{
			_lessThanTheValueThreshold = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_lessThanTheValueThreshold))
			{
				lightControl.LessThanTheValueThreshold = double.Parse(value);
			}
		}
	}

	public ConditionalLightControl()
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
		SizeChanged += SignalStatusLightControl_SizeChanged;
	}

	private void SignalStatusLightControl_SizeChanged(object sender, EventArgs e)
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
		base.Name = "ConditionalLightControl";
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		lightControl = new SunEyeVision.FrontendUI.Design.Controls.ConditionalLightControl();
		elementHost1.Child = lightControl;
	}
}
