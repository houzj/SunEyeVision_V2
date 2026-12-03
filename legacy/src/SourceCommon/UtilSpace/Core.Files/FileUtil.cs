using System;
using System.Collections;
using System.IO;

namespace SunEyeVision.SourceCommon.UtilSpace.FileUtils;

public class FileUtil
{
	private static object lockObj = new object();

	private FileUtil()
	{
	}

	public static object AccessFile(string fileName, AccessFileHandler handler, params object[] args)
	{
		lock (lockObj)
		{
			return handler?.Invoke(fileName, args);
		}
	}

	public static bool Save(string filename, string text)
	{
		return Save(filename, text, commit: true);
	}

	public static byte[] GetBytes(string filename)
	{
		using FileStream fileStream = File.Open(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		byte[] array = new byte[fileStream.Length];
		byte[] array2 = new byte[1024];
		int num = 0;
		int num2 = 0;
		while (true)
		{
			num = fileStream.Read(array2, 0, 1024);
			if (num == 0)
			{
				break;
			}
			Buffer.BlockCopy(array2, 0, array, num2, num);
			num2 += num;
		}
		return array;
	}

	public static bool Save(string filename, string text, bool commit)
	{
		return TempSave(filename, text);
	}

	public static bool Save(string filename, byte[] data)
	{
		return Save(filename, data, commit: true);
	}

	public static bool Save(string filename, byte[] data, bool commit)
	{
		return TempSave(filename, data);
	}

	private static bool TempSave(string fileName, string text)
	{
		lock (lockObj)
		{
			TextWriter textWriter = null;
			try
			{
				if (File.Exists(fileName))
				{
					File.Delete(fileName);
				}
				textWriter = File.CreateText(fileName);
				textWriter.Write(text);
				textWriter.Flush();
			}
			finally
			{
				textWriter?.Close();
			}
			return true;
		}
	}

	public static string[] LoadFile(string fileName)
	{
		StreamReader streamReader = null;
		try
		{
			streamReader = new StreamReader(fileName);
			string text = "";
			ArrayList arrayList = new ArrayList();
			while ((text = streamReader.ReadLine()) != null)
			{
				text = text.Trim();
				if (text.Length > 0)
				{
					arrayList.Add(text);
				}
			}
			return (string[])arrayList.ToArray(typeof(string));
		}
		finally
		{
			streamReader?.Close();
		}
	}

	private static bool TempSave(string fileName, byte[] data)
	{
		lock (lockObj)
		{
			FileStream fileStream = null;
			BinaryWriter binaryWriter = null;
			try
			{
				if (File.Exists(fileName))
				{
					File.Delete(fileName);
				}
				fileStream = new FileStream(fileName, FileMode.CreateNew);
				binaryWriter = new BinaryWriter(fileStream);
				binaryWriter.Write(data);
			}
			finally
			{
				binaryWriter?.Close();
				fileStream?.Close();
			}
			return true;
		}
	}

	public static void DeepCopy(string sourceDirectory, string destinationDirectory, bool overwrite)
	{
		if (!Directory.Exists(destinationDirectory))
		{
			Directory.CreateDirectory(destinationDirectory);
		}
		string[] files = Directory.GetFiles(sourceDirectory);
		foreach (string text in files)
		{
			File.Copy(text, Path.Combine(destinationDirectory, Path.GetFileName(text)), overwrite);
		}
		string[] directories = Directory.GetDirectories(sourceDirectory);
		foreach (string text2 in directories)
		{
			DeepCopy(text2, Path.Combine(destinationDirectory, Path.GetFileName(text2)), overwrite);
		}
	}
}
