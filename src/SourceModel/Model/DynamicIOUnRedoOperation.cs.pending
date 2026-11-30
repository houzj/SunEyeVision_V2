using System;
using System.Linq;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public class DynamicIOUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_DynamicIOData>
{
	public bool IsPart { get; set; } = true;

	public UnRedo_DynamicIOData Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<UnRedo_DynamicIOData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_DynamicIOData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_DynamicIOData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = false;

	public ExecutePriority ExecutePriority { get; set; }

	public DynamicIOUnRedoOperation(Action<UnRedo_DynamicIOData, IUnRedoParams> redoAction, Action<UnRedo_DynamicIOData, IUnRedoParams> undoAction, UnRedo_DynamicIOData data, Action<UnRedo_DynamicIOData> updateAction = null)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		Data = data;
		ExecutePriority = (Data.IsAllIO ? ExecutePriority.Heigher : ExecutePriority.Default);
		UpdateAction = updateAction;
	}

	public void Undo()
	{
		bool isReloadEnd = ParentNode.Actions.Last((IUnRedoOperation p) => p is IUnRedoDataDone<UnRedo_DynamicIOData>) == this;
		Data.IsReloadEnd = isReloadEnd;
		UndoAction(Data, Params);
	}

	public void Redo()
	{
		bool isReloadEnd = ParentNode.Actions.First((IUnRedoOperation p) => p is IUnRedoDataDone<UnRedo_DynamicIOData>) == this;
		Data.IsReloadEnd = isReloadEnd;
		RedoAction(Data, Params);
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
