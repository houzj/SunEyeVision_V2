using System.Collections.Generic;

namespace SunEyeVision.GlobalScript.Support;

public class GlobalScriptDataContext
{
	private string _globalScriptContent;

	private bool _isEnablePassword = false;

	private string _globalScriptPassword = string.Empty;

	private string _globalScriptComplieResult;

	private string _globalScriptDefault;

	private bool _isComplieOK = false;

	private bool _isComplieFinish = false;

	private object _lock = new object();

	private List<ShellRefrences> _globalScriptRefences = new List<ShellRefrences>();

	public string GlobalScriptContent
	{
		get
		{
			return _globalScriptContent;
		}
		set
		{
			lock (_lock)
			{
				_globalScriptContent = value;
			}
		}
	}

	public bool IsEnablePassword
	{
		get
		{
			return _isEnablePassword;
		}
		set
		{
			_isEnablePassword = value;
		}
	}

	public bool IsComplieOK
	{
		get
		{
			return _isComplieOK;
		}
		set
		{
			_isComplieOK = value;
		}
	}

	public bool IsComplieFinish
	{
		get
		{
			return _isComplieFinish;
		}
		set
		{
			_isComplieFinish = value;
		}
	}

	public string GlobalScriptPassword
	{
		get
		{
			return _globalScriptPassword;
		}
		set
		{
			_globalScriptPassword = value;
		}
	}

	public string GlobalScriptComplieResult
	{
		get
		{
			return _globalScriptComplieResult;
		}
		set
		{
			_globalScriptComplieResult = value;
		}
	}

	public string GlobalScriptDefault
	{
		get
		{
			return _globalScriptDefault;
		}
		set
		{
			_globalScriptDefault = value;
		}
	}

	public List<ShellRefrences> GlobalScriptRefences
	{
		get
		{
			return _globalScriptRefences;
		}
		set
		{
			if (_globalScriptRefences == null)
			{
				_globalScriptRefences = new List<ShellRefrences>();
			}
			if (value != null)
			{
				_globalScriptRefences.Clear();
				_globalScriptRefences.AddRange(value);
			}
		}
	}
}
