using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.RenderInterface;
using SunEyeVision.Controls.Wpf.Release;

namespace SunEyeVision.Controls.Winform.Release;

public class SevParamsConfigWithRenderControl : UserControl
{
	private bool m_bIsInit;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.Controls.Wpf.Release.SevParamsConfigWithRenderControl prControl;

	/// <summary>
	/// 数据源模块
	/// </summary>
	public ISevModule ModuleSource
	{
		get
		{
			if (m_bIsInit)
			{
				return prControl?.ModuleSource;
			}
			return null;
		}
		set
		{
			if (m_bIsInit && prControl.ModuleSource != value)
			{
				prControl.ModuleSource = value;
			}
		}
	}

	public IImageData ImageSource
	{
		get
		{
			if (m_bIsInit)
			{
				return prControl?.ImageSource;
			}
			return null;
		}
		set
		{
			if (m_bIsInit && prControl.ImageSource != value)
			{
				prControl.ImageSource = value;
			}
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	public IParamsConfig ParamsConfig
	{
		get
		{
			if (m_bIsInit)
			{
				return prControl?.ParamsConfig;
			}
			return null;
		}
		set
		{
			if (m_bIsInit && prControl.ParamsConfig != value)
			{
				prControl.ParamsConfig = value;
			}
		}
	}

	/// <summary>
	/// 是否显示ROI
	/// </summary>
	public bool ROIVisible
	{
		get
		{
			return prControl?.ROIVisible ?? true;
		}
		set
		{
			if (m_bIsInit && prControl.ROIVisible != value)
			{
				prControl.ROIVisible = value;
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
			return prControl?.CoordinateInfoVisible ?? true;
		}
		set
		{
			if (m_bIsInit && prControl.CoordinateInfoVisible != value)
			{
				prControl.CoordinateInfoVisible = value;
			}
		}
	}

	/// <summary>
	/// 多画面切换按钮是否可见
	/// </summary>
	public bool MultiImageButtonVisible
	{
		get
		{
			return prControl?.MultiImageButtonVisible ?? false;
		}
		set
		{
			if (m_bIsInit && prControl.MultiImageButtonVisible != value)
			{
				prControl.MultiImageButtonVisible = value;
			}
		}
	}

	/// <summary>
	/// 当前选中图像改变事件，双画面显示时Index表示画面序号，从左到右为0，1
	/// </summary>
	public event NameChangedEventHandler OnSelectedImageChanged;

	/// <summary>
	/// 鼠标左键点击位置像素坐标事件
	/// </summary>
	public event PixelPositionChanged OnMouseLeftButtonDownPixelChanged;

	public SevParamsConfigWithRenderControl()
	{
		InitializeComponent();
		m_bIsInit = false;
		if (!SunEyeVision.UIHelper.Extern.UIHelper.IsDesignMode() && !m_bIsInit)
		{
			LoadChildControl();
			m_bIsInit = true;
		}
	}

	public void UpdateView()
	{
		if (m_bIsInit)
		{
			prControl.UpdateView();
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
			prControl.DrawShape(shape);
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
			prControl.AddShape(shape);
		}
	}

	public bool SetBackgroundImage(ISevIO io)
	{
		if (m_bIsInit)
		{
			return prControl.SetBackgroundImage(io);
		}
		return false;
	}

	/// <summary>
	/// 放大视图，双画面显示时可指定操作某个画面，默认为右侧输出画面，index从左到右为0，1
	/// </summary>
	public void EnlargeView(int index = 1)
	{
		if (m_bIsInit)
		{
			prControl.EnlargeView(index);
		}
	}

	/// <summary>
	/// 缩小视图，双画面显示时可指定操作某个画面，默认为右侧输出画面，index从左到右为0，1
	/// </summary>
	public void ShrinkView(int index = 1)
	{
		if (m_bIsInit)
		{
			prControl.ShrinkView(index);
		}
	}

	/// <summary>
	/// 还原视图，双画面显示时可指定操作某个画面，默认为右侧输出画面，index从左到右为0，1
	/// </summary>
	public void InitView(int index = 1)
	{
		if (m_bIsInit)
		{
			prControl.InitViewSize(index);
		}
	}

	/// <summary>
	/// 清空渲染显示区域（包括图像和图形），双画面显示时可指定操作某个画面，默认为右侧输出画面，index从左到右为0，1
	/// </summary>
	public void ClearDisplayView(int index = 1)
	{
		if (m_bIsInit)
		{
			prControl.ClearDisplayView(index);
		}
	}

	/// <summary>
	/// 保存原图，双画面显示时可指定操作某个画面，默认为右侧输出画面，index从左到右为0，1
	/// </summary>
	public void SaveOriginalImage(string fileName, int index = 1)
	{
		if (m_bIsInit)
		{
			prControl.SaveOriginalImage(fileName, index);
		}
	}

	/// <summary>
	/// 保存原图，双画面显示时可指定操作某个画面，默认为右侧输出画面，index从左到右为0，1，jpgQuality范围[1,100]，数值越大质量越高，默认值95
	/// </summary>
	public void SaveOriginalImage(string fileName, int index, int jpgQuality)
	{
		if (m_bIsInit)
		{
			prControl.SaveOriginalImage(fileName, index, jpgQuality);
		}
	}

	/// <summary>
	/// 保存渲染图
	/// </summary>
	public void SaveRenderedImage(string fileName)
	{
		if (m_bIsInit)
		{
			prControl.SaveRenderedImage(fileName);
		}
	}

	/// <summary>
	/// 保存渲染图，jpgQuality范围[1,100]，数值越大质量越高，默认值95
	/// </summary>
	public void SaveRenderedImage(string fileName, int jpgQuality)
	{
		if (m_bIsInit)
		{
			prControl.SaveRenderedImage(fileName, jpgQuality);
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
			prControl.SetBackground(value);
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
			prControl.SetRenderInterval(millseconds);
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
			prControl.ChangeImageComboBoxVisibility(flag);
		}
	}

	/// <summary>
	/// 获取当前选中图像名称，双画面显示时可指定获取某个画面，默认为右侧输出画面，index从左到右为0，1
	/// </summary>
	public string GetSelectedImageDisplayName(int index = 1)
	{
		if (m_bIsInit)
		{
			return prControl.GetSelectedImageDisplayName(index);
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
			prControl.SetRenderCondition(status);
		}
	}

	private void RenderControl_OnMouseLeftButtonDownPixelChanged(int x, int y)
	{
		OnMouseLeftButtonDownPixelChanged?.Invoke(x, y);
	}

	/// <summary>
	/// 流程、Group运行参数页中的添加、删除、编辑按钮是否可见
	/// </summary>
	/// <param name="isEditable">是否可见 true:按钮可见,false:按钮不可见</param>
	public void SetParamTabEditable(bool isEditable)
	{
		if (m_bIsInit && prControl != null)
		{
			prControl.SetParamTabEditable(isEditable);
		}
	}

	/// <summary>
	/// 多画面切换按钮是否可见
	/// </summary>
	/// <param name="isVisible">是否按钮显示</param>
	public void SetMultiImageButtonVisible(bool isVisible)
	{
		if (m_bIsInit && prControl != null)
		{
			prControl.SetMultiImageButtonVisible(isVisible);
		}
	}

	/// <summary>
	/// 获取所有Tab名称
	/// </summary>
	public List<string> GetParamTabNames()
	{
		if (m_bIsInit && prControl != null)
		{
			return prControl.GetParamTabNames();
		}
		return new List<string>();
	}

	/// <summary>
	/// Tab页是否可见，如果绑定同一个数据源，调用此接口会同步更新与tabName对应的参数配置tab页的显示或者隐藏
	/// </summary>
	/// <param name="tabName">tab页名称</param>
	/// <param name="isVisible">是否可见</param>
	public void SetParamTabVisible(string tabName, bool isVisible)
	{
		if (m_bIsInit && prControl != null)
		{
			prControl.SetParamTabVisible(tabName, isVisible);
		}
	}

	/// <summary>
	/// 工具栏是否可见
	/// </summary>
	/// <param name="isVisible">是否可见</param>
	public void SetRenderToolbarVisible(bool isVisible)
	{
		if (m_bIsInit && prControl != null)
		{
			prControl.SetRenderToolbarVisible(isVisible);
		}
	}

	/// <summary>
	/// 获取可显示的图像名称列表
	/// </summary>
	public List<string> GetDisplayableImageNameList()
	{
		List<string> result = new List<string>();
		if (m_bIsInit && prControl != null)
		{
			result = prControl.GetDisplayableImageNameList();
		}
		return result;
	}

	/// <summary>
	/// 设置图像显示
	/// </summary>
	/// <param name="displayImageName">显示的图像名称</param>
	public void SetSelectedImage(string displayImageName)
	{
		if (m_bIsInit && prControl != null)
		{
			prControl.SetSelectedImage(displayImageName);
		}
	}

	/// <summary>
	/// 当图像堆叠时，切换背景图像
	/// </summary>
	/// <param name="backgroundImageName">背景图像名称</param>
	public void SwitchBackgroundImage(string backgroundImageName)
	{
		if (m_bIsInit && prControl != null)
		{
			prControl.SwitchBackgroundImage(backgroundImageName);
		}
	}

	/// <summary>
	/// 设置堆叠显示的图像(单张)
	/// </summary>
	/// <param name="displayImageName">图像名称</param>
	public void AddStackImage(string displayImageName)
	{
		if (m_bIsInit && prControl != null)
		{
			prControl.AddStackImage(displayImageName);
		}
	}

	/// <summary>
	/// 移除堆叠显示的图像
	/// </summary>
	/// <param name="displayImageName">图像名称</param>
	public void RemoveStackImage(string displayImageName)
	{
		if (m_bIsInit && prControl != null)
		{
			prControl.RemoveStackImage(displayImageName);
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
		this.elementHost1.Size = new System.Drawing.Size(400, 300);
		this.elementHost1.TabIndex = 0;
		this.elementHost1.Text = "elementHost1";
		this.elementHost1.Child = null;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.Controls.Add(this.elementHost1);
		base.Name = "SevParamsConfigWithRenderControl";
		base.Size = new System.Drawing.Size(400, 300);
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		prControl = new SunEyeVision.Controls.Wpf.Release.SevParamsConfigWithRenderControl();
		elementHost1.Child = prControl;
		prControl.OnSelectedImageChanged += RenderControl_OnSelectedImageChanged;
		prControl.OnMouseLeftButtonDownPixelChanged += RenderControl_OnMouseLeftButtonDownPixelChanged;
	}
}
