using System;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public class SubscribeUnRedoAction : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_SubscribeData>
{
	public bool IsPart { get; set; } = true;

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public UnRedo_SubscribeData Data { get; set; }

	public Action<UnRedo_SubscribeData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_SubscribeData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_SubscribeData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = false;

	public ExecutePriority ExecutePriority { get; set; }

	public SubscribeUnRedoAction(Action<UnRedo_SubscribeData, IUnRedoParams> redoAction, Action<UnRedo_SubscribeData, IUnRedoParams> undoAction, Action<UnRedo_SubscribeData> updateAction, UnRedo_SubscribeData data)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		UpdateAction = updateAction;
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
		UpdateAction(Data);
	}

	public void Dispose()
	{
		RedoAction = null;
		UndoAction = null;
		UpdateAction = null;
		Data = null;
	}
}
