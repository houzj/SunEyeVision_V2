using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.Windows.Media;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Controls;

namespace SunEyeVision.Controls.Winform.Release.ExportControl;

public class PicBox : UserControl, IBaseControl
{
	private bool m_bIsInit;

	private bool _fitSize = true;

	private string _stretch;

	private string _background;

	private string _borderBrush;

	private string _borderThickness;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.FrontendUI.Design.Controls.PicBox picBox;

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
				picBox.FitSize = value;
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
				picBox.Stretch = (Stretch)Enum.Parse(typeof(Stretch), value);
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
				picBox.DataSource = dataSource;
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
				picBox.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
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
				picBox.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string BorderThickness
	{
		get
		{
			return _borderThickness;
		}
		set
		{
			_borderThickness = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_borderThickness))
			{
				picBox.BorderThickness = (Thickness)new ThicknessConverter().ConvertFromString(value);
			}
		}
	}

	public PicBox()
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
		SizeChanged += PicBox_SizeChanged;
	}

	private void PicBox_SizeChanged(object sender, EventArgs e)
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
		base.Name = "PicBox";
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		picBox = new SunEyeVision.FrontendUI.Design.Controls.PicBox();
		elementHost1.Child = picBox;
	}
}
