using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using DelegateCommand = SunEyeVision.SourceCommon.Mvvm.Commands.DelegateCommand;
using SunEyeVision.SourceModel.Model;

namespace SunEyeVision.Plugin.Wpf.Native.Shell.FrontendDesign;

/// <summary>
/// 原厂 <c>Frontend.Base.Interface</c> 的数据源契约（纯数据，非设计器 UI），按源码还原。
/// 原厂 ToolFunctionSourceModle / FunctionInfo 实现这两个接口。
/// </summary>
public interface IDataSource
{
    int NodeId { get; }

    string strPubAddress { get; }

    bool IsValueRegister { get; }

    object Value { get; set; }

    string Type { get; }

    string FilterName { get; }

    event EventHandler ValueChanged;

    string ToString();
}

/// <summary>原厂 <c>Frontend.Base.Interface.IDataSourceHost</c>，按源码还原。</summary>
public interface IDataSourceHost
{
    Action[] Actions { get; }

    IList<IDataSource> DataSources { get; }

    string DisplayName { get; }

    uint ProcessId { get; }

    int nNodeID { get; }

    string strPubAddress { get; }

    string HashId { get; }

    IDataSource[] InputParamInfoTitle_Frontend { get; }

    IDataSource[] OutputParamInfoTitle_Frontend { get; }

    Dictionary<IDataSource, IDataSource> RelationDic_Frontend { get; }

    string ProcessName { get; }

    object GetModuleParams();
}

/// <summary>原厂 <c>Frontend.Base.FunctionInfo</c>，按源码还原。</summary>
public class FunctionInfo : IDataSource
{
    public int NodeId { get; set; }

    public string strPubAddress { get; set; }

    public bool IsValueRegister { get; set; }

    public object Value { get; set; }

    public string Type { get; set; }

    public string FilterName { get; set; }

    public event EventHandler ValueChanged;
}

/// <summary>
/// 原厂 <c>Frontend.Base.ToolFunctionSourceModle</c>，按源码还原。
/// 原厂 <c>GetModuleParams()</c> 自身即抛 <see cref="NotImplementedException"/>，此处保留原样。
/// </summary>
public class ToolFunctionSourceModle : IDataSourceHost
{
    public List<FunctionInfo> FunctionInfos { get; set; }

    public string strPubAddress { get; set; }

    public IList<IDataSource> DataSources { get; set; }

    public Action[] Actions { get; set; }

    public string DisplayName { get; set; }

    public uint ProcessId { get; set; }

    public int nNodeID { get; set; }

    public string HashId { get; set; }

    public IDataSource[] InputParamInfoTitle_Frontend { get; set; }

    public IDataSource[] OutputParamInfoTitle_Frontend { get; set; }

    public Dictionary<IDataSource, IDataSource> RelationDic_Frontend { get; set; }

    public string ProcessName { get; set; }

    public List<DelegateCommand> RunCommands { get; set; }

    public object GetModuleParams()
    {
        throw new NotImplementedException();
    }
}

/// <summary>原厂 <c>Frontend.Base.ModuleTagInfoProxy</c>，按源码还原（模块节点在变量树中的代理）。</summary>
public class ModuleTagInfoProxy : INotifyPropertyChanged
{
    private bool _configAvailable;
    private string _display;
    private string _group;

    public VmModule ModuleTagInfo;

    public bool IsGlobal { get; set; }

    public bool ConfigAvailable
    {
        get => _configAvailable;
        set
        {
            if (_configAvailable == value)
            {
                return;
            }

            _configAvailable = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ConfigAvailable)));
        }
    }

    public string DisplayName
    {
        get => _display;
        set
        {
            if (_display == value)
            {
                return;
            }

            _display = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DisplayName)));
        }
    }

    public string Group
    {
        get => _group;
        set
        {
            if (_group == value)
            {
                return;
            }

            _group = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Group)));
        }
    }

    public ModuleTagInfoProxy(VmModule module)
    {
        ModuleTagInfo = module;
        DisplayName = module.FullName;
        ConfigAvailable = module.ConfigAvailable;
    }

    public event PropertyChangedEventHandler PropertyChanged;
}

/// <summary>
/// 原厂 <c>FrontendUI.Design.Helper.SolutionFileInfo</c>（最近方案列表项）。原厂定义即两个字符串属性。
/// </summary>
public class SolutionFileInfo
{
    public string FileName { get; set; }

    public string FilePath { get; set; }
}

/// <summary>
/// 原厂 <c>FrontendUI.Design.FrontendWindowData</c> 的最小占位。
///
/// 原厂该类属“前端界面设计器 / 运行态前端窗口”（HMI 定制界面）子系统，依赖
/// ICSharpCode.WpfDesign 设计器宿主、设计面控件与前端运行窗口，属独立程序集 FrontendUI.Design，
/// 不在本次主界面（窗口壳 + 标题栏 + 画布工作区）迁移范围内。
///
/// 主窗控制器层只引用其中两个入口（启动时按 FrontendFirst/前端用户模式打开运行态前端窗口、
/// 菜单“新建前端界面”），因此以显式失败占位：调用即抛，绝不静默返回空窗口。
/// 依赖记录：FrontendUI.Design.dll（FrontendWindowData / EditFrontendWindow / FrontendEdit 等）。
/// </summary>
public sealed class FrontendWindowData
{
    private static readonly FrontendWindowData s_instance = new FrontendWindowData();

    public static FrontendWindowData Instance => s_instance;

    private FrontendWindowData()
    {
    }

    /// <summary>原厂入口：按设计数据创建前端运行态窗口。</summary>
    public Window InitRunWindowFromDesignData()
    {
        throw new NotSupportedException(NotMigratedMessage);
    }

    /// <summary>原厂入口：新建前端界面设计。</summary>
    public void CreateNewDesign()
    {
        throw new NotSupportedException(NotMigratedMessage);
    }

    private const string NotMigratedMessage = "前端界面（HMI）设计与运行态窗口尚未迁移：依赖原厂 FrontendUI.Design 程序集。";
}

/// <summary>原厂 <c>FrontendUI.Design.EditFrontendWindow</c>（前端界面编辑窗口）占位，调用即抛。</summary>
public sealed class EditFrontendWindow : Window
{
    public EditFrontendWindow()
    {
        throw new NotSupportedException("前端界面编辑器尚未迁移：依赖原厂 FrontendUI.Design 程序集。");
    }
}
