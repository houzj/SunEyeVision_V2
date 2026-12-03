using System;
using System.IO;
using ICSharpCode.SharpZipLib.Checksums;
using ICSharpCode.SharpZipLib.Zip.Compression;
using ICSharpCode.SharpZipLib.Zip.Compression.Streams;

namespace ICSharpCode.SharpZipLib.GZip;

public class GZipOutputStream : DeflaterOutputStream
{
	protected Crc32 crc = new Crc32();

	private bool headerWritten_;

	public GZipOutputStream(Stream baseOutputStream)
		: this(baseOutputStream, 4096)
	{
	}

	public GZipOutputStream(Stream baseOutputStream, int size)
		: base(baseOutputStream, new Deflater(-1, noZlibHeaderOrFooter: true), size)
	{
	}

	public void SetLevel(int level)
	{
		if (level < 1)
		{
			throw new ArgumentOutOfRangeException("level");
		}
		def.SetLevel(level);
	}

	public int GetLevel()
	{
		return def.GetLevel();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		if (!headerWritten_)
		{
			WriteHeader();
		}
		crc.Update(buffer, offset, count);
		base.Write(buffer, offset, count);
	}

	public override void Close()
	{
		Finish();
		if (IsStreamOwner)
		{
			baseOutputStream.Close();
		}
	}

	public override void Finish()
	{
		if (!headerWritten_)
		{
			WriteHeader();
		}
		base.Finish();
		int totalIn = def.TotalIn;
		int num = (int)(crc.Value & 0xFFFFFFFFu);
		byte[] array = new byte[8]
		{
			(byte)num,
			(byte)(num >> 8),
			(byte)(num >> 16),
			(byte)(num >> 24),
			(byte)totalIn,
			(byte)(totalIn >> 8),
			(byte)(totalIn >> 16),
			(byte)(totalIn >> 24)
		};
		baseOutputStream.Write(array, 0, array.Length);
	}

	private void WriteHeader()
	{
		if (!headerWritten_)
		{
			headerWritten_ = true;
			int num = (int)((DateTime.Now.Ticks - new DateTime(1970, 1, 1).Ticks) / 10000000);
			byte[] array = new byte[10]
			{
				31,
				139,
				8,
				0,
				(byte)num,
				(byte)(num >> 8),
				(byte)(num >> 16),
				(byte)(num >> 24),
				0,
				255
			};
			baseOutputStream.Write(array, 0, array.Length);
		}
	}
}
