using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;
using System.Xml.Linq;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.WPF.Controls;
using SunEyeVision.FrontendUI.WPF.Utility;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.WPF.Helper;

public class SolutionFileHelper
{
	public readonly object _Lock = new object();

	private const string _DESIGNERBUFFER_KEY = "DESIGNERBUFFER";

	private const string _Const_MultiImageData = "MultiImageData";

	private const string _Const_ColumnsData = "ColumnsData";

	private const string _Const_Document = "Document";

	private bool _isLoad = false;

	private string _tempStrDesingerBuffer;

	public bool IsModifyFromSev = false;

	public bool IsConvertFromVMDoing = false;

	public bool IsSolutionDesignerModified = false;

	private static object syncObj = new object();

	public static SolutionFileHelper instance = null;

	public MemoryStream SolutionDesignerBufferFromVM
	{
		get
		{
			if (string.IsNullOrWhiteSpace(_tempStrDesingerBuffer))
			{
				return null;
			}
			MemoryStream memoryStream = new MemoryStream();
			byte[] bytes = Encoding.UTF8.GetBytes(_tempStrDesingerBuffer);
			return new MemoryStream(bytes, 0, bytes.Length, writable: true, publiclyVisible: true);
		}
		set
		{
			if (value == null)
			{
				_tempStrDesingerBuffer = string.Empty;
			}
		}
	}

	public static SolutionFileHelper Instance => GetInstance();

	private SolutionFileHelper()
	{
		((ISevSolution)SevSolution.Instance).ModuleActionEvnetChangedCallBack += SolutionFileHelper_ModuleActionEvnetChanged;
		SevSolution.OnSolutionLoadBeginCallBack += SevSolution_OnSolutionLoadBeginCallBack;
		SevSolution.OnSolutionLoadEndCallBack += SevSolution_OnSolutionLoadEndCallBack;
		SevSolution.OnSolutionSaveBeginCallBack += SevSolution_OnSolutionSaveBeginCallBack;
		SevSolution.OnSolutionSaveEndCallBack += SevSolution_OnSolutionSaveEndCallBack;
		SevSolution.InstanceChanged += SevSolution_InstanceChanged;
	}

	private void SevSolution_InstanceChanged(object sender, EventArgs e)
	{
		GetInstance().ReSet();
	}

	private void SevSolution_OnSolutionSaveEndCallBack(object sender, EndEventArgs args)
	{
	}

	private void SevSolution_OnSolutionSaveBeginCallBack(object sender, ObjectEventArgs args)
	{
		GetInstance().SaveDesingerBuffer();
	}

	private void SevSolution_OnSolutionLoadEndCallBack(object sender, EndEventArgs args)
	{
		GetInstance().ReSet();
	}

	private void SevSolution_OnSolutionLoadBeginCallBack(object sender, ObjectEventArgs args)
	{
	}

	~SolutionFileHelper()
	{
		SevSolution.OnSolutionLoadBeginCallBack -= SevSolution_OnSolutionLoadBeginCallBack;
		SevSolution.OnSolutionLoadEndCallBack -= SevSolution_OnSolutionLoadEndCallBack;
		SevSolution.OnSolutionSaveBeginCallBack -= SevSolution_OnSolutionSaveBeginCallBack;
		SevSolution.OnSolutionSaveEndCallBack -= SevSolution_OnSolutionSaveEndCallBack;
		SevSolution.InstanceChanged -= SevSolution_InstanceChanged;
	}

	public static SolutionFileHelper GetInstance()
	{
		lock (syncObj)
		{
			if (instance == null)
			{
				instance = new SolutionFileHelper();
			}
			return instance;
		}
	}

	private void SolutionFileHelper_ModuleActionEvnetChanged(object sender, EventArgs e)
	{
		if (e is ModuleActionEventArgs e2)
		{
			ModuleNameValueChanged(e2.ActionName, e2.ModuleName, e2.NewModuleName);
		}
	}

	private void ModuleNameValueChanged(string actionName, string inModuleName, string inNewModuleName)
	{
		if (string.IsNullOrWhiteSpace(actionName) || string.IsNullOrWhiteSpace(inModuleName))
		{
			return;
		}
		FrontendWindow frontendWindow = FrontendWindowInstanceHelper.GetFrontendWindow();
		if (frontendWindow != null && frontendWindow.Visibility == Visibility.Visible)
		{
			return;
		}
		Task.Run(() =>
		{
			try
			{
				lock (_Lock)
				{
					IsConvertFromVMDoing = true;
					LoadDesingerBuffer();
					if (!string.IsNullOrWhiteSpace(_tempStrDesingerBuffer))
					{
						if (actionName == "ReName")
						{
							string text = inModuleName;
							string text2 = inNewModuleName;
							if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
							{
								ConvertReName(text, text2, ref _tempStrDesingerBuffer);
							}
						}
						else if (actionName == "DeleteModule" || actionName == "DeleteProcedure")
						{
							string text3 = inModuleName;
							if (!string.IsNullOrWhiteSpace(text3))
							{
								ConvertDeleteModule(text3, ref _tempStrDesingerBuffer);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Info((object)ex);
			}
			finally
			{
				IsConvertFromVMDoing = false;
			}
		});
	}

	private void ConvertReName(string oldName, string newName, ref string orgTempStrDesingerBuffer)
	{
		SpecialKeyConvert_ReName(oldName, newName, "MultiImageData", ref orgTempStrDesingerBuffer);
		SpecialKeyConvert_ReName(oldName, newName, "ColumnsData", ref orgTempStrDesingerBuffer);
		SpecialKeyConvert_ReName(oldName, newName, "Document", ref orgTempStrDesingerBuffer);
		if (orgTempStrDesingerBuffer.Contains(oldName))
		{
			orgTempStrDesingerBuffer = orgTempStrDesingerBuffer.Replace(oldName, newName);
			if (!IsModifyFromSev)
			{
				IsModifyFromSev = true;
			}
		}
	}

	private void ConvertDeleteModule(string moduleName, ref string orgTempStrDesingerBuffer)
	{
		SpecialKeyConvert_DeleteModule(moduleName, "MultiImageData", ref orgTempStrDesingerBuffer);
		SpecialKeyConvert_DeleteModule(moduleName, "ColumnsData", ref orgTempStrDesingerBuffer);
		SpecialKeyConvert_DeleteModule(moduleName, "Document", ref orgTempStrDesingerBuffer);
		while (orgTempStrDesingerBuffer.Contains(moduleName))
		{
			string pattern = "(\\b\\w+=\"[^;\"]*" + moduleName + "[^;\"]*\"(\\s+\\w+=\"[^\"]*\"){0,})|(\\b\\w+=\"[^;\"]*" + moduleName + "[^;\"]*\")|([^;\"]*" + moduleName + "[^;\"]*;?)";
			orgTempStrDesingerBuffer = Regex.Replace(orgTempStrDesingerBuffer, pattern, "");
			if (!IsModifyFromSev)
			{
				IsModifyFromSev = true;
			}
		}
	}

	private void SpecialKeyConvert_DeleteModuleForImageControl(string keyName, int idxStart0)
	{
		if (string.IsNullOrWhiteSpace(keyName) || idxStart0 < 0 || string.IsNullOrWhiteSpace(_tempStrDesingerBuffer) || !keyName.StartsWith("ImageSourceInfo="))
		{
			return;
		}
		int num = _tempStrDesingerBuffer.LastIndexOf("<", idxStart0);
		int num2 = _tempStrDesingerBuffer.IndexOf("/>", num);
		string text = _tempStrDesingerBuffer.Substring(num, num2 - num + 2);
		string text2 = text;
		if (!string.IsNullOrWhiteSpace(text) && text.StartsWith("<controls:ImageControl"))
		{
			text2 = text2.Replace(keyName, "");
			string findKey = "ShapeObjectPath=";
			string valueStringFromKey = GetValueStringFromKey(text2, findKey);
			if (!string.IsNullOrWhiteSpace(valueStringFromKey))
			{
				text2 = text2.Replace(valueStringFromKey, "");
			}
			string findKey2 = "LayerOverlayInfo1=";
			string valueStringFromKey2 = GetValueStringFromKey(text2, findKey2);
			if (!string.IsNullOrWhiteSpace(valueStringFromKey2))
			{
				text2 = text2.Replace(valueStringFromKey2, "");
			}
			string findKey3 = "LayerOverlayInfo2=";
			string valueStringFromKey3 = GetValueStringFromKey(text2, findKey3);
			if (!string.IsNullOrWhiteSpace(valueStringFromKey3))
			{
				text2 = text2.Replace(valueStringFromKey3, "");
			}
			string findKey4 = "LayerOverlayInfo3=";
			string valueStringFromKey4 = GetValueStringFromKey(text2, findKey4);
			if (!string.IsNullOrWhiteSpace(valueStringFromKey4))
			{
				text2 = text2.Replace(valueStringFromKey4, "");
			}
		}
		_tempStrDesingerBuffer = _tempStrDesingerBuffer.Replace(text, text2);
	}

	private static string GetValueStringFromKey(string sourceStr, string findKey)
	{
		string result = string.Empty;
		int length = findKey.Length;
		int num = sourceStr.IndexOf(findKey);
		if (num > -1)
		{
			int num2 = sourceStr.IndexOf("\"", num + length + 1);
			result = sourceStr.Substring(num, num2 - num + 1);
		}
		return result;
	}

	private void SpecialKeyConvert_DeleteModule(string moduleName, string constKey, ref string orgTempStrDesingerBuffer)
	{
		string text = string.Copy(orgTempStrDesingerBuffer);
		while (text.Contains(constKey))
		{
			string empty = string.Empty;
			int num = text.IndexOf(constKey);
			int num2 = text.IndexOf("\"", num + constKey.Length + 2);
			empty = text.Substring(num + constKey.Length + 2, num2 - (num + constKey.Length + 2));
			text = text.Replace(constKey + "=\"" + empty + "\"", "");
			string newValue = string.Empty;
			switch (constKey)
			{
			case "MultiImageData":
			{
				ExpandableCollection<DataMultiImageItem> expandableCollection2 = XElement.Parse(empty.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<DataMultiImageItem>>();
				if (expandableCollection2 == null)
				{
					break;
				}
				foreach (DataMultiImageItem item in expandableCollection2)
				{
					if (!string.IsNullOrWhiteSpace(item.ImageSourceInfo) && item.ImageSourceInfo.Contains(moduleName))
					{
						item.ImageSourceInfo = null;
						item.LayerOverlayInfo1 = null;
						item.LayerOverlayInfo2 = null;
						item.LayerOverlayInfo3 = null;
						item.ShapeObjectPath = null;
					}
					if (!string.IsNullOrWhiteSpace(item.LayerOverlayInfo1) && item.LayerOverlayInfo1.Contains(moduleName))
					{
						item.LayerOverlayInfo1 = null;
					}
					if (!string.IsNullOrWhiteSpace(item.LayerOverlayInfo2) && item.LayerOverlayInfo2.Contains(moduleName))
					{
						item.LayerOverlayInfo2 = null;
					}
					if (!string.IsNullOrWhiteSpace(item.LayerOverlayInfo3) && item.LayerOverlayInfo3.Contains(moduleName))
					{
						item.LayerOverlayInfo3 = null;
					}
					string shapeObjectPath = item.ShapeObjectPath;
					if (string.IsNullOrWhiteSpace(shapeObjectPath) || !shapeObjectPath.Contains(moduleName))
					{
						continue;
					}
					string[] array = shapeObjectPath?.Split(';');
					if (array == null)
					{
						continue;
					}
					int num3 = array.Count();
					if (num3 <= 0)
					{
						continue;
					}
					string text2 = string.Empty;
					for (int i = 0; i < num3; i++)
					{
						string text3 = array[i];
						if (!string.IsNullOrWhiteSpace(text3))
						{
							if (text3.Contains(moduleName))
							{
								array[i] = string.Empty;
							}
							else
							{
								text2 = text2 + text3 + ";";
							}
						}
					}
					if (!string.IsNullOrWhiteSpace(text2))
					{
						text2 = text2.Trim(';');
					}
					item.ShapeObjectPath = text2;
				}
				newValue = expandableCollection2.ToXml(omitXmlDeclaration: true).String2Base64();
				expandableCollection2 = null;
				break;
			}
			case "ColumnsData":
			{
				ExpandableCollection<DataColumnItem> expandableCollection = XElement.Parse(empty.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<DataColumnItem>>();
				if (expandableCollection == null)
				{
					break;
				}
				foreach (DataColumnItem item2 in expandableCollection)
				{
					if (!string.IsNullOrWhiteSpace(item2.BindingPath) && item2.BindingPath.Contains(moduleName))
					{
						item2.BindingPath = null;
					}
				}
				newValue = expandableCollection.ToXml(omitXmlDeclaration: true).String2Base64();
				expandableCollection = null;
				break;
			}
			case "Document":
				try
				{
					string orgTempStrDesingerBuffer2 = empty.Base64StringToString();
					ConvertDeleteModule(moduleName, ref orgTempStrDesingerBuffer2);
					newValue = orgTempStrDesingerBuffer2.String2Base64();
				}
				catch (Exception ex)
				{
					LogHelper.frontedLog.Info((object)ex);
				}
				break;
			}
			orgTempStrDesingerBuffer = orgTempStrDesingerBuffer.Replace(empty, newValue);
			if (!IsModifyFromSev)
			{
				IsModifyFromSev = true;
			}
		}
		text = null;
	}

	private void SpecialKeyConvert_ReName(string oldName, string newName, string constKey, ref string orgTempStrDesingerBuffer)
	{
		string text = string.Copy(orgTempStrDesingerBuffer);
		while (text.Contains(constKey))
		{
			string empty = string.Empty;
			int num = text.IndexOf(constKey);
			int num2 = text.IndexOf("\"", num + constKey.Length + 2);
			empty = text.Substring(num + constKey.Length + 2, num2 - (num + constKey.Length + 2));
			string orgTempStrDesingerBuffer2 = empty.Base64StringToString();
			text = text.Replace(constKey + "=\"" + empty + "\"", "");
			if (constKey == "Document")
			{
				ConvertReName(oldName, newName, ref orgTempStrDesingerBuffer2);
			}
			else
			{
				orgTempStrDesingerBuffer2 = orgTempStrDesingerBuffer2.Replace(oldName, newName);
			}
			string newValue = orgTempStrDesingerBuffer2.String2Base64();
			orgTempStrDesingerBuffer = orgTempStrDesingerBuffer.Replace(empty, newValue);
			if (!IsModifyFromSev)
			{
				IsModifyFromSev = true;
			}
		}
		text = null;
	}

	private void LoadDesingerBuffer()
	{
		if (_isLoad && !IsSolutionDesignerModified)
		{
			return;
		}
		MemoryStream memoryStream = null;
		byte[] array = SevSolution.Instance.UserData["DESIGNERBUFFER"];
		if (array != null)
		{
			memoryStream = new MemoryStream(array, 0, array.Length - 1, writable: true, publiclyVisible: true);
		}
		if (memoryStream != null)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader reader = XmlReader.Create(memoryStream))
			{
				memoryStream = null;
				xmlDocument.Load(reader);
				_tempStrDesingerBuffer = xmlDocument.OuterXml.ToString();
			}
			_isLoad = true;
			IsSolutionDesignerModified = false;
		}
	}

	public void SaveDesingerBuffer()
	{
		try
		{
			if (IsModifyFromSev && !string.IsNullOrWhiteSpace(_tempStrDesingerBuffer))
			{
				MemoryStream memoryStream = new MemoryStream();
				byte[] bytes = Encoding.UTF8.GetBytes(_tempStrDesingerBuffer);
				memoryStream = new MemoryStream(bytes, 0, bytes.Length, writable: true, publiclyVisible: true);
				SevSolution.Instance.UserData["DESIGNERBUFFER"] = StringUtil.UTF8GetBytesPadZero(memoryStream.ToArray());
				ReSet();
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Info((object)ex);
		}
	}

	private void ReSet()
	{
		_isLoad = false;
		IsModifyFromSev = false;
		_tempStrDesingerBuffer = string.Empty;
		IsSolutionDesignerModified = false;
	}
}
