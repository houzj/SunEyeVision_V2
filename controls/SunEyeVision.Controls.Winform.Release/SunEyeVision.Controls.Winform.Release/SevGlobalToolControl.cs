using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Controls.Wpf.Release;

namespace SunEyeVision.Controls.Winform.Release;

public class SevGlobalToolControl : UserControl
{
	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.Controls.Wpf.Release.SevGlobalToolControl globalToolControl;

	public SevGlobalToolControl()
	{
		InitializeComponent();
		if (!SunEyeVision.UIHelper.Extern.UIHelper.IsDesignMode())
		{
			LoadChildControl();
		}
	}

	/// <summary>
	/// 打开全局变量
	/// </summary>
	public void OpenGlobalVariable()
	{
		globalToolControl.OpenGlobalVariable();
	}

	/// <summary>
	/// 打开全局脚本
	/// </summary>
	public void OpenGlobalScript()
	{
		globalToolControl.OpenGlobalScript();
	}

	/// <summary>
	/// 打开相机管理
	/// </summary>
	public void OpenGlobalCamera()
	{
		globalToolControl.OpenGlobalCamera();
	}

	/// <summary>
	/// 打开通信管理
	/// </summary>
	public void OpenCommunicationManager()
	{
		globalToolControl.OpenCommunicationManager();
	}

	/// <summary>
	/// 打开全局触发
	/// </summary>
	public void OpenGlobalTrigger()
	{
		globalToolControl.OpenGlobalTrigger();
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
		this.elementHost1.BackColor = System.Drawing.Color.Black;
		this.elementHost1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.elementHost1.Location = new System.Drawing.Point(0, 0);
		this.elementHost1.Name = "elementHost1";
		this.elementHost1.Size = new System.Drawing.Size(574, 186);
		this.elementHost1.TabIndex = 0;
		this.elementHost1.Text = "elementHost1";
		this.elementHost1.Child = null;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this.elementHost1);
		base.Name = "SevGlobalToolControl";
		base.Size = new System.Drawing.Size(574, 186);
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		globalToolControl = new SunEyeVision.Controls.Wpf.Release.SevGlobalToolControl();
		elementHost1.Child = globalToolControl;
	}
}
