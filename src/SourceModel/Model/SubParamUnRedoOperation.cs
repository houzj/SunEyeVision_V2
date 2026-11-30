using System;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public class SubParamUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<SubscribeParamData>
{
	public bool IsPart { get; set; } = true;

	public SubscribeParamData Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<SubscribeParamData, IUnRedoParams> RedoAction { get; set; }

	public Action<SubscribeParamData, IUnRedoParams> UndoAction { get; set; }

	public Action<SubscribeParamData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; }

	public SubParamUnRedoOperation(Action<SubscribeParamData, IUnRedoParams> redoAction, Action<SubscribeParamData, IUnRedoParams> undoAction, SubscribeParamData data)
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
