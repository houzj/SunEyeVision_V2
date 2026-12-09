using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using SunEyeVision.CodeBuild.Presentation;

namespace SunEyeVision.CodeBuild;

public abstract class OpenedFile
{
	protected IViewContent currentView;

	private bool inLoadOperation;

	private bool inSaveOperation;

	private byte[] fileData;

	private bool isDirty;

	private bool isUntitled;

	private FileName fileName;

	public bool IsDirty
	{
		get
		{
			return isDirty;
		}
		set
		{
			if (isDirty != value)
			{
				isDirty = value;
				if (IsDirtyChanged != null)
				{
					IsDirtyChanged(this, EventArgs.Empty);
				}
			}
		}
	}

	public bool IsUntitled
	{
		get
		{
			return isUntitled;
		}
		protected set
		{
			isUntitled = value;
		}
	}

	public FileName FileName
	{
		get
		{
			return fileName;
		}
		set
		{
			if (fileName != value)
			{
				ChangeFileName(value);
			}
		}
	}

	public abstract IList<IViewContent> RegisteredViewContents { get; }

	public event EventHandler IsDirtyChanged;

	public event EventHandler FileNameChanged;

	public virtual void MakeDirty()
	{
		if (!inLoadOperation)
		{
			IsDirty = true;
		}
	}

	protected virtual void ChangeFileName(FileName newValue)
	{
		fileName = newValue;
		if (FileNameChanged != null)
		{
			FileNameChanged(this, EventArgs.Empty);
		}
	}

	public virtual void SaveToDisk()
	{
		if (IsUntitled)
		{
			throw new InvalidOperationException("Cannot save an untitled file to disk!");
		}
		bool flag = SD.FileService.SaveUsingTemporaryFile && File.Exists(FileName);
		string text = (flag ? string.Concat(FileName, ".bak") : ((string)FileName));
		using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write))
		{
			if (flag)
			{
				NativeMethods.SetFileCreationTime(fileStream.SafeFileHandle, File.GetCreationTimeUtc(FileName));
			}
			if (currentView != null)
			{
				SaveCurrentViewToStream(fileStream);
			}
			else
			{
				fileStream.Write(fileData, 0, fileData.Length);
			}
		}
		if (flag)
		{
			File.Delete(FileName);
			try
			{
				File.Move(text, FileName);
			}
			catch (UnauthorizedAccessException)
			{
				Thread.Sleep(250);
				File.Move(text, FileName);
			}
		}
		IsDirty = false;
	}

	private void SaveCurrentViewToStream(Stream stream)
	{
		inSaveOperation = true;
		try
		{
			currentView.Save(this, stream);
		}
		finally
		{
			inSaveOperation = false;
		}
	}
}
