using System;
using System.Collections.Generic;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.ShellModule;

/// <summary>
/// 脚本模块（原厂 Logic/ShellModule，手写 C# 脚本）。
///
/// 落地范围（本包）：
/// 1) 模块声明与端口：Base/Input2(InputImage)/Input/Output(ModuRunTime/ResultShow/ModuStatus)/TransmitInfo，
///    与 <c>modules/Logic/ShellModule/ShellModule.xml</c> 一致；
/// 2) 参数通道：AddInputParam / AddOutputParam / ShellContent / ScriptRefrence / CompileResult
///    （见 <see cref="ShellScriptIoTable"/>）；
/// 3) 执行入口：先按参数校验变量与端口的一致性（配置错误按 InvalidOperationException 报），
///    再因平台缺脚本执行能力抛 <see cref="NotSupportedException"/>(<see cref="ShellScriptRuntime"/>)。
///
/// 不伪造执行结果：脚本能力接通前不写任何输出端口（含 ModuStatus），由失败态呈现 NG。
/// </summary>
public class ShellModuleModule : SevModule
{
	/// <summary>
	/// 点集输出缓冲：脚本 pointset 变量是 byte[]，端口承载是 chunk（GetData 直接读指针），
	/// 指针要活到结果上报完成；保留到下一轮执行开始或模块销毁时释放。
	/// </summary>
	private readonly List<IntPtr> _pointSetBuffers = new List<IntPtr>();

	public ShellModuleModule(object param)
		: base(param, "ShellModule")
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
			throw new InvalidOperationException("脚本模块未配置脚本内容（参数 ShellContent），请先在参数页编写脚本");
		}

		List<string> missing = ShellScriptIoTable.FindMissingPorts(inputs, name => Inputs[name] != null);
		missing.AddRange(ShellScriptIoTable.FindMissingPorts(outputs, name => Outputs[name] != null));
		if (missing.Count > 0)
		{
			throw new InvalidOperationException($"脚本变量与模块端口不一致，缺少端口：{string.Join(",", missing.ToArray())}");
		}

		if (!ShellScriptHost.IsAvailable)
		{
			throw ShellScriptRuntime.CreateNotAvailable();
		}

		// 引用清单参与编译：原厂把参数 ScriptRefrence 的列表交给编译器
		//（Script.Support.decompiled.cs:165 ReferencedAssemblies.Add），解析不到的项回写 CompileResult。
		List<string> referenceNames = ShellScriptIoTable.ParseReferenceNames(
			ReadBinaryParamOrNull(ShellScriptIoTable.ScriptRefrenceKey));
		Type scriptType;
		try
		{
			scriptType = ShellScriptHost.Compile(script, inputs, outputs, referenceNames, out string diagnostics);
			WriteCompileResult(diagnostics);
		}
		catch (InvalidOperationException ex)
		{
			WriteCompileResult(ex.Message);
			throw;
		}
		ShellScriptVariableBridge bridge = new ShellScriptVariableBridge(
			name => ReadInputValue(inputs, name),
			(name, value) => WriteOutputValue(outputs, name, value));
		SunEyeVision.Tool.ShellModule.Scripting.ShellScriptRuntimeServices services =
			new SunEyeVision.Tool.ShellModule.Scripting.ShellScriptRuntimeServices
			{
				ResolveModule = ResolveScriptModule,
				ResolveLocalVariableModuleId = ResolveLocalVariableModuleId,
				// 脚本 ShowImage/DrawShape 的渲染出口：进程内直连参数页控件，
				// 服务端进程经平台推送帧回灌客户端 SevRenderControl（原厂 RenderManager.SetRenderControl）。
				RenderSink = SevScriptRenderManager.Instance
			};
		ShellScriptHost.Execute(scriptType, bridge, services);

		// 原厂 CMyAlgorithmManager::Process @0x180016860（ShellModule.dll）：初始 this+0xd8 = 1，
		// 失败/COM 执行出错置 0，随后 VM_M_SetInt(..., "ModuStatus", 0, *(this+0xd8))；与 PyShell 同为 1=成功。
		// 此前本工具恒发 0 是错值（会被执行引擎覆盖才未暴露），现删除自写，由引擎按执行状态统一发布 1/0。
	}

	/// <summary>
	/// 脚本读取输入变量：取同名端口当前值（脚本属性 getter 与 GetXxxValue 调用）。
	/// 数组型端口（int[]/float[]/string[]）返回逐元素解包后的 object[]，脚本侧再转成强类型数组。
	/// </summary>
	private object ReadInputValue(List<ShellScriptIoRow> rows, string name)
	{
		ShellScriptIoRow row = rows.Find(r => string.Equals(r.Name, name, StringComparison.Ordinal));
		if (row == null || Inputs[name] == null)
		{
			throw new InvalidOperationException($"脚本读取了未声明的输入变量：{name}");
		}
		SevIO port = Inputs[name];
		if (SunEyeVision.Tool.ShellModule.Scripting.ShellScriptRoiBridge.IsRoi(row.ValueType))
		{
			return SunEyeVision.Tool.ShellModule.Scripting.ShellScriptRoiBridge.Read(port, row.ValueType, ExecuteCount);
		}
		if (string.Equals(row.ValueType, "pointset", StringComparison.Ordinal))
		{
			return SunEyeVision.Tool.ShellModule.Scripting.ShellScriptPointSetBridge.Read(port, ExecuteCount);
		}
		int count = port.GetValueCount();
		if (row.ValueType.EndsWith("[]", StringComparison.Ordinal) || count > 1)
		{
			object[] items = new object[count];
			for (int i = 0; i < count; i++)
			{
				items[i] = port.GetValue(ExecuteCount, i);
			}
			return items;
		}
		return port.GetValue(ExecuteCount, 0);
	}

	/// <summary>脚本写输出变量：落到同名输出端口（脚本属性 setter 与 SetXxxValue 调用）。</summary>
	private void WriteOutputValue(List<ShellScriptIoRow> rows, string name, object value)
	{
		ShellScriptIoRow row = rows.Find(r => string.Equals(r.Name, name, StringComparison.Ordinal));
		if (row == null || Outputs[name] == null)
		{
			throw new InvalidOperationException($"脚本写入了未声明的输出变量：{name}");
		}
		if (SunEyeVision.Tool.ShellModule.Scripting.ShellScriptRoiBridge.IsRoi(row.ValueType))
		{
			SunEyeVision.Tool.ShellModule.Scripting.ShellScriptRoiBridge.Write(Outputs[name], row.ValueType, value, PublishOutputValue);
			return;
		}
		if (string.Equals(row.ValueType, "pointset", StringComparison.Ordinal))
		{
			byte[] buffer = value switch
			{
				byte[] bytes => bytes,
				object[] byteItems => ToBytes(byteItems, name),
				_ => throw new InvalidOperationException(
					$"点集输出变量 {name} 需要 byte[]，实际 {value?.GetType().Name ?? "null"}")
			};
			_pointSetBuffers.Add(
				SunEyeVision.Tool.ShellModule.Scripting.ShellScriptPointSetBridge.Write(Outputs[name], buffer, PublishOutputValue));
			return;
		}
		// 数组型变量（int[]/float[]/string[] 等）按元素逐个发布；byte[] 是二进制载荷，保持单值。
		if (TryExpandArray(value, out object[] items))
		{
			PublishOutputValue(Outputs[name], items);
			return;
		}
		PublishOutputValue(Outputs[name], new[] { value });
	}

	/// <summary>
	/// 脚本按名称取模块（原厂 <c>ScriptMethods.CurrentProcess.GetModule</c>）：
	/// 名称可为模块名或全路径（Group 内模块用 <c>组合模块1.图像源1</c>）。
	/// 读输出参数走端口，写运行参数走模块参数（原厂同样以字符串值下发，由底层按参数类型转换）。
	/// </summary>
	private SunEyeVision.Tool.ShellModule.Scripting.ModuleBase ResolveScriptModule(string name)
	{
		SevSolution solution = SevSolution.Instance;
		if (solution == null)
		{
			throw new InvalidOperationException("当前进程没有方案实例，脚本无法按名称取模块");
		}
		FullMoudleInfo target = default;
		bool found = false;
		foreach (FullMoudleInfo info in solution.GetFullModuleList())
		{
			if (string.Equals(info.Name, name, StringComparison.Ordinal)
				|| string.Equals(info.FullName, name, StringComparison.Ordinal))
			{
				target = info;
				found = true;
				break;
			}
		}
		if (!found)
		{
			return null;
		}
		SevModule module = solution.GetModule(target.ID)
			?? throw new InvalidOperationException($"当前方案里找不到模块：{name}（ID {target.ID}）");
		return new SunEyeVision.Tool.ShellModule.Scripting.ModuleBase(
			param =>
			{
				SevIO output = module.Outputs[param];
				if (output == null)
				{
					throw new InvalidOperationException($"模块 {module.FullName} 没有输出参数：{param}");
				}
				return output.GetValue(module.ExecuteCount, 0);
			},
			(param, value) => module.Params[param] = value);
	}

	/// <summary>
	/// 取当前脚本模块所属流程或组的局部变量模块 ID
	/// （原厂 <c>Shell_GetLocalVarModuleByID</c>，<c>Script.Algorithm.decompiled.cs:5171</c>）。
	/// 流程/组没有局部变量模块时报错，与 <c>VarModule.ResolveId</c> 的空值检查一起避免静默取错模块。
	/// </summary>
	private uint ResolveLocalVariableModuleId()
	{
		if (!SevScriptVariableChannel.TryResolveLocalModuleId(this, out uint varModuleId))
		{
			throw new InvalidOperationException(
				"当前流程/组没有局部变量模块，脚本无法访问 LocalVariable（原厂 LocalVariable 此时为 null）。");
		}
		return varModuleId;
	}

	/// <summary>
	/// 脚本写回的数组值是否按元素发布：int[]/float[]/string[]/ROI 数组逐个发布，
	/// byte[] 是二进制载荷（点集/字节变量）必须保持单值。
	/// </summary>
	internal static bool TryExpandArray(object value, out object[] items)
	{
		items = null;
		if (value is Array array && value is not byte[])
		{
			items = new object[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				items[i] = array.GetValue(i);
			}
			return true;
		}
		return false;
	}

	/// <summary>把脚本侧字节列表转成 byte[]（属性/方法写值可能来自 object[]）。</summary>
	private static byte[] ToBytes(object[] items, string name)
	{
		byte[] bytes = new byte[items.Length];
		for (int i = 0; i < items.Length; i++)
		{
			if (items[i] is null)
			{
				throw new InvalidOperationException($"点集输出变量 {name} 的第 {i} 个字节为空");
			}
			bytes[i] = Convert.ToByte(items[i], System.Globalization.CultureInfo.InvariantCulture);
		}
		return bytes;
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

	/// <summary>读二进制参数；未写过时返回 null（等价原厂参数缺省，不当作读取失败）。</summary>
	private byte[] ReadBinaryParamOrNull(string key)
	{
		return TryGetBinaryParam(key, out byte[] value) ? value : null;
	}

	/// <summary>
	/// 参数页「预编译」命令（原厂 <c>ButtonSelecter_Shell.ParamSetCommandExecute</c>：
	/// 控件只写二进制参数 <c>SetShellContent</c>，<c>ButtonSelecter_Shell.cs:429</c>）。
	/// 模块侧负责把正文落到 <c>ShellContent</c> 并编译，结果写 <c>CompileResult</c>
	/// （参数页随后轮询 <c>CompileResult</c>，12×500ms）。
	/// </summary>
	protected override void OnBinaryParamChanged(string key)
	{
		base.OnBinaryParamChanged(key);
		if (!string.Equals(key, "SetShellContent", StringComparison.Ordinal))
		{
			return;
		}
		byte[] content = ReadBinaryParamOrNull("SetShellContent");
		if (content != null)
		{
			SetBinaryParamValue(ShellScriptIoTable.ScriptContentKey, content);
		}
		CompileForParameterPage();
	}

	/// <summary>按参数表当前内容编译一次并回写结果（异常转成结果文本，不抛给参数写入链）。</summary>
	private void CompileForParameterPage()
	{
		try
		{
			List<ShellScriptIoRow> inputs = ShellScriptIoTable.Parse(ReadBinaryParamOrNull(ShellScriptIoTable.InputParamKey));
			List<ShellScriptIoRow> outputs = ShellScriptIoTable.Parse(ReadBinaryParamOrNull(ShellScriptIoTable.OutputParamKey));
			outputs.RemoveAll(row => ShellScriptIoTable.IsReservedOutput(row.Name));
			string script = ShellScriptIoTable.DecodeText(ReadBinaryParamOrNull(ShellScriptIoTable.ScriptContentKey));
			List<string> referenceNames = ShellScriptIoTable.ParseReferenceNames(
				ReadBinaryParamOrNull(ShellScriptIoTable.ScriptRefrenceKey));
			ShellScriptHost.Compile(script, inputs, outputs, referenceNames, out string diagnostics);
			WriteCompileResult(diagnostics);
		}
		catch (Exception ex)
		{
			WriteCompileResult(ex.Message);
		}
	}

	/// <summary>回写预编译结果参数（原厂模块侧写 CompileResult，参数页重开时读到）。</summary>
	private void WriteCompileResult(string text)
	{
		SetBinaryParamValue(ShellScriptIoTable.CompileResultKey, System.Text.Encoding.UTF8.GetBytes(text ?? string.Empty));
	}
}
