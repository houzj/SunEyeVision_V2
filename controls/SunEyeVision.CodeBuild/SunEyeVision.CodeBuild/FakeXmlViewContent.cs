using System;
using System.IO;
using System.Xml.Linq;

namespace SunEyeVision.CodeBuild;

public sealed class FakeXmlViewContent : IViewContent, IDisposable, IServiceProvider
{
	private XDocument document;

	private byte[] fileData;

	public XDocument Document => document;

	public OpenedFile PrimaryFile { get; set; }

	public bool IsDisposed { get; private set; }

	public FakeXmlViewContent(string fileName)
	{
	}

	public void Dispose()
	{
		if (IsDisposed)
		{
			return;
		}
		IsDisposed = true;
		if (document != null)
		{
			PrimaryFile.MakeDirty();
			if (PrimaryFile.RegisteredViewContents.Count == 1)
			{
				PrimaryFile.SaveToDisk();
			}
		}
	}

	void IViewContent.Save(OpenedFile file, Stream stream)
	{
		if (document != null)
		{
			document.Save(stream, SaveOptions.DisableFormatting);
		}
		else if (fileData != null)
		{
			stream.Write(fileData, 0, fileData.Length);
		}
	}

	object IServiceProvider.GetService(Type serviceType)
	{
		return null;
	}
}
