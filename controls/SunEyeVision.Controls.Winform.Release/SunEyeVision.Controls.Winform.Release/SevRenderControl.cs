using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.RenderInterface;
using SunEyeVision.Controls.Wpf.Release;

namespace SunEyeVision.Controls.Winform.Release;

public class SevRenderControl : UserControl
{
	private bool m_bIsInit;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.Controls.Wpf.Release.SevRenderControl renderControl;

	/// <summary>
	/// 数据源模块
	/// </summary>
	public ISevModule ModuleSource
	{
		get
		{
			return renderControl?.ModuleSource;
		}
		set
		{
			if (m_bIsInit && renderControl.ModuleSource != value)
			{
				renderControl.ModuleSource = value;
			}
		}
	}

	public IImageData ImageSource
	{
		get
		{
			if (m_bIsInit)
			{
				return renderControl?.ImageSource;
			}
			return null;
		}
		set
		{
			if (m_bIsInit && renderControl.ImageSource != value)
			{
				renderControl.ImageSource = value;
			}
		}
	}

	/// <summary>
	/// 是否显示坐标信息
	/// </summary>
	public bool CoordinateInfoVisible
	{
		get
		{
			return renderControl?.CoordinateInfoVisible ?? true;
		}
		set
		{
			if (m_bIsInit && renderControl.CoordinateInfoVisible != value)
			{
				renderControl.CoordinateInfoVisible = value;
			}
		}
	}

	/// <summary>
	/// 当前选中图像改变事件
	/// </summary>
	public event NameChangedEventHandler OnSelectedImageChanged;

	/// <summary>
	/// 鼠标左键点击位置像素坐标事件
	/// </summary>
	public event PixelPositionChanged OnMouseLeftButtonDownPixelChanged;

	public SevRenderControl()
	{
		InitializeComponent();
		m_bIsInit = false;
		if (!SunEyeVision.UIHelper.Extern.UIHelper.IsDesignMode() && !m_bIsInit)
		{
			LoadChildControl();
			m_bIsInit = true;
		}
	}

	public void UpdateSevResultShow()
	{
		if (m_bIsInit)
		{
			renderControl.UpdateSevResultShow();
		}
	}

	/// <summary>
	/// 绘制图形（立刻绘制）
	/// 传入图形可使用SunEyeVision.Controls.Wpf中名称以Ex结尾的图形结构体
	/// </summary>
	public void DrawShape(object shape)
	{
		if (m_bIsInit)
		{
			renderControl.DrawShape(shape);
		}
	}

	/// <summary>
	/// 添加图形（在下次刷新渲染时自动绘制）
	/// 传入图形可使用SunEyeVision.Controls.Wpf中名称以Ex结尾的图形结构体
	/// </summary>
	/// <param name="shape"></param>
	public void AddShape(object shape)
	{
		if (m_bIsInit)
		{
			renderControl.AddShape(shape);
		}
	}

	public bool SetBackgroundImage(ISevIO io)
	{
		if (m_bIsInit)
		{
			return renderControl.SetBackgroundImage(io);
		}
		return false;
	}

	/// <summary>
	/// 放大视图
	/// </summary>
	public void EnlargeView()
	{
		if (m_bIsInit)
		{
			renderControl.EnlargeView();
		}
	}

	/// <summary>
	/// 缩小视图
	/// </summary>
	public void ShrinkView()
	{
		if (m_bIsInit)
		{
			renderControl.ShrinkView();
		}
	}

	/// <summary>
	/// 还原视图
	/// </summary>
	public void InitView()
	{
		if (m_bIsInit)
		{
			renderControl.InitViewSize();
		}
	}

	/// <summary>
	/// 清空渲染显示区域（包括图像和图形）
	/// </summary>
	public void ClearDisplayView()
	{
		if (m_bIsInit)
		{
			renderControl.ClearDisplayView();
		}
	}

	/// <summary>
	/// 保存原图
	/// </summary>
	public void SaveOriginalImage(string fileName)
	{
		if (m_bIsInit)
		{
			renderControl.SaveOriginalImage(fileName);
		}
	}

	/// <summary>
	/// 保存原图，jpgQuality范围[1,100]，数值越大质量越高，默认值95
	/// </summary>
	public void SaveOriginalImage(string fileName, int jpgQuality)
	{
		if (m_bIsInit)
		{
			renderControl.SaveOriginalImage(fileName, jpgQuality);
		}
	}

	/// <summary>
	/// 保存渲染图
	/// </summary>
	public void SaveRenderedImage(string fileName)
	{
		if (m_bIsInit)
		{
			renderControl.SaveRenderedImage(fileName);
		}
	}

	/// <summary>
	/// 保存渲染图，jpgQuality范围[1,100]，数值越大质量越高，默认值95
	/// </summary>
	public void SaveRenderedImage(string fileName, int jpgQuality)
	{
		if (m_bIsInit)
		{
			renderControl.SaveRenderedImage(fileName, jpgQuality);
		}
	}

	/// <summary>
	/// 设置控件背景
	/// 参数为尺寸小于100*100的图像绝对路径或#+16进制数表示的颜色字符串
	/// </summary>
	/// <param name="value">尺寸小于100*100的图像绝对路径或#+16进制数表示的颜色字符串</param>
	public void SetBackground(string value)
	{
		if (m_bIsInit)
		{
			renderControl.SetBackground(value);
		}
	}

	/// <summary>
	/// 设置渲染间隔(ms)，用于减低渲染频率。设置后，执行结束触发渲染时先校验距离上一次渲染的时间是否已超过设置的间隔时间，已超过则正常渲染，未超过则跳过此次渲染
	/// </summary>
	/// <param name="millseconds"></param>
	public void SetRenderInterval(int millseconds)
	{
		if (m_bIsInit)
		{
			renderControl.SetRenderInterval(millseconds);
		}
	}

	/// <summary>
	/// 控制图层选择控件显示隐藏
	/// </summary>
	/// <param name="flag"></param>
	public void ChangeImageComboBoxVisibility(bool flag)
	{
		if (m_bIsInit)
		{
			renderControl.ChangeImageComboBoxVisibility(flag);
		}
	}

	/// <summary>
	/// 获取当前选中图像名称
	/// </summary>
	public string GetSelectedImageDisplayName()
	{
		if (m_bIsInit)
		{
			return renderControl.GetSelectedImageDisplayName();
		}
		return null;
	}

	private void RenderControl_OnSelectedImageChanged(object sender, NameChangedEventArgs args)
	{
		OnSelectedImageChanged?.Invoke(this, args);
	}

	/// <summary>
	/// 设置渲染条件：当设置条件status和模块状态值一致时才刷新
	/// </summary>
	/// <param name="status"></param>
	public void SetRenderCondition(RenderSatus status)
	{
		if (m_bIsInit)
		{
			renderControl.SetRenderCondition(status);
		}
	}

	/// <summary>
	/// 工具栏是否可见
	/// </summary>
	/// <param name="isVisible">是否可见</param>
	public void SetRenderToolbarVisible(bool isVisible)
	{
		if (m_bIsInit)
		{
			renderControl?.SetRenderToolbarVisible(isVisible);
		}
	}

	/// <summary>
	/// 获取可显示的图像名称列表
	/// </summary>
	public List<string> GetDisplayableImageNameList()
	{
		List<string> result = new List<string>();
		if (m_bIsInit)
		{
			result = renderControl?.GetDisplayableImageNameList();
		}
		return result;
	}

	/// <summary>
	/// 设置图像显示
	/// </summary>
	/// <param name="displayImageName">显示的图像名称</param>
	public void SetSelectedImage(string displayImageName)
	{
		if (m_bIsInit)
		{
			renderControl?.SetSelectedImage(displayImageName);
		}
	}

	/// <summary>
	/// 当图像堆叠时，切换背景图像
	/// </summary>
	/// <param name="backgroundImageName">背景图像名称</param>
	public void SwitchBackgroundImage(string backgroundImageName)
	{
		if (m_bIsInit)
		{
			renderControl?.SwitchBackgroundImage(backgroundImageName);
		}
	}

	/// <summary>
	/// 设置堆叠显示的图像(单张)
	/// </summary>
	/// <param name="displayImageName">图像名称</param>
	public void AddStackImage(string displayImageName)
	{
		if (m_bIsInit)
		{
			renderControl?.AddStackImage(displayImageName);
		}
	}

	/// <summary>
	/// 移除堆叠显示的图像
	/// </summary>
	/// <param name="displayImageName">图像名称</param>
	public void RemoveStackImage(string displayImageName)
	{
		if (m_bIsInit)
		{
			renderControl?.RemoveStackImage(displayImageName);
		}
	}

	private void RenderControl_OnMouseLeftButtonDownPixelChanged(int x, int y)
	{
		OnMouseLeftButtonDownPixelChanged?.Invoke(x, y);
	}

	/// <summary>
	/// 将rgb格式的颜色转换为渲染控件可接受的数值，每个参数范围均为0-255(接口已废弃)
	/// </summary>
	/// <param name="bR"></param>
	/// <param name="bG"></param>
	/// <param name="bB"></param>
	/// <returns></returns>
	public static int ConvertColor(byte bR, byte bG, byte bB)
	{
		int num = -16777216;
		num += bR << 16;
		num += bG << 8;
		return num + bB;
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
		this.elementHost1.Size = new System.Drawing.Size(400, 300);
		this.elementHost1.TabIndex = 0;
		this.elementHost1.Text = "elementHost1";
		this.elementHost1.Child = null;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Black;
		base.Controls.Add(this.elementHost1);
		base.Name = "SevRenderControl";
		base.Size = new System.Drawing.Size(400, 300);
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		renderControl = new SunEyeVision.Controls.Wpf.Release.SevRenderControl();
		elementHost1.Child = renderControl;
		renderControl.OnSelectedImageChanged += RenderControl_OnSelectedImageChanged;
		renderControl.OnMouseLeftButtonDownPixelChanged += RenderControl_OnMouseLeftButtonDownPixelChanged;
	}
}
