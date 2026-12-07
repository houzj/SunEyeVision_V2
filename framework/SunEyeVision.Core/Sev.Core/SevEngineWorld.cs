using System;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.Core;

/// <summary>
/// 引擎侧端口。对应原厂 <c>PlatformManager</c> 内部模块 IO 对象：
/// 端口声明（名、类型、是否必填、是否叶子、子项结构）与关联关系都由引擎持有，
/// 客户端只能经 <c>IMVS_GetModuInputIOInfo</c> / <c>IMVS_GetModuOutputIOInfo</c> 取到描述。
/// </summary>
internal sealed class SevEnginePort
{
	/// <summary>端口名（叶子名）。</summary>
	internal string Name { get; set; }

	/// <summary>组合端口取 Style（IMAGE/ROIBOX/...），叶子端口取 ValueType（image/int/float/string）。</summary>
	internal string TypeName { get; set; }

	/// <summary>是否必填（原厂 <c>IsForce</c>）。</summary>
	internal bool IsForce { get; set; }

	/// <summary>是否优先关联（原厂 <c>IsPrefer</c>）。</summary>
	internal bool IsPrefer { get; set; }

	/// <summary>
	/// 端口声明的扩展串（原厂 szExtraData，形如 "CanSubscribe=true;Visible=true"）。
	/// 客户端靠它还原 CanSubscribe / AutoSubscribeByOther / Visible 等可订阅标记，
	/// 调试窗口的「输入源」候选列表完全依赖这些标记，丢了会得到空列表。
	/// </summary>
	internal string ExtraData { get; set; }

	/// <summary>叶子端口无子项；组合端口按子项一一配对。</summary>
	internal List<SevEnginePort> Children { get; } = new List<SevEnginePort>();

	internal bool IsLeaf => Children.Count == 0;

	/// <summary>本输入端口关联到的输出端口；叶子端口直接指向输出叶子，组合端口由子项分别关联。</summary>
	internal SevEnginePort Relate { get; set; }

	/// <summary>就绪：必填端口必须有来源；组合端口要求子项全部就绪（与原厂 <c>GetReadyState</c> 同构）。</summary>
	internal bool Ready
	{
		get
		{
			if (!IsForce)
			{
				return true;
			}
			if (Relate != null)
			{
				return true;
			}
			if (IsLeaf)
			{
				return false;
			}
			return !Children.Any(p => p != null && !p.Ready);
		}
	}

	/// <summary>按叶子名查子端口（含自身）。</summary>
	internal SevEnginePort Find(string name)
	{
		if (string.Equals(Name, name, StringComparison.Ordinal))
		{
			return this;
		}
		foreach (SevEnginePort child in Children)
		{
			SevEnginePort found = child?.Find(name);
			if (found != null)
			{
				return found;
			}
		}
		return null;
	}
}

/// <summary>
/// 引擎侧模块。对应原厂 <c>PlatformManager</c> 的模块对象：身份、父子、端口、参数值、就绪状态都在引擎侧，
/// 客户端 <see cref="SevModule"/> 是按描述建出来的投影，不再反向作为引擎的数据源。
/// </summary>
internal sealed class SevEngineModule
{
	internal uint Id { get; set; }

	internal string Name { get; set; }

	/// <summary>模块类型名（本方中性命名，如 ImageSource / ContourMatch）。</summary>
	internal string ModuleTypeName { get; set; }

	internal uint ParentId { get; set; }

	/// <summary>1 = 流程，20 = 组，0 = 普通工具。</summary>
	internal uint ModuleType { get; set; }

	internal List<SevEnginePort> Inputs { get; } = new List<SevEnginePort>();

	internal List<SevEnginePort> Outputs { get; } = new List<SevEnginePort>();

	/// <summary>运行参数（原厂 <c>IMVS_SetParamValue</c> 写入的键值）。</summary>
	internal Dictionary<string, string> Parameters { get; } = new Dictionary<string, string>(StringComparer.Ordinal);

	/// <summary>界面参数字节（原厂 <c>IMVS_SetUIParamValueByObject</c>）。</summary>
	internal Dictionary<string, byte[]> UiParameters { get; } = new Dictionary<string, byte[]>(StringComparer.Ordinal);

	/// <summary>二进制参数（原厂 <c>IMVS_SetBinaryData</c> / <c>GetBinaryData</c>）。</summary>
	internal Dictionary<string, byte[]> BinaryParameters { get; } = new Dictionary<string, byte[]>(StringComparer.Ordinal);

	internal bool? Ready { get; set; }

	/// <summary>是否被屏蔽（原厂 IMVS_ShieldProcess 的屏蔽位）。</summary>
	internal bool Forbidden { get; set; }

	/// <summary>按输入端口集合聚合就绪（原厂 <c>ReflashReadyState</c> 的判据）。</summary>
	internal bool InputsReady => !Inputs.Any(p => p != null && !p.Ready);

	internal SevEnginePort FindPort(string name, bool isInput)
	{
		List<SevEnginePort> ports = isInput ? Inputs : Outputs;
		foreach (SevEnginePort port in ports)
		{
			SevEnginePort found = port?.Find(name);
			if (found != null)
			{
				return found;
			}
		}
		return null;
	}

	/// <summary>按类型取第一个端口（组合端口比 TypeName，叶子端口比 ValueType）。</summary>
	internal SevEnginePort FindPortByType(string typeName, bool isInput)
	{
		List<SevEnginePort> ports = isInput ? Inputs : Outputs;
		foreach (SevEnginePort port in ports)
		{
			if (port != null && string.Equals(port.TypeName, typeName, StringComparison.Ordinal))
			{
				return port;
			}
		}
		return null;
	}
}

/// <summary>
/// 引擎侧世界。对应原厂 <c>PlatformManager</c> 的模块表与连接表：这是唯一真源，
/// 客户端对象图（<see cref="SevSolution"/>）由这里的描述投影而来，不再与引擎共用同一批对象。
/// </summary>
internal sealed class SevEngineWorld
{
	private readonly object _sync = new object();

	private readonly Dictionary<uint, SevEngineModule> _modules = new Dictionary<uint, SevEngineModule>();

	/// <summary>正在构造的模块 ID（构造期参数表还没有归属模块，先挂在这里）。</summary>
	private readonly HashSet<uint> _constructing = new HashSet<uint>();

	/// <summary>构造期界面参数/二进制参数暂存（模块登记进引擎表时并入）。</summary>
	private readonly Dictionary<uint, Dictionary<string, byte[]>> _pendingUiParams =
		new Dictionary<uint, Dictionary<string, byte[]>>();

	private readonly Dictionary<uint, Dictionary<string, byte[]>> _pendingBinaryParams =
		new Dictionary<uint, Dictionary<string, byte[]>>();

	private readonly List<(uint Pre, uint Next)> _edges = new List<(uint, uint)>();

	private uint _nextModuleId;

	private uint _nextProcedureId = 10000u;

	private uint _nextGroupId = 21000u;

	internal static SevEngineWorld Instance { get; } = new SevEngineWorld();

	internal IReadOnlyDictionary<uint, SevEngineModule> Modules => _modules;

	internal IReadOnlyList<(uint Pre, uint Next)> Edges => _edges;

	/// <summary>分配普通模块 ID：原厂模块走方案级单池，从 0 起、按空洞补齐。</summary>
	internal uint NextModuleId()
	{
		lock (_sync)
		{
			for (uint id = 0u; id <= 9999u; id++)
			{
				if (!_modules.ContainsKey(id))
				{
					_nextModuleId = id;
					return id;
				}
			}
			throw new InvalidOperationException("模块数量已达上限 10000");
		}
	}

	internal uint NextProcedureId()
	{
		lock (_sync)
		{
			for (uint id = 10000u; id <= 10999u; id++)
			{
				if (!_modules.ContainsKey(id))
				{
					_nextProcedureId = id;
					return id;
				}
			}
			throw new InvalidOperationException("流程数量已达上限 1000");
		}
	}

	internal uint NextGroupId()
	{
		lock (_sync)
		{
			for (uint id = 21000u; id <= 21999u; id++)
			{
				if (!_modules.ContainsKey(id))
				{
					_nextGroupId = id;
					return id;
				}
			}
			throw new InvalidOperationException("组数量已达上限 1000");
		}
	}

	/// <summary>
	/// 取全局模块 ID：原厂每个全局模块有固定 ID（不按创建顺序分配），调用方按模块名给出期望值。
	/// 证据：原厂 <c>VM.GlobalScript.Methods/PlatformSdkFunction.cs:25-31</c> 声明
	/// <c>uGlobalScriptModuleID = 13000</c>（全局变量）、<c>uGlobalCommModuleID = 11000</c>（通信）；
	/// <c>TitleMenueItemData.LightSet</c> 按 14000 取控制器模块；vm-full.sol 的 ModuleBase 实测
	/// <c>Index=13000 Type=5 GlobalVariableModule</c>。期望值已被占用或未登记时，从 15000 起按空洞补。
	/// </summary>
	internal uint EnsureGlobalModuleId(uint preferredId)
	{
		lock (_sync)
		{
			if (preferredId != 0u && !_modules.ContainsKey(preferredId))
			{
				return preferredId;
			}
			for (uint id = 15000u; id <= 15999u; id++)
			{
				if (!_modules.ContainsKey(id))
				{
					return id;
				}
			}
			throw new InvalidOperationException("全局模块数量已达上限 1000");
		}
	}

	/// <summary>
	/// 按模块类型名找方案根下的全局模块（原厂一个方案只有一份全局变量/相机/通信模块）。
	/// 找不到返回 null。
	/// </summary>
	internal SevEngineModule FindRootModule(string moduleTypeName)
	{
		if (string.IsNullOrEmpty(moduleTypeName))
		{
			return null;
		}
		lock (_sync)
		{
			foreach (SevEngineModule module in _modules.Values)
			{
				if (module.ParentId == 0u && string.Equals(module.ModuleTypeName, moduleTypeName, StringComparison.Ordinal))
				{
					return module;
				}
			}
			return null;
		}
	}

	internal SevEngineModule Get(uint id)
	{
		lock (_sync)
		{
			_modules.TryGetValue(id, out SevEngineModule module);
			return module;
		}
	}

	internal SevEngineModule Add(uint id, string name, string moduleTypeName, uint parentId, uint moduleType)
	{
		lock (_sync)
		{
			SevEngineModule module = new SevEngineModule
			{
				Id = id,
				Name = name,
				ModuleTypeName = moduleTypeName,
				ParentId = parentId,
				ModuleType = moduleType
			};
			_modules[id] = module;
			// 构造期写入的参数并入模块表（模块构造可能早于登记，也可能晚于登记）。
			if (_pendingUiParams.TryGetValue(id, out Dictionary<string, byte[]> pendingUi))
			{
				foreach (KeyValuePair<string, byte[]> pair in pendingUi)
				{
					module.UiParameters[pair.Key] = pair.Value;
				}
				_pendingUiParams.Remove(id);
			}
			if (_pendingBinaryParams.TryGetValue(id, out Dictionary<string, byte[]> pendingBinary))
			{
				foreach (KeyValuePair<string, byte[]> pair in pendingBinary)
				{
					module.BinaryParameters[pair.Key] = pair.Value;
				}
				_pendingBinaryParams.Remove(id);
			}
			return module;
		}
	}

	/// <summary>标记模块进入构造期：此时参数表还没有归属模块，写入按 ID 暂存。</summary>
	internal void BeginConstruct(uint id)
	{
		lock (_sync)
		{
			_constructing.Add(id);
		}
	}

	internal void EndConstruct(uint id)
	{
		lock (_sync)
		{
			_constructing.Remove(id);
		}
	}

	internal bool IsConstructing(uint id)
	{
		lock (_sync)
		{
			return _constructing.Contains(id);
		}
	}

	/// <summary>
	/// 按包内声明把端口装进引擎侧模块。原厂由模块原生化从同一份 XML 读 IO，
	/// 客户端只能经平台接口取到描述；本方把这段解析放到引擎侧，客户端不再充当端口真源。
	/// </summary>
	internal static void FillPorts(SevEngineModule module, string moduleDir)
	{
		if (module == null || string.IsNullOrEmpty(moduleDir))
		{
			return;
		}
		FillPorts(module.Inputs, SevModuleDeclaration.GetPorts(moduleDir, 1));
		FillPorts(module.Outputs, SevModuleDeclaration.GetPorts(moduleDir, 2));
	}

	private static void FillPorts(List<SevEnginePort> target, IList<SunEyeVision.PlatformSDKCS.SevModuleIoPort> source)
	{
		if (source == null)
		{
			return;
		}
		foreach (SunEyeVision.PlatformSDKCS.SevModuleIoPort item in source)
		{
			SevEnginePort port = new SevEnginePort
			{
				Name = item.Name,
				TypeName = item.TypeName,
				IsForce = item.IsForce,
				IsPrefer = item.IsPrefer,
				ExtraData = item.ExtraData
			};
			FillPorts(port.Children, item.Children);
			target.Add(port);
		}
	}

	internal bool Remove(uint id)
	{
		lock (_sync)
		{
			if (!_modules.TryGetValue(id, out SevEngineModule module))
			{
				return false;
			}
			// 递归移除子节点与相关边（原厂删模块会连带子树与连线）。
			List<uint> children = _modules.Values.Where(p => p.ParentId == id).Select(p => p.Id).ToList();
			foreach (uint child in children)
			{
				Remove(child);
			}
			_edges.RemoveAll(e => e.Pre == id || e.Next == id);
			_modules.Remove(id);
			return true;
		}
	}

	/// <summary>取直接子节点（按 ID 排序，与原厂 <c>GetFirstLayerModuleTree</c> 顺序一致）。</summary>
	internal List<SevEngineModule> Children(uint parentId)
	{
		lock (_sync)
		{
			List<SevEngineModule> result = _modules.Values.Where(p => p.ParentId == parentId).ToList();
			result.Sort((a, b) => a.Id.CompareTo(b.Id));
			return result;
		}
	}

	internal void Connect(uint preId, uint nextId)
	{
		lock (_sync)
		{
			if (!_edges.Contains((preId, nextId)))
			{
				_edges.Add((preId, nextId));
			}
			SevEngineModule pre = Get(preId);
			SevEngineModule next = Get(nextId);
			if (pre == null || next == null)
			{
				return;
			}
			// 原厂由服务端在连线时按端口类型配对：这里对目标每个必填/优先输入，
			// 从源模块输出里取同类型端口建立关联（组合端口按子项一一配对）。
			foreach (SevEnginePort input in next.Inputs)
			{
				if (input == null || input.Relate != null)
				{
					continue;
				}
				if (!input.IsForce && !input.IsPrefer)
				{
					continue;
				}
				SevEnginePort output = pre.FindPortByType(input.TypeName, isInput: false);
				if (output == null)
				{
					continue;
				}
				RelatePort(input, output);
			}
			RefreshReady(next);
		}
	}

	/// <summary>
	/// 按订阅表记录的端口名精确关联（原厂订阅行本身就是叶子端口对：InImage ← Image、
	/// InImageWidth ← Width 等）。同名多个端口时不会互相串，命不中不猜。
	/// </summary>
	internal bool RelatePorts(uint preId, string pubPort, uint nextId, string subPort)
	{
		if (string.IsNullOrEmpty(pubPort) || string.IsNullOrEmpty(subPort))
		{
			return false;
		}
		lock (_sync)
		{
			SevEngineModule pre = Get(preId);
			SevEngineModule next = Get(nextId);
			SevEnginePort input = next?.FindPort(subPort, isInput: true);
			SevEnginePort output = pre?.FindPort(pubPort, isInput: false);
			if (input == null || output == null)
			{
				return false;
			}
			RelatePort(input, output);
			RefreshReady(next);
			return input.Relate != null;
		}
	}

	internal void Disconnect(uint preId, uint nextId)
	{
		lock (_sync)
		{
			_edges.RemoveAll(e => e.Pre == preId && e.Next == nextId);
			SevEngineModule next = Get(nextId);
			if (next == null)
			{
				return;
			}
			foreach (SevEnginePort input in next.Inputs)
			{
				ClearRelate(input);
			}
			RefreshReady(next);
		}
	}

	/// <summary>组合端口逐子项配对，叶子端口直接关联；与原厂 <c>VmIO.RelateIO</c> 的组合分支一致。</summary>
	internal static void RelatePort(SevEnginePort input, SevEnginePort output)
	{
		if (input == null)
		{
			return;
		}
		if (input.IsLeaf)
		{
			input.Relate = output != null && output.IsLeaf ? output : null;
			return;
		}
		if (output == null || input.Children.Count != output.Children.Count)
		{
			return;
		}
		for (int i = 0; i < input.Children.Count; i++)
		{
			RelatePort(input.Children[i], output.Children[i]);
		}
	}

	internal static void ClearRelate(SevEnginePort port)
	{
		if (port == null)
		{
			return;
		}
		port.Relate = null;
		foreach (SevEnginePort child in port.Children)
		{
			ClearRelate(child);
		}
	}

	/// <summary>重算模块就绪（原厂 <c>ReFlashReadyState</c>）。</summary>
	internal static bool RefreshReady(SevEngineModule module)
	{
		if (module == null)
		{
			return false;
		}
		module.Ready = module.InputsReady;
		return module.Ready.Value;
	}

	private static readonly Dictionary<string, string> EmptyStringTable = new Dictionary<string, string>();

	private static readonly Dictionary<string, byte[]> EmptyByteTable = new Dictionary<string, byte[]>();

	/// <summary>运行参数表（原厂服务端的「参数名 → 值字符串」）。</summary>
	internal IDictionary<string, string> Params(uint id)
	{
		SevEngineModule module = Get(id);
		return module == null ? EmptyStringTable : module.Parameters;
	}

	/// <summary>界面参数表（原厂服务端的 key → 字节块）。</summary>
	internal IDictionary<string, byte[]> UiParams(uint id)
	{
		SevEngineModule module = Get(id);
		if (module != null)
		{
			return module.UiParameters;
		}
		lock (_sync)
		{
			return PendingTable(_pendingUiParams, id);
		}
	}

	/// <summary>二进制参数表。</summary>
	internal IDictionary<string, byte[]> BinaryParams(uint id)
	{
		SevEngineModule module = Get(id);
		if (module != null)
		{
			return module.BinaryParameters;
		}
		lock (_sync)
		{
			return PendingTable(_pendingBinaryParams, id);
		}
	}

	private static Dictionary<string, byte[]> PendingTable(
		Dictionary<uint, Dictionary<string, byte[]>> tables, uint id)
	{
		if (!tables.TryGetValue(id, out Dictionary<string, byte[]> values))
		{
			values = new Dictionary<string, byte[]>();
			tables[id] = values;
		}
		return values;
	}

	internal void SetParameter(uint moduleId, string key, string value)
	{
		SevEngineModule module = Get(moduleId);
		if (module == null || key == null)
		{
			return;
		}
		module.Parameters[key] = value;
	}

	internal string GetParameter(uint moduleId, string key)
	{
		SevEngineModule module = Get(moduleId);
		if (module == null || key == null)
		{
			return null;
		}
		module.Parameters.TryGetValue(key, out string value);
		return value;
	}

	/// <summary>清空整个世界（打开新方案时由加载器调用）。</summary>
	internal void Reset()
	{
		lock (_sync)
		{
			_modules.Clear();
			_edges.Clear();
		}
	}
}
