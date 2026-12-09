using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.Windows.Media;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Controls;

namespace SunEyeVision.Controls.Winform.Release.ExportControl;

public class MultiImageControl : UserControl, IBaseControl
{
	private bool m_bIsInit;

	private string _font;

	private bool _fitSize = true;

	private string _crossBrush;

	private string _background;

	private string _borderBrush;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.FrontendUI.Design.Controls.MultiImageControl multiImageControl;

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
				multiImageControl.Font = new FontConverter().ConvertFromString(_font) as Font;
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
				multiImageControl.FitSize = value;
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

	public string CrossBrush
	{
		get
		{
			return _crossBrush;
		}
		set
		{
			_crossBrush = value;
			if (m_bIsInit && value != null && !string.IsNullOrEmpty(_crossBrush))
			{
				multiImageControl.CrossBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public object MultiImageDataSource
	{
		set
		{
			if (m_bIsInit)
			{
				object multiImageDataSource;
				if ((multiImageDataSource = value) == null)
				{
					throw new ArgumentException("MultiImageDataSource Type Error!");
				}
				multiImageControl.MultiImageDataSource = multiImageDataSource;
			}
		}
	}

	public object NumberOfScreensSource
	{
		set
		{
			if (m_bIsInit)
			{
				object numberOfScreensSource;
				if ((numberOfScreensSource = value) == null)
				{
					throw new ArgumentException("NumberOfScreensSource Type Error!");
				}
				multiImageControl.NumberOfScreensSource = numberOfScreensSource;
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
				multiImageControl.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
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
				multiImageControl.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public MultiImageControl()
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
		SizeChanged += MultiImageControl_SizeChanged;
	}

	private void MultiImageControl_SizeChanged(object sender, EventArgs e)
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
		base.Name = "MultiImageControl";
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		multiImageControl = new SunEyeVision.FrontendUI.Design.Controls.MultiImageControl();
		elementHost1.Child = multiImageControl;
	}
}
