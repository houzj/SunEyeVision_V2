using System;
using System.Windows;
using SunEyeVision.Plugin.Wpf.Controls.Foundation;

namespace SunEyeVision.Plugin.Wpf.Native.Shell.Unmigrated.WatchDog
{
    /// <summary>原厂 <c>VM.WatchDog.MonitorOperator</c>（被监控的操作类型）占位枚举。</summary>
    public enum MonitorOperator
    {
        None = 0,
    }

    /// <summary>原厂 <c>VM.WatchDog.RecordOperator</c>（记录内容）占位。</summary>
    public sealed class RecordOperator
    {
    }

    /// <summary>
    /// 原厂 <c>VM.WatchDog.WatchDogService</c> 占位。
    /// 原厂看门狗服务在独立程序集 VM.WatchDog，本平台尚未迁移该子系统；
    /// 调用即抛，绝不让"看门狗已启用"的配置静默无效。
    /// </summary>
    public sealed class WatchDogService
    {
        private static readonly WatchDogService s_instance = new WatchDogService();

        public static WatchDogService Instance => s_instance;

        private WatchDogService()
        {
        }

        public void Register(MonitorOperator monitorOperator, RecordOperator[] recordOperators, int timeoutMilliseconds)
        {
            throw new NotSupportedException("看门狗服务尚未迁移：依赖原厂 VM.WatchDog 程序集。");
        }

        public void Start()
        {
            throw new NotSupportedException("看门狗服务尚未迁移：依赖原厂 VM.WatchDog 程序集。");
        }
    }
}

namespace SunEyeVision.Plugin.Wpf.Native.Shell.Unmigrated.CalibGuide
{
    /// <summary>原厂 <c>VM.CalibGuide.TypeSelectWindow</c>（标定引导选择窗）占位，调用即抛。</summary>
    public sealed class TypeSelectWindow : BaseWindow
    {
        public TypeSelectWindow()
        {
            throw new NotSupportedException("标定引导尚未迁移：依赖原厂 VM.CalibGuide 程序集。");
        }
    }
}

namespace SunEyeVision.Plugin.Wpf.Native.Shell.Unmigrated.ModuleParamTool
{
    /// <summary>原厂 <c>ModuleParamTool.MainWindow</c>（模块参数工具主窗）占位，调用即抛。</summary>
    public sealed class MainWindow : Window
    {
        public MainWindow()
        {
            throw new NotSupportedException("模块参数工具尚未迁移：依赖原厂 ModuleParamTool 程序集。");
        }
    }
}
