using System;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public class ConnectionUnRedoAction : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_ConnectionData>
{
	public bool IsPart { get; set; } = true;

	public UnRedo_ConnectionData Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<UnRedo_ConnectionData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_ConnectionData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_ConnectionData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; }

	public ConnectionUnRedoAction(Action<UnRedo_ConnectionData, IUnRedoParams> redoAction, Action<UnRedo_ConnectionData, IUnRedoParams> undoAction, UnRedo_ConnectionData data)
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
