using System;
using System.Linq.Expressions;

namespace SunEyeVision.Controls.Interface;

public interface IUnRedoParams
{
	object Dispatcher { get; set; }

	Expression<Action> RecoverCallBack { get; set; }
}
