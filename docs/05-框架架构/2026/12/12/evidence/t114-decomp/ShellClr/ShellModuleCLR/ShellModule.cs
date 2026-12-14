using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Hik.Script.Methods;
using Hik.Script.Support;
using iMVS6000.Module;
using iMVS6000.Module.Structs;

namespace ShellModuleCLR;

public class ShellModule : ModuleBaseCLR
{
	public const string O_PARAM_STATUS_OLD = "模块状态";

	public const string O_PARAM_RESULT_OLD = "结果显示";

	public const string O_PARAM_STATUS = "ModuStatus";

	public const string O_PARAM_RESULT = "ResultShow";

	private const string SAVE_KEY_VER = "Version";

	private const string SAVE_KEY_IN = "Input";

	private const string SAVE_KEY_OUT = "Output";

	private const string SAVE_KEY_SHELL = "ShellContent";

	private const string SAVE_VAL_VER = "V3.2.0";

	private const string SAVE_STANDER_VER = "V3.1.0";

	private string moduIdInfo = "";

	public static HikScriptSupport scriptSupport = new HikScriptSupport();

	private List<ModuleParamItem> moduleParamsIn = new List<ModuleParamItem>();

	private List<ModuleParamItem> moduleParamsOut = new List<ModuleParamItem>();

	private bool isOldVersion320 = true;

	private bool isOldVersion = false;

	private string shellContent;

	private string compileError;

	private string shellContentPath;

	private bool isNeedCompile = true;

	private IntPtr[] ptrSolData = new IntPtr[4];

	public List<ModuleParamItem> ModuleParamsIn => moduleParamsIn;

	public List<ModuleParamItem> ModuleParamsOut => moduleParamsOut;

	public ShellModule()
	{
		ScriptMethods.Algorithm = this;
		Init(null);
	}

	private string SetModuleIdEvent()
	{
		if (string.IsNullOrEmpty(moduIdInfo))
		{
			int nodeId = -1;
			if (ModuleGetNodeID(ref nodeId) != 0)
			{
				moduIdInfo = "";
			}
			else
			{
				moduIdInfo = nodeId.ToString();
			}
		}
		return moduIdInfo;
	}

	public static void delegateOutputCallBack(IntPtr strResult, IntPtr pUser)
	{
		scriptSupport.CodeRun();
	}

	public bool Init(string[] args)
	{
		ScriptMethods.Algorithm.ModuleLoad += OnLoadSolution;
		ScriptMethods.Algorithm.ModuleSave += OnSaveSolution;
		ScriptMethods.Algorithm.GetParamValue += OnGetParam;
		ScriptMethods.Algorithm.SetParamValue += OnSetParam;
		ScriptMethods.Algorithm.Process += OnProcess;
		Debugger.Log(0, null, "测试：数据文件读取");
		string path = AppDomain.CurrentDomain.BaseDirectory + "Shell.txt";
		try
		{
			if (File.Exists(path))
			{
				using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				int num = (int)fileStream.Length;
				byte[] array = new byte[num];
				int num2 = fileStream.Read(array, 0, array.Length);
				shellContent = Encoding.UTF8.GetString(array);
			}
		}
		catch (Exception)
		{
		}
		return true;
	}

	private void OnGetParam(object sender, ParamValueEventArgs e)
	{
		Debugger.Log(0, null, "测试：获取参数");
		e.Status = 0;
		if ("ShellContent" == e.ParamName)
		{
			string text = AppDomain.CurrentDomain.BaseDirectory + Guid.NewGuid().ToString("N") + "shellContent.txt";
			byte[] bytes = Encoding.UTF8.GetBytes(shellContent);
			try
			{
				using FileStream fileStream = File.Open(text, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite);
				fileStream.SetLength(0L);
				fileStream.Write(bytes, 0, bytes.Length);
				fileStream.Flush();
			}
			catch (Exception)
			{
				text = "";
			}
			shellContentPath = text;
			e.ParamValue = StringToBytesUTF8(text);
		}
		else if ("CompileResult" == e.ParamName)
		{
			if (!string.IsNullOrEmpty(compileError))
			{
				string text = AppDomain.CurrentDomain.BaseDirectory + Guid.NewGuid().ToString("N") + "compileResult.txt";
				byte[] bytes = Encoding.UTF8.GetBytes(compileError);
				try
				{
					using FileStream fileStream2 = File.Open(text, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite);
					fileStream2.SetLength(0L);
					fileStream2.Write(bytes, 0, bytes.Length);
					fileStream2.Flush();
				}
				catch (Exception ex)
				{
					Debugger.Log(0, null, $"[ShellModule]Exception:{ex.Message}");
					text = "";
				}
				e.ParamValue = StringToBytesUTF8(text);
				compileError = "";
			}
			else
			{
				string text = "";
				e.ParamValue = StringToBytesUTF8(text);
			}
		}
		else
		{
			e.Status = -536870131;
		}
		Debugger.Log(0, null, "测试：获取参数结束");
	}

	private void OnSetParam(object sender, ParamValueEventArgs e)
	{
		e.Status = 0;
		Debugger.Log(0, null, "测试：设置参数开始" + e.ParamName);
		if ("AddIOInputStart" == e.ParamName)
		{
			moduleParamsIn.Clear();
		}
		else if ("AddInputParam" == e.ParamName)
		{
			string text = ModuleBaseCLR.BytesToStringAnsi(e.ParamValue);
			if (string.IsNullOrEmpty(text))
			{
				e.Status = -536870130;
				return;
			}
			string[] array = text.Split(':');
			ModuleParamItem moduleParamItem = new ModuleParamItem();
			moduleParamItem.Name = array[0];
			moduleParamItem.StructName = array[0];
			moduleParamItem.ValueType = array[1];
			moduleParamItem.IsForce = true;
			moduleParamItem.IsShow = true;
			moduleParamsIn.Add(moduleParamItem);
		}
		else if (!("AddIOInputEnd" == e.ParamName))
		{
			if ("AddIOOutputStart" == e.ParamName)
			{
				moduleParamsOut.Clear();
			}
			else if ("AddOutputParam" == e.ParamName)
			{
				string text = ModuleBaseCLR.BytesToStringAnsi(e.ParamValue);
				if (string.IsNullOrEmpty(text))
				{
					e.Status = -536870130;
					return;
				}
				string[] array = text.Split(':');
				ModuleParamItem moduleParamItem = new ModuleParamItem();
				moduleParamItem.Name = array[0];
				moduleParamItem.StructName = array[0];
				moduleParamItem.ValueType = array[1];
				moduleParamItem.IsForce = true;
				moduleParamItem.IsShow = true;
				moduleParamsOut.Add(moduleParamItem);
			}
			else if ("AddIOOutputEnd" == e.ParamName)
			{
				isNeedCompile = true;
			}
			else if ("ShellContent" == e.ParamName)
			{
				string text2 = ModuleBaseCLR.BytesToStringAnsi(e.ParamValue);
				try
				{
					if (!string.IsNullOrEmpty(text2) && File.Exists(text2))
					{
						using (FileStream fileStream = new FileStream(text2, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
						{
							int num = (int)fileStream.Length;
							byte[] array2 = new byte[num];
							int num2 = fileStream.Read(array2, 0, array2.Length);
							shellContent = Encoding.UTF8.GetString(array2);
						}
						CompileCode();
						isNeedCompile = false;
					}
				}
				catch (Exception ex)
				{
					Debugger.Log(0, null, $"[ShellModule]Exception:{ex.Message}");
					isNeedCompile = true;
				}
				finally
				{
					if (File.Exists(text2))
					{
						File.Delete(text2);
					}
				}
			}
			else
			{
				e.Status = -536870131;
			}
		}
		Debugger.Log(0, null, "测试：设置参数结束" + e.ParamName);
	}

	private void OnProcess(object sender, ProcessEventArgs e)
	{
		try
		{
			if (isNeedCompile)
			{
				CompileCode();
				isNeedCompile = false;
			}
			if (scriptSupport.CodeRun())
			{
				Debugger.Log(0, null, "ShellModule：SetIntValue, ModuStatus [1], return value" + ScriptMethods.Algorithm.SetIntValue("ModuStatus", 1));
				Debugger.Log(0, null, "ShellModule：SetStringValue, ResultShow [执行一次], return value " + ScriptMethods.Algorithm.SetStringValue("ResultShow", "执行一次"));
				e.Status = 0;
			}
			else
			{
				int num = ScriptMethods.Algorithm.SetIntValue("ModuStatus", 0);
				Debugger.Log(0, null, "ShellModule：SetIntValue, ModuStatus [0], return value" + num);
				ScriptMethods.Algorithm.SetStringValue("ResultShow", "执行异常");
				Debugger.Log(0, null, "ShellModule：SetStringValue, ResultShow [执行异常], return value " + num);
				e.Status = -536870888;
			}
		}
		catch (OutOfMemoryException)
		{
			Debugger.Log(0, null, string.Format("[ShellModule]Exception:{0}", "内存溢出"));
		}
		catch (Exception ex2)
		{
			Debugger.Log(0, null, $"[ShellModule]Exception:{ex2.Message}");
		}
	}

	private void OnSaveSolution(object sender, ModuleSaveEventArgs e)
	{
		Debugger.Log(0, null, "测试：保存方案数据操作结束");
		e.Status = 0;
		try
		{
			SAVE_MODULE_DATA_PARAM data = e.Data;
			data.struModuleData.struCustomUserData.eUserDataType = eCUSTOM_USERDATA_TYPE.USERDATA_BINARY;
			data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.nNum = 4;
			int num = 0;
			int num2 = 0;
			byte[] array = ModuleBaseCLR.StringToBytesAnsi("V3.2.0");
			if (array != null)
			{
				num = array.Length;
				ref IntPtr reference = ref ptrSolData[num2];
				reference = Marshal.AllocHGlobal(num);
				Marshal.Copy(array, 0, ptrSolData[num2], num);
				data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.struBinaryData[num2].byName = "Version";
				data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.struBinaryData[num2].nDataLen = num;
				data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.struBinaryData[num2].pUserData = ptrSolData[num2];
				num2++;
			}
			num = 0;
			byte[] array2 = ModuleBaseCLR.StringToBytesAnsi(ModuleBaseCLR.SerializationToXml(moduleParamsIn, omitXmlDeclaration: true));
			if (array2 != null)
			{
				num = array2.Length;
				ref IntPtr reference2 = ref ptrSolData[num2];
				reference2 = Marshal.AllocHGlobal(num);
				Marshal.Copy(array2, 0, ptrSolData[num2], num);
				data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.struBinaryData[num2].byName = "Input";
				data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.struBinaryData[num2].nDataLen = num;
				data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.struBinaryData[num2].pUserData = ptrSolData[num2];
				num2++;
			}
			num = 0;
			byte[] array3 = ModuleBaseCLR.StringToBytesAnsi(ModuleBaseCLR.SerializationToXml(ModuleParamsOut, omitXmlDeclaration: true));
			if (array3 != null)
			{
				num = array3.Length;
				ref IntPtr reference3 = ref ptrSolData[num2];
				reference3 = Marshal.AllocHGlobal(num);
				Marshal.Copy(array3, 0, ptrSolData[num2], num);
				data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.struBinaryData[num2].byName = "Output";
				data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.struBinaryData[num2].nDataLen = num;
				data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.struBinaryData[num2].pUserData = ptrSolData[num2];
				num2++;
			}
			byte[] array4 = ModuleBaseCLR.StringToBytesAnsi(shellContent);
			if (array4 != null)
			{
				num = array4.Length;
				ref IntPtr reference4 = ref ptrSolData[num2];
				reference4 = Marshal.AllocHGlobal(num);
				Marshal.Copy(array4, 0, ptrSolData[num2], num);
				data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.struBinaryData[num2].byName = "ShellContent";
				data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.struBinaryData[num2].nDataLen = num;
				data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.struBinaryData[num2].pUserData = ptrSolData[num2];
			}
			e.Data = data;
			if (!string.IsNullOrEmpty(shellContentPath) && File.Exists(shellContentPath))
			{
				File.Delete(shellContentPath);
			}
		}
		catch (Exception)
		{
			e.Status = -536870657;
		}
		Debugger.Log(0, null, "测试：保存方案数据操作结束");
	}

	private void OnLoadSolution(object sender, ModuleLoadEventArgs e)
	{
		Debugger.Log(0, null, "测试：加载方案数据操作开始");
		e.Status = 0;
		try
		{
			USER_BINARY_DATA[] struBinaryData = e.Data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.struBinaryData;
			int nNum = e.Data.struModuleData.struCustomUserData.uUserData.struBinaryDataList.nNum;
			if (3 != nNum && 4 != nNum)
			{
				e.Status = -536870130;
				return;
			}
			byte[] array = new byte[struBinaryData[0].nDataLen];
			Marshal.Copy(struBinaryData[0].pUserData, array, 0, array.Length);
			string input = ModuleBaseCLR.BytesTryToStringUtf8(array);
			if (struBinaryData[0].byName == "Version" && judgeVersion(input, "V3.1.0"))
			{
				isOldVersion = false;
			}
			else
			{
				isOldVersion = true;
			}
			for (int i = ((!isOldVersion) ? 1 : 0); i < nNum; i++)
			{
				USER_BINARY_DATA uSER_BINARY_DATA = struBinaryData[i];
				byte[] array2 = new byte[uSER_BINARY_DATA.nDataLen];
				Marshal.Copy(uSER_BINARY_DATA.pUserData, array2, 0, array2.Length);
				string text = ModuleBaseCLR.BytesTryToStringUtf8(array2);
				if (uSER_BINARY_DATA.byName == "ShellContent")
				{
					if ("?" == text.Substring(0, text.IndexOf("using")))
					{
						shellContent = text.Substring(1);
					}
					else
					{
						shellContent = text;
					}
				}
				else
				{
					ParseModuleParams(uSER_BINARY_DATA.byName, isOldVersion, text.Substring(1));
				}
			}
			if (isNeedCompile)
			{
				CompileCode();
				isNeedCompile = false;
			}
		}
		catch (Exception ex)
		{
			e.Status = -536870657;
			Debugger.Log(0, null, $"[ShellModule]Exception:{ex.Message}");
		}
		Debugger.Log(0, null, "测试：加载方案数据操作结束");
	}

	private bool judgeVersion(string input, string version)
	{
		try
		{
			if (input == version)
			{
				return true;
			}
			if (!input.StartsWith("V"))
			{
				return false;
			}
			string[] array = input.Substring(1).Split('.');
			string[] array2 = version.Substring(1).Split('.');
			if (array.Length != array2.Length)
			{
				return false;
			}
			for (int i = 0; i < array.Length; i++)
			{
				int num = Convert.ToInt32(array[i]);
				int num2 = Convert.ToInt32(array2[i]);
				if (num > num2)
				{
					return true;
				}
				if (num != num2)
				{
					return false;
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			Debugger.Log(0, null, $"[ShellModule]Exception:{ex.Message}");
			return false;
		}
	}

	public override void OnFnSigFinishedCallback(ref int status)
	{
		for (int i = 0; i < ptrSolData.Length; i++)
		{
			if (!(ptrSolData[i] == IntPtr.Zero))
			{
				Marshal.FreeHGlobal(ptrSolData[i]);
				ref IntPtr reference = ref ptrSolData[i];
				reference = IntPtr.Zero;
			}
		}
		base.OnFnSigFinishedCallback(ref status);
	}

	private ArrayList GetRefrences()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(typeof(object).Assembly.Location);
		arrayList.Add("System.dll");
		arrayList.Add(typeof(Enumerable).Assembly.Location);
		arrayList.Add(typeof(XmlDocument).Assembly.Location);
		arrayList.Add(typeof(XObject).Assembly.Location);
		arrayList.Add("System.Windows.Forms.dll");
		arrayList.Add("System.Drawing.dll");
		return arrayList;
	}

	private byte[] StringToBytesUTF8(string buffer)
	{
		if (string.IsNullOrEmpty(buffer))
		{
			return null;
		}
		return Encoding.UTF8.GetBytes(buffer);
	}

	public bool CompileCode()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		Debugger.Log(0, null, "测试：编译程序集");
		ArrayList arrayList = default;
		scriptSupport.Compile(shellContent, GetRefrences(), ref arrayList, false);
		int num = 0;
		int num2 = 0;
		string text = "";
		string text2 = "";
		foreach (object item in arrayList)
		{
			HikCompileMessage val = (HikCompileMessage)item;
			if (val.IsError)
			{
				num2++;
				text2 = text2 + "Error : " + val.Text + "\r\n";
			}
			else
			{
				num++;
				text2 = text2 + "Warnings : " + val.Text + "\r\n";
			}
		}
		text = $"Compile complete -- {num2} Errors, {num} Warnings \r\n";
		compileError = text + text2;
		return true;
	}

	private void ParseModuleParams(string paramKey, bool isOldVersion, string paramValue)
	{
		try
		{
			if (isOldVersion)
			{
				if (paramKey == "Input")
				{
					IMVS_MODU_IO_PARAM_LIST_CLR oldParams = ModuleBaseCLR.DeSerialization(XElement.Parse(paramValue), typeof(IMVS_MODU_IO_PARAM_LIST_CLR)) as IMVS_MODU_IO_PARAM_LIST_CLR;
					moduleParamsIn = UpdateToNewVersion(oldParams);
				}
				else if (paramKey == "Output")
				{
					IMVS_MODU_IO_PARAM_LIST_CLR oldParams2 = ModuleBaseCLR.DeSerialization(XElement.Parse(paramValue), typeof(IMVS_MODU_IO_PARAM_LIST_CLR)) as IMVS_MODU_IO_PARAM_LIST_CLR;
					moduleParamsOut = UpdateToNewVersion(oldParams2);
				}
			}
			else if (paramKey == "Input")
			{
				moduleParamsIn = ModuleBaseCLR.DeSerialization(XElement.Parse(paramValue), typeof(List<ModuleParamItem>)) as List<ModuleParamItem>;
			}
			else if (paramKey == "Output")
			{
				moduleParamsOut = ModuleBaseCLR.DeSerialization(XElement.Parse(paramValue), typeof(List<ModuleParamItem>)) as List<ModuleParamItem>;
			}
		}
		catch (Exception ex)
		{
			Debugger.Log(0, null, $"[ShellModule]Exception:{ex.Message}");
		}
	}

	private List<ModuleParamItem> UpdateToNewVersion(IMVS_MODU_IO_PARAM_LIST_CLR oldParams)
	{
		List<ModuleParamItem> list = new List<ModuleParamItem>();
		if (null == oldParams)
		{
			return list;
		}
		for (int i = 0; i < oldParams.ParamsNum; i++)
		{
			ModuleParamItem moduleParamItem = new ModuleParamItem();
			if (oldParams.ModuleParams[i].Name == "模块状态")
			{
				moduleParamItem.Name = "ModuStatus";
				moduleParamItem.StructName = "ModuStatus";
			}
			else if (oldParams.ModuleParams[i].Name == "结果显示" || oldParams.ModuleParams[i].Name == "Result")
			{
				moduleParamItem.Name = "ResultShow";
				moduleParamItem.StructName = "ResultShow";
			}
			else
			{
				moduleParamItem.Name = oldParams.ModuleParams[i].Name;
				moduleParamItem.StructName = oldParams.ModuleParams[i].StructName;
			}
			moduleParamItem.ValueType = oldParams.ModuleParams[i].ValueType;
			moduleParamItem.IsShow = oldParams.ModuleParams[i].IsShow;
			moduleParamItem.IsForce = oldParams.ModuleParams[i].IsForce;
			list.Add(moduleParamItem);
		}
		return list;
	}

	static ShellModule()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
	}
}
