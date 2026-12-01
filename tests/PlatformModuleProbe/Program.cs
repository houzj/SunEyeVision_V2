using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using SunEyeVision.SourceCommon.ExternalCall.Common;
using SunEyeVision.SourceCommon.PlatformSDKCS;
using SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;
using SunEyeVision.SourceModel.Model;
using SunEyeVision.SourceParameter.ParamTab;

// P0 探针：验证「托管 VmModule + 原厂 XML」能否建出 AlgorithmTabRoot。
// 只读原厂证据目录，不修改产品代码；结论用于判定工具调试窗迁移路线 A 是否成立。
internal static class Program
{
    private const uint ModuleId = 21001u;

    private static int Main()
    {
        var dir = @"D:\MyWork\SunEyeVision_V2\docs\evidence\original-release-units\BlobAnalysis";
        var moduleXml = Path.Combine(dir, "IMVSBlobFindModu.xml");
        var tabXml = Path.Combine(dir, "IMVSBlobFindModuAlgorithmTab.xml");
        Console.WriteLine($"[probe] 证据目录存在={Directory.Exists(dir)} moduleXml={File.Exists(moduleXml)} tabXml={File.Exists(tabXml)}");

        try
        {
            if (PlatformKernel.IsModuleRegistered(ModuleId))
            {
                PlatformKernel.UnregisterModule(ModuleId);
            }
            PlatformKernel.RegisterModule(ModuleId);

            var seeded = SeedParams(moduleXml);
            Console.WriteLine($"[probe] 播种参数 {seeded} 条（来自 {Path.GetFileName(moduleXml)}）");

            var typeTable = SunEyeVision.SourceCommon.UtilSpace.ActivatorWrap.TypeTable;
            Console.WriteLine($"[probe] ParamTab 程序集={typeof(AlgorithmTabRoot).Assembly.GetName().Name} 初始化错误={SunEyeVision.SourceCommon.UtilSpace.ActivatorWrap.InitializationError ?? "<无>"}");
            Console.WriteLine($"[probe] ActivatorWrap 类型表条目={typeTable.Count}");
            var tabKeys = typeTable.Keys.Cast<string>().Where(k => k.EndsWith("Tab", StringComparison.Ordinal) || k.Contains("ParamTab.")).Take(12).ToList();
            Console.WriteLine($"[probe] 含 Tab 的键 {tabKeys.Count} 个: {string.Join(" | ", tabKeys)}");
            Console.WriteLine($"[probe] 键 \"Tab\" 命中={typeTable.ContainsKey("Tab")} 值={(typeTable["Tab"] as Type)?.AssemblyQualifiedName ?? "<null>"}");

            var module = new VmModule { ID = ModuleId, StrModuleName = "IMVSBlobFindModu" };
            module.Params.XmlPath = tabXml;
            Console.WriteLine($"[probe] VmModule 构造完成 id={module.ID} type={module.StrModuleName} xmlPath={module.Params.XmlPath}");

            var root = new AlgorithmTabRoot(module.Params);
            Console.WriteLine($"[probe] AlgorithmTabRoot 构造完成 owner={(root.Owner as VmModule)?.StrModuleName ?? root.Owner?.GetType().Name}");

            Report("Tabs(解析结果)", root.Tabs);
            Report("TabsA", root.TabsA);
            root.DoIniter();
            Console.WriteLine("[probe] DoIniter() 完成");
            Report("TabsA(after)", root.TabsA);
            Report("VisibleTabsA", root.VisibleTabsA);
            Report("BottomExcuteButtons", root.BottomExcuteButtons);
            Report("BottomExcuteButtonsA", root.BottomExcuteButtonsA);
            Report("BottomExcuteButtonsLeft", root.BottomExcuteButtonsLeft);
            Report("ExternParamsList", root.ExternParamsList);
            Report("ExternParamsListA", root.ExternParamsListA);

            var tabs = root.TabsA?.Count ?? 0;
            var buttons = root.BottomExcuteButtonsA?.Count ?? 0;
            var runOk = VerifySelfExecute();
            var addOk = VerifyAddOneModule();
            var resultOk = VerifyModuleResult();
            var mapOk = VerifyResultMapping();
            var toolOk = VerifyImageSourceTool();
            var processOk = VerifyProcessGraph();
            var chainOk = VerifyTwoToolChain();
            var gapsOk = VerifyKernelGaps();
            var persistOk = VerifySolutionPersistence();
            var processMgmtOk = VerifyProcessManagement();
            var treeOk = VerifyModuleTree();
            var originalLoadOk = VerifyOriginalSolutionLoad();
            var ok = tabs > 0 && buttons > 0 && runOk && addOk && resultOk && mapOk && toolOk && processOk && chainOk && gapsOk && persistOk && processMgmtOk && treeOk && originalLoadOk;
            Console.WriteLine($"[probe] RESULT={(ok ? "PASS" : "FAIL")} tabs={tabs} buttons={buttons} selfExecute={runOk} addModule={addOk} result={resultOk} mapping={mapOk} tool={toolOk} process={processOk} chain={chainOk} gaps={gapsOk} persist={persistOk} procMgmt={processMgmtOk} tree={treeOk} vmsol={originalLoadOk}");
            return ok ? 0 : 2;

        }
        catch (Exception ex)
        {
            Console.WriteLine("[probe] RESULT=FAIL");
            Console.WriteLine(ex.ToString());
            return 1;
        }
    }

    /// <summary>
    /// 验证内核“运行一次”出口：VmModule.Run() 最终经 ModuleManager.SelfRun 调用 IMVS_SelfExecuteOneModule。
    /// </summary>
    private static bool VerifySelfExecute()
    {
        const uint hostedId = 21002u;
        var invoked = 0;
        PlatformKernel.RegisterModule(hostedId, selfExecuteHandler: () => { invoked++; return 0; });
        try
        {
            var handle = SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.mhandle;
            var okRun = ServerSDKAPI.IMVS_SelfExecuteOneModule(handle, hostedId) == 0 && invoked == 1;
            var okSync = ServerSDKAPI.IMVS_SyncSelfExecuteOneModule(handle, hostedId) == 0 && invoked == 2;
            const uint noHandlerId = 21003u;
            PlatformKernel.RegisterModule(noHandlerId);
            var expected = ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
            var okNoHandler = ServerSDKAPI.IMVS_SelfExecuteOneModule(handle, noHandlerId) == expected;
            var okUnknown = ServerSDKAPI.IMVS_SelfExecuteOneModule(handle, 29999u) == ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
            Console.WriteLine($"[probe] selfExecute 调用={invoked} okRun={okRun} okSync={okSync} okNoHandler={okNoHandler} okUnknown={okUnknown}");
            return okRun && okSync && okNoHandler && okUnknown;
        }
        finally
        {
            if (PlatformKernel.IsModuleRegistered(hostedId)) PlatformKernel.UnregisterModule(hostedId);
            if (PlatformKernel.IsModuleRegistered(21003u)) PlatformKernel.UnregisterModule(21003u);
        }
    }

    /// <summary>
    /// 验证原厂模块创建出口：IMVS_AddOneModule 分配节点号并按 DLL 名回填模块名。
    /// </summary>
    private static bool VerifyAddOneModule()
    {
        var input = new ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO
        {
            nParentNodeID = 7u,
            strModuleDllName = StringUtil.UTF8GetFixLenBytes("IMVSBlobFindModu.dll", 64),
            strDisplayName = StringUtil.UTF8GetFixLenBytes("BLOB分析1", 256),
            nReserved = new uint[4]
        };
        var info = default(ImvsSdkDefine.IMVS_MODULE_INFO);
        var code = ServerSDKAPI.IMVS_AddOneModule(SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.mhandle, ref input, ref info);
        var name = StringUtil.UTF8GetString(info.strModuleName);
        Console.WriteLine($"[probe] AddOneModule code={code} node={info.nNodeID} name={name} pid={info.nProcessID} guid={StringUtil.UTF8GetString(info.strModuleGUID)}");
        if (code != 0 || info.nNodeID == 0u || name != "IMVSBlobFindModu")
        {
            return false;
        }
        try
        {
            var module = new VmModule((object)info);
            Console.WriteLine($"[probe] VmModule(info) 构造 id={module.ID} type={((SunEyeVision.SourceContracts.IVmModule)module).ModuleTypeName}");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[probe] VmModule(info) 构造失败: {ex.GetType().Name}: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 验证流程内核：建流程 → 两个模块挂到该流程 → 建立连接 → 按流程取模块列表。
    /// </summary>
    private static bool VerifyProcessGraph()
    {
        var handle = SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.mhandle;
        var procInfo = default(ImvsSdkDefine.IMVS_PROCESS_INFO);
        var procCode = ServerSDKAPI.IMVS_AddOneProcess(handle, "Probe流程", ref procInfo);
        if (procCode != 0 || procInfo.nProcID < 10000u)
        {
            Console.WriteLine($"[probe] AddOneProcess 失败 code={procCode}");
            return false;
        }
        var first = AddModuleToProcess(procInfo.nProcID, "ImageSourceModule.dll", "图像源1");
        var second = AddModuleToProcess(procInfo.nProcID, "IMVSBlobFindModu.dll", "BLOB分析1");
        if (first == 0u || second == 0u)
        {
            Console.WriteLine($"[probe] 流程内建模块失败 first={first} second={second}");
            return false;
        }
        var connectCode = ServerSDKAPI.IMVS_ConnectOneModule(handle, first, second);
        var executed = new List<uint>();
        PlatformKernel.RegisterModule(first, selfExecuteHandler: () => { executed.Add(first); return 0; });
        PlatformKernel.RegisterModule(second, selfExecuteHandler: () => { executed.Add(second); return 0; });
        var callbacks = new List<uint>();
        SunEyeVision.SourceCommon.PlatformSDKCS.WorkStatusCallBack onWorkStatus = status => callbacks.Add(status.nProcessID);
        SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.OnWorkStatusCallBack += onWorkStatus;
        int executeCode;
        try
        {
            executeCode = ServerSDKAPI.IMVS_ExecuteOnce_V30(handle, procInfo.nProcID, null, false);
        }
        finally
        {
            SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.OnWorkStatusCallBack -= onWorkStatus;
        }
        var orderOk = executed.Count == 2 && executed[0] == first && executed[1] == second;
        var callbackOk = callbacks.Contains(procInfo.nProcID);
        var listSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_INFO_LIST));
        var listPtr = System.Runtime.InteropServices.Marshal.AllocHGlobal(listSize);
        try
        {
            var empty = new ImvsSdkDefine.IMVS_MODULE_INFO_LIST { astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[2064], nReserved = new uint[4] };
            System.Runtime.InteropServices.Marshal.StructureToPtr(empty, listPtr, false);
            var listCode = ServerSDKAPI.IMVS_GetModuleListInProcess(handle, procInfo.nProcID, listPtr);
            var list = (ImvsSdkDefine.IMVS_MODULE_INFO_LIST)System.Runtime.InteropServices.Marshal.PtrToStructure(listPtr, typeof(ImvsSdkDefine.IMVS_MODULE_INFO_LIST));
            var names = new List<string>();
            for (var i = 0; i < list.nNum; i++)
            {
                names.Add(StringUtil.UTF8GetString(list.astModuleInfo[i].strModuleName));
            }
            var ok = listCode == 0 && list.nNum == 2u && connectCode == 0 && executeCode == 0 && orderOk && callbackOk;
            Console.WriteLine($"[probe] 流程 pid={procInfo.nProcID} 模块数={list.nNum} 名称={string.Join(",", names)} connect={connectCode} listCode={listCode} exec={executeCode} order={(orderOk ? "上游→下游" : string.Join(">", executed))} callback={callbackOk}");
            return ok;
        }
        finally
        {
            System.Runtime.InteropServices.Marshal.FreeHGlobal(listPtr);
            PlatformKernel.UnregisterModule(first);
            PlatformKernel.UnregisterModule(second);
        }
    }

    /// <summary>
    /// 联调：图像源 → BLOB 分析。建流程与两个模块，上报端口订阅
    /// （BLOB 的 <c>InImage</c> ← 图像源的 <c>Image</c>），执行一次并读 BLOB 结果。
    /// </summary>
    private static bool VerifyTwoToolChain()
    {
        var handle = SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.mhandle;
        var procInfo = default(ImvsSdkDefine.IMVS_PROCESS_INFO);
        if (ServerSDKAPI.IMVS_AddOneProcess(handle, "联调流程", ref procInfo) != 0)
        {
            Console.WriteLine("[probe] 联调流程创建失败");
            return false;
        }
        var source = AddModuleToProcess(procInfo.nProcID, "ImageSourceModule.dll", "图像源1");
        var blob = AddModuleToProcess(procInfo.nProcID, "IMVSBlobFindModu.dll", "BLOB分析1");
        if (source == 0u || blob == 0u)
        {
            Console.WriteLine($"[probe] 联调建模块失败 source={source} blob={blob}");
            return false;
        }
        // 用户提供的标定测试图，作为图像源的真实输入。
        string imagePath = @"D:\MyWork\测试图片\标定\1.jpg";
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"[probe] 测试图不存在: {imagePath}");
            return false;
        }
        ServerSDKAPI.IMVS_SetParamValueForImageSource(handle, source, "AddImageCheck", imagePath);
        PlatformKernel.SetModuleStringParam(blob, "LowThreshold", "100");
        PlatformKernel.SetModuleStringParam(blob, "HightThreshold", "255");

        int subscribeCode;
        int subscribeSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_SUBSCRIBE_INFO));
        IntPtr subscribePtr = System.Runtime.InteropServices.Marshal.AllocHGlobal(subscribeSize);
        try
        {
            var subscribe = new ImvsSdkDefine.IMVS_SUBSCRIBE_INFO
            {
                nSubModuleID = blob,
                strSubInput = StringUtil.UTF8GetFixLenBytes("InImage", 256),
                nPubModuleID = source,
                strPubOutput = StringUtil.UTF8GetFixLenBytes("Image", 256),
                strIndex = StringUtil.UTF8GetFixLenBytes(string.Empty, 256),
                nReserved = new uint[4]
            };
            System.Runtime.InteropServices.Marshal.StructureToPtr(subscribe, subscribePtr, false);
            subscribeCode = ServerSDKAPI.IMVS_SubscribeResultEx(handle, subscribePtr);
        }
        finally
        {
            System.Runtime.InteropServices.Marshal.FreeHGlobal(subscribePtr);
        }

        PlatformKernel.RegisterModule(source, selfExecuteHandler: () => SunEyeVision.Tool.ImageSource.Native.ImageSourceExecutor.Execute(source));
        PlatformKernel.RegisterModule(blob, selfExecuteHandler: () => SunEyeVision.Tool.BlobAnalysis.Native.BlobFindExecutor.Execute(blob));
        var executeCode = ServerSDKAPI.IMVS_ExecuteOnce_V30(handle, procInfo.nProcID, null, false);

        SunEyeVision.SourceCommon.PlatformSDKCS.CModuleResultBase sourceResultBase = new SunEyeVision.Tool.ImageSource.Native.ImageSourceResult();
        var sourceRaw = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(source);
        if (sourceRaw.HasValue)
        {
            var raw = sourceRaw.Value;
            new SunEyeVision.SourceCommon.PlatformSDKCS.ModuleResultManager().SetModuleResult(ref raw, ref sourceResultBase);
        }
        var sourceResult = (SunEyeVision.Tool.ImageSource.Native.ImageSourceResult)sourceResultBase;
        SunEyeVision.SourceCommon.PlatformSDKCS.CModuleResultBase blobResultBase = new SunEyeVision.Tool.BlobAnalysis.Native.BlobFindResult();
        var blobRaw = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(blob);
        if (blobRaw.HasValue)
        {
            var raw = blobRaw.Value;
            new SunEyeVision.SourceCommon.PlatformSDKCS.ModuleResultManager().SetModuleResult(ref raw, ref blobResultBase);
        }
        var blobResult = (SunEyeVision.Tool.BlobAnalysis.Native.BlobFindResult)blobResultBase;
        var ok = subscribeCode == 0 && executeCode == 0
                 && sourceResult.ImageData.Width > 0 && sourceResult.ImageData.Height > 0
                 && blobResult.BlobNum > 0 && blobResult.Area.Count == blobResult.BlobNum;
        Console.WriteLine($"[probe] 联调 图像源={sourceResult.ImageData.Width}x{sourceResult.ImageData.Height} " +
            $"blobNum={blobResult.BlobNum} areas={(blobResult.Area.Count > 0 ? string.Join(",", blobResult.Area) : "空")} " +
            $"subscribe={subscribeCode} exec={executeCode}");
        PlatformKernel.UnregisterModule(source);
        PlatformKernel.UnregisterModule(blob);
        return ok;
    }

    /// <summary>
    /// 验证 E0 补齐的四个内核缺口：模块启用状态、带计数的流程执行、UI 参数模糊查询、
    /// 模块执行状态上报（客户端靠它解除单模块执行等待）。
    /// </summary>
    private static bool VerifyKernelGaps()
    {
        var handle = SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.mhandle;
        const uint moduleId = 21010u;
        PlatformKernel.RegisterModule(moduleId, selfExecuteHandler: () => 0);
        try
        {
            uint stateValue = 0u;
            var stateCode = ServerSDKAPI.IMVS_GetModuleState(handle, moduleId, ref stateValue);
            var enabledOk = stateCode == 0 && stateValue == 1u;
            ServerSDKAPI.IMVS_EnableModule(handle, moduleId, 0u);
            uint disabledValue = 1u;
            ServerSDKAPI.IMVS_GetModuleState(handle, moduleId, ref disabledValue);
            var disabledOk = disabledValue == 0u;
            ServerSDKAPI.IMVS_EnableModule(handle, moduleId, 1u);

            var key = "SourceIndexProbe模块";
            var payload = System.Text.Encoding.UTF8.GetBytes("{\"x\":1}");
            var dataPtr = System.Runtime.InteropServices.Marshal.AllocHGlobal(payload.Length);
            try
            {
                System.Runtime.InteropServices.Marshal.Copy(payload, 0, dataPtr, payload.Length);
                ServerSDKAPI.IMVS_SetUIParamValue(handle, moduleId, key, dataPtr, (uint)payload.Length, 1000u);
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.FreeHGlobal(dataPtr);
            }
            var ids = new ImvsSdkDefine.IMVS_MODULE_ID_LIST { anModuleId = new uint[2064], nReserved = new uint[4] };
            ids.anModuleId[0] = moduleId;
            ids.nNum = 1;
            var fuzzy = ServerSDKManager.serverSDKManager.mModuleManager.FuzzyQueryUIParamValue(ids, "SourceIndex", true);
            var exact = ServerSDKManager.serverSDKManager.mModuleManager.FuzzyQueryUIParamValue(ids, "Position", false);
            var fuzzyOk = fuzzy.nNum == 1 && fuzzy.astUiParamInfo[0].nValNum == 1;
            var exactOk = exact.nNum == 0;

            // 模块执行状态上报：单模块执行后客户端应收到 bIsSelfRun=1 的记录。
            var reported = new List<uint>();
            SunEyeVision.SourceCommon.PlatformSDKCS.ReportModuleStatusCallBack onReport = list =>
            {
                for (var i = 0; i < list.nNum; i++)
                {
                    if (list.pstModuleStatuInfo[i].bIsSelfRun == 1)
                    {
                        reported.Add(list.pstModuleStatuInfo[i].nModuleID);
                    }
                }
            };
            SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.OnReportModuleStatusCallBack += onReport;
            int runCode;
            try
            {
                ServerSDKAPI.IMVS_SelfExecuteOneModule(handle, moduleId);
                runCode = 0;
            }
            finally
            {
                SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.OnReportModuleStatusCallBack -= onReport;
            }
            var reportOk = reported.Contains(moduleId);

            // 带计数的流程执行
            var procInfo = default(ImvsSdkDefine.IMVS_PROCESS_INFO);
            ServerSDKAPI.IMVS_AddOneProcess(handle, "E0流程", ref procInfo);
            var procModule = AddModuleToProcess(procInfo.nProcID, "ImageSourceModule.dll", "E0模块");
            PlatformKernel.RegisterModule(procModule, selfExecuteHandler: () => 0);
            uint executeCount = 0u;
            var exCode = ServerSDKAPI.IMVS_PF_ExecuteOnceEX_V30(handle, procInfo.nProcID, null, ref executeCount);
            var exOk = exCode == 0 && executeCount == 1u;
            PlatformKernel.UnregisterModule(procModule);

            Console.WriteLine($"[probe] E0 启用={enabledOk} 禁用={disabledOk} 模糊查={fuzzyOk} 精确查空={exactOk} 状态上报={reportOk} 计数执行={exOk}(count={executeCount}) 单模块={runCode}");
            return enabledOk && disabledOk && fuzzyOk && exactOk && reportOk && exOk;
        }
        finally
        {
            PlatformKernel.UnregisterModule(moduleId);
        }
    }

    /// <summary>
    /// 验证方案持久化：建流程+两模块+连线+参数+UI 参数 → 保存 .Sev → 关闭 → 加载 → 逐项比对。
    /// </summary>
    private static bool VerifySolutionPersistence()
    {
        var handle = SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.mhandle;
        var directory = Path.Combine(Path.GetTempPath(), "suneye-sev-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "probe.Sev");

        var procInfo = default(ImvsSdkDefine.IMVS_PROCESS_INFO);
        if (ServerSDKAPI.IMVS_AddOneProcess(handle, "持久化流程", ref procInfo) != 0)
        {
            return false;
        }
        var first = AddModuleToProcess(procInfo.nProcID, "ImageSourceModule.dll", "图像源1");
        var second = AddModuleToProcess(procInfo.nProcID, "IMVSBlobFindModu.dll", "BLOB分析1");
        if (first == 0u || second == 0u)
        {
            return false;
        }
        ServerSDKAPI.IMVS_ConnectOneModule(handle, first, second);
        PlatformKernel.SetModuleStringParam(second, "LowThreshold", "123");
        var position = new byte[8];
        BitConverter.GetBytes(12).CopyTo(position, 0);
        BitConverter.GetBytes(34).CopyTo(position, 4);
        var positionPtr = System.Runtime.InteropServices.Marshal.AllocHGlobal(position.Length);
        try
        {
            System.Runtime.InteropServices.Marshal.Copy(position, 0, positionPtr, position.Length);
            ServerSDKAPI.IMVS_SetUIParamValue(handle, second, "Position", positionPtr, (uint)position.Length, 1000u);
        }
        finally
        {
            System.Runtime.InteropServices.Marshal.FreeHGlobal(positionPtr);
        }

        var savedCount = 0;
        var loadedCount = 0;
        // 保存的是整个方案（本轮所有用例建的流程都会入文件），断言按“保存前流程数”比对。
        var beforeProcesses = CountProcesses(handle);
        SunEyeVision.SourceCommon.PlatformSDKCS.ModuleSolutionSaveEndCallBack onSaved = _ => savedCount++;
        SunEyeVision.SourceCommon.PlatformSDKCS.ModuleSolutionLoadEndCallBack onLoaded = _ => loadedCount++;
        SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.OnModuleSolutionSaveEndCallBack += onSaved;
        SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.OnModuleSolutionLoadEndCallBack += onLoaded;
        int saveCode, closeCode, loadCode;
        try
        {
            saveCode = ServerSDKAPI.IMVS_SaveSolution(handle, path, null, IntPtr.Zero, 0u);
            closeCode = ServerSDKAPI.IMVS_CloseSolution(handle);
            loadCode = ServerSDKAPI.IMVS_LoadSolution(handle, path, null, true, true);
        }
        finally
        {
            SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.OnModuleSolutionSaveEndCallBack -= onSaved;
            SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.OnModuleSolutionLoadEndCallBack -= onLoaded;
        }

        var fileOk = File.Exists(path);
        // 关闭后应为空表，加载后应恢复一个流程两个模块。
        var processList = new ImvsSdkDefine.IMVS_PROCESS_INFO_LIST { astProcessInfo = new ImvsSdkDefine.IMVS_PROCESS_INFO[1000], nReserved = new uint[4] };
        var listSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_PROCESS_INFO_LIST));
        var listPtr = System.Runtime.InteropServices.Marshal.AllocHGlobal(listSize);
        var restoredProcesses = 0;
        var restoredModules = 0;
        var lowOk = false;
        var positionOk = false;
        try
        {
            System.Runtime.InteropServices.Marshal.StructureToPtr(processList, listPtr, false);
            if (ServerSDKAPI.IMVS_GetAllProcessList(handle, listPtr) == 0)
            {
                var list = (ImvsSdkDefine.IMVS_PROCESS_INFO_LIST)System.Runtime.InteropServices.Marshal.PtrToStructure(listPtr, typeof(ImvsSdkDefine.IMVS_PROCESS_INFO_LIST));
                restoredProcesses = (int)list.nNum;
            }
            var moduleListPtr = System.Runtime.InteropServices.Marshal.AllocHGlobal(System.Runtime.InteropServices.Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_INFO_LIST)));
            try
            {
                var emptyModules = new ImvsSdkDefine.IMVS_MODULE_INFO_LIST { astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[2064], nReserved = new uint[4] };
                System.Runtime.InteropServices.Marshal.StructureToPtr(emptyModules, moduleListPtr, false);
                if (ServerSDKAPI.IMVS_GetModuleListInProcess(handle, procInfo.nProcID, moduleListPtr) == 0)
                {
                    var modules = (ImvsSdkDefine.IMVS_MODULE_INFO_LIST)System.Runtime.InteropServices.Marshal.PtrToStructure(moduleListPtr, typeof(ImvsSdkDefine.IMVS_MODULE_INFO_LIST));
                    restoredModules = (int)modules.nNum;
                }
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.FreeHGlobal(moduleListPtr);
            }
            lowOk = PlatformKernel.TryGetModuleStringParam(second, "LowThreshold", out string low) && low == "123";
            var ids = new ImvsSdkDefine.IMVS_MODULE_ID_LIST { anModuleId = new uint[2064], nReserved = new uint[4] };
            ids.anModuleId[0] = second;
            ids.nNum = 1;
            var positions = ServerSDKManager.serverSDKManager.mModuleManager.FuzzyQueryUIParamValue(ids, "Position", false);
            if (positions.nNum == 1 && positions.astUiParamInfo[0].nValNum == 1)
            {
                byte[] data = positions.astUiParamInfo[0].astParamVal[0].pParamData;
                positionOk = data != null && data.Length >= 8 && BitConverter.ToInt32(data, 0) == 12 && BitConverter.ToInt32(data, 4) == 34;
            }
        }
        finally
        {
            System.Runtime.InteropServices.Marshal.FreeHGlobal(listPtr);
        }

        // 加载后的模型仍可执行：补执行体后按连线顺序跑。
        var executed = new List<uint>();
        PlatformKernel.RegisterModule(first, selfExecuteHandler: () => { executed.Add(first); return 0; });
        PlatformKernel.RegisterModule(second, selfExecuteHandler: () => { executed.Add(second); return 0; });
        var executeCode = ServerSDKAPI.IMVS_ExecuteOnce_V30(handle, procInfo.nProcID, null, false);
        PlatformKernel.UnregisterModule(first);
        PlatformKernel.UnregisterModule(second);
        var orderOk = executed.Count == 2 && executed[0] == first && executed[1] == second;

        var ok = saveCode == 0 && closeCode == 0 && loadCode == 0 && fileOk
                 && savedCount > 0 && loadedCount > 0
                 && restoredProcesses == beforeProcesses && restoredModules == 2 && lowOk && positionOk && orderOk;
        Console.WriteLine($"[probe] 持久化 保存={saveCode} 关闭={closeCode} 加载={loadCode} 文件={fileOk} 回调={savedCount}/{loadedCount} " +
            $"流程={restoredProcesses}/{beforeProcesses} 模块={restoredModules} 参数={lowOk} 位置={positionOk} 顺序={orderOk} exec={executeCode}");
        return ok;
    }

    /// <summary>读当前方案里的流程数（无流程时按 0 处理）。</summary>
    private static int CountProcesses(IntPtr handle)
    {
        var listSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_PROCESS_INFO_LIST));
        var listPtr = System.Runtime.InteropServices.Marshal.AllocHGlobal(listSize);
        try
        {
            var empty = new ImvsSdkDefine.IMVS_PROCESS_INFO_LIST { astProcessInfo = new ImvsSdkDefine.IMVS_PROCESS_INFO[1000], nReserved = new uint[4] };
            System.Runtime.InteropServices.Marshal.StructureToPtr(empty, listPtr, false);
            var code = ServerSDKAPI.IMVS_GetAllProcessList(handle, listPtr);
            if (code != 0 && code != ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND)
            {
                return -1;
            }
            var list = (ImvsSdkDefine.IMVS_PROCESS_INFO_LIST)System.Runtime.InteropServices.Marshal.PtrToStructure(listPtr, typeof(ImvsSdkDefine.IMVS_PROCESS_INFO_LIST));
            return (int)list.nNum;
        }
        finally
        {
            System.Runtime.InteropServices.Marshal.FreeHGlobal(listPtr);
        }
    }

    /// <summary>
    /// 验证流程管理导出：屏蔽/启用、NG 停止参数、等待时间、可执行流程列表。
    /// </summary>
    private static bool VerifyProcessManagement()
    {
        var handle = SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.mhandle;
        var procInfo = default(ImvsSdkDefine.IMVS_PROCESS_INFO);
        if (ServerSDKAPI.IMVS_AddOneProcess(handle, "流程管理", ref procInfo) != 0)
        {
            return false;
        }
        var processId = procInfo.nProcID;
        var shieldCode = ServerSDKAPI.IMVS_ShieldProcess(handle, processId, 1u);
        uint shieldedFlag = 0u;
        ServerSDKAPI.IMVS_GetProcedureShieldGlobalCtrl(handle, processId, ref shieldedFlag);
        uint allFlag = 0u;
        ServerSDKAPI.IMVS_GetAllProcedureShieldState(handle, ref allFlag);

        var listSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_PROCESS_INFO_LIST));
        var listPtr = System.Runtime.InteropServices.Marshal.AllocHGlobal(listSize);
        var excluded = true;
        try
        {
            var empty = new ImvsSdkDefine.IMVS_PROCESS_INFO_LIST { astProcessInfo = new ImvsSdkDefine.IMVS_PROCESS_INFO[1000], nReserved = new uint[4] };
            System.Runtime.InteropServices.Marshal.StructureToPtr(empty, listPtr, false);
            ServerSDKAPI.IMVS_GetAllExecutableProcedure(handle, listPtr);
            var list = (ImvsSdkDefine.IMVS_PROCESS_INFO_LIST)System.Runtime.InteropServices.Marshal.PtrToStructure(listPtr, typeof(ImvsSdkDefine.IMVS_PROCESS_INFO_LIST));
            for (var i = 0; i < list.nNum; i++)
            {
                if (list.astProcessInfo[i].nProcID == processId)
                {
                    excluded = false;
                    break;
                }
            }
        }
        finally
        {
            System.Runtime.InteropServices.Marshal.FreeHGlobal(listPtr);
        }

        ServerSDKAPI.IMVS_SetProcRunParam(handle, processId, 1u);
        uint stopAction = 0u;
        ServerSDKAPI.IMVS_GetProcRunParam(handle, processId, ref stopAction);
        ServerSDKAPI.IMVS_SetProcedureWaitTime(handle, processId, 500u);
        uint waitTime = 0u;
        ServerSDKAPI.IMVS_GetProcedureWaitTime(handle, processId, ref waitTime);

        var unshieldCode = ServerSDKAPI.IMVS_ShieldProcess(handle, processId, 0u);
        uint restoredFlag = 1u;
        ServerSDKAPI.IMVS_GetProcedureShieldGlobalCtrl(handle, processId, ref restoredFlag);

        var ok = shieldCode == 0 && unshieldCode == 0
                 && shieldedFlag == 1u && allFlag == 1u && excluded
                 && stopAction == 1u && waitTime == 500u && restoredFlag == 0u;
        Console.WriteLine($"[probe] 流程管理 屏蔽={shieldCode}/{shieldedFlag} 汇总={allFlag} 排除={excluded} " +
            $"停止参数={stopAction} 等待={waitTime} 恢复={restoredFlag}");
        return ok;
    }

    /// <summary>
    /// 验证画布树导出：流程下第一层模块树（nObjectType=1）。
    /// </summary>
    private static bool VerifyModuleTree()
    {
        var handle = SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.mhandle;
        var procInfo = default(ImvsSdkDefine.IMVS_PROCESS_INFO);
        if (ServerSDKAPI.IMVS_AddOneProcess(handle, "树流程", ref procInfo) != 0)
        {
            return false;
        }
        var processId = procInfo.nProcID;
        var first = AddModuleToProcess(processId, "ImageSourceModule.dll", "图像源1");
        var second = AddModuleToProcess(processId, "IMVSBlobFindModu.dll", "BLOB分析1");
        if (first == 0u || second == 0u)
        {
            return false;
        }
        var treeSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_NODE_TREE_INFO));
        var treePtr = System.Runtime.InteropServices.Marshal.AllocHGlobal(treeSize);
        int childCount;
        bool namesOk;
        int wrongTypeCode;
        int missingCode;
        try
        {
            ServerSDKAPI.IMVS_GetFirstLayerModuleTree(handle, processId, 1u, treePtr);
            var tree = (ImvsSdkDefine.IMVS_NODE_TREE_INFO)System.Runtime.InteropServices.Marshal.PtrToStructure(treePtr, typeof(ImvsSdkDefine.IMVS_NODE_TREE_INFO));
            childCount = tree.nChildNodeNum;
            var ids = new List<uint>();
            for (var i = 0; i < tree.nChildNodeNum; i++)
            {
                ids.Add(tree.astChildNodeInfo[i].nNodeID);
            }
            namesOk = ids.Contains(first) && ids.Contains(second);
            wrongTypeCode = ServerSDKAPI.IMVS_GetFirstLayerModuleTree(handle, processId, 7u, treePtr);
            missingCode = ServerSDKAPI.IMVS_GetFirstLayerModuleTree(handle, 65000u, 1u, treePtr);
        }
        finally
        {
            System.Runtime.InteropServices.Marshal.FreeHGlobal(treePtr);
        }
        var ok = childCount == 2 && namesOk
                 && wrongTypeCode == ImvsSdkDefine.IMVS_EC_PARAM
                 && missingCode == ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
        Console.WriteLine($"[probe] 画布树 子节点={childCount} 命中={namesOk} 错类型={wrongTypeCode} 缺流程={missingCode}");
        return ok;
    }

    /// <summary>
    /// 验证 P2-D 地基：`VmSolution.Load` 能把 .Sev 加载成原厂模型（流程集合 + 流程内节点）。
    /// 这是主窗画布 `Procedures="{Binding Solution.Children}"` 的数据源。
    /// </summary>
    private static bool VerifyOriginalSolutionLoad()
    {
        var handle = SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.mhandle;
        var directory = Path.Combine(Path.GetTempPath(), "suneye-vmsol-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "load.Sev");

        var procInfo = default(ImvsSdkDefine.IMVS_PROCESS_INFO);
        if (ServerSDKAPI.IMVS_AddOneProcess(handle, "原厂加载流程", ref procInfo) != 0)
        {
            return false;
        }
        var source = AddModuleToProcess(procInfo.nProcID, "ImageSourceModule.dll", "图像源1");
        var blob = AddModuleToProcess(procInfo.nProcID, "IMVSBlobFindModu.dll", "BLOB分析1");
        if (source == 0u || blob == 0u)
        {
            return false;
        }
        ServerSDKAPI.IMVS_ConnectOneModule(handle, source, blob);
        if (ServerSDKAPI.IMVS_SaveSolution(handle, path, null, IntPtr.Zero, 0u) != 0)
        {
            return false;
        }

        int processCount;
        int moduleCount;
        var linked = false;
        try
        {
            SunEyeVision.SourceModel.Model.TempVmSolution.Init();
#pragma warning disable CS0618
            SunEyeVision.SourceModel.Model.VmSolution.Import(path, null);
#pragma warning restore CS0618
            var solution = SunEyeVision.SourceModel.Model.VmSolution.Instance;
            // 方案加载后必须让懒加载集合重建：产品里是“先加载方案、后绑定画布”，
            // 绑定首次访问才会 LoadModules；探针已提前访问过，这里显式重置。
            typeof(SunEyeVision.SourceModel.Model.VmSolution)
                .GetMethod("ResetLazyBuilder", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.Invoke(solution, null);
            var children = ((SunEyeVision.SourceContracts.IChildren)solution).Children;
            processCount = children.Count;
            moduleCount = 0;
            var target = children.OfType<SunEyeVision.SourceModel.Model.VmProcedure>()
                .FirstOrDefault(item => item.Name == "原厂加载流程");
            if (target != null)
            {
                moduleCount = target.Modules.Count;
                var predecessor = target.Modules.FirstOrDefault(item => item.ID == source);
                linked = predecessor != null && predecessor.GetNextModules().Cast<object>()
                    .Any(item => item is SunEyeVision.SourceModel.Model.VmModule next && next.ID == blob);
            }
        }
        catch (Exception error)
        {
            Console.WriteLine($"[probe] 原厂加载失败: {error}");
            return false;
        }
        var ok = processCount > 0 && moduleCount == 2 && linked;
        Console.WriteLine($"[probe] 原厂加载 流程={processCount} 命中节点={moduleCount} 连线={linked}");
        return ok;
    }

    /// <summary>按原厂入口在指定流程下建一个模块，返回节点号。</summary>
    private static uint AddModuleToProcess(uint processId, string dllName, string displayName)
    {
        var input = new ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO
        {
            nParentNodeType = 1u,
            nParentNodeID = processId,
            strModuleDllName = StringUtil.UTF8GetFixLenBytes(dllName, 64),
            strDisplayName = StringUtil.UTF8GetFixLenBytes(displayName, 256),
            nReserved = new uint[4]
        };
        var info = default(ImvsSdkDefine.IMVS_MODULE_INFO);
        var code = ServerSDKAPI.IMVS_AddOneModule(SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.mhandle, ref input, ref info);
        return code == 0 ? info.nNodeID : 0u;
    }

    /// <summary>
    /// 验证结果链：模块发布结果 → 跑一次 → 内核记录 → IMVS_QueryModuleHistoryResult 带回结果负载。
    /// </summary>
    private static bool VerifyModuleResult()
    {
        const uint id = 21006u;
        PlatformKernel.RegisterModule(id, selfExecuteHandler: () => 0);
        try
        {
            var handle = SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.mhandle;
            var entry = new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX
            {
                nValueStatus = 0,
                strParamName = StringUtil.UTF8GetFixLenBytes("Score", 128),
                nParamType = 0,
                nValueNum = 0,
                nReserved = new uint[4]
            };
            var payload = ExternalCallHelper.StructToBytes(entry, System.Runtime.InteropServices.Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX)));
            PlatformKernel.PublishModuleResult(id, payload, 1);
            ServerSDKAPI.IMVS_SelfExecuteOneModule(handle, id);

            IntPtr ptr = IntPtr.Zero;
            var code = ServerSDKAPI.IMVS_QueryModuleHistoryResult(handle, id, 0, 1u, ref ptr);
            if (code != 0 || ptr == IntPtr.Zero)
            {
                Console.WriteLine($"[probe] 结果查询失败 code={code}");
                return false;
            }
            var list = default(ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST);
            ExternalCallHelper.PtrToStructureWithoutFree(ptr, ref list);
            var items = list.pastModuResultList();
            string name = string.Empty;
            int resultNum = 0;
            if (items.Length == 1 && items[0].pInfo != IntPtr.Zero)
            {
                resultNum = items[0].nResultNum;
                var payloadItems = ExternalCallHelper.PtrToStructurs<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX>(items[0].pInfo, resultNum);
                name = payloadItems.Length > 0 ? StringUtil.UTF8GetString(payloadItems[0].strParamName) : string.Empty;
            }
            var ok = list.nNum == 1 && items.Length == 1 && items[0].nModuleID == id
                     && items[0].nExecuteCount == 1 && items[0].nStatus == 0 && resultNum == 1 && name == "Score";
            Console.WriteLine($"[probe] 结果查询 nNum={list.nNum} total={list.nTotalNum} 结果数={resultNum} 名称={name} execCount={(items.Length > 0 ? items[0].nExecuteCount : 0)}");
            ServerSDKAPI.IMVS_ReleaseDynamicMemory(handle, ImvsSdkDefine.IMVS_RELEASE_MEMORY_TYPE.RELEASE_MEMORY_BASE_ARRAY, ptr);
            return ok;
        }
        finally
        {
            PlatformKernel.UnregisterModule(id);
        }
    }

    private sealed class ProbeResult : SunEyeVision.SourceCommon.PlatformSDKCS.CModuleResultBase
    {
        // 与原件结果类同修饰符（BlobFindResult 等均为 internal set），用于验证跨程序集反射写入。
        public float Score { get; internal set; }
    }

    /// <summary>
    /// 端到端验证：模块组包发布结果（指针用偏移）→ 查询重定位 → SetModuleResult 映射到强类型结果对象。
    /// </summary>
    private static bool VerifyResultMapping()
    {
        const uint id = 21007u;
        int entrySize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX));
        PlatformKernel.RegisterModule(id, selfExecuteHandler: () =>
        {
            byte[] payload = new byte[entrySize + sizeof(float)];
            var entry = new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX
            {
                strParamName = StringUtil.UTF8GetFixLenBytes("Score", 128),
                nParamType = 2,
                nValueNum = 1,
                pFloatValue = (IntPtr)entrySize,
                nReserved = new uint[4]
            };
            byte[] entryBytes = ExternalCallHelper.StructToBytes(entry, entrySize);
            Buffer.BlockCopy(entryBytes, 0, payload, 0, entrySize);
            Buffer.BlockCopy(BitConverter.GetBytes(0.75f), 0, payload, entrySize, sizeof(float));
            PlatformKernel.PublishModuleResult(id, payload, 1);
            return 0;
        });
        try
        {
            var handle = SunEyeVision.SourceCommon.PlatformSDKCS.CVmObjectBase.mhandle;
            ServerSDKAPI.IMVS_SelfExecuteOneModule(handle, id);
            IntPtr ptr = IntPtr.Zero;
            var code = ServerSDKAPI.IMVS_QueryModuleHistoryResult(handle, id, 0, 1u, ref ptr);
            if (code != 0 || ptr == IntPtr.Zero)
            {
                Console.WriteLine($"[probe] 结果映射查询失败 code={code}");
                return false;
            }
            var list = default(ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST);
            ExternalCallHelper.PtrToStructureWithoutFree(ptr, ref list);
            var items = list.pastModuResultList();
            SunEyeVision.SourceCommon.PlatformSDKCS.CModuleResultBase result = new ProbeResult();
            if (items.Length == 1)
            {
                var item = items[0];
                new SunEyeVision.SourceCommon.PlatformSDKCS.ModuleResultManager().SetModuleResult(ref item, ref result);
            }
            var score = ((ProbeResult)result).Score;
            Console.WriteLine($"[probe] 结果映射 Score={score} ErrorCode={result.ErrorCode} execCount={(items.Length > 0 ? items[0].nExecuteCount : 0)}");
            ServerSDKAPI.IMVS_ReleaseDynamicMemory(handle, ImvsSdkDefine.IMVS_RELEASE_MEMORY_TYPE.RELEASE_MEMORY_BASE_ARRAY, ptr);
            return Math.Abs(score - 0.75f) < 1e-6f;
        }
        finally
        {
            PlatformKernel.UnregisterModule(id);
        }
    }

    /// <summary>
    /// 验证移植后的原厂工具三件套：ImageSourceModuleTool : VmModule，参数类按原厂参数名读写内核参数表。
    /// </summary>
    private static bool VerifyImageSourceTool()
    {
        const uint id = 21008u;
        PlatformKernel.RegisterModule(id);
        PlatformKernel.SetModuleStringParam(id, "Interval", "42");
        try
        {
            var tool = new SunEyeVision.Tool.ImageSource.Native.ImageSourceModuleTool();
            tool.ID = id;
            tool.ModuParams.ModuleID = id;
            var interval = tool.ModuParams.Interval;
            Console.WriteLine($"[probe] ImageSourceModuleTool 基类={tool.GetType().BaseType?.Name} Interval={interval}");
            return interval == 42 && tool.GetType().BaseType?.Name == "VmModule";
        }
        finally
        {
            PlatformKernel.UnregisterModule(id);
        }
    }

    private static int SeedParams(string moduleXml)    {
        var doc = XDocument.Load(moduleXml);
        var count = 0;
        foreach (var element in doc.Descendants())
        {
            var name = element.Attribute("Name")?.Value;
            if (string.IsNullOrEmpty(name))
            {
                continue;
            }
            var cur = element.Element("CurValue");
            if (cur is null)
            {
                continue;
            }
            PlatformKernel.SetModuleStringParam(ModuleId, name, cur.Value);
            count++;
        }
        return count;
    }

    private static void Report(string label, IEnumerable items)
    {
        var list = items?.Cast<object>().Where(x => x is not null).ToList() ?? new List<object>();
        Console.WriteLine($"[probe] {label} = {list.Count}");
        foreach (var item in list.Take(40))
        {
            var type = item.GetType();
            var name = type.GetProperty("NameA")?.GetValue(item)
                       ?? type.GetProperty("Name")?.GetValue(item)
                       ?? type.GetProperty("Text")?.GetValue(item);
            Console.WriteLine($"[probe]   {label}: {type.Name} name={name}");
        }
    }
}
