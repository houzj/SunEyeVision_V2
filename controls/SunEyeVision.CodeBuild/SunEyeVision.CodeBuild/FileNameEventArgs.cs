using System;

namespace SunEyeVision.CodeBuild;

public class FileNameEventArgs : EventArgs
{
	private FileName fileName;

	public FileNameEventArgs(FileName fileName)
	{
		this.fileName = fileName;
	}

	public FileNameEventArgs(string fileName)
	{
		this.fileName = FileName.Create(fileName);
	}
}
