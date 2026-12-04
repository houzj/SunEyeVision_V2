using System;

namespace VMControls.Interface;

public interface IVmDisplayObject
{
	event EventHandler ValueChanged;
}
