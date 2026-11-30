using System;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public class CopyModuleParamOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<AllModuleParamData>
{
	public bool IsPart { get; set; } = true;

	public AllModuleParamData Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<AllModuleParamData, IUnRedoParams> RedoAction { get; set; }

	public Action<AllModuleParamData, IUnRedoParams> UndoAction { get; set; }

	public Action<AllModuleParamData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; }

	public CopyModuleParamOperation(Action<AllModuleParamData, IUnRedoParams> redoAction, Action<AllModuleParamData, IUnRedoParams> undoAction, AllModuleParamData data)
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
