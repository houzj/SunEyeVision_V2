using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows;
using SunEyeVision.BaseData;
using SunEyeVision.Log;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Localization;

public class LocalizationResourceDictionary : DynamicResourceDictionary
{
	private static object syncObj = new object();

	private static Lazy<LocalizationResourceDictionary> instance = new Lazy<LocalizationResourceDictionary>(() => new LocalizationResourceDictionary());

	private static ResourceDictionary resourceDictionary3D;

	private string _currentType = "zh-cn";

	private static int updateTime = 0;

	private static AutoResetEvent autoReset = new AutoResetEvent(initialState: false);

	/// <summary>
	/// 单例。WPF <see cref="ResourceDictionary"/> 有线程亲和性：一旦在后台线程构造，
	/// 后续 UI 线程读取会抛异常，<see cref="AppLocalizationService.GetLang"/> 的 catch
	/// 便退回键名（实测日志：<c>LocalizationResourceDictionary----构造----catch----调用线程必须是 STA</c>）。
	/// 因此：应用已建立时统一切到 Dispatcher 线程创建；应用尚未建立且当前线程不是 STA 时
	/// 返回 null，由调用方回退为键名，等 UI 线程再创建。
	/// </summary>
	public static LocalizationResourceDictionary Instance
	{
		get
		{
			lock (syncObj)
			{
				if (instance.IsValueCreated)
				{
					return instance.Value;
				}
				if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
				{
					return null;
				}
				return instance.Value;
			}
		}
	}

	public static bool SetLangResource(string langType)
	{
		if (langType == Instance._currentType)
		{
			return false;
		}
		LogHelper.Info("LocalizationResourceDictionary----SetLangResource----start");
		lock (syncObj)
		{
			try
			{
				LogHelper.Info("LocalizationResourceDictionary----SetLangResource----start--进锁");
				Instance._currentType = langType;
				Uri source = new Uri(CurrentPathHelper.Instance.GetCurrentPath() + "/Lang/" + langType + ".xaml", UriKind.RelativeOrAbsolute);
				Instance.Source = source;
				if (CheckAdditionExist.IsExistAddition)
				{
					Instance.Add3DResource(langType);
				}
				string uriString = $"Resources/{langType}.xaml";
				source = new Uri(uriString, UriKind.RelativeOrAbsolute);
				LocalLanguageResourceDictionary.Instance.Source = source;
				LogHelper.Info("LocalizationResourceDictionary----SetLangResource----end");
			}
			catch (Exception ex)
			{
				Debugger.Log(0, null, "set language is error:" + ex.ToString());
			}
			return true;
		}
	}

	public LocalizationResourceDictionary()
	{
		try
		{
			LogHelper.Info("LocalizationResourceDictionary----构造----start");
			if (CurrentPathHelper.Instance.IsSDKMode)
			{
				CultureInfo currentCulture = CultureInfo.CurrentCulture;
				if (!currentCulture.Name.StartsWith("zh"))
				{
					CultureInfo cultureInfo = (CultureInfo.DefaultThreadCurrentUICulture = (CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US")));
					Thread.CurrentThread.CurrentCulture = cultureInfo;
					Thread.CurrentThread.CurrentUICulture = cultureInfo;
				}
			}
			if (Application.Current == null)
			{
				new FrameworkElement();
			}
			LoadLangResource();
			LogHelper.Info("LocalizationResourceDictionary----构造----end");
		}
		catch (Exception ex)
		{
			LogHelper.Info($"LocalizationResourceDictionary----构造----catch---start----{ex.Message}");
			Thread thread = new Thread(() =>
			{
				try
				{
					new FrameworkElement();
				}
				catch (Exception ex2)
				{
					Debugger.Log(0, null, "new FrameworkElement is error:" + ex2.ToString());
				}
				finally
				{
					autoReset.Set();
				}
			});
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
			autoReset.WaitOne(2000);
			Debugger.Log(0, null, "GetResource is error:" + ex.ToString());
			UpdateSource();
			Debugger.Log(0, null, "set language is error:" + ex.ToString());
			LogHelper.Info($"LocalizationResourceDictionary----构造----catch---end----{ex.Message}");
		}
	}

	public void UpdateSource()
	{
		try
		{
			LogHelper.Info("LocalizationResourceDictionary----UpdateSource----start");
			if (updateTime <= 1)
			{
				Interlocked.Increment(ref updateTime);
				LoadLangResource();
				LogHelper.Info("LocalizationResourceDictionary----UpdateSource----end");
			}
		}
		catch (Exception ex)
		{
			LogHelper.Info($"LocalizationResourceDictionary----UpdateSource----catch---{ex.Message}");
			Debugger.Log(0, null, "set language is error:" + ex.ToString());
		}
	}

	private void LoadLangResource()
	{
		LogHelper.Info("LocalizationResourceDictionary----LoadLangResource----start");
		string text = "zh-cn";
		Uri uri = null;
		if (File.Exists(CurrentPathHelper.Instance.GetCurrentPath() + "LangCFG/LanguageSet.cfg"))
		{
			text = AppLocalizationService.GetLangParm();
		}
		_currentType = text;
		string path = CurrentPathHelper.Instance.GetCurrentPath() + "/Lang/";
		string fullPath = Path.GetFullPath(Path.Combine(path, text + ".xaml"));
		uri = new Uri(fullPath, UriKind.RelativeOrAbsolute);
		Source = uri;
		if (CheckAdditionExist.IsExistAddition)
		{
			Add3DResource();
		}
		LogHelper.Info("LocalizationResourceDictionary----LoadLangResource----end");
	}

	private void Add3DResource(string langType = null)
	{
		LogHelper.Info("LocalizationResourceDictionary----Add3DResource----start");
		if (resourceDictionary3D == null)
		{
			resourceDictionary3D = new ResourceDictionary();
		}
		string text = "zh-cn";
		if (!string.IsNullOrEmpty(langType))
		{
			text = langType;
		}
		else if (File.Exists(CurrentPathHelper.Instance.GetCurrentPath() + "LangCFG/LanguageSet.cfg"))
		{
			text = AppLocalizationService.GetLangParm();
		}
		string text2 = CurrentPathHelper.Instance.GetCurrentPath() + "/Lang/" + text + "3D.xaml";
		if (File.Exists(text2))
		{
			resourceDictionary3D.Source = new Uri(text2, UriKind.RelativeOrAbsolute);
			if (MergedDictionaries.Count > 0)
			{
				MergedDictionaries.Clear();
			}
			MergedDictionaries.Add(resourceDictionary3D);
		}
		LogHelper.Info("LocalizationResourceDictionary----Add3DResource----end");
	}
}
