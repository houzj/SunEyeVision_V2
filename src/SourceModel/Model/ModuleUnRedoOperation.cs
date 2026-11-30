using System;
using System.IO;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public class ModuleUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<VmModuleDataInfo>
{
	public bool IsPart { get; set; } = true;

	public VmModuleDataInfo Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<VmModuleDataInfo, IUnRedoParams> RedoAction { get; set; }

	public Action<VmModuleDataInfo, IUnRedoParams> UndoAction { get; set; }

	public Action<VmModuleDataInfo> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; }

	public ModuleUnRedoOperation(Action<VmModuleDataInfo, IUnRedoParams> redoAction, Action<VmModuleDataInfo, IUnRedoParams> undoAction, VmModuleDataInfo data)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		Data = data;
	}

	public ModuleUnRedoOperation(Action<VmModuleDataInfo, IUnRedoParams> redoAction, Action<VmModuleDataInfo, IUnRedoParams> undoAction, VmModuleDataInfo data, Action<VmModuleDataInfo> updateAction)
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
