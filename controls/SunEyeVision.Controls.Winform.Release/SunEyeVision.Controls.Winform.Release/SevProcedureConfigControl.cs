using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf.Release;

namespace SunEyeVision.Controls.Winform.Release;

public class SevProcedureConfigControl : UserControl, IBindSomeProcedures
{
	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	private ElementHost elementHost1;

	private SunEyeVision.Controls.Wpf.Release.SevProcedureConfigControl procedureConfigControl;

	/// <summary>
	/// Winform窗口句柄
	/// </summary>
	public IntPtr WinformHandle
	{
		get
		{
			return procedureConfigControl?.WinformHandle ?? IntPtr.Zero;
		}
		set
		{
			if (procedureConfigControl != null)
			{
				procedureConfigControl.WinformHandle = value;
			}
		}
	}

	public SevProcedureConfigControl()
	{
		InitializeComponent();
		if (!SunEyeVision.UIHelper.Extern.UIHelper.IsDesignMode())
		{
			LoadChildControl();
		}
	}

	/// <summary>
	/// 根据流程名称绑定单流程
	/// </summary>
	public void BindSingleProcedure(string name)
	{
		if (procedureConfigControl != null)
		{
			procedureConfigControl.BindSingleProcedure(name);
		}
	}

	/// <summary>
	/// 绑定多流程
	/// </summary>
	public void BindMultiProcedure()
	{
		if (procedureConfigControl != null)
		{
			procedureConfigControl.BindMultiProcedure();
		}
	}

	/// <summary>
	/// 绑定部分流程
	/// </summary>
	/// <param name="nameList"></param>
	void IBindSomeProcedures.BindSomeProcedures(List<string> nameList)
	{
		if (procedureConfigControl != null)
		{
			((IBindSomeProcedures)procedureConfigControl).BindSomeProcedures(nameList);
		}
	}

	/// <summary>
	/// 锁定工作区
	/// </summary>
	public void LockWorkArea()
	{
		if (procedureConfigControl != null)
		{
			procedureConfigControl.LockWorkArea();
		}
	}

	/// <summary>
	/// 解除锁定工作区
	/// </summary>
	public void UnlockWorkArea()
	{
		if (procedureConfigControl != null)
		{
			procedureConfigControl.UnlockWorkArea();
		}
	}

	/// <summary>
	/// 流程、Group运行参数页中的添加、删除、编辑按钮是否可见
	/// </summary>
	/// <param name="isEditable">是否可见 true:按钮可见,false:按钮不可见</param>
	public void SetParamTabEditable(bool isEditable)
	{
		if (procedureConfigControl != null)
		{
			procedureConfigControl.SetParamTabEditable(isEditable);
		}
	}

	/// <summary> 
	/// 清理所有正在使用的资源。
	/// </summary>
	/// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}
		catch (Exception)
		{
		}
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
		this.elementHost1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
		this.elementHost1.Name = "elementHost1";
		this.elementHost1.Size = new System.Drawing.Size(211, 191);
		this.elementHost1.TabIndex = 0;
		this.elementHost1.Text = "elementHost1";
		this.elementHost1.Child = null;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this.elementHost1);
		base.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
		base.Name = "SevProcedureConfigControl";
		base.Size = new System.Drawing.Size(211, 191);
		base.ResumeLayout(false);
	}

	private void LoadChildControl()
	{
		procedureConfigControl = new SunEyeVision.Controls.Wpf.Release.SevProcedureConfigControl();
		elementHost1.Child = procedureConfigControl;
		Load += SevProcedureConfigControl_Load;
	}

	private void SevProcedureConfigControl_Load(object sender, EventArgs e)
	{
		procedureConfigControl.WinformHandle = FindForm()?.Handle ?? IntPtr.Zero;
	}
}
