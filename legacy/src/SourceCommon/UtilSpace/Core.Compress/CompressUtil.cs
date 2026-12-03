using System;
using System.Collections;
using System.IO;
using System.Text;
using ICSharpCode.SharpZipLib.Zip;
using ICSharpCode.SharpZipLib.Zip.Compression;

namespace SunEyeVision.SourceCommon.UtilSpace.Compress;

public class CompressUtil
{
	public static byte[] flag = new byte[14]
	{
		78, 101, 101, 100, 68, 101, 99, 111, 109, 112,
		114, 101, 115, 115
	};

	private CompressUtil()
	{
	}

	public static byte[] CompressBytes(byte[] data)
	{
		Deflater deflater = new Deflater(9);
		deflater.SetInput(data);
		deflater.Finish();
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			byte[] array = new byte[1024];
			while (!deflater.IsFinished)
			{
				int count = deflater.Deflate(array);
				memoryStream.Write(array, 0, count);
			}
		}
		finally
		{
			memoryStream.Close();
		}
		return memoryStream.ToArray();
	}

	public static byte[] CompressBytesWithFlag(byte[] data, int offset, int count)
	{
		Deflater deflater = new Deflater(1);
		deflater.SetInput(data, 0, count);
		deflater.Finish();
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.Seek(flag.Length, SeekOrigin.Begin);
		try
		{
			byte[] array = new byte[1024];
			while (!deflater.IsFinished)
			{
				int count2 = deflater.Deflate(array);
				memoryStream.Write(array, 0, count2);
			}
			memoryStream.Seek(0L, SeekOrigin.Begin);
			memoryStream.Write(flag, 0, flag.Length);
		}
		finally
		{
			memoryStream.Close();
		}
		return memoryStream.ToArray();
	}

	public static byte[] DecompressBytes(byte[] data)
	{
		Inflater inflater = new Inflater();
		inflater.SetInput(data);
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			byte[] buffer = new byte[1024];
			while (!inflater.IsFinished)
			{
				int count = inflater.Inflate(buffer);
				memoryStream.Write(buffer, 0, count);
			}
		}
		finally
		{
			memoryStream.Close();
		}
		return memoryStream.ToArray();
	}

	public static void CompressBytesToFile(string zipFile, string unzipFile, byte[] data)
	{
		FileStream fileStream = new FileStream(zipFile, FileMode.Create);
		using (ZipOutputStream zipOutputStream = new ZipOutputStream(fileStream))
		{
			ZipEntry entry = new ZipEntry(ZipEntry.CleanName(Path.GetFileName(unzipFile)));
			zipOutputStream.PutNextEntry(entry);
			zipOutputStream.Write(data, 0, data.Length);
			zipOutputStream.Finish();
			zipOutputStream.Close();
		}
		fileStream.Close();
	}

	public static void ZipFiles(FileStream[] files, string zipedFile)
	{
		using FileStream baseOutputStream = new FileStream(zipedFile, FileMode.Create);
		using ZipOutputStream zipOutputStream = new ZipOutputStream(baseOutputStream);
		foreach (FileStream fileStream in files)
		{
			ZipEntry entry = new ZipEntry(ZipEntry.CleanName(Path.GetFileName(fileStream.Name)));
			zipOutputStream.PutNextEntry(entry);
			byte[] array = new byte[fileStream.Length];
			fileStream.Read(array, 0, array.Length);
			zipOutputStream.Write(array, 0, array.Length);
			fileStream.Close();
		}
		zipOutputStream.Finish();
		zipOutputStream.Close();
	}

	public static void ZipFiles(string dir, string zipedFile, bool zipFinishRemoved, int CompressLevel = 6)
	{
		using (FileStream baseOutputStream = new FileStream(zipedFile, FileMode.Create))
		{
			using ZipOutputStream zipOutputStream = new ZipOutputStream(baseOutputStream);
			if (CompressLevel > -1 && CompressLevel < 10)
			{
				zipOutputStream.SetLevel(CompressLevel);
			}
			else
			{
				zipOutputStream.SetLevel(6);
			}
			WalkZip(dir, dir, zipOutputStream, zipedFile, zipFinishRemoved);
			zipOutputStream.Finish();
			zipOutputStream.Close();
		}
		if (zipFinishRemoved)
		{
			Directory.Delete(dir, recursive: false);
		}
	}

	private static void WalkZip(string rootDir, string dir, ZipOutputStream output, string outFile, bool zipFinishRemoved)
	{
		string[] files = Directory.GetFiles(dir);
		foreach (string text in files)
		{
			if (!(Path.GetExtension(text) == ".zip") && !(text.ToLower() == outFile.ToLower()))
			{
				ZipEntry zipEntry = new ZipEntry(ZipEntry.CleanName(GetShortFileName(rootDir, text)));
				zipEntry.IsUnicodeText = true;
				output.PutNextEntry(zipEntry);
				FileStream fileStream = File.Open(text, FileMode.Open, FileAccess.Read, FileShare.Read);
				byte[] array = new byte[fileStream.Length];
				fileStream.Read(array, 0, (int)fileStream.Length);
				output.Write(array, 0, array.Length);
				fileStream.Close();
				if (zipFinishRemoved)
				{
					File.Delete(text);
				}
			}
		}
		string[] directories = Directory.GetDirectories(dir);
		foreach (string text2 in directories)
		{
			ZipEntry zipEntry2 = new ZipEntry((ZipEntry.CleanName(GetShortFileName(rootDir, text2)) + "\\").Replace("//", "/"));
			zipEntry2.IsUnicodeText = true;
			output.PutNextEntry(zipEntry2);
			WalkZip(rootDir, text2, output, outFile, zipFinishRemoved);
			if (zipFinishRemoved)
			{
				Directory.Delete(text2, recursive: false);
			}
		}
	}

	private static string GetShortFileName(string dir, string p)
	{
		return p.Substring(dir.Length);
	}

	public static string DecompressBytes(string filePath)
	{
		byte[] array = DecompressToBytes(filePath);
		return GetString(array, 0, array.Length);
	}

	private static string GetString(byte[] value, int startIndex, int length)
	{
		for (int num = startIndex + length - 1; num >= startIndex; num--)
		{
			if (value[num] != 0)
			{
				length = num + 1 - startIndex;
				break;
			}
		}
		return Encoding.UTF8.GetString(value, startIndex, length);
	}

	public static Stream DecompressToStream(string filePath)
	{
		byte[] buffer = DecompressToBytes(filePath);
		return new MemoryStream(buffer);
	}

	public static void DecompressToFiles(string zipfile, string destDir)
	{
		if (!destDir.EndsWith("\\"))
		{
			destDir += "\\";
		}
		using ZipInputStream zipInputStream = new ZipInputStream(File.OpenRead(zipfile));
		ZipEntry nextEntry;
		while ((nextEntry = zipInputStream.GetNextEntry()) != null)
		{
			byte[] array = new byte[zipInputStream.Length];
			zipInputStream.Read(array, 0, array.Length);
			using FileStream fileStream = new FileStream(destDir + nextEntry.Name, FileMode.Create);
			fileStream.Write(array, 0, array.Length);
		}
	}

	private static byte[] DecompressToBytes(string filePath)
	{
		using ZipInputStream zipInputStream = new ZipInputStream(File.OpenRead(filePath));
		ArrayList arrayList = new ArrayList();
		int num = 0;
		ZipEntry nextEntry;
		while ((nextEntry = zipInputStream.GetNextEntry()) != null)
		{
			byte[] array = new byte[zipInputStream.Length];
			zipInputStream.Read(array, 0, array.Length);
			arrayList.Add(array);
			num += array.Length;
		}
		byte[] array2 = new byte[num];
		int num2 = 0;
		foreach (byte[] item in arrayList)
		{
			Buffer.BlockCopy(item, 0, array2, num2, item.Length);
			num2 += item.Length;
		}
		return array2;
	}
}
