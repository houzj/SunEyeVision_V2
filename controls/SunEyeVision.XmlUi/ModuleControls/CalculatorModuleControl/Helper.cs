using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Core;
using SunEyeVision.Utility;
using SunEyeVision.Controls.Interface;

namespace CalculatorModuleControl;

public static class Helper
{
	private const string VariableTemplate = "<{0}:<base64 {1} />>";

	private const string POINT = "POINT";

	private static readonly string[] RegexEscapecharacters = new string[13]
	{
		"^", "$", ".", "(", ")", "*", "?", "+", "[", "]",
		"{", "}", "|"
	};

	public static string VariableToModuleString(string input, SevModule moduleTag, string[] filterParams, Dictionary<string, SevIO> filterstore)
	{
		if (moduleTag == null)
		{
			return input;
		}
		SevProcedure root = moduleTag.Root;
		if (root == null)
		{
			return input;
		}
		IEnumerable<SevModule> enumerable = moduleTag.GetFrontParamItems().OfType<SevModule>();
		List<SevIO> list = new List<SevIO>();
		if (filterParams == null)
		{
			filterParams = new string[3] { "string", "int", "float" };
		}
		bool flag = filterParams.Contains("POINT");
		if (enumerable != null)
		{
			foreach (SevModule item in enumerable)
			{
				List<SevIO> list2 = new List<SevIO>();
				if (item.Outputs == null || item.Outputs.Count == 0)
				{
					continue;
				}
				list.AddRange(item.Outputs.GetAllLeafIO());
				if (flag)
				{
					list.AddRange(from a in item.Outputs.GetAllTrunkIO()
						where a.TypeName == "POINT"
						select a);
				}
			}
		}
		if (moduleTag.Parent is ISevGroup && moduleTag.Parent is SevModule)
		{
			SevModule vmModule = moduleTag.Parent as SevModule;
			if (vmModule.Inputs != null && vmModule.Inputs.Count > 0)
			{
				list.AddRange(vmModule.Inputs.GetAllLeafIO());
				if (flag)
				{
					list.AddRange(from a in vmModule.Inputs.GetAllTrunkIO()
						where a.TypeName == "POINT"
						select a);
				}
			}
		}
		else if (moduleTag.Parent is ISevProcedure && moduleTag.Parent is SevModule { Inputs: not null } vmModule2 && vmModule2.Inputs.Count > 0)
		{
			list.AddRange(vmModule2.Inputs.GetAllLeafIO());
			if (flag)
			{
				list.AddRange(from a in vmModule2.Inputs.GetAllTrunkIO()
					where a.TypeName == "POINT"
					select a);
			}
		}
		SevModule vmModule3 = SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 13000);
		if (vmModule3 != null)
		{
			SevIOCollection outputs = vmModule3.Outputs;
			if (outputs != null)
			{
				list.AddRange(outputs.GetAllLeafIO());
				if (flag)
				{
					list.AddRange(from a in outputs.GetAllTrunkIO()
						where a.TypeName == "POINT"
						select a);
				}
			}
		}
		ISevModule localVarModule = moduleTag.GetLocalVarModule();
		if (localVarModule != null)
		{
			SevIOCollection outputs2 = (localVarModule as SevModule).Outputs;
			if (outputs2 != null)
			{
				list.AddRange(outputs2.GetAllLeafIO());
				if (flag)
				{
					list.AddRange(from a in outputs2.GetAllTrunkIO()
						where a.TypeName == "POINT"
						select a);
				}
			}
		}
		int index = ((filterstore != null) ? filterstore.Count : 0);
		foreach (SevIO filter in list)
		{
			if (filter == null)
			{
				continue;
			}
			string pattern = $"<\\s*{GetEscapeString(filter.ModulePathName)}\\s*>";
			input = Regex.Replace(input, pattern, (Match m) =>
			{
				string text = ("CalculatorInput" + index).String2Base64();
				if (filterstore != null && !filterstore.Keys.Contains(text))
				{
					filterstore.Add(text, filter);
					int num = index;
					index = num + 1;
				}
				return $"<{filter.TypeName}:<base64 {text} />>";
			});
		}
		return input;
	}

	public static string GetEscapeString(string input)
	{
		string[] regexEscapecharacters = RegexEscapecharacters;
		foreach (string text in regexEscapecharacters)
		{
			if (input.Contains(text))
			{
				input = Regex.Replace(input, "\\" + text, (Match m) => m.Value.Replace(m.Value, $"\\{m.Value}"));
			}
		}
		return input;
	}

	public static T DeSerializationFromJson<T>(this string jsonstring) where T : class, new()
	{
		T result = null;
		try
		{
			result = JsonConvert.DeserializeObject(jsonstring, typeof(T)) as T;
			return result;
		}
		catch (Exception)
		{
		}
		return result;
	}

	public static string SerializationToJson<T>(this T source) where T : class
	{
		return JsonConvert.SerializeObject((object)source);
	}

	public static string ToJson(this object source)
	{
		return JsonConvert.SerializeObject(source);
	}
}
