using System;
using ICSharpCode.SharpZipLib.Core;

namespace ICSharpCode.SharpZipLib.Zip;

public class FastZipEvents
{
	public ProcessDirectoryDelegate ProcessDirectory;

	public ProcessFileDelegate ProcessFile;

	public DirectoryFailureDelegate DirectoryFailure;

	public FileFailureDelegate FileFailure;

	public bool OnDirectoryFailure(string directory, Exception e)
	{
		bool result = false;
		if (DirectoryFailure != null)
		{
			ScanFailureEventArgs e2 = new ScanFailureEventArgs(directory, e);
			DirectoryFailure(this, e2);
			result = e2.ContinueRunning;
		}
		return result;
	}

	public bool OnFileFailure(string file, Exception e)
	{
		bool result = false;
		if (FileFailure != null)
		{
			ScanFailureEventArgs e2 = new ScanFailureEventArgs(file, e);
			FileFailure(this, e2);
			result = e2.ContinueRunning;
		}
		return result;
	}

	public bool OnProcessFile(string file)
	{
		bool result = true;
		if (ProcessFile != null)
		{
			ScanEventArgs e = new ScanEventArgs(file);
			ProcessFile(this, e);
			result = e.ContinueRunning;
		}
		return result;
	}

	public void OnProcessDirectory(string directory, bool hasMatchingFiles)
	{
		if (ProcessDirectory != null)
		{
			DirectoryEventArgs e = new DirectoryEventArgs(directory, hasMatchingFiles);
			ProcessDirectory(this, e);
		}
	}
}
