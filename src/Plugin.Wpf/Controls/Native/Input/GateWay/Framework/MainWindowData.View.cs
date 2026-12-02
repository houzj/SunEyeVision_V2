using System.Windows.Input;
using SunEyeVision.SourceCommon.Mvvm.Commands;
using SunEyeVision.SourceContracts;
using SunEyeVision.SourceModel.Model;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

/// <summary>
/// 主窗口数据：原厂契约部分。
/// <para>
/// 原厂主窗口（<c>HostShell/Main/VisionMasterMain/MainWindow.xaml:26-33</c>）把 <c>VmMainViewConfigControl</c>
/// 绑到 <c>SelectedModule</c>、<c>IsParamsEditState</c>、<c>IsLockWorkArea</c>、<c>IsOpenParams</c>、<c>ZoomIndex</c>，
/// 并接 <c>SectionChanged → SelectionChangedCommand</c>；<c>MainViewControl</c> 另需 <c>Solution</c>、
/// <c>SelectedItem</c>、<c>IsLoadingFlag</c>、<c>LogData</c>、<c>IsLogFold</c>。本文件只补这些契约成员，
/// 不改 <see cref="MainWindowData"/> 原有的菜单与命令职责。
/// </para>
/// </summary>
public partial class MainWindowData
{
    private IVmModule _selectedModule;
    private object _selectedItem;
    private double _zoomIndex = 1.0;
    private bool _isLockWorkArea;
    private bool _isOpenParams;
    private bool _isParamsEditState = true;
    private bool _isLoadingFlag;
    private bool _isLogFold;
    private bool _isSdkMode;
    private object _logData;
    private string _currentLogContent;
    private string _currentLogTime;
    private string _currentLogType;
    private ICommand _selectionChangedCommand;
    private ICommand _logCommand;
    private ICommand _logTypeCommand;

    /// <summary>方案根：与原厂 <c>MainViewControl.Solution</c>（<c>IVmSolution</c>）同型。</summary>
    public IVmSolution Solution
    {
        get { return VmSolution.Instance; }
    }

    /// <summary>当前选中模块（双向绑定）。</summary>
    public IVmModule SelectedModule
    {
        get { return _selectedModule; }
        set
        {
            if (ReferenceEquals(_selectedModule, value))
            {
                return;
            }
            _selectedModule = value;
            OnPropertyChanged("SelectedModule");
        }
    }

    /// <summary>当前选中项，驱动模块结果视图。</summary>
    public object SelectedItem
    {
        get { return _selectedItem; }
        set
        {
            if (ReferenceEquals(_selectedItem, value))
            {
                return;
            }
            _selectedItem = value;
            OnPropertyChanged("SelectedItem");
        }
    }

    /// <summary>画布缩放，与原厂 <c>ConfigZoomIndex</c> 同义。</summary>
    public double ZoomIndex
    {
        get { return _zoomIndex; }
        set
        {
            if (_zoomIndex == value)
            {
                return;
            }
            _zoomIndex = value;
            OnPropertyChanged("ZoomIndex");
        }
    }

    public bool IsLockWorkArea
    {
        get { return _isLockWorkArea; }
        set
        {
            if (_isLockWorkArea == value)
            {
                return;
            }
            _isLockWorkArea = value;
            OnPropertyChanged("IsLockWorkArea");
        }
    }

    public bool IsOpenParams
    {
        get { return _isOpenParams; }
        set
        {
            if (_isOpenParams == value)
            {
                return;
            }
            _isOpenParams = value;
            OnPropertyChanged("IsOpenParams");
        }
    }

    public bool IsParamsEditState
    {
        get { return _isParamsEditState; }
        set
        {
            if (_isParamsEditState == value)
            {
                return;
            }
            _isParamsEditState = value;
            OnPropertyChanged("IsParamsEditState");
        }
    }

    public bool IsLoadingFlag
    {
        get { return _isLoadingFlag; }
        set
        {
            if (_isLoadingFlag == value)
            {
                return;
            }
            _isLoadingFlag = value;
            OnPropertyChanged("IsLoadingFlag");
            OnPropertyChanged("IsShowProgressMask");
        }
    }

    public bool IsLogFold
    {
        get { return _isLogFold; }
        set
        {
            if (_isLogFold == value)
            {
                return;
            }
            _isLogFold = value;
            OnPropertyChanged("IsLogFold");
        }
    }

    public bool IsSdkMode
    {
        get { return _isSdkMode; }
        set
        {
            if (_isSdkMode == value)
            {
                return;
            }
            _isSdkMode = value;
            OnPropertyChanged("IsSdkMode");
        }
    }

    public object LogData
    {
        get { return _logData; }
        set
        {
            if (ReferenceEquals(_logData, value))
            {
                return;
            }
            _logData = value;
            OnPropertyChanged("LogData");
        }
    }

    public string CurrentLogContent
    {
        get { return _currentLogContent; }
        set
        {
            if (_currentLogContent == value)
            {
                return;
            }
            _currentLogContent = value;
            OnPropertyChanged("CurrentLogContent");
        }
    }

    public string CurrentLogTime
    {
        get { return _currentLogTime; }
        set
        {
            if (_currentLogTime == value)
            {
                return;
            }
            _currentLogTime = value;
            OnPropertyChanged("CurrentLogTime");
        }
    }

    public string CurrentLogType
    {
        get { return _currentLogType; }
        set
        {
            if (_currentLogType == value)
            {
                return;
            }
            _currentLogType = value;
            OnPropertyChanged("CurrentLogType");
        }
    }

    public ICommand SelectionChangedCommand
    {
        get
        {
            if (_selectionChangedCommand == null)
            {
                _selectionChangedCommand = new DelegateCommand(() => { });
            }
            return _selectionChangedCommand;
        }
        set { _selectionChangedCommand = value; }
    }

    public ICommand LogCommand
    {
        get
        {
            if (_logCommand == null)
            {
                _logCommand = new DelegateCommand(() => { });
            }
            return _logCommand;
        }
        set { _logCommand = value; }
    }

    public ICommand LogTypeCommand
    {
        get
        {
            if (_logTypeCommand == null)
            {
                _logTypeCommand = new DelegateCommand(() => { });
            }
            return _logTypeCommand;
        }
        set { _logTypeCommand = value; }
    }

    /// <summary>程序集版本串，界面只显示这一处。</summary>
    public string VersionInfo
    {
        get { return typeof(MainWindowData).Assembly.GetName().Version?.ToString() ?? string.Empty; }
    }

    /// <summary>进度遮罩状态，原厂标题栏按它禁用按钮。</summary>
    public bool IsShowProgressMask
    {
        get { return _isLoadingFlag; }
        set { IsLoadingFlag = value; }
    }
}
