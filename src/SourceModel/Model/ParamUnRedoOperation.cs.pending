using System;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public class ParamUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_ParamsData>
{
	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public bool IsDataComplete { get; set; } = false;

	public ExecutePriority ExecutePriority { get; set; }

	public bool IsPart { get; set; } = true;

	public UnRedo_ParamsData Data { get; set; }

	public Action<UnRedo_ParamsData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_ParamsData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_ParamsData> UpdateAction { get; set; }

	public ParamUnRedoOperation(Action<UnRedo_ParamsData, IUnRedoParams> redoAction, Action<UnRedo_ParamsData, IUnRedoParams> undoAction, Action<UnRedo_ParamsData> updateAction, UnRedo_ParamsData data, bool isLower = false)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		UpdateAction = updateAction;
		Data = data;
		ExecutePriority = (isLower ? ExecutePriority.Lower : ExecutePriority.Default);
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
