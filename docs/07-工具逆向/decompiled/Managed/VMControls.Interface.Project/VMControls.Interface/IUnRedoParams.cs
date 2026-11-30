using System;
using System.Linq.Expressions;

namespace VMControls.Interface;

public interface IUnRedoParams
{
	object Dispatcher { get; set; }

	Expression<Action> RecoverCallBack { get; set; }
}
