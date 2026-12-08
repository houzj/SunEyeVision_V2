using System;
using System.Collections.Generic;
using System.Text;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.PyShellModule;

/// <summary>
/// Python 脚本模块（原厂 Logic/PyShellModule）。
///
/// 模块声明与端口与 <c>modules/Logic/PyShellModule/PyShellModule.xml</c> 一致；
/// 脚本按原厂契约在进程内 CPython 执行（见 <see cref="PythonScriptHost"/>）：
///
///     from ioHelper import *
///
///     def Process(data) -&gt; int:
///         moduleVar = IoHelper(data, INIT_MODULE_VAR)
///         moduleVar.out0 = moduleVar.in0 + 1
///         return 0
///
/// 变量访问经 <c>libShTool</c> 等价扩展转到 <see cref="PyIoHandle"/>，输出变量在脚本结束时回传端口。
/// 解释器不可用时抛 <see cref="InvalidOperationException"/>，不伪造结果。
/// </summary>
public class PyShellModuleModule : SevModule
{
	private const string LogicalCategory = "Python 脚本";

	/// <summary>
	/// 点集输出缓冲：原厂 SetPointSetValue 把 PointSet.buffer 交给 chunk 承载，chunk 的 GetData
	/// 直接读指针，因此指针要活到结果上报完成；这里保留到下一轮执行开始时释放（与工具侧点集输出同构）。
	/// </summary>
	private readonly List<IntPtr> _pointSetBuffers = new List<IntPtr>();

	public PyShellModuleModule(object param)
		: base(param, "PyShellModule")
	{
	}

	public override void ExecuteModule()
	{
		ReleasePointSetBuffers();
		List<ShellScriptIoRow> inputs = ShellScriptIoTable.Parse(ReadBinaryParamOrNull(ShellScriptIoTable.InputParamKey));
		List<ShellScriptIoRow> outputs = ShellScriptIoTable.Parse(ReadBinaryParamOrNull(ShellScriptIoTable.OutputParamKey));
		outputs.RemoveAll(row => ShellScriptIoTable.IsReservedOutput(row.Name));

		string script = ShellScriptIoTable.DecodeText(ReadBinaryParamOrNull(ShellScriptIoTable.ScriptContentKey));
		if (script.Trim().Length == 0)
		{
			throw new InvalidOperationException("Python 脚本模块未配置脚本内容（参数 ShellContent），请先在参数页编写脚本");
		}

		List<string> missing = ShellScriptIoTable.FindMissingPorts(inputs, name => Inputs[name] != null);
		missing.AddRange(ShellScriptIoTable.FindMissingPorts(outputs, name => Outputs[name] != null));
		if (missing.Count > 0)
		{
			throw new InvalidOperationException($"脚本变量与模块端口不一致，缺少端口：{string.Join(",", missing.ToArray())}");
		}

		if (!PythonScriptHost.IsAvailable)
		{
			throw new InvalidOperationException(PythonScriptHost.InitError);
		}

		StringBuilder debug = new StringBuilder();
		PyIoHandle inHandle = CreateInputHandle(debug, inputs);
		PyIoHandle outHandle = CreateOutputHandle(debug, outputs);
		PyIoHandle moduleHandle = CreateModuleHandle(debug);

		int exitCode;
		try
		{
			exitCode = PythonScriptHost.Execute(
				script,
				ResolveScriptDirectory(),
				(int)ID,
				inHandle,
				outHandle,
				moduleHandle,
				inputs,
				outputs);
		}
		catch (Exception ex)
		{
			WriteCompileResult(debug.AppendLine(ex.Message).ToString());
			throw;
		}

		WriteCompileResult(debug.ToString());
		if (exitCode != 0)
		{
			throw new InvalidOperationException(LogicalCategory + "脚本 Process 返回 " + exitCode.ToString() + "（0 表示成功）");
		}

		// 原厂 CMyAlgorithmManager::Process @0x180014430（PyShellModule.dll）：编译成功且脚本执行成功时
		// iVar11 = 1，随后 VM_M_SetInt(..., "ModuStatus", 0, iVar11)；失败/编译失败为 0。
		// 此前本工具恒发 0 是错值（会被执行引擎覆盖才未暴露），现删除自写，由引擎按执行状态统一发布 1/0。
	}

	/// <summary>输入句柄：只读（原厂约定输入变量对脚本只读）。</summary>
	private PyIoHandle CreateInputHandle(StringBuilder debug, List<ShellScriptIoRow> inputs)
	{
		return new PyIoHandle(
			ReadPort,
			(name, value) => throw new InvalidOperationException($"脚本试图写入输入变量：{name}（输入变量对脚本只读）"),
			name => ReadFields(inputs, name),
			(name, value) => throw new InvalidOperationException($"脚本试图写入输入变量：{name}（输入变量对脚本只读）"),
			ReadGlobal,
			(moduleId, name, value) => throw new InvalidOperationException($"脚本试图通过输入句柄写入全局变量：{name}"),
			ReadGlobalFields,
			(moduleId, name, value) => throw new InvalidOperationException($"脚本试图通过输入句柄写入全局变量：{name}"),
			message => debug.AppendLine(message));
	}

	/// <summary>输出句柄：只写（原厂约定输出变量对脚本只写）。</summary>
	private PyIoHandle CreateOutputHandle(StringBuilder debug, List<ShellScriptIoRow> outputs)
	{
		return new PyIoHandle(
			name => throw new InvalidOperationException($"脚本试图读取输出变量：{name}（输出变量对脚本只写）"),
			WritePort,
			name => throw new InvalidOperationException($"脚本试图读取输出变量：{name}（输出变量对脚本只写）"),
			(name, value) => WriteFields(outputs, name, value),
			(moduleId, name) => throw new InvalidOperationException($"脚本试图读取全局变量：{name}"),
			WriteGlobal,
			(moduleId, name) => throw new InvalidOperationException($"脚本试图读取全局变量：{name}"),
			WriteGlobalFields,
			message => debug.AppendLine(message));
	}

	/// <summary>模块句柄：全局变量读写与调试输出。</summary>
	private PyIoHandle CreateModuleHandle(StringBuilder debug)
	{
		return new PyIoHandle(
			name => throw new InvalidOperationException($"脚本试图通过模块句柄读取端口：{name}"),
			(name, value) => throw new InvalidOperationException($"脚本试图通过模块句柄写入端口：{name}"),
			name => throw new InvalidOperationException($"脚本试图通过模块句柄读取端口：{name}"),
			(name, value) => throw new InvalidOperationException($"脚本试图通过模块句柄写入端口：{name}"),
			ReadGlobal,
			WriteGlobal,
			ReadGlobalFields,
			WriteGlobalFields,
			message => debug.AppendLine(message));
	}

	private object ReadPort(string name)
	{
		if (Inputs[name] == null)
		{
			throw new InvalidOperationException($"脚本读取了未声明的输入变量：{name}");
		}
		return Inputs[name].GetValue(ExecuteCount, 0);
	}

	private void WritePort(string name, object value)
	{
		if (Outputs[name] == null)
		{
			throw new InvalidOperationException($"脚本写入了未声明的输出变量：{name}");
		}
		PublishOutputValue(Outputs[name], new[] { value });
	}

	private IReadOnlyDictionary<string, object> ReadFields(List<ShellScriptIoRow> rows, string name)
	{
		ShellScriptIoRow row = FindRow(rows, name);
		if (Inputs[name] == null)
		{
			throw new InvalidOperationException($"脚本读取了未声明的输入变量：{name}");
		}
		if (string.Equals(row.ValueType, "IMAGE", StringComparison.Ordinal))
		{
			return ScriptCompositeTypes.ReadImage(Inputs[name], ExecuteCount);
		}
		if (string.Equals(row.ValueType, "pointset", StringComparison.Ordinal))
		{
			return ScriptCompositeTypes.ReadPointSet(Inputs[name], ExecuteCount);
		}
		if (ScriptCompositeTypes.IsSupported(row.ValueType))
		{
			return ScriptCompositeTypes.Read(Inputs[name], row.ValueType, ExecuteCount);
		}
		throw new NotSupportedException($"脚本组合类型变量尚未接通：{name}（类型 {row.ValueType}）");
	}

	private void WriteFields(List<ShellScriptIoRow> rows, string name, IReadOnlyDictionary<string, object> fields)
	{
		ShellScriptIoRow row = FindRow(rows, name);
		if (Outputs[name] == null)
		{
			throw new InvalidOperationException($"脚本写入了未声明的输出变量：{name}");
		}
		if (string.Equals(row.ValueType, "IMAGE", StringComparison.Ordinal))
		{
			ScriptCompositeTypes.WriteImage(Outputs[name], fields, PublishOutputValue);
			return;
		}
		if (string.Equals(row.ValueType, "pointset", StringComparison.Ordinal))
		{
			_pointSetBuffers.Add(ScriptCompositeTypes.WritePointSet(Outputs[name], fields, PublishOutputValue));
			return;
		}
		if (ScriptCompositeTypes.IsSupported(row.ValueType))
		{
			ScriptCompositeTypes.Write(Outputs[name], row.ValueType, fields, PublishOutputValue);
			return;
		}
		throw new NotSupportedException($"脚本组合类型变量尚未接通：{name}（类型 {row.ValueType}）");
	}

	/// <summary>释放上一轮点集输出缓冲（chunk 指针的生命周期到此结束）。</summary>
	private void ReleasePointSetBuffers()
	{
		foreach (IntPtr pointer in _pointSetBuffers)
		{
			if (pointer != IntPtr.Zero)
			{
				System.Runtime.InteropServices.Marshal.FreeHGlobal(pointer);
			}
		}
		_pointSetBuffers.Clear();
	}

	public override void Dispose()
	{
		ReleasePointSetBuffers();
		base.Dispose();
	}

	private static ShellScriptIoRow FindRow(List<ShellScriptIoRow> rows, string name)
	{
		ShellScriptIoRow row = rows.Find(r => string.Equals(r.Name, name, StringComparison.Ordinal));
		if (row == null)
		{
			throw new InvalidOperationException($"脚本访问了未声明的变量：{name}");
		}
		return row;
	}

	/// <summary>
	/// 读简单变量（原厂 <c>GetGlobalSimpleVar</c>，<c>libShTool.pyd</c> 按声明类型返回
	/// int/float/string/byte 及数组；本侧先实现标量三类，其余在桥内显式报错）。
	/// </summary>
	private object ReadGlobal(int moduleId, string name)
	{
		return PyGlobalVariableBridge.Read(moduleId, name);
	}

	private void WriteGlobal(int moduleId, string name, object value)
	{
		PyGlobalVariableBridge.Write(moduleId, name, value);
	}

	private IReadOnlyDictionary<string, object> ReadGlobalFields(int moduleId, string name)
	{
		throw new NotSupportedException(
			$"脚本读取组合类型变量尚未接通：{name}（模块 {moduleId}）；原厂按类型走 GetGlobalPointSet/ImageData/RoiBox 等子值接口。");
	}

	private void WriteGlobalFields(int moduleId, string name, IReadOnlyDictionary<string, object> fields)
	{
		throw new NotSupportedException(
			$"脚本写组合类型变量尚未接通：{name}（模块 {moduleId}）；原厂按类型走 SetGlobalPointSet/ImageData/RoiBox 等子值接口。");
	}

	/// <summary>脚本资产目录（与模块程序集同目录，包含 ioHelper.py / libShTool.py / 组合数据类型字段定义.py）。</summary>
	private static string ResolveScriptDirectory()
	{
		string location = typeof(PyShellModuleModule).Assembly.Location;
		if (string.IsNullOrEmpty(location))
		{
			throw new InvalidOperationException("无法定位 Python 脚本模块的程序集目录，脚本资产（ioHelper.py 等）无法加载");
		}
		return System.IO.Path.GetDirectoryName(location);
	}

	private void WriteCompileResult(string message)
	{
		SetBinaryParamValue(ShellScriptIoTable.CompileResultKey, Encoding.UTF8.GetBytes(message ?? string.Empty));
	}

	/// <summary>
	/// 参数页「预编译」命令：原厂 Python 控件写正文参数 <c>ShellContent</c>（不另发命令键），
	/// 模块在该参数变更时做语法检查并回写 <c>CompileResult</c>
	/// （<c>PyShellModuleControl/Apps.XmlParser.ParamTab/ButtonSelecter_PyShell.cs:261/386-428</c>）。
	/// </summary>
	protected override void OnBinaryParamChanged(string key)
	{
		base.OnBinaryParamChanged(key);
		if (!string.Equals(key, ShellScriptIoTable.ScriptContentKey, StringComparison.Ordinal))
		{
			return;
		}
		try
		{
			string script = ShellScriptIoTable.DecodeText(ReadBinaryParamOrNull(ShellScriptIoTable.ScriptContentKey));
			PythonScriptHost.TryCompile(script, out string diagnostics);
			WriteCompileResult(diagnostics);
		}
		catch (Exception ex)
		{
			WriteCompileResult(ex.Message);
		}
	}

	/// <summary>读二进制参数；未写过时返回 null（等价原厂参数缺省，不当作读取失败）。</summary>
	private byte[] ReadBinaryParamOrNull(string key)
	{
		return TryGetBinaryParam(key, out byte[] value) ? value : null;
	}
}
