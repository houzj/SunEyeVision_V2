using System;
using System.Linq.Expressions;
using System.Windows.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IUnRedoService
{
	void SetOpenParamValue(bool isOpen);

	void SetIsLaziLoading(bool isLaziLoading);

	void SetRunningStatus(bool isRunning);

	void SetLockStatus(bool isLock);

	void Register(IUnRedoOperation unRedoOperation, string displayName, Expression<Func<IBuilder, IUnRedoOperation, bool>> CanRegister = null);

	void Undo(object dispatcher);

	void Redo(object dispatcher);

	bool IsNeedExport();

	bool ValiteType(string typeName);

	void ModifyDisplayInfo(string displayStr);

	void RemoveEmptyOperation();

	IUnRedoSchedule GetScheduleInstance();

	UserControl GetUnRedoView();

	void DeleteLastOperation();

	void UpdateUnRedoStep(double size);

	string GetExportMessage(string message = null);

	bool SetCopyStatus(string isCopy = null);

	void SetForbidRecord(bool isForbid);

	bool IsInUnRedo();

	bool IsNeedCache();
}
