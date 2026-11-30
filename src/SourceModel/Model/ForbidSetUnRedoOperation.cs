using System;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public class ForbidSetUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_ForbidData>
{
	public bool IsPart { get; set; } = true;

	public UnRedo_ForbidData Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<UnRedo_ForbidData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_ForbidData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_ForbidData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; }

	public ForbidSetUnRedoOperation(Action<UnRedo_ForbidData, IUnRedoParams> redoAction, Action<UnRedo_ForbidData, IUnRedoParams> undoAction, UnRedo_ForbidData data)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		Data = data;
	}

	public void Redo()
	{
		RedoAction(Data, Params);
	}

	public void Undo()
	{
		UndoAction(Data, Params);
	}

	public void Update()
	{
	}

	public void Dispose()
	{
		RedoAction = null;
		UndoAction = null;
		UpdateAction = null;
		Data = null;
	}
}
