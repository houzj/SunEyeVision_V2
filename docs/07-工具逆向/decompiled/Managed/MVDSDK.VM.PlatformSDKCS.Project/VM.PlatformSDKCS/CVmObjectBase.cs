using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Apps.Log;
using HikExternalCall.Common;
using VM.Utility;

namespace VM.PlatformSDKCS;

public class CVmObjectBase
{
	public static IntPtr mhandle;

	private static delegateOutputCallBack PlatformInfoCallBack;

	protected static List<uint> moduleIdList;

	protected static List<CModuleResultBase> moduleResultList;

	protected static Dictionary<string, int> moduleNameIndexMap;

	protected static bool IsSDK;

	private const string GlobalScriptExeName = "GlobalScript";

	private static readonly object syncObj;

	private static readonly CVmObjectBase m_VmBase;

	public static CVmObjectBase VmBaseInstance => m_VmBase;

	public static event ModuleRegisterCallBack OnModuleRegisterCallBack;

	public static event ProcessRegisterCallBack OnProcessRegisterCallBack;

	public static event ModuleRegisterCallBack OnModuleUpDateCallBack;

	public static event ModuleUnRegisterCallBack OnModuleUnRegisterCallBack;

	public static event ServerResultCallBack OnServerResultCallBack;

	public static event DongleCallBack OnDongleCallBack;

	public static event ServerStatusCallBack OnServerStatusCallBack;

	public static event ModuleExtraInfoCallBack OnModuleExtraInfoCallBack;

	public static event ModuleWorkStatusCallBack OnModuleWorkStatusCallBack;

	public static event ModuleDataStatusCallBack OnModuleDataStatusCallBack;

	public static event ProcessExecuteStatusCallBack OnProcessExecuteStatusCallBack;

	public static event ModuleStartRunStatusCallBack OnModuleStartRunStatusCallBack;

	public static event ModuleStartRunStatusCallBack OnModuleStopRunStatusCallBack;

	public static event ModuleStopRunProcessStatusCallBack OnModuleStopRunProcessStatusCallBack;

	public static event ModuleStartContinuouslyProcessStatusCallBack OnModuleStartContinuouslyProcessStatusCallBack;

	public static event ModuleStartRunStatusCallBack OnModuleContinousRunStatusCallBack;

	public static event ModuleXmlinfoCallBack OnModuleXMLInfoCallBack;

	public static event ModuleSolutionSaveBeginCallBack OnModuleSolutionSaveBeginCallBack;

	public static event ModuleSolutionSaveProcessCallBack OnModuleSolutionSaveProcessCallBack;

	public static event ModuleSolutionSaveEndCallBack OnModuleSolutionSaveEndCallBack;

	public static event ModuleSolutionLoadBeginCallBack OnModuleSolutionLoadBeginCallBack;

	public static event ModuleSolutionLoadEndCallBack OnModuleSolutionLoadEndCallBack;

	public static event ModuleSolutionLoadProcessCallBack OnModuleSolutionLoadProcessCallBack;

	public static event ModuleSolutionInterfaceFileCallBack OnModuleSolutionInterfaceFileCallBack;

	public static event ModuleResultExCallBack OnModuleResultExCallBack;

	public static event WorkStatusCallBack OnWorkStatusCallBack;

	public static event CameraCollectCallBack OnCameraCollectCallBack;

	public static event CommuConnectCallBack OnCommuConnectCallBack;

	public static event ModuleExecuteResultsCallBack OnModuleExecuteResultsCallBack;

	public static event SolutionInfoCallBack OnSolutionInfoCallBack;

	public static event ChunkResultExCallBack OnNativeChunkResultCallBack;

	public static event ModuleSolutionSaveByExtern OnModuleSolutionSaveByExtern;

	public static event ResourceUsageCallBack OnResourceUsagePush;

	public static event ReportDataCallBack OnReportDataToVM;

	public static event SetNeedShowSaveNotice OnSetNeedShowSaveNotice;

	public static event ClientHeartNotice OnClientHeartNotice;

	public static event ProxyCrashNotice OnProxyCrashNotice;

	public static event GlobalScriptCrashMotice OnGlobalScriptCrashNotice;

	public static event ModelLoadWarn OnModelLoadWarn;

	public static event GlobalScriptReportCallBack OnGlobalScriptRecvDataCallBack;

	public static event ExecuteAfterLoad OnExecuteAfterLoad;

	public static event GroupExportBeginCallBack OnGroupExportBeginCallBack;

	public static event GroupExportProcessCallBack OnGroupExportProcessCallBack;

	public static event GroupExportEndCallBack OnGroupExportEndCallBack;

	public static event GroupImportBeginCallBack OnGroupImportBeginCallBack;

	public static event GroupImportProcessCallBack OnGroupImportProcessCallBack;

	public static event GroupImportEndCallBack OnGroupImportEndCallBack;

	public static event GroupImportGuidCallBack OnGroupImportGuidCallBack;

	public static event GroupImportInterfaceFileCallBack OnGroupImportInterfaceFileCallBack;

	public static event UIGlobalProcessObjectIDCallBack OnUIGlobalProcessObjectIDCallBack;

	public static event ProcessImportUiDataCallBack OnProcessImportUiDataCallBack;

	public static event GroupImportUiDataCallBack OnGroupImportUiDataCallBack;

	public static event ProcessExportBeginCallBack OnProcessExportBeginCallBack;

	public static event ProcessExportProgressCallBack OnProcessExportProgressCallBack;

	public static event ProcessExportEndCallBack OnProcessExportEndCallBack;

	public static event ProcessImportBeginCallBack OnProcessImportBeginCallBack;

	public static event ProcessImportProgressCallBack OnProcessImportProgressCallBack;

	public static event ProcessImportEndCallBack OnProcessImportEndCallBack;

	public static event ProcessImportGuidCallBack OnProcessImportGuidCallBack;

	public static event ProcessImportInterfaceFileCallBack OnProcessImportInterfaceFileCallBack;

	public static event ProcessImportIgnoreGlobalVarCallBack OnProcessImportIgnoreGlobalVarCallBack;

	public static event ReportModuleStatusCallBack OnReportModuleStatusCallBack;

	public static event ProcedureUnRegisterCallBack OnProcedureUnRegisterCallBack;

	public static event CloseSolutionCallBack OnCloseSolutionCallBack;

	public static event DataQueueReportDataCallBack OnDataQueueReportDataCallBack;

	public static event CommunicationDataCallBack OnCommuRecvDataCallBack;

	public static event CommunicationDataCallBack OnCommuStatusCallBack;

	public static bool GetIsSDKMode()
	{
		return IsSDK;
	}

	static CVmObjectBase()
	{
		IsSDK = false;
		syncObj = new object();
		if (m_VmBase == null)
		{
			lock (syncObj)
			{
				if (m_VmBase == null)
				{
					m_VmBase = new CVmObjectBase();
				}
			}
		}
		mhandle = IntPtr.Zero;
		int num = -536870657;
		if (IntPtr.Zero == mhandle)
		{
			ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO pstPlatformBasicInfo = default;
			string config = ConfigurationHelper.GetConfig("StartServerByExe");
			string config2 = ConfigurationHelper.GetConfig("ServerSetting");
			string config3 = ConfigurationHelper.GetConfig("ServerPath");
			string config4 = ConfigurationHelper.GetConfig("ClientType");
			if (config2 != null)
			{
				string[] array = config2.Split(':');
				if (array.Length != 2)
				{
					throw new Exception("SDK: Address is invalid.");
				}
				pstPlatformBasicInfo.nIp = IPAddrConvert.StringToInt(array[0]);
				pstPlatformBasicInfo.nPort = Convert.ToUInt16(array[1]);
				if ("1" == config)
				{
					pstPlatformBasicInfo.nHandleType = 1u;
				}
				else
				{
					pstPlatformBasicInfo.nHandleType = 0u;
				}
				if (config4 == "2")
				{
					pstPlatformBasicInfo.nClientType = 2u;
				}
				num = ServerSDKAPI.IMVS_CreateHandle(ref mhandle, ref pstPlatformBasicInfo);
				if (num != 0)
				{
					throw new VmException(num);
				}
			}
			else
			{
				AssemblyResolveHelper.GetInstance();
				if ("" == config3)
				{
					num = ServerSDKAPI.IMVS_PF_CreateHandle(ref mhandle);
					if (num != 0)
					{
						throw new VmException(num);
					}
				}
				else
				{
					num = ServerSDKAPI.IMVS_PF_CreateHandle(ref mhandle, config3);
					if (num != 0)
					{
						throw new VmException(num);
					}
				}
				IsSDK = true;
			}
			string config5 = ConfigurationHelper.GetConfig("IsRunBackground");
			string config6 = ConfigurationHelper.GetConfig("IsAutoLoadPath");
			Process[] processesByName = Process.GetProcessesByName("GlobalScript");
			if ((!(config5 == "1") && !(config6 == "True")) || processesByName == null || processesByName.Length == 0)
			{
				IntPtr intPtr = Marshal.AllocHGlobal(2048);
				num = ServerSDKAPI.IMVS_StartGlobalScript(mhandle, 2048u, intPtr);
				Marshal.FreeHGlobal(intPtr);
				if (num != 0 && num != -536870899)
				{
					throw new VmException(num);
				}
			}
		}
		IntPtr user = default;
		PlatformInfoCallBack = delegateOutputCallBackFunc;
		num = ServerSDKAPI.IMVS_RegisterOutputPlatformInfoCallBack(mhandle, PlatformInfoCallBack, user);
		if (num != 0)
		{
			throw new VmException(num);
		}
		if (moduleNameIndexMap == null)
		{
			moduleNameIndexMap = new Dictionary<string, int>();
			addModuleNameIndex();
		}
		moduleIdList = new List<uint>();
		moduleResultList = new List<CModuleResultBase>();
		OnModuleExecuteResultsCallBack += ParseModuleRunResults;
		OnModuleResultExCallBack += ParseModuleResults;
		OnWorkStatusCallBack += ParseWorkStatus;
	}

	private static void addModuleNameIndex()
	{
		moduleNameIndexMap.Add("ImageSourceModule", 105);
		moduleNameIndexMap.Add("SaveImage", 2);
		moduleNameIndexMap.Add("IMVSHPFeatureMatchModu", 3);
		moduleNameIndexMap.Add("IMVSFastFeatureMatchModu", 4);
		moduleNameIndexMap.Add("IMVSCircleFindModu", 5);
		moduleNameIndexMap.Add("IMVSLineFindModu", 6);
		moduleNameIndexMap.Add("IMVSBlobFindModu", 7);
		moduleNameIndexMap.Add("IMVSCaliperModu", 8);
		moduleNameIndexMap.Add("IMVSCaliperEdgeModu", 9);
		moduleNameIndexMap.Add("IMVSEdgeWidthFindModu", 10);
		moduleNameIndexMap.Add("IMVSFixtureModu", 11);
		moduleNameIndexMap.Add("IMVSRectFindModu", 12);
		moduleNameIndexMap.Add("IMVSPeakFindModu", 13);
		moduleNameIndexMap.Add("IMVSCaliperCornerModu", 14);
		moduleNameIndexMap.Add("IMVSPairLineModu", 15);
		moduleNameIndexMap.Add("IMVSL2CMeasureModu", 16);
		moduleNameIndexMap.Add("IMVSC2CMeasureModu", 17);
		moduleNameIndexMap.Add("IMVSP2CMeasureModu", 18);
		moduleNameIndexMap.Add("IMVSP2LMeasureModu", 19);
		moduleNameIndexMap.Add("IMVSL2LMeasureModu", 20);
		moduleNameIndexMap.Add("IMVSP2PMeasureModu", 21);
		moduleNameIndexMap.Add("IMVSCircleFitModu", 22);
		moduleNameIndexMap.Add("IMVSLineFitModu", 23);
		moduleNameIndexMap.Add("IMVSIntensityMeasureModu", 24);
		moduleNameIndexMap.Add("IMVSPixelCountModu", 25);
		moduleNameIndexMap.Add("IMVSHistToolModu", 26);
		moduleNameIndexMap.Add("GeometryCreate", 27);
		moduleNameIndexMap.Add("IMVS2dBcrModu", 28);
		moduleNameIndexMap.Add("IMVSBcrModu", 29);
		moduleNameIndexMap.Add("IMVSOcrModu", 30);
		moduleNameIndexMap.Add("IMVSVericodeModu", 31);
		moduleNameIndexMap.Add("IMVSCalibBoardCalibModu", 32);
		moduleNameIndexMap.Add("IMVSAlignCalibModu", 33);
		moduleNameIndexMap.Add("IMVSCalibTransformModu", 34);
		moduleNameIndexMap.Add("IMVSScaleTransformModu", 35);
		moduleNameIndexMap.Add("IMVSImageCorrectModu", 36);
		moduleNameIndexMap.Add("IMVSImageMorphModu", 37);
		moduleNameIndexMap.Add("IMVSBinaryModu", 38);
		moduleNameIndexMap.Add("IMVSImageFilterModu", 39);
		moduleNameIndexMap.Add("IMVSImageEnhanceModu", 40);
		moduleNameIndexMap.Add("IMVSImageMathModu", 41);
		moduleNameIndexMap.Add("IMVSImageSharpnessModu", 42);
		moduleNameIndexMap.Add("IMVSImageFixtureModu", 43);
		moduleNameIndexMap.Add("IMVSShadeCorrectModu", 44);
		moduleNameIndexMap.Add("IMVSAffineTransformModu", 45);
		moduleNameIndexMap.Add("IMVSPolarUnwarpModu", 46);
		moduleNameIndexMap.Add("IMVSColorExtractModu", 47);
		moduleNameIndexMap.Add("IMVSColorMeasureModu", 48);
		moduleNameIndexMap.Add("IMVSColorTransformModu", 49);
		moduleNameIndexMap.Add("IfModule", 50);
		moduleNameIndexMap.Add("BranchModule_STD", 51);
		moduleNameIndexMap.Add("AndModule", 52);
		moduleNameIndexMap.Add("FormatModule", 53);
		moduleNameIndexMap.Add("CalculatorModule", 54);
		moduleNameIndexMap.Add("StringCompareModule", 55);
		moduleNameIndexMap.Add("ShellModule", 56);
		moduleNameIndexMap.Add("PointSetMODU_STD", 58);
		moduleNameIndexMap.Add("IMVSOcrDlModu", 65);
		moduleNameIndexMap.Add("BranchStringCpm", 66);
		moduleNameIndexMap.Add("IMVSFrameMeanModu", 67);
		moduleNameIndexMap.Add("IMVSImageCalibModu", 68);
		moduleNameIndexMap.Add("IMVSImageCombineProcessModu", 69);
		moduleNameIndexMap.Add("IMVSImageNormlizeModu", 70);
		moduleNameIndexMap.Add("IMVSMarkInspModu", 71);
		moduleNameIndexMap.Add("IMVSRegionCopyModu", 72);
		moduleNameIndexMap.Add("ReadDatasModule", 74);
		moduleNameIndexMap.Add("SaveTextModule", 75);
		moduleNameIndexMap.Add("SendDatasModule", 76);
		moduleNameIndexMap.Add("TimeStatisticModule", 77);
		moduleNameIndexMap.Add("IMVSCameraMapModu", 78);
		moduleNameIndexMap.Add("IMVSSinglePointAlignModu", 79);
		moduleNameIndexMap.Add("IMVSMultiPointAlignModu", 80);
		moduleNameIndexMap.Add("IMVSLineAlignModu", 81);
		moduleNameIndexMap.Add("IMVSCnnFlawModu", 83);
		moduleNameIndexMap.Add("IMVSCnnCharDetectModu", 84);
		moduleNameIndexMap.Add("IMVSCnnClassifyModu", 85);
		moduleNameIndexMap.Add("IMVSCnnDetectModu", 86);
		moduleNameIndexMap.Add("IMVSCnnTrainToolModu", 87);
		moduleNameIndexMap.Add("IMVSCircleEdgeInspModu", 88);
		moduleNameIndexMap.Add("IMVSLineEdgeInspModu", 89);
		moduleNameIndexMap.Add("IMVSCircleEdgePairInspModu", 90);
		moduleNameIndexMap.Add("IMVSLineEdgePairInspModu", 91);
		moduleNameIndexMap.Add("IMVSEdgeInspGroupModu", 92);
		moduleNameIndexMap.Add("IMVSEdgePairInspGroupModu", 93);
		moduleNameIndexMap.Add("IMVSEdgeFlawInspModu", 94);
		moduleNameIndexMap.Add("IMVSEdgePairFlawInspModu", 95);
		moduleNameIndexMap.Add("BranchStringCpmL", 96);
		moduleNameIndexMap.Add("IMVSCnnCharDetectModuC", 97);
		moduleNameIndexMap.Add("IMVSCnnClassifyModuC", 98);
		moduleNameIndexMap.Add("IMVSCnnDetectModuC", 99);
		moduleNameIndexMap.Add("ImageBufferModule", 100);
		moduleNameIndexMap.Add("IMVSGrayMatchModu", 101);
		moduleNameIndexMap.Add("IMVSColorDistinguishModu", 102);
		moduleNameIndexMap.Add("IMVSImageUndoDistortModu", 103);
		moduleNameIndexMap.Add("CameraIOModule", 104);
		moduleNameIndexMap.Add("LightModule", 106);
		moduleNameIndexMap.Add("IMVSQuadrangleFindModu", 107);
		moduleNameIndexMap.Add("IMVSLineFindGroupModu", 108);
		moduleNameIndexMap.Add("IMVSMultiLineFindModu", 109);
		moduleNameIndexMap.Add("IMVSTwoImgCalibModu", 110);
		moduleNameIndexMap.Add("IMVSNImgCalibModu", 111);
		moduleNameIndexMap.Add("IMVSImgStitchCalibModu", 112);
		moduleNameIndexMap.Add("IMVSGeometricTransformModu", 113);
		moduleNameIndexMap.Add("DataSetModule", 114);
		moduleNameIndexMap.Add("DataAssembleModule", 115);
		moduleNameIndexMap.Add("DataAnalysisModule", 116);
		moduleNameIndexMap.Add("LocalImageView", 0);
		moduleNameIndexMap.Add("IMVSCnnSingleCharDetectModu", 117);
		moduleNameIndexMap.Add("IMVSCnnSingleCharDetectModuC", 118);
		moduleNameIndexMap.Add("IMVSGroup", 119);
	}

	private static void delegateOutputCallBackFunc(IntPtr pInputStruct, IntPtr pUser)
	{
		try
		{
			ImvsSdkDefine.IMVS_OUTPUT_PLATFORM_INFO iMVS_OUTPUT_PLATFORM_INFO = (ImvsSdkDefine.IMVS_OUTPUT_PLATFORM_INFO)Marshal.PtrToStructure(pInputStruct, typeof(ImvsSdkDefine.IMVS_OUTPUT_PLATFORM_INFO));
			switch (iMVS_OUTPUT_PLATFORM_INFO.nInfoType)
			{
			case 769u:
			{
				ImvsSdkDefine.IMVS_PROCESS_INFO processInfo = (ImvsSdkDefine.IMVS_PROCESS_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_PROCESS_INFO));
				if (OnProcessRegisterCallBack != null)
				{
					OnProcessRegisterCallBack(processInfo);
				}
				break;
			}
			case 1u:
			{
				ImvsSdkDefine.IMVS_MODULE_INFO moduleInfo2 = (ImvsSdkDefine.IMVS_MODULE_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_MODULE_INFO));
				if (OnModuleRegisterCallBack != null)
				{
					OnModuleRegisterCallBack(moduleInfo2);
				}
				break;
			}
			case 257u:
				_ = (ImvsSdkDefine.IMVS_EXCEPTION_HB_MODULE_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_EXCEPTION_HB_MODULE_INFO));
				break;
			case 6u:
				_ = (ImvsSdkDefine.IMVS_MODULE_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_MODULE_INFO));
				break;
			case 9u:
			{
				ImvsSdkDefine.IMVS_DONGLE_INFO moduleInfo3 = (ImvsSdkDefine.IMVS_DONGLE_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_DONGLE_INFO));
				OnDongleCallBack?.Invoke(moduleInfo3);
				break;
			}
			case 10u:
			{
				ImvsSdkDefine.IMVS_SERVER_INFO moduleInfo = (ImvsSdkDefine.IMVS_SERVER_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_SERVER_INFO));
				if (OnServerStatusCallBack != null)
				{
					OnServerStatusCallBack(moduleInfo);
				}
				break;
			}
			case 13u:
				_ = (ImvsSdkDefine.IMVS_MODULE_RESULT_EXTRA_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_EXTRA_INFO));
				break;
			case 260u:
				_ = (ImvsSdkDefine.IMVS_STATUS_START_RUN_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_STATUS_START_RUN_INFO));
				break;
			case 259u:
				_ = (ImvsSdkDefine.IMVS_STATUS_START_RUN_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_STATUS_START_RUN_INFO));
				break;
			case 772u:
			{
				ImvsSdkDefine.IMVS_STATUS_PROCESS_STOP_INFO statusInfo4 = (ImvsSdkDefine.IMVS_STATUS_PROCESS_STOP_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_STATUS_PROCESS_STOP_INFO));
				if (OnModuleStopRunProcessStatusCallBack != null)
				{
					OnModuleStopRunProcessStatusCallBack(statusInfo4);
				}
				break;
			}
			case 771u:
			{
				ImvsSdkDefine.IMVS_STATUS_PROCESS_START_CONTINUOUSLY_INFO statusInfo3 = (ImvsSdkDefine.IMVS_STATUS_PROCESS_START_CONTINUOUSLY_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_STATUS_PROCESS_START_CONTINUOUSLY_INFO));
				if (OnModuleStartContinuouslyProcessStatusCallBack != null)
				{
					OnModuleStartContinuouslyProcessStatusCallBack(statusInfo3);
				}
				break;
			}
			case 258u:
			{
				ImvsSdkDefine.IMVS_STATUS_START_RUN_INFO statusInfo2 = (ImvsSdkDefine.IMVS_STATUS_START_RUN_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_STATUS_START_RUN_INFO));
				if (OnModuleContinousRunStatusCallBack != null)
				{
					OnModuleContinousRunStatusCallBack(statusInfo2);
				}
				break;
			}
			case 774u:
			{
				ImvsSdkDefine.IMVS_PROC_CONTIEXECUTE_INFO_LIST statusInfo = (ImvsSdkDefine.IMVS_PROC_CONTIEXECUTE_INFO_LIST)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_PROC_CONTIEXECUTE_INFO_LIST));
				if (OnProcessExecuteStatusCallBack != null)
				{
					OnProcessExecuteStatusCallBack(statusInfo);
				}
				break;
			}
			case 15u:
				_ = (ImvsSdkDefine.IMVS_XML_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_XML_INFO));
				break;
			case 16u:
			{
				ImvsSdkDefine.IMVS_SOLUTION_SAVE_BEGEIN_INFO solutionSaveBeginInfo = (ImvsSdkDefine.IMVS_SOLUTION_SAVE_BEGEIN_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_SOLUTION_SAVE_BEGEIN_INFO));
				if (OnModuleSolutionSaveBeginCallBack != null)
				{
					OnModuleSolutionSaveBeginCallBack(solutionSaveBeginInfo);
				}
				break;
			}
			case 17u:
			{
				ImvsSdkDefine.IMVS_SOLUTION_SAVE_END_INFO solutionSaveEndInfo = (ImvsSdkDefine.IMVS_SOLUTION_SAVE_END_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_SOLUTION_SAVE_END_INFO));
				if (OnModuleSolutionSaveEndCallBack != null)
				{
					OnModuleSolutionSaveEndCallBack(solutionSaveEndInfo);
				}
				break;
			}
			case 18u:
			{
				ImvsSdkDefine.IMVS_SOLUTION_SAVE_PROCESS_INFO solutionSaveProcessInfo = (ImvsSdkDefine.IMVS_SOLUTION_SAVE_PROCESS_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_SOLUTION_SAVE_PROCESS_INFO));
				if (OnModuleSolutionSaveProcessCallBack != null)
				{
					OnModuleSolutionSaveProcessCallBack(solutionSaveProcessInfo);
				}
				break;
			}
			case 19u:
			{
				ImvsSdkDefine.IMVS_SOLUTION_LOAD_BEGEIN_INFO solutionLoadBeginInfo = (ImvsSdkDefine.IMVS_SOLUTION_LOAD_BEGEIN_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_SOLUTION_LOAD_BEGEIN_INFO));
				if (OnModuleSolutionLoadBeginCallBack != null)
				{
					OnModuleSolutionLoadBeginCallBack(solutionLoadBeginInfo);
				}
				break;
			}
			case 20u:
			{
				ImvsSdkDefine.IMVS_SOLUTION_LOAD_END_INFO solutionLoadEndInfo = (ImvsSdkDefine.IMVS_SOLUTION_LOAD_END_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_SOLUTION_LOAD_END_INFO));
				if (OnModuleSolutionLoadEndCallBack != null)
				{
					OnModuleSolutionLoadEndCallBack(solutionLoadEndInfo);
				}
				break;
			}
			case 21u:
			{
				ImvsSdkDefine.IMVS_SOLUTION_LOAD_PROCESS_INFO solutionLoadProcessInfo = (ImvsSdkDefine.IMVS_SOLUTION_LOAD_PROCESS_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_SOLUTION_LOAD_PROCESS_INFO));
				if (OnModuleSolutionLoadProcessCallBack != null)
				{
					OnModuleSolutionLoadProcessCallBack(solutionLoadProcessInfo);
				}
				break;
			}
			case 22u:
			{
				ImvsSdkDefine.IMVS_SOLUTION_LOAD_INTERFACE_FILE_INFO solutionLoadInterfaceFileInfo = (ImvsSdkDefine.IMVS_SOLUTION_LOAD_INTERFACE_FILE_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_SOLUTION_LOAD_INTERFACE_FILE_INFO));
				if (OnModuleSolutionInterfaceFileCallBack != null)
				{
					OnModuleSolutionInterfaceFileCallBack(solutionLoadInterfaceFileInfo);
				}
				break;
			}
			case 773u:
				_ = (ImvsSdkDefine.IMVS_DETAIL_PLATFORM_BEGIN_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_DETAIL_PLATFORM_BEGIN_INFO));
				break;
			case 775u:
				_ = (ImvsSdkDefine.IMVS_DETAIL_PLATFORM_END_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_DETAIL_PLATFORM_END_INFO));
				break;
			case 14u:
			{
				ImvsSdkDefine.IMVS_MODULE_WORK_STAUS iMVS_MODULE_WORK_STAUS = (ImvsSdkDefine.IMVS_MODULE_WORK_STAUS)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_MODULE_WORK_STAUS));
				if (OnModuleExecuteResultsCallBack != null)
				{
					OnModuleExecuteResultsCallBack(iMVS_MODULE_WORK_STAUS);
				}
				if (OnWorkStatusCallBack != null)
				{
					OnWorkStatusCallBack(iMVS_MODULE_WORK_STAUS);
				}
				break;
			}
			case 23u:
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX iMVS_MODULE_RESULT_INFO_LIST_EX = (ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX));
				if (OnModuleExecuteResultsCallBack != null)
				{
					OnModuleExecuteResultsCallBack(iMVS_MODULE_RESULT_INFO_LIST_EX);
				}
				if (OnModuleResultExCallBack != null)
				{
					OnModuleResultExCallBack(iMVS_MODULE_RESULT_INFO_LIST_EX);
				}
				break;
			}
			case 24u:
			{
				ImvsSdkDefine.IMVS_CAMERA_COLLECT_INFO cameraCollectInfo = (ImvsSdkDefine.IMVS_CAMERA_COLLECT_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_CAMERA_COLLECT_INFO));
				if (OnCameraCollectCallBack != null)
				{
					OnCameraCollectCallBack(cameraCollectInfo);
				}
				break;
			}
			case 25u:
			{
				ImvsSdkDefine.IMVS_COMMUNICATION_CONNECT_INFO connectCollectInfo = (ImvsSdkDefine.IMVS_COMMUNICATION_CONNECT_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_COMMUNICATION_CONNECT_INFO));
				if (OnCommuConnectCallBack != null)
				{
					OnCommuConnectCallBack(connectCollectInfo);
				}
				break;
			}
			case 776u:
			{
				ImvsSdkDefine.IMVS_RESOURCE_USAGE_INFO resourceInfo = (ImvsSdkDefine.IMVS_RESOURCE_USAGE_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_RESOURCE_USAGE_INFO));
				OnResourceUsagePush?.Invoke(resourceInfo);
				break;
			}
			case 770u:
			{
				ImvsSdkDefine.IMVS_ALGORITHM_INIT_RESULT_INFO algResultInfor = (ImvsSdkDefine.IMVS_ALGORITHM_INIT_RESULT_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_ALGORITHM_INIT_RESULT_INFO));
				if (OnReportDataToVM != null)
				{
					OnReportDataToVM(algResultInfor);
				}
				break;
			}
			case 777u:
			{
				ImvsSdkDefine.IMVS_PROXY_CRASH_SP_INFO proxyCrashInfo = (ImvsSdkDefine.IMVS_PROXY_CRASH_SP_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_PROXY_CRASH_SP_INFO));
				if (OnProxyCrashNotice != null)
				{
					OnProxyCrashNotice(proxyCrashInfo);
				}
				break;
			}
			case 784u:
				_ = (ImvsSdkDefine.IMVS_GLOBALSCRIPT_CRASH_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_GLOBALSCRIPT_CRASH_INFO));
				break;
			case 785u:
			{
				ImvsSdkDefine.IMVS_GLOBALSCRIPT_REPORTDATA_INFO globalScrptReportInfo = (ImvsSdkDefine.IMVS_GLOBALSCRIPT_REPORTDATA_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_GLOBALSCRIPT_REPORTDATA_INFO));
				if (OnGlobalScriptRecvDataCallBack != null)
				{
					OnGlobalScriptRecvDataCallBack(globalScrptReportInfo);
				}
				break;
			}
			case 786u:
			{
				ImvsSdkDefine.IMVS_LOAD_MODULE_ERROR_INFO_LIST loadModuleInfoList = (ImvsSdkDefine.IMVS_LOAD_MODULE_ERROR_INFO_LIST)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_LOAD_MODULE_ERROR_INFO_LIST));
				if (OnModelLoadWarn != null)
				{
					OnModelLoadWarn(loadModuleInfoList);
				}
				break;
			}
			case 787u:
			{
				ImvsSdkDefine.IMVS_EXECUTE_STATE_AFTER_LOAD_INFO stExecuteState = (ImvsSdkDefine.IMVS_EXECUTE_STATE_AFTER_LOAD_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_EXECUTE_STATE_AFTER_LOAD_INFO));
				if (OnExecuteAfterLoad != null)
				{
					OnExecuteAfterLoad(stExecuteState);
				}
				break;
			}
			case 789u:
			{
				ImvsSdkDefine.IMVS_EXPORT_GROUP_BEGIN_INFO groupExportBeginInfo = (ImvsSdkDefine.IMVS_EXPORT_GROUP_BEGIN_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_EXPORT_GROUP_BEGIN_INFO));
				if (OnGroupExportBeginCallBack != null)
				{
					OnGroupExportBeginCallBack(groupExportBeginInfo);
				}
				break;
			}
			case 790u:
			{
				ImvsSdkDefine.IMVS_EXPORT_GROUP_END_INFO groupExportEndInfo = (ImvsSdkDefine.IMVS_EXPORT_GROUP_END_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_EXPORT_GROUP_END_INFO));
				if (OnGroupExportEndCallBack != null)
				{
					OnGroupExportEndCallBack(groupExportEndInfo);
				}
				break;
			}
			case 791u:
			{
				ImvsSdkDefine.IMVS_EXPORT_GROUP_PROGRESS_INFO groupExportProcessInfo = (ImvsSdkDefine.IMVS_EXPORT_GROUP_PROGRESS_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_EXPORT_GROUP_PROGRESS_INFO));
				if (OnGroupExportProcessCallBack != null)
				{
					OnGroupExportProcessCallBack(groupExportProcessInfo);
				}
				break;
			}
			case 792u:
			{
				ImvsSdkDefine.IMVS_IMPORT_GROUP_BEGIN_INFO groupImportBeginInfo = (ImvsSdkDefine.IMVS_IMPORT_GROUP_BEGIN_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_IMPORT_GROUP_BEGIN_INFO));
				if (OnGroupImportBeginCallBack != null)
				{
					OnGroupImportBeginCallBack(groupImportBeginInfo);
				}
				break;
			}
			case 793u:
			{
				ImvsSdkDefine.IMVS_IMPORT_GROUP_END_INFO groupImportEndInfo = (ImvsSdkDefine.IMVS_IMPORT_GROUP_END_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_IMPORT_GROUP_END_INFO));
				if (OnGroupImportEndCallBack != null)
				{
					OnGroupImportEndCallBack(groupImportEndInfo);
				}
				break;
			}
			case 800u:
			{
				ImvsSdkDefine.IMVS_IMPORT_GROUP_PROGRESS_INFO groupImportProcessInfo = (ImvsSdkDefine.IMVS_IMPORT_GROUP_PROGRESS_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_IMPORT_GROUP_PROGRESS_INFO));
				if (OnGroupImportProcessCallBack != null)
				{
					OnGroupImportProcessCallBack(groupImportProcessInfo);
				}
				break;
			}
			case 801u:
			{
				ImvsSdkDefine.IMVS_GROUP_NEW_MODULEID_NAME_INFO_LIST groupImportGuidInfoList = (ImvsSdkDefine.IMVS_GROUP_NEW_MODULEID_NAME_INFO_LIST)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_GROUP_NEW_MODULEID_NAME_INFO_LIST));
				if (OnGroupImportGuidCallBack != null)
				{
					OnGroupImportGuidCallBack(groupImportGuidInfoList);
				}
				break;
			}
			case 802u:
			{
				ImvsSdkDefine.IMVS_GROUP_IMPORT_INTERFACE_FILE_INFO groupImportInterfaceFileInfo = (ImvsSdkDefine.IMVS_GROUP_IMPORT_INTERFACE_FILE_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_GROUP_IMPORT_INTERFACE_FILE_INFO));
				if (OnGroupImportInterfaceFileCallBack != null)
				{
					OnGroupImportInterfaceFileCallBack(groupImportInterfaceFileInfo);
				}
				break;
			}
			case 822u:
			{
				ImvsSdkDefine.IMVS_GLOBAL_PROCESS_UI_OBJECT_INFO uiGlobalProcessObjectInfo = (ImvsSdkDefine.IMVS_GLOBAL_PROCESS_UI_OBJECT_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_GLOBAL_PROCESS_UI_OBJECT_INFO));
				if (OnUIGlobalProcessObjectIDCallBack != null)
				{
					OnUIGlobalProcessObjectIDCallBack(uiGlobalProcessObjectInfo);
				}
				break;
			}
			case 823u:
			{
				ImvsSdkDefine.IMVS_IMPORT_PROCESS_GET_UIDATA_INFO processImportUiDataInfo = (ImvsSdkDefine.IMVS_IMPORT_PROCESS_GET_UIDATA_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_IMPORT_PROCESS_GET_UIDATA_INFO));
				if (OnProcessImportUiDataCallBack != null)
				{
					OnProcessImportUiDataCallBack(processImportUiDataInfo);
				}
				break;
			}
			case 824u:
			{
				ImvsSdkDefine.IMVS_IMPORT_GROUP_GET_UIDATA_INFO groupImportUiDataInfo = (ImvsSdkDefine.IMVS_IMPORT_GROUP_GET_UIDATA_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_IMPORT_GROUP_GET_UIDATA_INFO));
				if (OnGroupImportUiDataCallBack != null)
				{
					OnGroupImportUiDataCallBack(groupImportUiDataInfo);
				}
				break;
			}
			case 805u:
			{
				ImvsSdkDefine.IMVS_EXPORT_PROCESS_BEGIN_INFO processExportBeginInfo = (ImvsSdkDefine.IMVS_EXPORT_PROCESS_BEGIN_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_EXPORT_PROCESS_BEGIN_INFO));
				if (OnProcessExportBeginCallBack != null)
				{
					OnProcessExportBeginCallBack(processExportBeginInfo);
				}
				break;
			}
			case 806u:
			{
				ImvsSdkDefine.IMVS_EXPORT_PROCESS_END_INFO processExportEndInfo = (ImvsSdkDefine.IMVS_EXPORT_PROCESS_END_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_EXPORT_PROCESS_END_INFO));
				if (OnProcessExportEndCallBack != null)
				{
					OnProcessExportEndCallBack(processExportEndInfo);
				}
				break;
			}
			case 807u:
			{
				ImvsSdkDefine.IMVS_EXPORT_PROCESS_PROGRESS_INFO processExportProgressInfo = (ImvsSdkDefine.IMVS_EXPORT_PROCESS_PROGRESS_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_EXPORT_PROCESS_PROGRESS_INFO));
				if (OnProcessExportProgressCallBack != null)
				{
					OnProcessExportProgressCallBack(processExportProgressInfo);
				}
				break;
			}
			case 808u:
			{
				ImvsSdkDefine.IMVS_IMPORT_PROCESS_BEGIN_INFO processImportBeginInfo = (ImvsSdkDefine.IMVS_IMPORT_PROCESS_BEGIN_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_IMPORT_PROCESS_BEGIN_INFO));
				if (OnProcessImportBeginCallBack != null)
				{
					OnProcessImportBeginCallBack(processImportBeginInfo);
				}
				break;
			}
			case 809u:
			{
				ImvsSdkDefine.IMVS_IMPORT_PROCESS_END_INFO processImportEndInfo = (ImvsSdkDefine.IMVS_IMPORT_PROCESS_END_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_IMPORT_PROCESS_END_INFO));
				if (OnProcessImportEndCallBack != null)
				{
					OnProcessImportEndCallBack(processImportEndInfo);
				}
				break;
			}
			case 816u:
			{
				ImvsSdkDefine.IMVS_IMPORT_PROCESS_PROGRESS_INFO processImportProgressInfo = (ImvsSdkDefine.IMVS_IMPORT_PROCESS_PROGRESS_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_IMPORT_PROCESS_PROGRESS_INFO));
				if (OnProcessImportProgressCallBack != null)
				{
					OnProcessImportProgressCallBack(processImportProgressInfo);
				}
				break;
			}
			case 818u:
			{
				ImvsSdkDefine.IMVS_IMPORT_PROCESS_MODULE_ID_INFO_LIST processImportGuidInfoList = (ImvsSdkDefine.IMVS_IMPORT_PROCESS_MODULE_ID_INFO_LIST)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_IMPORT_PROCESS_MODULE_ID_INFO_LIST));
				if (OnProcessImportGuidCallBack != null)
				{
					OnProcessImportGuidCallBack(processImportGuidInfoList);
				}
				break;
			}
			case 817u:
			{
				ImvsSdkDefine.IMVS_PROCESS_IMPORT_INTERFACE_FILE_INFO processImportInterfaceFileInfo = (ImvsSdkDefine.IMVS_PROCESS_IMPORT_INTERFACE_FILE_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_PROCESS_IMPORT_INTERFACE_FILE_INFO));
				if (OnProcessImportInterfaceFileCallBack != null)
				{
					OnProcessImportInterfaceFileCallBack(processImportInterfaceFileInfo);
				}
				break;
			}
			case 821u:
			{
				ImvsSdkDefine.IMVS_IMPORT_PROCESS_IGNOREGLOBALVAR_INFO processImportIgnoreGlobalVarInfo = (ImvsSdkDefine.IMVS_IMPORT_PROCESS_IGNOREGLOBALVAR_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_IMPORT_PROCESS_IGNOREGLOBALVAR_INFO));
				if (OnProcessImportIgnoreGlobalVarCallBack != null)
				{
					OnProcessImportIgnoreGlobalVarCallBack(processImportIgnoreGlobalVarInfo);
				}
				break;
			}
			case 825u:
			{
				ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST reportModuleStatusInfo = (ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_REPORT_MODULE_STATUS_INFO_LIST));
				if (OnReportModuleStatusCallBack != null)
				{
					OnReportModuleStatusCallBack(reportModuleStatusInfo);
				}
				break;
			}
			case 788u:
			{
				ImvsSdkDefine.IMVS_PROCEDURE_UNREGISTER_INFO procedureUnregisterInfo = (ImvsSdkDefine.IMVS_PROCEDURE_UNREGISTER_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_PROCEDURE_UNREGISTER_INFO));
				if (OnProcedureUnRegisterCallBack != null)
				{
					OnProcedureUnRegisterCallBack(procedureUnregisterInfo);
				}
				break;
			}
			case 832u:
			{
				ImvsSdkDefine.IMVS_CLOSE_SOLUTION_STATUS_INFO closeSolInfo = (ImvsSdkDefine.IMVS_CLOSE_SOLUTION_STATUS_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_CLOSE_SOLUTION_STATUS_INFO));
				if (OnCloseSolutionCallBack != null)
				{
					OnCloseSolutionCallBack(closeSolInfo);
				}
				break;
			}
			case 1280u:
			{
				ImvsSdkDefine.IMVS_REPORT_DATAQUEUE_INFO dataQueueReportInfo = (ImvsSdkDefine.IMVS_REPORT_DATAQUEUE_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_REPORT_DATAQUEUE_INFO));
				if (OnDataQueueReportDataCallBack != null)
				{
					OnDataQueueReportDataCallBack(dataQueueReportInfo);
				}
				break;
			}
			case 1024u:
			{
				ImvsSdkDefine.IMVS_COMMU_REPORT_DATA_INFO reportDataInfo2 = (ImvsSdkDefine.IMVS_COMMU_REPORT_DATA_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_COMMU_REPORT_DATA_INFO));
				if (OnCommuRecvDataCallBack != null)
				{
					OnCommuRecvDataCallBack(reportDataInfo2);
				}
				break;
			}
			case 1025u:
			{
				ImvsSdkDefine.IMVS_COMMU_REPORT_DATA_INFO reportDataInfo = (ImvsSdkDefine.IMVS_COMMU_REPORT_DATA_INFO)Marshal.PtrToStructure(iMVS_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkDefine.IMVS_COMMU_REPORT_DATA_INFO));
				if (OnCommuStatusCallBack != null)
				{
					OnCommuStatusCallBack(reportDataInfo);
				}
				break;
			}
			}
		}
		catch (VmException)
		{
		}
		catch (Exception ex2)
		{
			LogHelper.Error("delegateOutputCallBackFunc内部抛出异常：" + ex2.Message + ", 堆栈信息：" + ex2.StackTrace);
			throw;
		}
	}

	private static void ParseModuleRunResults(object stModuleRunResults)
	{
		if (stModuleRunResults is ImvsSdkDefine.IMVS_MODULE_WORK_STAUS)
		{
			_ = (ImvsSdkDefine.IMVS_MODULE_WORK_STAUS)stModuleRunResults;
		}
		else if (stModuleRunResults is ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX)
		{
			_ = (ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX)stModuleRunResults;
		}
	}

	private static void ParseModuleResults(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX stModuleResult)
	{
		try
		{
			string key = Marshal.PtrToStringAuto(stModuleResult.pstrModuleName);
			if (!moduleNameIndexMap.ContainsKey(key))
			{
				return;
			}
			switch (moduleNameIndexMap[key])
			{
			case 0:
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX[] array = ExternalCallHelper.PtrToStructurs<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX>(stModuleResult.pInfo, stModuleResult.nResultNum);
				for (int i = 0; i < array.Length; i++)
				{
					ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX iMVS_MODULE_RESULT_INFO_EX2 = array[i];
					switch (iMVS_MODULE_RESULT_INFO_EX2.nParamType)
					{
					case 1:
						switch (StringUtil.UTF8GetString(iMVS_MODULE_RESULT_INFO_EX2.strParamName))
						{
						case "width":
							if (iMVS_MODULE_RESULT_INFO_EX2.nValueNum > 0)
							{
								ExternalCallHelper.PtrToStructurs<int>(iMVS_MODULE_RESULT_INFO_EX2.pIntValue, iMVS_MODULE_RESULT_INFO_EX2.nValueNum);
							}
							break;
						case "height":
							if (iMVS_MODULE_RESULT_INFO_EX2.nValueNum > 0)
							{
								ExternalCallHelper.PtrToStructurs<int>(iMVS_MODULE_RESULT_INFO_EX2.pIntValue, iMVS_MODULE_RESULT_INFO_EX2.nValueNum);
							}
							break;
						case "pixelformat":
							if (iMVS_MODULE_RESULT_INFO_EX2.nValueNum > 0)
							{
								ExternalCallHelper.PtrToStructurs<int>(iMVS_MODULE_RESULT_INFO_EX2.pIntValue, iMVS_MODULE_RESULT_INFO_EX2.nValueNum);
							}
							break;
						}
						break;
					case 4:
					{
						string strA2 = StringUtil.UTF8GetString(iMVS_MODULE_RESULT_INFO_EX2.strParamName);
						if (string.Compare(strA2, "image") == 0 && iMVS_MODULE_RESULT_INFO_EX2.nValueNum > 0)
						{
							ExternalCallHelper.PtrToStructurs<ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX>(iMVS_MODULE_RESULT_INFO_EX2.pImageValue, iMVS_MODULE_RESULT_INFO_EX2.nValueNum);
						}
						break;
					}
					}
				}
				break;
			}
			case 1:
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX[] array = ExternalCallHelper.PtrToStructurs<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX>(stModuleResult.pInfo, stModuleResult.nResultNum);
				for (int i = 0; i < array.Length; i++)
				{
					ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX iMVS_MODULE_RESULT_INFO_EX3 = array[i];
					switch (iMVS_MODULE_RESULT_INFO_EX3.nParamType)
					{
					case 1:
						switch (StringUtil.UTF8GetString(iMVS_MODULE_RESULT_INFO_EX3.strParamName))
						{
						case "width":
							if (iMVS_MODULE_RESULT_INFO_EX3.nValueNum > 0)
							{
								ExternalCallHelper.PtrToStructurs<int>(iMVS_MODULE_RESULT_INFO_EX3.pIntValue, iMVS_MODULE_RESULT_INFO_EX3.nValueNum);
							}
							break;
						case "height":
							if (iMVS_MODULE_RESULT_INFO_EX3.nValueNum > 0)
							{
								ExternalCallHelper.PtrToStructurs<int>(iMVS_MODULE_RESULT_INFO_EX3.pIntValue, iMVS_MODULE_RESULT_INFO_EX3.nValueNum);
							}
							break;
						case "pixelformat":
							if (iMVS_MODULE_RESULT_INFO_EX3.nValueNum > 0)
							{
								ExternalCallHelper.PtrToStructurs<int>(iMVS_MODULE_RESULT_INFO_EX3.pIntValue, iMVS_MODULE_RESULT_INFO_EX3.nValueNum);
							}
							break;
						}
						break;
					case 4:
					{
						string strA3 = StringUtil.UTF8GetString(iMVS_MODULE_RESULT_INFO_EX3.strParamName);
						if (string.Compare(strA3, "image") == 0 && iMVS_MODULE_RESULT_INFO_EX3.nValueNum > 0)
						{
							ExternalCallHelper.PtrToStructurs<ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX>(iMVS_MODULE_RESULT_INFO_EX3.pImageValue, iMVS_MODULE_RESULT_INFO_EX3.nValueNum);
						}
						break;
					}
					}
				}
				break;
			}
			case 105:
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX[] array = ExternalCallHelper.PtrToStructurs<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX>(stModuleResult.pInfo, stModuleResult.nResultNum);
				for (int i = 0; i < array.Length; i++)
				{
					ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX iMVS_MODULE_RESULT_INFO_EX = array[i];
					switch (iMVS_MODULE_RESULT_INFO_EX.nParamType)
					{
					case 1:
						switch (StringUtil.UTF8GetString(iMVS_MODULE_RESULT_INFO_EX.strParamName))
						{
						case "width":
							if (iMVS_MODULE_RESULT_INFO_EX.nValueNum > 0)
							{
								ExternalCallHelper.PtrToStructurs<int>(iMVS_MODULE_RESULT_INFO_EX.pIntValue, iMVS_MODULE_RESULT_INFO_EX.nValueNum);
							}
							break;
						case "height":
							if (iMVS_MODULE_RESULT_INFO_EX.nValueNum > 0)
							{
								ExternalCallHelper.PtrToStructurs<int>(iMVS_MODULE_RESULT_INFO_EX.pIntValue, iMVS_MODULE_RESULT_INFO_EX.nValueNum);
							}
							break;
						case "pixelformat":
							if (iMVS_MODULE_RESULT_INFO_EX.nValueNum > 0)
							{
								ExternalCallHelper.PtrToStructurs<int>(iMVS_MODULE_RESULT_INFO_EX.pIntValue, iMVS_MODULE_RESULT_INFO_EX.nValueNum);
							}
							break;
						}
						break;
					case 4:
					{
						string strA = StringUtil.UTF8GetString(iMVS_MODULE_RESULT_INFO_EX.strParamName);
						if (string.Compare(strA, "image") == 0 && iMVS_MODULE_RESULT_INFO_EX.nValueNum > 0)
						{
							ExternalCallHelper.PtrToStructurs<ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX>(iMVS_MODULE_RESULT_INFO_EX.pImageValue, iMVS_MODULE_RESULT_INFO_EX.nValueNum);
						}
						break;
					}
					}
				}
				break;
			}
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	private static void ParseWorkStatus(ImvsSdkDefine.IMVS_MODULE_WORK_STAUS workStatusInfo)
	{
	}
}
