using System.ComponentModel;
using SunEyeVision.SourceCommon.GateWay.BaseXml;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class ModuleTagInfo : BaseNode, INotifyPropertyChanged
{
	public string HashCode;

	public int _nNodeID = -1;

	public int _nParentNodeID = -1;

	public string strModuleName;

	public string m_strDisplayName = "";

	private bool _IsSaveTabXml = true;

	public int nNodeID
	{
		get
		{
			return _nNodeID;
		}
		set
		{
			if (_nNodeID != value)
			{
				_nNodeID = value;
			}
		}
	}

	public int nParentNodeID
	{
		get
		{
			return _nParentNodeID;
		}
		set
		{
			if (_nParentNodeID != value)
			{
				_nParentNodeID = value;
			}
		}
	}

	public bool IsSaveTabXml
	{
		get
		{
			return _IsSaveTabXml;
		}
		set
		{
			if (_IsSaveTabXml != value)
			{
				_IsSaveTabXml = value;
			}
		}
	}

	public virtual AlgorithmTabRoot AlgorithmItems { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public string GetDataPath()
	{
		return "Module " + nNodeID;
	}
}
