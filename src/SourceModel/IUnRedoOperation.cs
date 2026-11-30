using System;

namespace SunEyeVision.SourceModel;

public interface IUnRedoOperation : IDisposable
{
	bool IsPart { get; set; }

	void Undo();

	void Redo();
}
