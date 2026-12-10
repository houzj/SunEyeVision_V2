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

public class SevParamsConfigControl : UserControl
{
	private bool m_bIsInit;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.Controls.Wpf.Release.SevParamsConfigControl paramsTabUserControl;

	/// <summary>
	/// 内部使用
	/// </summary>
	public IParamsConfig ParamsConfig
	{
		get
		{
			return paramsTabUserControl?.ParamsConfig;
		}
		set
		{
			if (m_bIsInit && paramsTabUserControl.ParamsConfig != value)
			{
				paramsTabUserControl.ParamsConfig = value;
			}
		}
	}

	public ISevModule ModuleSource
	{
		get
		{
			return paramsTabUserControl?.ModuleSource;
		}
		set
		{
			if (m_bIsInit && paramsTabUserControl.ModuleSource != value)
			{
				paramsTabUserControl.ModuleSource = value;
			}
		}
	}

	public SevParamsConfigControl()
	{
		InitializeComponent();
		m_bIsInit = false;
		if (!SunEyeVision.UIHelper.Extern.UIHelper.IsDesignMode() && !m_bIsInit)
		{
			LoadChildControl();
			m_bIsInit = true;
		}
	}

	public void NotifyItemValueChanged(string key)
	{
		if (m_bIsInit)
		{
			paramsTabUserControl.NotifyItemValueChanged(key);
		}
	}

	/// <summary>
	/// 更新所有项
	/// </summary>
	public void UpdateAllItem()
	{
		if (m_bIsInit)
		{
			paramsTabUserControl.UpdateAllItem();
		}
	}

	/// <summary>
	/// 更新Tab页
	/// </summary>
	/// <param name="index">页序号</param>
	public void UpdataTab(int index)
	{
		if (m_bIsInit)
		{
			paramsTabUserControl.UpdataTab(index);
		}
	}

	/// <summary>
	/// 流程、Group运行参数页中的添加、删除、编辑按钮是否可见
	/// </summary>
	/// <param name="isEditable">是否可见 true:按钮可见,false:按钮不可见</param>
	public void SetParamTabEditable(bool isEditable)
	{
		if (m_bIsInit && paramsTabUserControl != null)
		{
			paramsTabUserControl.SetParamTabEditable(isEditable);
		}
	}

	/// <summary>
	/// 获取所有Tab名称
	/// </summary>
	public List<string> GetParamTabNames()
	{
		if (m_bIsInit && paramsTabUserControl != null)
		{
			return paramsTabUserControl.GetParamTabNames();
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
		if (m_bIsInit && paramsTabUserControl != null)
		{
			paramsTabUserControl.SetParamTabVisible(tabName, isVisible);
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
		this.elementHost1.BackColor = System.Drawing.Color.White;
		this.elementHost1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.elementHost1.Location = new System.Drawing.Point(0, 0);
		this.elementHost1.Name = "elementHost1";
		this.elementHost1.Size = new System.Drawing.Size(281, 239);
		this.elementHost1.TabIndex = 0;
		this.elementHost1.Text = "elementHost1";
		this.elementHost1.Child = null;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.Controls.Add(this.elementHost1);
		base.Name = "SevParamsConfigControl";
		base.Size = new System.Drawing.Size(281, 239);
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		paramsTabUserControl = new SunEyeVision.Controls.Wpf.Release.SevParamsConfigControl();
		elementHost1.Child = paramsTabUserControl;
	}
}
