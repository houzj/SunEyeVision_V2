using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Controls.Wpf.Release;

namespace SunEyeVision.Controls.Winform.Release;

public class SevFrontendControl : UserControl
{
	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.Controls.Wpf.Release.SevFrontendControl frontendRootControl;

	public SevFrontendControl()
	{
		InitializeComponent();
		if (!SunEyeVision.UIHelper.Extern.UIHelper.IsDesignMode())
		{
			LoadChildControl();
		}
	}

	/// <summary>
	/// 加载运行界面
	/// </summary>
	public void LoadFrontendSource()
	{
		frontendRootControl?.LoadFrontendSource();
	}

	/// <summary>
	/// 主动自适应大小
	/// </summary>
	public void AutoChangeSize()
	{
		frontendRootControl?.AutoChangeSize();
	}

	/// <summary>
	/// 流程、Group运行参数页中的添加、删除、编辑按钮是否可见
	/// </summary>
	/// <param name="isEditable">是否可见 true:按钮可见,false:按钮不可见</param>
	public void SetParamTabEditable(bool isEditable)
	{
		if (frontendRootControl != null)
		{
			frontendRootControl.SetParamTabEditable(isEditable);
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
		this.elementHost1.BackColor = System.Drawing.Color.Black;
		this.elementHost1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.elementHost1.Location = new System.Drawing.Point(0, 0);
		this.elementHost1.Name = "elementHost1";
		this.elementHost1.Size = new System.Drawing.Size(281, 239);
		this.elementHost1.TabIndex = 0;
		this.elementHost1.Text = "elementHost1";
		this.elementHost1.Child = null;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this.elementHost1);
		base.Name = "SevFrontendControl";
		base.Size = new System.Drawing.Size(281, 239);
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		frontendRootControl = new SunEyeVision.Controls.Wpf.Release.SevFrontendControl();
		elementHost1.Child = frontendRootControl;
	}
}
