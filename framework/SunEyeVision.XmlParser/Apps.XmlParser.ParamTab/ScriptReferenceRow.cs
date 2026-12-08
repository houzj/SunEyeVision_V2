using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 脚本引用程序集一行（原厂 ShellRefrences：<c>Name</c> + <c>refrencesType</c>）。
///
/// 取证（反编译 ShellModuleControl.decompiled.cs）：
/// :494-498 按 <c>名称\n类型\r</c> 逐条解析，:349 按同一格式写回参数 <c>ScriptRefrence</c>；
/// 类型取值见原厂 <c>RefrencesType</c>（GlobalScriptUI/RefrencesType.cs）：
/// System=0 / GlobalScript=1 / GlobalScriptCustom=2 / ShellScript=3 / ShellScriptCustom=4 / Unknow=5 /
/// Core=6（原厂 VM）/ Platform=7（原厂 VmPlatfrom）。
/// 原厂脚本引用对话框新增 <c>Script.Methods.dll</c> 时用的就是 ShellScript(3)（ShellRun.xaml.cs:572-576）。
/// </summary>
public sealed class ScriptReferenceRow : BaseNode, INotifyPropertyChanged
{
	/// <summary>原厂 RefrencesType 的显示名与取值（顺序即下拉顺序；Unknow=5 不提供选择）。</summary>
	private static readonly (string Display, int Value)[] TypeTable = new[]
	{
		("系统程序集", 0),
		("全局脚本", 1),
		("全局脚本自定义", 2),
		("模块脚本", 3),
		("模块脚本自定义", 4),
		("产品核心程序集", 6),
		("平台程序集", 7)
	};

	private string _name = string.Empty;

	private int _typeIndex;

	private DelegateCommand _deleteCommand;

	/// <summary>删除本行（由参数页统一处理集合与参数回写）。</summary>
	public Action<ScriptReferenceRow> RemoveRequested;

	public string NameA
	{
		get
		{
			return _name;
		}
		set
		{
			string text = value ?? string.Empty;
			if (_name != text)
			{
				_name = text;
				OnPropertyChanged("NameA");
			}
		}
	}

	/// <summary>下拉选中项索引（对应 <see cref="TypeNames"/>）。</summary>
	public int TypeIndexA
	{
		get
		{
			return _typeIndex;
		}
		set
		{
			int index = value < 0 || value >= TypeTable.Length ? 0 : value;
			if (_typeIndex != index)
			{
				_typeIndex = index;
				OnPropertyChanged("TypeIndexA");
			}
		}
	}

	public IList<string> TypeNames
	{
		get
		{
			List<string> names = new List<string>(TypeTable.Length);
			foreach ((string display, int _) in TypeTable)
			{
				names.Add(display);
			}
			return names;
		}
	}

	/// <summary>该行对应的原厂类型值（写参数时使用）。</summary>
	public int TypeValue => TypeTable[TypeIndexA].Value;

	public ICommand DeleteCommand => _deleteCommand ?? (_deleteCommand = new DelegateCommand(Delete));

	public event PropertyChangedEventHandler PropertyChanged;

	private void Delete()
	{
		RemoveRequested?.Invoke(this);
	}

	private void OnPropertyChanged(string proName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(proName));
	}

	/// <summary>按原厂格式生成一行：<c>名称\n类型</c>（行间以 \r 分隔，由调用方拼接）。</summary>
	internal string ToParamLine()
	{
		return NameA + "\n" + TypeValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
	}

	/// <summary>从原厂参数行解析；格式不符时返回 null（不猜类型）。</summary>
	internal static ScriptReferenceRow FromParamLine(string line)
	{
		if (string.IsNullOrEmpty(line))
		{
			return null;
		}
		string[] parts = line.Split('\n');
		if (parts.Length != 2 || parts[0].Length == 0)
		{
			return null;
		}
		if (!int.TryParse(parts[1], System.Globalization.NumberStyles.Integer,
			System.Globalization.CultureInfo.InvariantCulture, out int value))
		{
			return null;
		}
		ScriptReferenceRow row = new ScriptReferenceRow();
		row.NameA = parts[0];
		row.TypeIndexA = IndexOfValue(value);
		return row;
	}

	internal static int IndexOfValue(int value)
	{
		for (int i = 0; i < TypeTable.Length; i++)
		{
			if (TypeTable[i].Value == value)
			{
				return i;
			}
		}
		throw new System.IO.InvalidDataException($"脚本引用类型取值不受支持：{value}");
	}
}
