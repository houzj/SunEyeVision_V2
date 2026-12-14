using System;
using System.Collections.Generic;

namespace SunEyeVision.ModuleFrame;

/// <summary>
/// 模块结果字段对象（原厂 <c>vm::FieldResult</c>）与按需取用池。
///
/// 本仓挂载点：<c>SunEyeVision.Core/Sev.Core/SevExecutionEngine.cs:BuildResultRecord</c>
/// 每轮结果从本池按需取字段，字段对象承载原厂名字/类型标志后交给结果项构造。
///
/// 原厂职责：模块结果不是一次性把全部字段铺开，而是由 <c>CSingleModuleRst::NewFieldResult</c>
/// 从模块自带的字段池里<b>按需</b>取出一个 FieldResult；池内还有可用对象就复用，
/// 不够才扩容并新建。取出的字段对象再按需挂子字段、写字段名/类型标志。
///
/// 逐条原厂证据（只按证据迁移，未自研简化）：
/// <list type="bullet">
/// <item>字段对象本体：<c>02749_1800fa070_FUN_1800fa070.c:5-9</c> —— 构造时写
/// <c>std::_Func_base&lt;vm::FieldResult*&gt;::vftable</c>，析构按实参决定 <c>operator_delete</c>。</item>
/// <item>NewFieldResult 入口：<c>02743_1800f9c80_FUN_1800f9c80.c:9-18</c> ——
/// 从 <c>param_1+0x138</c> 指向的池取字段；取到空则记日志 "alloc field result fail" 并返回空。</item>
/// <item>按需取用/扩容：<c>00179_180007510_FUN_180007510.c:9-26</c> —— 池指针在
/// <c>+0x48</c>、当前下标在 <c>+0x40</c>、容量在池首 <c>*(+0x48)</c>；
/// 下标小于容量时直接复用 <c>池[8+下标*8]</c> 并递增下标；否则先
/// <c>FUN_1801a3ee0(+0x38, +0x44+1)</c> 扩容，再 <c>FUN_18000f560()</c> 新建并写回池、递增下标。</item>
/// <item>构造固化（pointset 字段）：<c>02738_1800f8ac0_FUN_1800f8ac0.c:40-49</c> ——
/// 取到字段后把 <c>+0x10</c> 的标志 <c>| 1</c>，再用 <c>FUN_18003fca0</c> 把名字写成 "pointset"。</item>
/// <item>字段名/类型标志写入：<c>01060_18003fca0_FUN_18003fca0.c:14-35</c> ——
/// <c>+0x10</c> 标志 <c>| 2</c>，名字串写到 <c>+0x20</c> 的 string（SSO 用 DAT_1802b15e8，否则 FUN_180006470 拷贝）。</item>
/// <item>子字段按值逐个建并追加：<c>02738_1800f8ac0_FUN_1800f8ac0.c:50-61</c> ——
/// 循环每个值，从字段的 <c>+0x28</c> 子池经 <c>FUN_18000ddc0</c> 取一个子字段；
/// <c>:69-72</c> 复用已有子字段或用 <c>FUN_180006470</c> 把新值追加进去。</item>
/// </list>
/// </summary>
internal sealed class SevFieldResult
{
	/// <summary>字段标志（原厂对象 +0x10；02738_1800f8ac0:41 的 <c>|1</c> 与 01060_18003fca0:15 的 <c>|2</c>）。</summary>
	internal uint Flags;

	/// <summary>字段名（原厂对象 +0x20 的 string，由 FUN_18003fca0 写入；01060_18003fca0:24-31）。</summary>
	internal string Name;

	/// <summary>子字段池（原厂对象 +0x28；02738_1800f8ac0:52,58）。</summary>
	private readonly SevFieldResultPool _childPool = new SevFieldResultPool();

	/// <summary>已挂接的子字段（原厂对象 +0x30 计数 / +0x38 数组；02738_1800f8ac0:59-61,69-70）。</summary>
	internal readonly List<SevFieldResult> Fields = new List<SevFieldResult>();

	/// <summary>
	/// 把字段名固化为原厂写入值（原厂 <c>FUN_18003fca0</c>，01060_18003fca0:14-31）。
	/// 原厂此处同时把 <c>+0x10</c> 标志 <c>| 2</c>（:15），本实现保持一致。
	/// </summary>
	internal void SetName(string name)
	{
		Flags |= 2u;
		Name = name;
	}

	/// <summary>
	/// 固化为 pointset 字段：标志置位 + 名字 "pointset"（02738_1800f8ac0:41,49）。
	/// </summary>
	internal void MarkPointSet()
	{
		Flags |= 1u;
		SetName("pointset");
	}

	/// <summary>
	/// 按需取一个子字段并挂到本字段（原厂 02738_1800f8ac0:58-61 取子字段，:69-72 追加）。
	/// </summary>
	/// <returns>取到的子字段；池分配失败时返回 null（原厂 02743_1800f9c80:10-17 的空返回分支）。</returns>
	internal SevFieldResult AcquireField()
	{
		SevFieldResult child = _childPool.Acquire();
		if (child != null)
		{
			Fields.Add(child);
		}
		return child;
	}
}

/// <summary>
/// 字段对象按需取用池（原厂 <c>CSingleModuleRst</c> <c>+0x138</c> 池以及字段自身 <c>+0x28</c> 子池，
/// 两者都经同一个 <c>FUN_180007510</c> 取用逻辑）。
/// </summary>
internal sealed class SevFieldResultPool
{
	// 原厂对象布局见 00179_180007510_FUN_180007510.c:9-26：
	//   +0x38 扩容器；+0x40 当前下标；+0x44 扩容基准；+0x48 指向池数组的指针，池数组首元素是容量。
	private readonly List<SevFieldResult> _items = new List<SevFieldResult>();
	private int _index;

	/// <summary>
	/// 按原厂顺序取一个字段：先复用池中未用对象，池满才扩容并新建（00179_180007510:9-26）。
	/// </summary>
	internal SevFieldResult Acquire()
	{
		if (_index < _items.Count)
		{
			// 原厂 00179_180007510:12-15：下标小于容量时复用池内对象，随后递增下标。
			SevFieldResult reused = _items[_index];
			_index++;
			return reused;
		}

		// 原厂 00179_180007510:19-25：先扩容，再 FUN_18000f560 新建、写回池、递增下标。
		SevFieldResult created = new SevFieldResult();
		_items.Add(created);
		_index++;
		return created;
	}
}
