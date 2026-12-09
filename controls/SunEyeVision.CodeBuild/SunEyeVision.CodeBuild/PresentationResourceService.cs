using System;
using System.Collections.Generic;
using System.Windows.Media.Imaging;

namespace SunEyeVision.CodeBuild;

public static class PresentationResourceService
{
	private static readonly Dictionary<string, BitmapSource> bitmapCache;

	private static readonly IResourceService resourceService;

	static PresentationResourceService()
	{
		bitmapCache = new Dictionary<string, BitmapSource>();
		resourceService = ServiceSingleton.GetRequiredService<IResourceService>();
		resourceService.LanguageChanged += OnLanguageChanged;
	}

	private static void OnLanguageChanged(object sender, EventArgs e)
	{
		lock (bitmapCache)
		{
			bitmapCache.Clear();
		}
	}
}
