using System;

namespace SunEyeVision.Framework.Container.Events;

public abstract class NamedEventArgs : EventArgs
{
	private string _name;

	public virtual string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	protected NamedEventArgs()
	{
	}

	protected NamedEventArgs(string name)
	{
		_name = name;
	}
}
