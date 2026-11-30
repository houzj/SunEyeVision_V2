using System;
using System.IO;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public class ProcessUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_ProcessData>
{
	public bool IsPart { get; set; } = true;

	public UnRedo_ProcessData Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<UnRedo_ProcessData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_ProcessData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_ProcessData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; }

	public ProcessUnRedoOperation(Action<UnRedo_ProcessData, IUnRedoParams> redoAction, Action<UnRedo_ProcessData, IUnRedoParams> undoAction, UnRedo_ProcessData data)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		Data = data;
	}

	public ProcessUnRedoOperation(Action<UnRedo_ProcessData, IUnRedoParams> redoAction, Action<UnRedo_ProcessData, IUnRedoParams> undoAction, UnRedo_ProcessData data, Action<UnRedo_ProcessData> updateAction)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		UpdateAction = updateAction;
		IsDataComplete = false;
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
		if (Data.Path != null && Data.Path.Contains("TempFiles") && File.Exists(Data.Path))
		{
			File.Delete(Data.Path);
		}
		Data = null;
	}
}
