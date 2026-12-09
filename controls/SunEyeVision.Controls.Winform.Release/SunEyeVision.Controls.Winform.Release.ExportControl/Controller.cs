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

public class Controller : UserControl, IBaseControl
{
	private bool m_bIsInit;

	private string _font;

	private string _buttonColor;

	private string _iconColor;

	private bool _fitSize = true;

	private string _borderBrush;

	private object _controlTypeSource;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.FrontendUI.Design.Controls.Controller controller;

	public FitSizeInfo IsFitSize { get; set; } = new FitSizeInfo(x: true, y: true);

	private bool InitSized { get; set; } = false;

	public ControlInfo BaseInfo { get; set; }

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
				controller.Font = new FontConverter().ConvertFromString(_font) as Font;
			}
		}
	}

	public string ButtonColor
	{
		get
		{
			return _buttonColor;
		}
		set
		{
			_buttonColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_buttonColor))
			{
				controller.ButtonColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(_buttonColor));
			}
		}
	}

	public string IconColor
	{
		get
		{
			return _iconColor;
		}
		set
		{
			_iconColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_iconColor))
			{
				controller.IconColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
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
				controller.FitSize = value;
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
			if (m_bIsInit)
			{
				if (!(value is ISevRun dataSource))
				{
					throw new ArgumentException("DataSource Type Error!");
				}
				controller.DataSource = dataSource;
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
				controller.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public object ControlTypeSource
	{
		set
		{
			_controlTypeSource = value;
			if (m_bIsInit)
			{
				if (value == null)
				{
					throw new ArgumentException("ControlTypeSource Type Error!");
				}
				controller.ControlTypeSource = value;
			}
		}
	}

	public Controller()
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
		SizeChanged += Controller_SizeChanged;
	}

	private void Controller_SizeChanged(object sender, EventArgs e)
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
		this.elementHost1.TabIndex = 0;
		this.elementHost1.Text = "elementHost1";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this.elementHost1);
		base.Name = "Controller";
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		controller = new SunEyeVision.FrontendUI.Design.Controls.Controller();
		elementHost1.Child = controller;
	}
}
