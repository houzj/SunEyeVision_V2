using System;
using System.IO;
using System.Windows;
using SunEyeVision.SourceModel.Model;

namespace SunEyeVision.UI.Shell.Windows;

/// <summary>
/// 临时验证窗口：把原厂 <see cref="SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.MainViewControl"/>
/// 挂到 <see cref="VmSolution"/> 上，用于确认原厂画布能显示流程与节点。
/// 只用于 P2-D 接线前的可行性验证，接线完成后删除。
/// </summary>
public partial class VmSolutionProbeWindow : Window
{
    public VmSolutionProbeWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 加载方案到原厂模型并绑定画布。顺序：先 Import，再 ReloadFromKernel，最后设 Solution。
    /// </summary>
    public void LoadSolution(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            throw new FileNotFoundException("方案文件不存在。", path);
        }
        var steps = Path.Combine(Path.GetTempPath(), "suneye-vmsol-steps.txt");
        void Step(string text) => File.AppendAllText(steps, DateTime.Now.ToString("O") + " " + text + Environment.NewLine);
        Step("  import.begin");
#pragma warning disable CS0618
        VmSolution.Import(path, null);
#pragma warning restore CS0618
        Step("  import.end");
        VmSolution.Instance.ReloadFromKernel();
        Step("  reload.end");
        WorkspaceView.Solution = VmSolution.Instance;
        Step("  set-solution.end");
    }
}
