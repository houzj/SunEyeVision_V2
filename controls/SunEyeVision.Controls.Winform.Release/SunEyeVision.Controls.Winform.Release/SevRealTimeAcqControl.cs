using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf.Release;

namespace SunEyeVision.Controls.Winform.Release;

public class SevRealTimeAcqControl : UserControl
{
	private bool m_bIsInit;

	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.Controls.Wpf.Release.SevRealTimeAcqControl realTimeAcqControl;

	public ISevModule ModuleSource
	{
		get
		{
			return realTimeAcqControl?.ModuleSource;
		}
		set
		{
			if (m_bIsInit && realTimeAcqControl.ModuleSource != value)
			{
				realTimeAcqControl.ModuleSource = value;
			}
		}
	}

	public bool IsShowButton
	{
		get
		{
			if (realTimeAcqControl == null)
			{
				return true;
			}
			return (realTimeAcqControl?.IsShowButton).Value;
		}
		set
		{
			if (m_bIsInit && realTimeAcqControl.IsShowButton != value)
			{
				realTimeAcqControl.IsShowButton = value;
			}
		}
	}

	public SevRealTimeAcqControl()
	{
		InitializeComponent();
		m_bIsInit = false;
		if (!SunEyeVision.UIHelper.Extern.UIHelper.IsDesignMode() && !m_bIsInit)
		{
			LoadChildControl();
			m_bIsInit = true;
		}
	}

	public void StartGrabbing()
	{
		realTimeAcqControl?.StartGrabbing();
	}

	public void StopGrabbing()
	{
		realTimeAcqControl?.StopGrabbing();
	}

	public void ShowButton(bool flag)
	{
		realTimeAcqControl?.ShowButton(flag);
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
		this.elementHost1.Location = new System.Drawing.Point(0, 0);
		this.elementHost1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.elementHost1.Name = "elementHost1";
		this.elementHost1.Size = new System.Drawing.Size(400, 300);
		this.elementHost1.TabIndex = 0;
		this.elementHost1.Text = "elementHost1";
		this.elementHost1.Child = null;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Black;
		base.Controls.Add(this.elementHost1);
		base.Name = "SevRealTimeAcqControl";
		base.Size = new System.Drawing.Size(400, 300);
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		realTimeAcqControl = new SunEyeVision.Controls.Wpf.Release.SevRealTimeAcqControl();
		elementHost1.Child = realTimeAcqControl;
	}
}
