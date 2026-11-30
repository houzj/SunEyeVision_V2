using System;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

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
