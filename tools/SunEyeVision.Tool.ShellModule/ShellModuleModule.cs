using System;
using System.Collections.Generic;
using System.IO;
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

	/// <summary>
	/// 默认脚本正文（原厂 ShellModuleCLR.ShellModule.Init 的 Shell.txt 同位物）：
	/// 原厂在模块 Init（ShellModuleCLR.dll 反编译 :101-117）从模块目录读 Shell.txt 填入 shellContent，
	/// 因此「从未下发脚本就点执行」跑的是默认模板（仅 return true、不写任何输出端口），
	/// 不报错也不更新输出——与原厂实测一致。本仓正文经参数 ShellContent 下发（预编译时写），
	/// 未下发时按同一语义落到默认模板；模板文本与参数页出厂正文
	/// （modules/Logic/ShellModule/ShellModuleAlgorithmTab.xml 的 Textinshell，即原厂 Shell.txt
	/// 的本仓命名空间适配版）保持一致，保证能在本仓脚本宿主里编译通过。
	/// </summary>
	private const string DefaultShellContent = @"using System;
using System.Text;
using System.Windows.Forms;
using SunEyeVision.Tool.ShellModule.Scripting;
public partial class UserScript:ScriptMethods,IProcessMethods
{
    //the count of process
	//执行次数计数
    int processCount ;

    /// <summary>
    /// Initialize the field's value when compiling
	/// 预编译时变量初始化
    /// </summary>
    public void Init()
    {
        //You can add other global fields here
		//变量初始化，其余变量可在该函数中添加
        processCount = 0;

    }

    /// <summary>
    /// Enter the process function when running code once
	/// 流程执行一次进入Process函数
    /// </summary>
    /// <returns></returns>
    public bool Process()
    {
        //You can add your codes here, for realizing your desired function
		//每次执行将进入该函数，此处添加所需的逻辑流程处理
        //MessageBox.Show(""Process Success"");

        return true;
    }
}";

	public ShellModuleModule(object param)
		: base(param, "ShellModule")
	{
		// 原厂脚本模块的结果回显依赖结果上报白名单（SevSolution.ResetAllModulesCallBackStatus：
		// 模块未开启时 SetNone → 全部不上报 → 参数页监视区永不刷新）。对齐原厂"结果可回显"行为。
		EnableResultCallback();
	}

	public override void ExecuteModule()
	{
		ReleasePointSetBuffers();
		List<ShellScriptIoRow> inputs = ShellScriptIoTable.Parse(ReadBinaryParamOrNull(ShellScriptIoTable.InputParamKey));
		List<ShellScriptIoRow> outputs = ShellScriptIoTable.Parse(ReadBinaryParamOrNull(ShellScriptIoTable.OutputParamKey));
		outputs.RemoveAll(row => ShellScriptIoTable.IsReservedOutput(row.Name));

		string script = ReadScriptContent();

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
		// 原厂 CMyAlgorithmManager::Process @0x180016860（ShellModule.dll）：初始 this+0xd8 = 1，
		// 失败/COM 执行出错置 0，随后 VM_M_SetInt(..., "ModuStatus", 0, *(this+0xd8))；与 PyShell 同为 1=成功。
		// 此前本工具恒发 0 是错值（会被执行引擎覆盖才未暴露），现删除自写，由引擎按执行状态统一发布 1/0。
		try
		{
			ShellScriptHost.Execute(scriptType, bridge, services);
		}
		catch
		{
			// 原厂 ShellModuleCLR.ShellModule.OnProcess（ShellModuleCLR.dll 反编译 :282-289）：
			// CodeRun 失败 → ModuStatus=0 + ResultShow="执行异常" + e.Status=-536870888（NG）。
			// 本仓 NG 态由执行引擎按异常统一上报（ModuStatus 引擎发 0），这里补原厂同款 ResultShow 文本；
			// 异常照旧上抛，不吞（rule-015）。
			PublishFrameworkOutput("ResultShow", new object[] { "执行异常" });
			throw;
		}
		// 原厂 OnProcess 成功分支（:276-281）：CodeRun() 通过 → SetStringValue("ResultShow", "执行一次")。
		PublishFrameworkOutput("ResultShow", new object[] { "执行一次" });
	}

	/// <summary>
	/// 写框架端口（原厂 VM_M_SetString/SetInt 语义：ResultShow/ModuStatus 等模块自带端口）。
	/// 走与用户变量相同的固化链（PublishOutputValue → 结果快照 → 结果上报）。
	/// </summary>
	private void PublishFrameworkOutput(string portName, object[] values)
	{
		SevIO port = Outputs[portName] ?? throw new InvalidOperationException($"模块 {StrModuleName ?? GetType().Name} 缺少框架端口：{portName}");
		PublishOutputValue(port, values);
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
		object v0 = port.GetValue(ExecuteCount, 0);
		return v0;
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
	/// 取本次执行的脚本正文：ShellContent 参数优先；未下发时按原厂语义落默认模板
	/// （原厂 ShellModuleCLR.ShellModule.Init 从模块目录读 Shell.txt，:101-117；
	/// OnProcess 只编译 shellContent 并 CodeRun，不存在「未配置脚本」的报错分支）。
	/// </summary>
	private string ReadScriptContent()
	{
		string script = ShellScriptIoTable.DecodeText(ReadBinaryParamOrNull(ShellScriptIoTable.ScriptContentKey));
		if (script.Trim().Length > 0)
		{
			return script;
		}
		// 原厂每次模块 Init 都从磁盘重读 Shell.txt（可被安装目录替换）——同位保留文件优先。
		try
		{
			string shellTxt = System.IO.Path.Combine(((SunEyeVision.Controls.Interface.ISevModule)this).ModuleDir ?? string.Empty, "Shell.txt");
			if (File.Exists(shellTxt))
			{
				return File.ReadAllText(shellTxt, System.Text.Encoding.UTF8);
			}
		}
		catch (Exception ex)
		{
			SunEyeVision.Log.LogHelper.Error($"读取默认脚本 Shell.txt 失败，改用内置默认模板:{ex.Message}");
		}
		return DefaultShellContent;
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
