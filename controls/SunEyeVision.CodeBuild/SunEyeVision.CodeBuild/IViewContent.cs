using System;
using System.IO;

namespace SunEyeVision.CodeBuild;

public interface IViewContent : IDisposable, IServiceProvider
{
	OpenedFile PrimaryFile { get; }

	bool IsDisposed { get; }

	void Save(OpenedFile file, Stream stream);
}
