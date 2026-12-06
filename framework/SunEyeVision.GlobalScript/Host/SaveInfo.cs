using System;
using System.Collections.Generic;

namespace SunEyeVision.GlobalScript.Support;

[Serializable]
public class SaveInfo
{
	private string _version = "V3.4.0";

	public string Version
	{
		get
		{
			return _version;
		}
		set
		{
			_version = value;
		}
	}

	public string ScriptPassword { get; set; }

	public string ScriptContent { get; set; }

	public List<ShellRefrences> ScriptRefences { get; set; }
}
