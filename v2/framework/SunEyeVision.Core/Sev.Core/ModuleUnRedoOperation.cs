using System;
using System.IO;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Core;

public class ModuleUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<SevModuleDataInfo>
{
	public bool IsPart { get; set; } = true;

	public SevModuleDataInfo Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<SevModuleDataInfo, IUnRedoParams> RedoAction { get; set; }

	public Action<SevModuleDataInfo, IUnRedoParams> UndoAction { get; set; }

	public Action<SevModuleDataInfo> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; }

	public ModuleUnRedoOperation(Action<SevModuleDataInfo, IUnRedoParams> redoAction, Action<SevModuleDataInfo, IUnRedoParams> undoAction, SevModuleDataInfo data)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		Data = data;
	}

	public ModuleUnRedoOperation(Action<SevModuleDataInfo, IUnRedoParams> redoAction, Action<SevModuleDataInfo, IUnRedoParams> undoAction, SevModuleDataInfo data, Action<SevModuleDataInfo> updateAction)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		UpdateAction = updateAction;
		Data = data;
		IsDataComplete = false;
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
		if (Data.strPath != null && Data.strPath.Contains("TempFiles") && File.Exists(Data.strPath))
		{
			File.Delete(Data.strPath);
		}
		Data = null;
	}
}
