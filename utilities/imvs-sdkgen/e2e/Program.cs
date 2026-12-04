using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using SunEyeVision.ImvsSdk;
using SunEyeVision.ImvsSdk.Native;

namespace SunEyeVision.ImvsSdk.E2E;

/// <summary>
/// 端到端验证：错误码翻译 → 建句柄 → 加载方案 → 读模块清单 → 读参数 → 执行取结果 → 另存 → 销毁。
/// 用法：E2E.exe [方案路径] [--run] [--save]
/// </summary>
internal static class Program
{
    [DllImport("kernel32", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool SetDllDirectory(string pathName);

    [DllImport("kernel32", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr LoadLibraryW(string path);

    private const string NativeDir =
        @"C:\Program Files\VisionMaster4.4.0\Applications\PublicFile\x64";

    /// <summary>引擎与它的通信依赖都不在 PublicFile\x64，必须先按绝对路径预加载。</summary>
    private const string AppDir =
        @"C:\Program Files\VisionMaster4.4.0\Applications";

    private static unsafe int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        SetDllDirectory(NativeDir);

        string path = null;
        bool run = false;
        bool save = false;
        bool paramTest = false;
        bool keep = false;
        foreach (string arg in args)
        {
            if (arg == "--run")
            {
                run = true;
            }
            else if (arg == "--save")
            {
                save = true;
            }
            else if (arg == "--param")
            {
                paramTest = true;
            }
            else if (arg == "--keep")
            {
                keep = true;
            }
            else
            {
                path = arg;
            }
        }

        Console.WriteLine("1) 错误码翻译：0xE0000001 -> " + ImvsSession.Describe(unchecked((int)0xE0000001)));
        Console.WriteLine("2) 错误码翻译：0xE0000204 -> " + ImvsSession.Describe(unchecked((int)0xE0000204)));

        ImvsSession session = new ImvsSession();
        try
        {
            try
            {
                session.Open();
                Console.WriteLine("3) CreateHandle 成功，句柄 = 0x" + session.Handle.ToString("X"));
            }
            catch (Exception ex)
            {
                Console.WriteLine("3) CreateHandle 失败：" + ex.Message);
                return 2;
            }

            Console.WriteLine("4) 加载前模块数 = " + session.GetModules().Length);

            if (path == null)
            {
                Console.WriteLine("5) 未提供方案路径，跳过");
                return 0;
            }

            try
            {
                session.LoadSolution(path);
                Console.WriteLine("5) 加载方案成功：" + path);
            }
            catch (Exception ex)
            {
                Console.WriteLine("5) 加载方案失败：" + ex.Message);
                return 3;
            }

            IMVS_PF_MODULE_INFO[] modules = session.GetModules();
            Console.WriteLine("6) 模块数 = " + modules.Length);
            for (int i = 0; i < modules.Length; i++)
            {
                Console.WriteLine(string.Format("   模块[{0}] id={1} 流程={2} 名称={3} 显示={4}",
                    i,
                    modules[i].nModuleID,
                    modules[i].nProcessID,
                    ImvsSession.ModuleName(modules[i]),
                    ImvsSession.ModuleDisplayName(modules[i])));
            }

            Console.WriteLine("7) 模块参数");
            for (int i = 0; i < modules.Length; i++)
            {
                uint id = modules[i].nModuleID;
                string name = ImvsSession.ModuleName(modules[i]);
                try
                {
                    ImvsParam[] parameters = session.GetParams(id);
                    Console.WriteLine(string.Format("   [{0}] id={1} 参数数={2}", name, id, parameters.Length));
                    int shown = Math.Min(parameters.Length, 20);
                    for (int j = 0; j < shown; j++)
                    {
                        Console.WriteLine(string.Format("     {0} = {1}", parameters[j].Name, parameters[j].Value));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(string.Format("   [{0}] id={1} 读参数失败：{2}", name, id, ex.Message));
                }
            }

            if (paramTest)
            {
                Console.WriteLine("7b) 参数写入往返");
                try
                {
                    uint circleId = 0;
                    foreach (IMVS_PF_MODULE_INFO module in modules)
                    {
                        if (ImvsSession.ModuleName(module) == "IMVSCircleFindModu")
                        {
                            circleId = module.nModuleID;
                        }
                    }

                    string before = session.GetParam(circleId, "EdgeThresh");
                    session.SetParam(circleId, "EdgeThresh", "20");
                    string changed = session.GetParam(circleId, "EdgeThresh");
                    string restored;
                    if (keep)
                    {
                        // --keep：保留写入值，用于对比修改前后的方案文件字节差异。
                        restored = changed;
                    }
                    else
                    {
                        session.SetParam(circleId, "EdgeThresh", before);
                        restored = session.GetParam(circleId, "EdgeThresh");
                    }
                    Console.WriteLine(string.Format(
                        "   模块 {0} EdgeThresh：原值={1} 写入20后={2} 最终={3}（keep={4}）",
                        circleId, before, changed, restored, keep));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("   参数写入失败：" + ex.Message);
                }
            }

            if (run)
            {
                RunAndRead(session, modules);
            }

            if (save)
            {
                string target = Path.Combine(AppContext.BaseDirectory, keep ? "modified.sol" : "resave.sol");
                Console.WriteLine("9) 另存方案到 " + target);
                try
                {
                    if (File.Exists(target))
                    {
                        File.Delete(target);
                    }
                    session.SaveSolution(target);
                    System.Threading.Thread.Sleep(2000);
                    FileInfo info = new FileInfo(target);
                    Console.WriteLine(string.Format("   保存结果：{0} 字节", info.Length));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("   保存失败：" + ex.Message);
                }
            }
        }
        finally
        {
            try
            {
                session.Dispose();
                Console.WriteLine("10) DestroyHandle 完成");
            }
            catch (Exception ex)
            {
                Console.WriteLine("10) DestroyHandle 失败：" + ex.Message);
            }
        }

        return 0;
    }

    private static unsafe void RunAndRead(ImvsSession session, IMVS_PF_MODULE_INFO[] modules)
    {
        int callbackCount = 0;
        Console.WriteLine("8) 注册结果回调并执行一次");
        try
        {
            session.RegisterResultCallbackV30(result =>
            {
                callbackCount++;
                if (result.InfoType == 0)
                {
                    IMVS_PF_MODU_RES_INFO raw =
                        Marshal.PtrToStructure<IMVS_PF_MODU_RES_INFO>(result.Data);
                    string moduleName = ImvsSession.ReadFixedText(raw.strModuleName, 64);
                    Console.WriteLine(string.Format(
                        "   模块结果：{0} ID={1} 状态={2} 数据长度={3}",
                        ImvsSession.ReadFixedText(raw.strDisplayName, 256),
                        raw.nModuleID, raw.nStatus, raw.nLen));

                    if (moduleName == "IMVSCircleFindModu" && raw.pData != IntPtr.Zero)
                    {
                        IMVS_PF_CIRCLEFIND_MODU_INFO circle =
                            result.ReadData<IMVS_PF_CIRCLEFIND_MODU_INFO>();
                        Console.WriteLine(string.Format(
                            "     圆心=({0:F3}, {1:F3}) 半径={2:F3} 拟合误差={3:F3} 轮廓点={4}",
                            circle.stCirPt.fPtX, circle.stCirPt.fPtY,
                            circle.fRadius, circle.fFitDiff, circle.stOutlinePts.iPtNum));
                    }
                }
                else
                {
                    Console.WriteLine(string.Format("   回调类型={0} 长度={1}",
                        result.InfoType, result.Length));
                }
            });
            Console.WriteLine("   回调注册成功");
        }
        catch (Exception ex)
        {
            Console.WriteLine("   回调注册失败：" + ex.Message);
        }

        try
        {
            session.EnableAllModuleCallbacks();
        }
        catch (Exception ex)
        {
            Console.WriteLine("   开启模块回调失败：" + ex.Message);
        }

        try
        {
            uint processId = modules.Length > 0 ? modules[0].nProcessID : 0;
            session.ExecuteProcess(processId, null);
            Console.WriteLine("   ExecuteOnce_V30 返回成功，流程 ID = " + processId);
            System.Threading.Thread.Sleep(3000);
        }
        catch (Exception ex)
        {
            Console.WriteLine("   ExecuteOnce_V30 失败：" + ex.Message);
        }

        Console.WriteLine("   回调次数 = " + callbackCount);
    }
}
