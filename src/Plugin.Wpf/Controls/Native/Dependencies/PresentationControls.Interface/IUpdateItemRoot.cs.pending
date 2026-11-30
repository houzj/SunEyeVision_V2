using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.Interface;

public interface IUpdateItemRoot
{
	void UpdateRootItem(string key);

	void UpdatDynamicIO(string name);

	void UpdateRunParamBind(string fullName, Dictionary<object, object> moduleMap);

	void DeleteRunParamBind(object module, object curModule, Expression<Action<object>> expression);

	void UpdateSingleParamBind(object oldModule, object newModule);

	IList<ISubParam> GetAllRunParamBind(string moduleName);

	void UpdateRunParamStatus(IList<string> comNames);

	void UpdateRunParamSubscribe(string paramName, string newSubscribe);
}
