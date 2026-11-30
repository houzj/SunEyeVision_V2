using System;

namespace VM.PlatformSDKCS;

public abstract class CModuleBase : CVmObjectBase, IBaseTool, IDisposable, ICloneable
{
	public virtual string Name { get; set; }

	public CModuleBase()
	{
	}

	public CModuleBase(CModuleBase cOther)
	{
	}

	public abstract object Clone();

	public abstract void Dispose();
}
