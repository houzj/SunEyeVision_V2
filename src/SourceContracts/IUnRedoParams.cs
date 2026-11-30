using System;
using System.Linq.Expressions;

namespace SunEyeVision.SourceContracts;

public interface IUnRedoParams
{
	object Dispatcher { get; set; }

	Expression<Action> RecoverCallBack { get; set; }
}
