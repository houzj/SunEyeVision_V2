using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf.Release;

namespace SunEyeVision.Controls.Winform.Release;

public class SevComprehensiveConfigWithRenderControl : UserControl
{
	private bool m_bIsInit;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.Controls.Wpf.Release.SevComprehensiveConfigWithRenderControl prControl;

	/// <summary>
	/// 绑定方案
	/// </summary>
	public ISevModule SolutionSource
	{
		get
		{
			if (m_bIsInit)
			{
				return prControl?.SolutionSource;
			}
			return null;
		}
		set
		{
			if (m_bIsInit && prControl.SolutionSource != value)
			{
				prControl.SolutionSource = value;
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

	public SevComprehensiveConfigWithRenderControl()
	{
		InitializeComponent();
		m_bIsInit = false;
		if (!SunEyeVision.UIHelper.Extern.UIHelper.IsDesignMode() && !m_bIsInit)
		{
			LoadChildControl();
			m_bIsInit = true;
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
		base.Name = "SevComprehensiveConfigWithRenderControl";
		base.Size = new System.Drawing.Size(400, 300);
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		prControl = new SunEyeVision.Controls.Wpf.Release.SevComprehensiveConfigWithRenderControl();
		elementHost1.Child = prControl;
	}
}
