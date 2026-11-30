using System;

namespace SunEyeVision.SourceModel;

public interface IUnRedoDataDone<T>
{
	T Data { get; set; }

	Action<T, IUnRedoParams> RedoAction { get; set; }

	Action<T, IUnRedoParams> UndoAction { get; set; }

	Action<T> UpdateAction { get; set; }
}
