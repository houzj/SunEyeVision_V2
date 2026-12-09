using System;
using System.Collections.Generic;
using System.Drawing;

namespace SunEyeVision.CodeBuild;

public static class FileIconService
{
	private static Dictionary<string, Bitmap> bitmapCache = new Dictionary<string, Bitmap>();

	public static Bitmap GetBitmap(string name)
	{
		Bitmap value = null;
		if (IsFileImage(name))
		{
			lock (bitmapCache)
			{
				if (bitmapCache.TryGetValue(name, out value))
				{
					return value;
				}
				value = (Bitmap)Image.FromFile(StringParser.Parse(name.Substring(5, name.Length - 5)));
				bitmapCache[name] = value;
			}
		}
		return value;
	}

	public static bool IsFileImage(string name)
	{
		return name.StartsWith("file:", StringComparison.OrdinalIgnoreCase);
	}
}
