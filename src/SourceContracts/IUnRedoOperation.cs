using System;

namespace SunEyeVision.SourceContracts;

public interface IUnRedoOperation : IDisposable
{
	bool IsPart { get; set; }

	void Undo();

	void Redo();
}
