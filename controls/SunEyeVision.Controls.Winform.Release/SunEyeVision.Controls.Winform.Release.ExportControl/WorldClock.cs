using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.Windows.Media;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Controls;

namespace SunEyeVision.Controls.Winform.Release.ExportControl;

public class WorldClock : UserControl, IBaseControl
{
	private bool m_bIsInit;

	private string _font;

	private string _foreground;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.FrontendUI.Design.Controls.WorldClock worldClock;

	public FitSizeInfo IsFitSize { get; set; } = new FitSizeInfo(x: false, y: false);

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
				worldClock.Font = new FontConverter().ConvertFromString(_font) as Font;
			}
		}
	}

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
				worldClock.ForeColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public object DisplayTypeSelectSource
	{
		set
		{
			if (m_bIsInit)
			{
				object displayTypeSelectSource;
				if ((displayTypeSelectSource = value) == null)
				{
					throw new ArgumentException("DisplayTypeSelectSource Type Error!");
				}
				worldClock.DisplayTypeSelectSource = displayTypeSelectSource;
			}
		}
	}

	public object TimeZoneSelectSource
	{
		set
		{
			if (m_bIsInit)
			{
				object timeZoneSelectSource;
				if ((timeZoneSelectSource = value) == null)
				{
					throw new ArgumentException("TimeZoneSelectSource Type Error!");
				}
				worldClock.TimeZoneSelectSource = timeZoneSelectSource;
			}
		}
	}

	public WorldClock()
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
		SizeChanged += WorldClock_SizeChanged;
	}

	private void WorldClock_SizeChanged(object sender, EventArgs e)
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
		base.Name = "WorldClock";
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		worldClock = new SunEyeVision.FrontendUI.Design.Controls.WorldClock();
		elementHost1.Child = worldClock;
	}
}
