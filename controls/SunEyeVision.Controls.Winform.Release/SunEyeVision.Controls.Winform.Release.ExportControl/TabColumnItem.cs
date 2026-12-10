using System;
using System.Drawing;
using System.Windows.Forms;

namespace SunEyeVision.Controls.Winform.Release.ExportControl;

public class TabColumnItem : TabPage, IBaseControl
{
	private string _tabItemname = Guid.NewGuid().ToString("N");

	private Color _tabItemForeground;

	public FitSizeInfo IsFitSize { get; set; } = new FitSizeInfo(x: true, y: true);

	private bool InitSized { get; set; } = false;

	public ControlInfo BaseInfo { get; set; }

	public string TabItemName
	{
		get
		{
			return _tabItemname;
		}
		set
		{
			if (_tabItemname != value)
			{
				_tabItemname = value;
				Text = _tabItemname;
			}
		}
	}

	/// <summary>
	/// 字体色
	/// </summary>
	public Color TabItemForeground
	{
		get
		{
			return _tabItemForeground;
		}
		set
		{
			if (_tabItemForeground != value)
			{
				_tabItemForeground = value;
				ForeColor = _tabItemForeground;
			}
		}
	}

	public TabColumnItem()
	{
		SizeChanged += TabColumnItem_SizeChanged;
	}

	private void TabColumnItem_SizeChanged(object sender, EventArgs e)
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
}
