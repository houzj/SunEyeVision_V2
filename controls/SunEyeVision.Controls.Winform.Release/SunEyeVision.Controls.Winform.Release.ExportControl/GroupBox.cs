using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SunEyeVision.Controls.Winform.Release.ExportControl;

[ToolboxItem(true)]
public class GroupBox : System.Windows.Forms.GroupBox, IBaseControl
{
	private string _header = "GroupBox";

	private Color _background = Color.FromArgb(255, 56, 56, 56);

	private Color _foreground = Color.FromArgb(255, 153, 153, 153);

	private Color _borderBrush = Color.White;

	private Font _font = new Font("微软雅黑", 16f, FontStyle.Regular);

	private bool _fitSize = true;

	/// <summary>
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	public string Header
	{
		get
		{
			return _header;
		}
		set
		{
			_header = value;
			Invalidate();
		}
	}

	public Color Background
	{
		get
		{
			return _background;
		}
		set
		{
			_background = value;
			Invalidate();
		}
	}

	public Color Foreground
	{
		get
		{
			return _foreground;
		}
		set
		{
			_foreground = value;
			Invalidate();
		}
	}

	public Color BorderBrush
	{
		get
		{
			return _borderBrush;
		}
		set
		{
			_borderBrush = value;
			Invalidate();
		}
	}

	public override Font Font
	{
		get
		{
			return _font;
		}
		set
		{
			_font = value;
			Invalidate();
		}
	}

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

	public GroupBox()
	{
		InitializeComponent();
		SizeChanged += GroupBox_SizeChanged;
	}

	private void GroupBox_SizeChanged(object sender, EventArgs e)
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

	protected override void OnPaint(PaintEventArgs e)
	{
		SizeF sizeF = e.Graphics.MeasureString(Header, Font);
		e.Graphics.Clear(BackColor);
		Rectangle clientRectangle = ClientRectangle;
		clientRectangle.Y += (int)Math.Ceiling(sizeF.Height) / 2;
		clientRectangle.Height -= (int)Math.Ceiling(sizeF.Height) / 2;
		e.Graphics.FillRectangle(new SolidBrush(Background), clientRectangle);
		e.Graphics.DrawString(Header, Font, new SolidBrush(Foreground), 10f, 1f);
		Pen pen = new Pen(BorderBrush, 3f);
		e.Graphics.DrawLine(pen, 1f, sizeF.Height / 2f, 8f, sizeF.Height / 2f);
		e.Graphics.DrawLine(pen, sizeF.Width + 8f, sizeF.Height / 2f, Width - 2, sizeF.Height / 2f);
		e.Graphics.DrawLine(pen, 1f, sizeF.Height / 2f, 1f, Height - 2);
		e.Graphics.DrawLine(pen, 1, Height - 2, Width - 2, Height - 2);
		e.Graphics.DrawLine(pen, Width - 2, sizeF.Height / 2f, Width - 2, Height - 2);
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
		this.components = new System.ComponentModel.Container();
	}
}
