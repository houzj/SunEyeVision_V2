using System;
using System.Linq;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

public class UserDataUnRedoOperation : DisplayNotify, IUnRedoActionOperation, IUnRedoOperation, IDisposable, IUnRedoDataDone<UnRedo_UserData>
{
	public bool IsPart { get; set; } = true;

	public UnRedo_UserData Data { get; set; }

	public IUnRedoParams Params { get; set; }

	public IBuilder ParentNode { get; set; }

	public Action<UnRedo_UserData, IUnRedoParams> RedoAction { get; set; }

	public Action<UnRedo_UserData, IUnRedoParams> UndoAction { get; set; }

	public Action<UnRedo_UserData> UpdateAction { get; set; }

	public bool IsDataComplete { get; set; } = true;

	public ExecutePriority ExecutePriority { get; set; } = ExecutePriority.Default;

	public UserDataUnRedoOperation(Action<UnRedo_UserData, IUnRedoParams> redoAction, Action<UnRedo_UserData, IUnRedoParams> undoAction, UnRedo_UserData data, Action<UnRedo_UserData> updateAction = null)
	{
		RedoAction = redoAction;
		UndoAction = undoAction;
		Data = data;
		if (Data.PropertyKey.Contains("CheckItemParamReady"))
		{
			ExecutePriority = ExecutePriority.Heigher;
		}
		IsDataComplete = !Data.IsAllUserData;
		UpdateAction = updateAction;
	}

	public void Redo()
	{
		if (Data.PropertyKey.Contains("[ParamRoot]"))
		{
			bool isEnd = ParentNode.Actions.Last((IUnRedoOperation p) => p is IUnRedoDataDone<UnRedo_UserData> unRedoDataDone && unRedoDataDone.Data.PropertyKey.Contains("[ParamRoot]")) == this;
			Data.IsEnd = isEnd;
		}
		RedoAction(Data, Params);
	}

	public void Undo()
	{
		if (Data.PropertyKey.Contains("[ParamRoot]"))
		{
			bool isEnd = ParentNode.Actions.First((IUnRedoOperation p) => p is IUnRedoDataDone<UnRedo_UserData> unRedoDataDone && unRedoDataDone.Data.PropertyKey.Contains("[ParamRoot]")) == this;
			Data.IsEnd = isEnd;
		}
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
