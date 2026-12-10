using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.Windows.Media;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Controls;

namespace SunEyeVision.Controls.Winform.Release.ExportControl;

public class LogControl : UserControl, IBaseControl
{
	private bool m_bIsInit;

	private string _foreground;

	private bool _fitSize = true;

	private string _titleColor;

	private string _titleTextColor;

	private string _gridHeadTextColor;

	private string _gridHeadColor;

	private string _gridBackgroud;

	private string _zebraStripeColor;

	private string _showTitleBar;

	private string _title;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.FrontendUI.Design.Controls.LogControl logControl;

	public FitSizeInfo IsFitSize { get; set; } = new FitSizeInfo(x: false, y: false);

	private bool InitSized { get; set; } = false;

	public ControlInfo BaseInfo { get; set; }

	public new string ForeColor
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
				logControl.ForeColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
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
				logControl.FitSize = value;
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

	public string TitleColor
	{
		get
		{
			return _titleColor;
		}
		set
		{
			_titleColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_titleColor))
			{
				logControl.TitleColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string TitleTextColor
	{
		get
		{
			return _titleTextColor;
		}
		set
		{
			_titleTextColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_titleTextColor))
			{
				logControl.TitleTextColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string GridHeadTextColor
	{
		get
		{
			return _gridHeadTextColor;
		}
		set
		{
			_gridHeadTextColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_gridHeadTextColor))
			{
				logControl.GridHeadTextColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string GridHeadColor
	{
		get
		{
			return _gridHeadColor;
		}
		set
		{
			_gridHeadColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_gridHeadColor))
			{
				logControl.GridHeadColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string GridBackgroud
	{
		get
		{
			return _gridBackgroud;
		}
		set
		{
			_gridBackgroud = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_gridBackgroud))
			{
				logControl.GridBackgroud = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string ZebraStripeColor
	{
		get
		{
			return _zebraStripeColor;
		}
		set
		{
			_zebraStripeColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_zebraStripeColor))
			{
				logControl.ZebraStripeColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string ShowTitleBar
	{
		get
		{
			return _showTitleBar;
		}
		set
		{
			_showTitleBar = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_showTitleBar))
			{
				logControl.ShowTitleBar = bool.Parse(value);
			}
		}
	}

	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_title))
			{
				logControl.Title = value;
			}
		}
	}

	public LogControl()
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
		AutoSize = true;
		SizeChanged += LogControl_SizeChanged;
	}

	private void LogControl_SizeChanged(object sender, EventArgs e)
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
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this.elementHost1);
		base.Name = "LogControl";
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		logControl = new SunEyeVision.FrontendUI.Design.Controls.LogControl();
		elementHost1.Child = logControl;
	}
}
