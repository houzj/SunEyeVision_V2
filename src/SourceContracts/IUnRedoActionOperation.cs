using System;

namespace SunEyeVision.SourceContracts;

public interface IUnRedoActionOperation : IUnRedoOperation, IDisposable
{
	IUnRedoParams Params { get; set; }

	IBuilder ParentNode { get; set; }

	bool IsDataComplete { get; set; }

	ExecutePriority ExecutePriority { get; set; }

	void Update();
}
