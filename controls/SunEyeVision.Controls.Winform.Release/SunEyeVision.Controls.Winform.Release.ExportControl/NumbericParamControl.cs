using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.Windows.Media;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Controls;

namespace SunEyeVision.Controls.Winform.Release.ExportControl;

public class NumbericParamControl : UserControl, IBaseControl
{
	private bool m_bIsInit;

	private bool _fitSize = true;

	private string _font;

	private string _background;

	private string _foreground;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.FrontendUI.Design.Controls.NumbericParamControl numbericParamControl;

	public FitSizeInfo IsFitSize { get; set; } = new FitSizeInfo(x: true, y: false);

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
				numbericParamControl.FitSize = value;
				if (!value)
				{
					IsFitSize = new FitSizeInfo(x: false, y: false);
				}
				else
				{
					IsFitSize = new FitSizeInfo(x: true, y: false);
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
				numbericParamControl.Font = new FontConverter().ConvertFromString(value) as Font;
			}
		}
	}

	public object NumbericParamSource
	{
		set
		{
			if (m_bIsInit)
			{
				object numbericParamSource;
				if ((numbericParamSource = value) == null)
				{
					throw new ArgumentException("NumbericParamSource Type Error!");
				}
				numbericParamControl.NumbericParamSource = numbericParamSource;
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
				numbericParamControl.ParamTypeSource = paramTypeSource;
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
				numbericParamControl.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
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
			if (m_bIsInit && !string.IsNullOrEmpty(value))
			{
				numbericParamControl.Foreground = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public NumbericParamControl()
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
		SizeChanged += NumbericParamControl_SizeChanged;
	}

	private void NumbericParamControl_SizeChanged(object sender, EventArgs e)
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
		base.Name = "NumbericParamControl";
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		numbericParamControl = new SunEyeVision.FrontendUI.Design.Controls.NumbericParamControl();
		elementHost1.Child = numbericParamControl;
	}
}
