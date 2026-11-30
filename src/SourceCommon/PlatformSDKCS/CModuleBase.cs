using System;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 模块基类 | Module base class
/// </summary>
public abstract class CModuleBase : CVmObjectBase, IBaseTool, IDisposable, ICloneable
{
	/// <summary>
	/// CH: 模块名称 | EN: Module name
	/// </summary>
	public virtual string Name { get; set; }

	/// <summary>
	/// 构造函数 | Constructs a new instance of this class
	/// </summary>
	public CModuleBase()
	{
	}

	/// <summary>
	/// 复制构造函数 | Constructs a new instance of this class as a deep copy of the given instance
	/// </summary>
	public CModuleBase(CModuleBase cOther)
	{
	}

	/// <summary>
	/// CH: 创建一个模块的深度复制对象 | EN: Creates a deep copy of the module
	/// </summary>
	public abstract object Clone();

	/// <summary>
	/// CH: 释放模块资源 | EN: Release module resources
	/// </summary>
	public abstract void Dispose();
}
