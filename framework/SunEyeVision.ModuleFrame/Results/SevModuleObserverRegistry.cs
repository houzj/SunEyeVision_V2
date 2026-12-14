using System;
using System.Collections.Generic;

namespace SunEyeVision.ModuleFrame;

/// <summary>
/// 模块删除监听者接口（原厂监听者虚表 <c>vtable + 0x18</c> 的回调）。
///
/// 原厂证据：<c>03024_18010ad10_FUN_18010ad10.c:133-142</c> ——
/// <c>CTopoDataMgr::DeleteModule</c> 从监听者表 <c>+0x100</c> 遍历到 <c>+0x108</c>，
/// 对每个非空监听者执行 <c>(**(code **)(*plVar4 + 0x18))(plVar4, param_2)</c>，
/// 其中 <c>param_2</c> 就是被删除的模块 ID。
/// </summary>
internal interface ISevModuleDeleteObserver
{
	/// <summary>被删除的模块 ID（原厂回调第二个实参 <c>param_2</c>）。</summary>
	void OnModuleDeleted(uint moduleId);
}

/// <summary>
/// 模块删除监听者注册表（原厂 <c>CTopoDataMgr</c> 监听者表 <c>+0x100 .. +0x108</c> 的托管等价物）。
///
/// 原厂职责（逐条对表，未自研简化）：
/// <list type="bullet">
/// <item>监听者表是 <c>CTopoDataMgr</c> 内一段连续的指针数组，起止地址分别存于
/// <c>+0x100</c>（begin）与 <c>+0x108</c>（end）；<c>03024_18010ad10:133-134</c>。</item>
/// <item>删除流程在从模块表、连线表移除节点之后遍历该表（<c>03024_18010ad10:130-132</c>
/// 先做 RemoveNodeConnection / 删除各表项，<c>:133-142</c> 再通知监听者）。</item>
/// <item>遍历时跳过空项（<c>plVar4 != 0</c>），逐个以模块 ID 调用虚表 <c>+0x18</c>
/// （<c>03024_18010ad10:136-139</c>）。</item>
/// <item>通知发生在 <c>CTopoDataMgr</c> 的互斥锁保护区间内
/// （<c>03024_18010ad10:33</c> 加锁、<c>:173</c> 解锁，通知循环 <c>:133-142</c> 在两者之间），
/// 因此本实现在 <see cref="NotifyModuleDeleted"/> 中于同一把锁内回调。</item>
/// </list>
///
/// 注册入口证据（已补证）：<c>03066_180113260_FUN_180113260.c:12-39</c> ——
/// 该函数在 <c>+0x118</c> 互斥锁内把 observer 指针写入 <c>+0x100</c> 向量、
/// 推进 <c>+0x108</c> 结束指针（<c>:16-38</c>），即 <c>Register</c> 的原厂对应物。
/// 调用者（原厂监听者单例的构造处）：<c>01495_18007cb00_FUN_18007cb00.c:28</c>
/// （<c>CCustomOutputMapping</c>）、<c>01599_180083100_FUN_180083100.c:26</c>
/// （<c>CFrameRuntimeInfo</c>）、<c>01791_180093940_FUN_180093940.c:21</c>
/// （<c>CGlobalVarBindingHandler</c>）。它们与删除通知的 <c>+0x18</c> 回调同属一张表。
/// <c>03024</c> 本身只消费表，故这里以原厂注册函数为准实现 <c>Register</c>；
/// <c>Unregister</c> 未见独立原生函数，按同一向量的逆操作装配，不引入通知语义。
/// </summary>
internal static class SevModuleObserverRegistry
{
	private static readonly object SyncRoot = new object();

	/// <summary>监听者表（原厂 <c>+0x100 .. +0x108</c> 的指针数组）。</summary>
	private static readonly List<ISevModuleDeleteObserver> Observers = new List<ISevModuleDeleteObserver>();

	/// <summary>
	/// 登记一个监听者。对应原厂监听者表新增一项（装配入口，无独立原生函数证据，见类注释「证据边界」）。
	/// </summary>
	internal static void Register(ISevModuleDeleteObserver observer)
	{
		if (observer == null)
		{
			return;
		}
		lock (SyncRoot)
		{
			if (!Observers.Contains(observer))
			{
				Observers.Add(observer);
			}
		}
	}

	/// <summary>
	/// 注销一个监听者。对应原厂监听者表删除一项（装配入口，无独立原生函数证据，见类注释「证据边界」）。
	/// </summary>
	internal static void Unregister(ISevModuleDeleteObserver observer)
	{
		if (observer == null)
		{
			return;
		}
		lock (SyncRoot)
		{
			Observers.Remove(observer);
		}
	}

	/// <summary>
	/// 通知所有监听者某模块已被删除。逐语义对应
	/// <c>CTopoDataMgr::DeleteModule</c> 的监听者表遍历
	/// （<c>03024_18010ad10:133-142</c>：begin/end 遍历、跳过空项、以模块 ID 调虚表 <c>+0x18</c>）。
	/// </summary>
	/// <remarks>
	/// 与原厂一致，本方法在锁内逐个回调（原厂 03024:33 加锁 .. :173 解锁，通知循环居中）。
	/// 监听者实现不得在本回调中再次调用本注册表，以免重入死锁——这是原厂同一把锁的固有约束。
	/// </remarks>
	internal static void NotifyModuleDeleted(uint moduleId)
	{
		lock (SyncRoot)
		{
			foreach (ISevModuleDeleteObserver observer in Observers)
			{
				// 原厂 03024:137 的 plVar4 != 0 判空；托管 List 不含 null，这里仍显式防御。
				if (observer != null)
				{
					// 原厂 03024:138 的 (**(code **)(*plVar4 + 0x18))(plVar4, param_2)。
					observer.OnModuleDeleted(moduleId);
				}
			}
		}
	}
}
