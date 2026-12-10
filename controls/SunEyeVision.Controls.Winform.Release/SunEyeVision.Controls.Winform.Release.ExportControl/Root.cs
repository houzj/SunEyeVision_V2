using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Winform.Release.ExportControl;

public class Root : Panel, IBaseControl, IRootWin
{
	/// <summary> 
	/// 必需的设计器变量。
	/// </summary>
	private IContainer components = null;

	public FitSizeInfo IsFitSize { get; set; } = new FitSizeInfo(x: true, y: true);

	private bool InitSized { get; set; } = false;

	public ControlInfo BaseInfo { get; set; }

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

	public Root()
	{
		BackColor = ColorTranslator.FromHtml("#383838");
		SizeChanged += RootPanel_SizeChanged;
	}

	private void RootPanel_SizeChanged(object sender, EventArgs e)
	{
		if (InitSized)
		{
			Root currentControl = sender as Root;
			BeginRender(currentControl);
			return;
		}
		ControlInfo baseInfo = default;
		baseInfo.Left = Left;
		baseInfo.Top = Top;
		baseInfo.Width = Width;
		baseInfo.Height = Height;
		BaseInfo = baseInfo;
		InitSized = true;
	}

	public void RefreshTarget(string moduleName = null, string controlType = null)
	{
		DoneRefreshTarget(this, moduleName);
	}

	private void DoneRefreshTarget(Control control, string moduleName = null)
	{
		control.Controls.OfType<Control>().ToList().ForEach((Control x) =>
		{
			if (x is IRootWinChild rootWinChild)
			{
				rootWinChild.RefreshTargetChild(moduleName);
			}
			else if (x.Controls.Count > 0)
			{
				DoneRefreshTarget(x, moduleName);
			}
		});
	}

	private void BeginRender(Control currentControl)
	{
		float wScale = (float)currentControl.Width / (float)BaseInfo.Width;
		float hScale = (float)currentControl.Height / (float)BaseInfo.Height;
		RenderSize(currentControl, wScale, hScale);
	}

	private void RenderSize(Control currentControl, float wScale, float hScale)
	{
		currentControl.Controls.OfType<Control>().ToList().ForEach((Control x) =>
		{
			if (x is IBaseControl baseControl)
			{
				(baseControl as Control).Left = (int)((float)baseControl.BaseInfo.Left * wScale);
				(baseControl as Control).Top = (int)((float)baseControl.BaseInfo.Top * hScale);
				(baseControl as Control).Width = (baseControl.IsFitSize.FitWidth ? ((int)((float)baseControl.BaseInfo.Width * wScale)) : baseControl.BaseInfo.Width);
				(baseControl as Control).Height = (baseControl.IsFitSize.FitHeight ? ((int)((float)baseControl.BaseInfo.Height * hScale)) : baseControl.BaseInfo.Height);
				if (x.Controls.Count > 0)
				{
					RenderSize(x, wScale, hScale);
				}
			}
		});
	}
}
