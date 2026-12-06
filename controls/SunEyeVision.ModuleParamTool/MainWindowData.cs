using System.Collections.ObjectModel;

namespace SunEyeVision.ModuleParamTool;

public class MainWindowData : NotifyPropertyChanged
{
	private static MainWindowData _instance;

	private ObservableCollection<SevIoTreeNode> inputTree;

	private ObservableCollection<SevIoTreeNode> outputTree;

	private ObservableCollection<SevModuleTreeNode> _ModuleTree;

	private ObservableCollection<Procedure> _Procedures;

	private ObservableCollection<Module> _Modules;

	private ObservableCollection<ModuleParam> _InputParams;

	private ObservableCollection<ModuleParam> _OutputParams;

	private ObservableCollection<ModuleParam> _OtherParams;

	public static MainWindowData Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new MainWindowData();
			}
			return _instance;
		}
	}

	public ObservableCollection<SevIoTreeNode> InputTree
	{
		get
		{
			if (inputTree == null)
			{
				inputTree = new ObservableCollection<SevIoTreeNode>();
			}
			return inputTree;
		}
		set
		{
			inputTree = value;
			OnPropertyChanged("InputTree");
		}
	}

	public ObservableCollection<SevIoTreeNode> OutputTree
	{
		get
		{
			if (outputTree == null)
			{
				outputTree = new ObservableCollection<SevIoTreeNode>();
			}
			return outputTree;
		}
		set
		{
			outputTree = value;
			OnPropertyChanged("OutputTree");
		}
	}

	public ObservableCollection<SevModuleTreeNode> ModuleTree
	{
		get
		{
			if (_ModuleTree == null)
			{
				_ModuleTree = new ObservableCollection<SevModuleTreeNode>();
			}
			return _ModuleTree;
		}
		set
		{
			_ModuleTree = value;
		}
	}

	public ObservableCollection<Procedure> Procedures
	{
		get
		{
			if (_Procedures == null)
			{
				_Procedures = new ObservableCollection<Procedure>();
			}
			return _Procedures;
		}
		set
		{
			_Procedures = value;
		}
	}

	public ObservableCollection<Module> Modules
	{
		get
		{
			if (_Modules == null)
			{
				_Modules = new ObservableCollection<Module>();
			}
			return _Modules;
		}
		set
		{
			_Modules = value;
		}
	}

	public ObservableCollection<ModuleParam> InputParams
	{
		get
		{
			if (_InputParams == null)
			{
				_InputParams = new ObservableCollection<ModuleParam>();
			}
			return _InputParams;
		}
		set
		{
			_InputParams = value;
		}
	}

	public ObservableCollection<ModuleParam> OutputParams
	{
		get
		{
			if (_OutputParams == null)
			{
				_OutputParams = new ObservableCollection<ModuleParam>();
			}
			return _OutputParams;
		}
		set
		{
			_OutputParams = value;
		}
	}

	public ObservableCollection<ModuleParam> OtherParams
	{
		get
		{
			if (_OtherParams == null)
			{
				_OtherParams = new ObservableCollection<ModuleParam>();
			}
			return _OtherParams;
		}
		set
		{
			_OtherParams = value;
		}
	}

	public void ClearData()
	{
		InputTree.Clear();
		OutputTree.Clear();
		ModuleTree.Clear();
		Procedures.Clear();
		Modules.Clear();
	}
}
