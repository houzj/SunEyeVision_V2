using System;
using SunEyeVision.AppInterface;

namespace SunEyeVision.Frontend.Base.Interface;

public interface IProject
{
	string strCurrentSolutionFileName { get; set; }

	bool NeedShowSaveNotice { get; set; }

	bool IsSingleRunEnable { get; }

	event EventHandler OnPreSaveProject;

	event EventHandler OnPreLoadProject;

	event EventHandler OnLoadSucceed;

	event EventHandler OnLoadFailed;

	event SolutionEventHandler OnSaveFinish;

	bool GetRunnable();
}
