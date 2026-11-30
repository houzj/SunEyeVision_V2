using System;
using System.Linq.Expressions;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IUnRedoSchedule
{
	bool IsRunning { get; set; }

	bool CanUndo { get; }

	bool CanRedo { get; }

	bool IsOpenParam { get; set; }

	string MaskMessage { get; set; }

	bool isCopy { get; set; }

	void SetIsLaziLoading(bool isLaziLoading);

	void SetRunningStatus(bool isRunning);

	void SetLockStatus(bool isLock);

	void Register(IUnRedoOperation unRedoOperation, string displayStr, Expression<Func<IBuilder, IUnRedoOperation, bool>> CanRegister = null);

	void Undo(object dispatcher);

	void Redo(object dispatcher);

	bool IsNeedExport();

	bool ValiteType(string typeName);

	void ModifyDisplayInfo(string displayStr);

	void RemoveEmptyOperation();

	void DeleteLastOperation();

	void UpdateUnRedoStep(double size);

	void SetForbidRecord(bool isForbid);

	bool GetIsInUnRedo();

	bool IsNeedCache();
}
