using System;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IUnRedoDataDone<T>
{
	T Data { get; set; }

	Action<T, IUnRedoParams> RedoAction { get; set; }

	Action<T, IUnRedoParams> UndoAction { get; set; }

	Action<T> UpdateAction { get; set; }
}
