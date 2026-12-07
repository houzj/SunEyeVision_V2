using System;
using System.IO;
using System.Text;
using System.Xml;
using SunEyeVision.Log;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.WPF.Helper;

public class DocumentManager
{
	private static string DefaultDesignerPath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "myLibs\\SunEyeVision.FrontendUI.WPF\\Config\\DefaultDesign.xaml";

	private string _dmd5;

	public const string SolutionDesignerKey = "DefaultDesigner";

	private string _smd5;

	private string _tmd5;

	private static DocumentManager _instance;

	private MemoryStream _tempxml;

	private MemoryStream _solutionxml;

	private MemoryStream _designxml;

	private byte[] _defaultSubBuffer;

	private static readonly object syncObj = new object();

	private const string DESIGNERBUFFER_KEY = "DESIGNERBUFFER";

	public bool isSolutionDesignerBuffer_Loaded = false;

	public byte[] DefaultSubBuffer => _defaultSubBuffer ?? (_defaultSubBuffer = File.ReadAllBytes(AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "myLibs\\SunEyeVision.FrontendUI.WPF\\Config\\DefaultSubDesign.xaml"));

	public MemoryStream SolutionDesignerBuffer
	{
		get
		{
			if (!isSolutionDesignerBuffer_Loaded)
			{
				isSolutionDesignerBuffer_Loaded = true;
				try
				{
					byte[] array = SevSolution.Instance.UserData["DESIGNERBUFFER"];
					if (array != null)
					{
						MemoryStream input = new MemoryStream(array, 0, array.Length - 1, writable: true, publiclyVisible: true);
						XmlDocument xmlDocument = new XmlDocument();
						MemoryStream solutionxml = new MemoryStream();
						using (XmlReader reader = XmlReader.Create(input))
						{
							input = null;
							xmlDocument.Load(reader);
							string s = xmlDocument.OuterXml.ToString();
							byte[] bytes = Encoding.UTF8.GetBytes(s);
							solutionxml = new MemoryStream(bytes, 0, bytes.Length, writable: true, publiclyVisible: true);
						}
						_solutionxml = solutionxml;
						_smd5 = _solutionxml.GetMd5();
						_dmd5 = _smd5;
					}
				}
				catch (Exception ex)
				{
					LogHelper.frontedLog.Info((object)ex);
				}
			}
			if (_solutionxml != null)
			{
				_solutionxml.Seek(0L, SeekOrigin.Begin);
			}
			return _solutionxml;
		}
		set
		{
			if (_solutionxml != null)
			{
				_solutionxml.Dispose();
			}
			_solutionxml = value;
			_smd5 = value.GetMd5();
			try
			{
				SevSolution.Instance.UserData["DESIGNERBUFFER"] = StringUtil.UTF8GetBytesPadZero(value.ToArray());
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Info((object)ex);
			}
		}
	}

	public MemoryStream TempDesignerBuffer
	{
		get
		{
			if (_tempxml != null)
			{
				_tempxml.Seek(0L, SeekOrigin.Begin);
			}
			return _tempxml;
		}
		set
		{
			if (_tempxml != null)
			{
				_tempxml.Dispose();
			}
			_tempxml = value;
			_tmd5 = value.GetMd5();
		}
	}

	internal MemoryStream DesignerBuffer
	{
		get
		{
			if (_designxml != null)
			{
				_designxml.Seek(0L, SeekOrigin.Begin);
			}
			return _designxml;
		}
		set
		{
			if (_designxml != null)
			{
				_designxml.Dispose();
			}
			_designxml = value;
			_dmd5 = value.GetMd5();
		}
	}

	private DocumentManager()
	{
		LoadSolutionDesigner();
	}

	public void LoadSolutionDesigner()
	{
		string config = ConfigurationHelper.GetConfig("IsRunBackground");
		if (!string.IsNullOrWhiteSpace(config) && int.Parse(config) == 1)
		{
			if (SolutionDesignerBuffer == null)
			{
				byte[] array = File.ReadAllBytes(DefaultDesignerPath);
				MemoryStream solutionDesignerBuffer = new MemoryStream(array, 0, array.Length, writable: true, publiclyVisible: true);
				SolutionDesignerBuffer = solutionDesignerBuffer;
			}
			_dmd5 = SolutionDesignerBuffer.GetMd5();
			return;
		}
		string config2 = ConfigurationHelper.GetConfig("IsAutoLoadPath");
		if (!string.IsNullOrWhiteSpace(config2) && bool.Parse(config2))
		{
			if (SolutionDesignerBuffer == null)
			{
				byte[] array2 = File.ReadAllBytes(DefaultDesignerPath);
				MemoryStream solutionDesignerBuffer2 = new MemoryStream(array2, 0, array2.Length, writable: true, publiclyVisible: true);
				SolutionDesignerBuffer = solutionDesignerBuffer2;
			}
			_dmd5 = SolutionDesignerBuffer.GetMd5();
		}
		else
		{
			try
			{
				Init();
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Info((object)ex);
			}
			LogHelper.frontedLog.Info((object)"LoadSolutionDesigner运行界面加载设计器方案完成");
		}
	}

	public void Init()
	{
		LogHelper.frontedLog.Info((object)"从配置的设计器默认文件里读取buffer开始");
		byte[] array = File.ReadAllBytes(DefaultDesignerPath);
		MemoryStream input = new MemoryStream(array, 0, array.Length, writable: true, publiclyVisible: true);
		XmlDocument xmlDocument = new XmlDocument();
		MemoryStream ms = new MemoryStream();
		using (XmlReader reader = XmlReader.Create(input))
		{
			input = null;
			xmlDocument.Load(reader);
			string s = xmlDocument.OuterXml.ToString();
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			ms = new MemoryStream(bytes, 0, bytes.Length, writable: true, publiclyVisible: true);
		}
		InitXMLAndMd5(ms);
		LogHelper.frontedLog.Info((object)"初始化SolutionDesignerBuffer、解决方案md5(_smd5)、设计器保存文件md5值(_dmd5)");
	}

	public static DocumentManager Creat()
	{
		return new DocumentManager();
	}

	public static DocumentManager Instance()
	{
		if (_instance == null)
		{
			lock (syncObj)
			{
				if (_instance == null)
				{
					_instance = new DocumentManager();
				}
			}
		}
		return _instance;
	}

	public bool NeedSave()
	{
		if (string.IsNullOrEmpty(_tmd5))
		{
			return false;
		}
		return _tmd5 != _smd5;
	}

	public bool NeedSaveForDesigner()
	{
		if (string.IsNullOrEmpty(_tmd5))
		{
			return false;
		}
		return _tmd5 != _dmd5;
	}

	private void InitXMLAndMd5(MemoryStream ms)
	{
		TempDesignerBuffer = null;
		if (_solutionxml != null)
		{
			_solutionxml.Dispose();
		}
		_solutionxml = ms;
		_smd5 = ms.GetMd5();
		_dmd5 = _smd5;
	}
}
