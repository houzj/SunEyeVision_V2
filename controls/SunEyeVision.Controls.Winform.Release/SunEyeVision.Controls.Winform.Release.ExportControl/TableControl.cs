using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.Windows.Media;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Controls;

namespace SunEyeVision.Controls.Winform.Release.ExportControl;

public class TableControl : UserControl, IBaseControl
{
	private bool m_bIsInit;

	private bool _fitSize = true;

	private string _font;

	private string _Title;

	private string _titleColor;

	private string _titleTextColor;

	private string _showTitleBar;

	private string _rowTitleName;

	private string _background;

	private string _borderBrush;

	private string _foreground;

	private string _rowBackgroundColor;

	private string _alternatingRowBackgroundColor;

	private string _dataGridColumnHeaderBackgroundColor;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.FrontendUI.Design.Controls.TableControl tableControl;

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
				tableControl.FitSize = value;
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
				tableControl.Font = new FontConverter().ConvertFromString(value) as Font;
			}
		}
	}

	public string Title
	{
		get
		{
			return _Title;
		}
		set
		{
			_Title = value;
			if (m_bIsInit)
			{
				tableControl.Title = value;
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
				tableControl.TitleColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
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
				tableControl.TitleTextColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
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
				tableControl.ShowTitleBar = bool.Parse(value);
			}
		}
	}

	public object ColumnsDataSource
	{
		set
		{
			if (m_bIsInit)
			{
				object columnsDataSource;
				if ((columnsDataSource = value) == null)
				{
					throw new ArgumentException("ColumnsDataSource Type Error!");
				}
				tableControl.ColumnsDataSource = columnsDataSource;
			}
		}
	}

	public object ColumnCountSource
	{
		set
		{
			if (m_bIsInit)
			{
				object columnCountSource;
				if ((columnCountSource = value) == null)
				{
					throw new ArgumentException("ColumnCountSource Type Error!");
				}
				tableControl.ColumnCountSource = columnCountSource;
			}
		}
	}

	public object RowCountSource
	{
		set
		{
			if (m_bIsInit)
			{
				object rowCountSource;
				if ((rowCountSource = value) == null)
				{
					throw new ArgumentException("RowCountSource Type Error!");
				}
				tableControl.RowCountSource = rowCountSource;
			}
		}
	}

	public string RowTitleName
	{
		get
		{
			return _rowTitleName;
		}
		set
		{
			_rowTitleName = value;
			if (m_bIsInit)
			{
				tableControl.RowTitleName = value;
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
				tableControl.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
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
				tableControl.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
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
			if (m_bIsInit && !string.IsNullOrEmpty(_foreground))
			{
				tableControl.Foreground = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string RowBackgroundColor
	{
		get
		{
			return _rowBackgroundColor;
		}
		set
		{
			_rowBackgroundColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_rowBackgroundColor))
			{
				tableControl.RowBackgroundColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string AlternatingRowBackgroundColor
	{
		get
		{
			return _alternatingRowBackgroundColor;
		}
		set
		{
			_alternatingRowBackgroundColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_alternatingRowBackgroundColor))
			{
				tableControl.AlternatingRowBackgroundColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public string DataGridColumnHeaderBackgroundColor
	{
		get
		{
			return _dataGridColumnHeaderBackgroundColor;
		}
		set
		{
			_dataGridColumnHeaderBackgroundColor = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_dataGridColumnHeaderBackgroundColor))
			{
				tableControl.DataGridColumnHeaderBackgroundColor = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
			}
		}
	}

	public TableControl()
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
		SizeChanged += TableControl_SizeChanged;
	}

	private void TableControl_SizeChanged(object sender, EventArgs e)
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
		base.Name = "TableControl";
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		tableControl = new SunEyeVision.FrontendUI.Design.Controls.TableControl();
		elementHost1.Child = tableControl;
	}
}
