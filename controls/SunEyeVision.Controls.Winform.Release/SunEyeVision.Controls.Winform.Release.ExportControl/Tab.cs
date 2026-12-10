using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SunEyeVision.Controls.Winform.Release.ExportControl;

public class Tab : TabControl, IBaseControl
{
	private bool _fitSize = true;

	private Color _backColor = Color.FromArgb(70, 70, 71);

	private Color _borderColor = ColorTranslator.FromHtml("#FF28292C");

	private Color _headForeColor = Color.White;

	private Color _headSelectedLineColor = Color.Orange;

	private Color _headerSelectedBackColor = ColorTranslator.FromHtml("#5d6064");

	private Color _headerBackColor = Color.Transparent;

	private const int WM_SETFONT = 48;

	private const int WM_FONTCHANGE = 29;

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

	[Browsable(true)]
	[EditorBrowsable(EditorBrowsableState.Always)]
	[DefaultValue(typeof(Color), "70, 70, 71")]
	public override Color BackColor
	{
		get
		{
			return _backColor;
		}
		set
		{
			_backColor = value;
			Invalidate(invalidateChildren: true);
		}
	}

	[DefaultValue(typeof(Color), "Black")]
	[Description("TabContorl边框色")]
	public Color BorderColor
	{
		get
		{
			return _borderColor;
		}
		set
		{
			_borderColor = value;
			Invalidate(invalidateChildren: true);
		}
	}

	[DefaultValue(typeof(Color), "White")]
	[Description("TabPage头部选中后的前景色")]
	public Color HeadForeColor
	{
		get
		{
			return _headForeColor;
		}
		set
		{
			_headForeColor = value;
		}
	}

	[DefaultValue(typeof(Color), "Orange")]
	[Description("TabPage头部选中后底部线的颜色")]
	public Color HeadSelectedLineColor
	{
		get
		{
			return _headSelectedLineColor;
		}
		set
		{
			_headSelectedLineColor = value;
		}
	}

	[DefaultValue(typeof(Color), "#5d6064")]
	[Description("TabPage头部选中后的背景颜色")]
	public Color HeaderSelectedBackColor
	{
		get
		{
			return _headerSelectedBackColor;
		}
		set
		{
			_headerSelectedBackColor = value;
		}
	}

	[DefaultValue(typeof(Color), "Transparent")]
	[Description("TabPage头部默认背景颜色")]
	public Color HeaderBackColor
	{
		get
		{
			return _headerBackColor;
		}
		set
		{
			_headerBackColor = value;
		}
	}

	public Tab()
	{
		SetStyles();
		ItemSize = new Size(ItemSize.Width, 35);
		SizeChanged += Tab_SizeChanged;
	}

	private void Tab_SizeChanged(object sender, EventArgs e)
	{
		if (((DefaultSize.Width != Width - 1 && DefaultSize.Width != Width) || DefaultSize.Height != Height || Location.X != 0 || Location.Y != 0) && !InitSized)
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

	private void SetStyles()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer | ControlStyles.OptimizedDoubleBuffer, value: true);
		UpdateStyles();
	}

	/// <summary>
	/// 绘制控件的背景。
	/// </summary>
	protected override void OnPaintBackground(PaintEventArgs pevent)
	{
		if (DesignMode)
		{
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Bounds, SystemColors.ControlLightLight, SystemColors.ControlLight, LinearGradientMode.Vertical);
			pevent.Graphics.FillRectangle(linearGradientBrush, Bounds);
			linearGradientBrush.Dispose();
		}
		else
		{
			PaintTransparentBackground(pevent.Graphics, ClientRectangle);
		}
	}

	/// <summary>
	/// TabContorl 背景色设置
	/// </summary>
	protected void PaintTransparentBackground(Graphics g, Rectangle clipRect)
	{
		if (Parent != null)
		{
			clipRect.Offset(Location);
			PaintEventArgs e = new PaintEventArgs(g, clipRect);
			GraphicsState gstate = g.Save();
			g.SmoothingMode = SmoothingMode.HighSpeed;
			try
			{
				g.TranslateTransform(-Location.X, -Location.Y);
				InvokePaintBackground(Parent, e);
				InvokePaint(Parent, e);
				return;
			}
			finally
			{
				g.Restore(gstate);
				clipRect.Offset(-Location.X, -Location.Y);
				using SolidBrush brush = new SolidBrush(_backColor);
				clipRect.Inflate(1, 1);
				g.FillRectangle(brush, clipRect);
			}
		}
		LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Bounds, SystemColors.ControlLightLight, SystemColors.ControlLight, LinearGradientMode.Vertical);
		g.FillRectangle(linearGradientBrush, Bounds);
		linearGradientBrush.Dispose();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		PaintTransparentBackground(e.Graphics, ClientRectangle);
		PaintAllTheTabs(e);
		PaintTheTabPageBorder(e);
		PaintTheSelectedTab(e);
	}

	private void PaintAllTheTabs(PaintEventArgs e)
	{
		if (TabCount > 0)
		{
			for (int i = 0; i < TabCount; i++)
			{
				PaintTab(e, i);
			}
		}
	}

	private void PaintTab(PaintEventArgs e, int index)
	{
		GraphicsPath tabPath = GetTabPath(index);
		PaintTabBackground(e.Graphics, index, tabPath);
		PaintTabBorder(e.Graphics, index, tabPath);
		PaintTabText(e.Graphics, index);
	}

	private void PaintTabBackground(Graphics graph, int index, GraphicsPath path)
	{
		Rectangle tabRect = GetTabRect(index);
		if (tabRect.Width != 0 && tabRect.Height != 0)
		{
			Brush brush = new LinearGradientBrush(tabRect, _headerBackColor, _headerBackColor, LinearGradientMode.Vertical);
			graph.FillPath(brush, path);
			if (index == SelectedIndex)
			{
				graph.FillRectangle(new SolidBrush(_headerSelectedBackColor), tabRect);
			}
			brush.Dispose();
		}
	}

	private void PaintTabBorder(Graphics graph, int index, GraphicsPath path)
	{
		Pen pen = new Pen(_borderColor);
		graph.DrawPath(pen, path);
		pen.Dispose();
	}

	private void PaintTabText(Graphics graph, int index)
	{
		string text = TabPages[index].Text;
		StringFormat stringFormat = new StringFormat();
		stringFormat.Alignment = StringAlignment.Near;
		stringFormat.LineAlignment = StringAlignment.Center;
		stringFormat.Trimming = StringTrimming.EllipsisCharacter;
		Brush brush = null;
		brush = new SolidBrush(_headForeColor);
		Font font = Font;
		Rectangle tabRect = GetTabRect(index);
		int stringWidth = GetStringWidth(text, graph, font);
		Rectangle rectangle = new Rectangle(tabRect.Left + (tabRect.Width - stringWidth) / 2 - 1, tabRect.Top, tabRect.Width, tabRect.Height);
		graph.DrawString(text, font, brush, rectangle, stringFormat);
	}

	private void PaintTheTabPageBorder(PaintEventArgs e)
	{
		if (TabCount > 0)
		{
			Rectangle bounds = TabPages[0].Bounds;
			ControlPaint.DrawBorder(bounds: new Rectangle(bounds.X - 2, bounds.Y - 1, bounds.Width + 5, bounds.Height + 2), graphics: e.Graphics, color: BorderColor, style: ButtonBorderStyle.Solid);
		}
	}

	private void PaintTheSelectedTab(PaintEventArgs e)
	{
		if (SelectedIndex != -1)
		{
			int num = 0;
			Rectangle tabRect = GetTabRect(SelectedIndex);
			num = tabRect.Right;
			e.Graphics.DrawLine(new Pen(_headSelectedLineColor), tabRect.Left, tabRect.Bottom + 1, num, tabRect.Bottom + 1);
		}
	}

	private GraphicsPath GetTabPath(int index)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.Reset();
		Rectangle tabRect = GetTabRect(index);
		switch (Alignment)
		{
		default:
			graphicsPath.AddLine(tabRect.Left, tabRect.Top, tabRect.Left, tabRect.Bottom + 1);
			graphicsPath.AddLine(tabRect.Left, tabRect.Top, tabRect.Right, tabRect.Top);
			graphicsPath.AddLine(tabRect.Right, tabRect.Top, tabRect.Right, tabRect.Bottom + 1);
			graphicsPath.AddLine(tabRect.Right, tabRect.Bottom + 1, tabRect.Left, tabRect.Bottom + 1);
			return graphicsPath;
		}
	}

	[DllImport("user32.dll")]
	private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

	protected override void OnCreateControl()
	{
		base.OnCreateControl();
		OnFontChanged(EventArgs.Empty);
	}

	protected override void OnFontChanged(EventArgs e)
	{
		base.OnFontChanged(e);
		IntPtr wParam = Font.ToHfont();
		SendMessage(Handle, 48, wParam, (IntPtr)(-1));
		SendMessage(Handle, 29, IntPtr.Zero, IntPtr.Zero);
		UpdateStyles();
	}

	public override bool PreProcessMessage(ref Message msg)
	{
		return base.PreProcessMessage(ref msg);
	}

	private int GetMouseDownTabHead(Point point)
	{
		for (int i = 0; i < TabCount; i++)
		{
			if (GetTabRect(i).Contains(point))
			{
				return i;
			}
		}
		return -1;
	}

	public int GetStringWidth(string strSource, Graphics g, Font font)
	{
		string[] array = strSource.Split(new string[1] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
		float num = 0f;
		string[] array2 = array;
		foreach (string text in array2)
		{
			SizeF sizeF = g.MeasureString(strSource.Replace(" ", "A"), font);
			if (sizeF.Width > num)
			{
				num = sizeF.Width;
			}
		}
		return (int)num;
	}
}
