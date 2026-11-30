using System;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public class ModelUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_ModelData>
{
	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public bool IsDataComplete { get; set; } = false;

	public ExecutePriority ExecutePriority { get; set; }

	public bool IsPart { get; set; } = true;

	public UnRedo_ModelData Data { get; set; }

	public Action<UnRedo_ModelData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_ModelData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_ModelData> UpdateAction { get; set; }

	public ModelUnRedoOperation(Action<UnRedo_ModelData, IUnRedoParams> redoAction, Action<UnRedo_ModelData, IUnRedoParams> undoAction, Action<UnRedo_ModelData> updateAction, UnRedo_ModelData data)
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
