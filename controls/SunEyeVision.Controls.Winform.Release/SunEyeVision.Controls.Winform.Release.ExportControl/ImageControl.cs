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

public class ImageControl : UserControl, IBaseControl
{
	private bool m_bIsInit;

	private string _crossBrush;

	private string _font;

	private string _crossThickness;

	private string _horizontalOffset;

	private string _verticalOffset;

	private string _showCross;

	private string _background;

	private string _borderBrush;

	private bool _fitSize = true;

	private bool _autoStrechA = true;

	private string _showHistoricalImageList;

	private string _historicalImagesNumber;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.FrontendUI.Design.Controls.ImageControl imageControl;

	public FitSizeInfo IsFitSize { get; set; } = new FitSizeInfo(x: true, y: true);

	private bool InitSized { get; set; } = false;

	public ControlInfo BaseInfo { get; set; }

	public string CrossBrush
	{
		get
		{
			return _crossBrush;
		}
		set
		{
			_crossBrush = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_crossBrush))
			{
				imageControl.CrossBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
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
				imageControl.Font = new FontConverter().ConvertFromString(_font) as Font;
			}
		}
	}

	public string CrossThickness
	{
		get
		{
			return _crossThickness;
		}
		set
		{
			_crossThickness = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_crossThickness))
			{
				imageControl.CrossThickness = double.Parse(value);
			}
		}
	}

	public string HorizontalOffset
	{
		get
		{
			return _horizontalOffset;
		}
		set
		{
			_horizontalOffset = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_horizontalOffset))
			{
				imageControl.HorizontalOffset = double.Parse(value);
			}
		}
	}

	public string VerticalOffset
	{
		get
		{
			return _verticalOffset;
		}
		set
		{
			_verticalOffset = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_verticalOffset))
			{
				imageControl.VerticalOffset = double.Parse(_verticalOffset);
			}
		}
	}

	public string ShowCross
	{
		get
		{
			return _showCross;
		}
		set
		{
			_showCross = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_showCross))
			{
				imageControl.ShowCross = bool.Parse(value);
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
				imageControl.Background = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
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
				imageControl.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value));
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
				imageControl.FitSize = value;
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

	public bool AutoStrechA
	{
		get
		{
			return _autoStrechA;
		}
		set
		{
			_autoStrechA = value;
			if (m_bIsInit)
			{
				imageControl.AutoStrechA = value;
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

	public object ImageSource
	{
		set
		{
			if (m_bIsInit && value is ISevDisplayObject imageSource)
			{
				imageControl.ImageSource = imageSource;
			}
		}
	}

	public object ShapeObjectPathSource
	{
		set
		{
			object shapeObjectPathSource;
			if (m_bIsInit && (shapeObjectPathSource = value) != null)
			{
				imageControl.ShapeObjectPathSource = shapeObjectPathSource;
			}
		}
	}

	public object LayerOverlayInfo1Source
	{
		set
		{
			if (m_bIsInit && value is ISevDisplayObject layerOverlayInfo1Source)
			{
				imageControl.LayerOverlayInfo1Source = layerOverlayInfo1Source;
			}
		}
	}

	public object LayerOverlayInfo2Source
	{
		set
		{
			if (m_bIsInit && value is ISevDisplayObject layerOverlayInfo2Source)
			{
				imageControl.LayerOverlayInfo2Source = layerOverlayInfo2Source;
			}
		}
	}

	public object LayerOverlayInfo3Source
	{
		set
		{
			if (m_bIsInit && value is ISevDisplayObject layerOverlayInfo3Source)
			{
				imageControl.LayerOverlayInfo3Source = layerOverlayInfo3Source;
			}
		}
	}

	public string ShowHistoricalImageList
	{
		get
		{
			return _showHistoricalImageList;
		}
		set
		{
			_showHistoricalImageList = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_showHistoricalImageList))
			{
				imageControl.ShowHistoricalImageList = bool.Parse(value);
			}
		}
	}

	public string HistoricalImagesNumber
	{
		get
		{
			return _historicalImagesNumber;
		}
		set
		{
			_historicalImagesNumber = value;
			if (m_bIsInit && !string.IsNullOrEmpty(_historicalImagesNumber))
			{
				imageControl.HistoricalImagesNumber = int.Parse(value);
			}
		}
	}

	public ImageControl()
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
		SizeChanged += ImageControl_SizeChanged;
	}

	private void ImageControl_SizeChanged(object sender, EventArgs e)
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
		base.OnPaint(e);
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
		base.Name = "ImageControl";
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		imageControl = new SunEyeVision.FrontendUI.Design.Controls.ImageControl();
		elementHost1.Child = imageControl;
	}
}
