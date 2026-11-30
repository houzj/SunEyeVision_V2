using System;

namespace VMControls.Interface;

public interface IUnRedoOperation : IDisposable
{
	bool IsPart { get; set; }

	void Undo();

	void Redo();
}
