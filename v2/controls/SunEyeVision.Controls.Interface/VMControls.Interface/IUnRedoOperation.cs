using System;

namespace SunEyeVision.Controls.Interface;

public interface IUnRedoOperation : IDisposable
{
	bool IsPart { get; set; }

	void Undo();

	void Redo();
}
