using System;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Wpf.DataForUI;

public class RootOperation : DisplayNotify, IUnRedoOperation, IDisposable, IRootParam
{
	public bool IsPart { get; set; } = false;

	public bool ForbidBuild { get; set; }

	public string RootOperType { get; set; }

	public void Redo()
	{
	}

	public void Undo()
	{
	}

	public void Dispose()
	{
	}
}
