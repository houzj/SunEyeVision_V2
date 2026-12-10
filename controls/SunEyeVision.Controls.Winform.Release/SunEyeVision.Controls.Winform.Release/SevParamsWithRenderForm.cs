using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SunEyeVision.Core;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.Controls.Winform.Release;

public class SevParamsWithRenderForm : Form
{
	/// <summary>
	/// Required designer variable.
	/// </summary>
	private IContainer components = null;

	private SevParamsConfigWithRenderControl vmParamsConfigWithRenderControl;

	/// <summary>
	/// 数据源模块
	/// </summary>
	public ISevModule ModuleSource
	{
		get
		{
			return vmParamsConfigWithRenderControl?.ModuleSource;
		}
		set
		{
			vmParamsConfigWithRenderControl.ModuleSource = value;
		}
	}

	public IImageData ImageSource
	{
		get
		{
			return vmParamsConfigWithRenderControl.ImageSource;
		}
		set
		{
			vmParamsConfigWithRenderControl.ImageSource = value;
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	public IParamsConfig ParamsConfig
	{
		get
		{
			return vmParamsConfigWithRenderControl.ParamsConfig;
		}
		set
		{
			vmParamsConfigWithRenderControl.ParamsConfig = value;
		}
	}

	/// <summary>
	/// 是否显示ROI
	/// </summary>
	public bool ROIVisible
	{
		get
		{
			return vmParamsConfigWithRenderControl.ROIVisible;
		}
		set
		{
			vmParamsConfigWithRenderControl.ROIVisible = value;
		}
	}

	public SevParamsWithRenderForm()
	{
		InitializeComponent();
	}

	public void UpdateView()
	{
		vmParamsConfigWithRenderControl.UpdateView();
	}

	public void DrawShape(object shape)
	{
		vmParamsConfigWithRenderControl.DrawShape(shape);
	}

	public bool SetBackgroundImage(ISevIO io)
	{
		return vmParamsConfigWithRenderControl.SetBackgroundImage(io);
	}

	/// <summary>
	/// 流程、Group运行参数页中的添加、删除、编辑按钮是否可见
	/// </summary>
	/// <param name="isEditable">是否可见 true:按钮可见,false:按钮不可见</param>
	public void SetParamTabEditable(bool isEditable)
	{
		vmParamsConfigWithRenderControl.SetParamTabEditable(isEditable);
	}

	/// <summary>
	/// 多画面切换按钮是否可见
	/// </summary>
	/// <param name="isVisible">是否按钮显示</param>
	public void SetMultiImageButtonVisible(bool isVisible)
	{
		vmParamsConfigWithRenderControl.SetMultiImageButtonVisible(isVisible);
	}

	protected override void OnClosed(EventArgs e)
	{
		SevSolution instance = SevSolution.Instance;
		if (instance != null && ((ISevSolution)instance).IsContinuousSelfExecute)
		{
			((ISevSolution)SevSolution.Instance).IsContinuousSelfExecute = false;
		}
		ModuleSource = null;
		base.OnClosed(e);
	}

	/// <summary>
	/// Clean up any resources being used.
	/// </summary>
	/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	/// <summary>
	/// Required method for Designer support - do not modify
	/// the contents of this method with the code editor.
	/// </summary>
	private void InitializeComponent()
	{
		this.vmParamsConfigWithRenderControl = new SunEyeVision.Controls.Winform.Release.SevParamsConfigWithRenderControl();
		base.SuspendLayout();
		this.vmParamsConfigWithRenderControl.AutoSize = true;
		this.vmParamsConfigWithRenderControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.vmParamsConfigWithRenderControl.BackColor = System.Drawing.Color.WhiteSmoke;
		this.vmParamsConfigWithRenderControl.Dock = System.Windows.Forms.DockStyle.Fill;
		this.vmParamsConfigWithRenderControl.ImageSource = null;
		this.vmParamsConfigWithRenderControl.Location = new System.Drawing.Point(0, 0);
		this.vmParamsConfigWithRenderControl.ModuleSource = null;
		this.vmParamsConfigWithRenderControl.Name = "vmParamsConfigWithRenderControl";
		this.vmParamsConfigWithRenderControl.Size = new System.Drawing.Size(800, 450);
		this.vmParamsConfigWithRenderControl.TabIndex = 0;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(800, 450);
		base.Controls.Add(this.vmParamsConfigWithRenderControl);
		base.Name = "SevParamsWithRenderForm";
		this.Text = "SevParamsWithRenderForm";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
