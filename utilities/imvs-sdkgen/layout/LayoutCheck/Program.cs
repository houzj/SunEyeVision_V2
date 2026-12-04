using System;
using System.Runtime.InteropServices;
using SunEyeVision.ImvsSdk.Native;

namespace SunEyeVision.ImvsSdk.LayoutCheck;

/// <summary>逐结构体打印托管侧布局尺寸，供与 C++ sizeof 对照。</summary>
internal static class Program
{
    private static void Print(Type type)
    {
        Console.WriteLine("{0} {1}", type.Name, Marshal.SizeOf(type));
    }

    private static int Main()
    {
        Print(typeof(IMVS_PF_MODULE_INFO));
        Print(typeof(IMVS_PF_MODULE_INFO_LIST));
        Print(typeof(IMVS_PF_MODULE_PARAM));
        Print(typeof(IMVS_PF_MODULE_PARAM_LIST));
        Print(typeof(IMVS_PF_FILTER_MODULE));
        Print(typeof(IMVS_PF_FILTER_DATATYPE));
        Print(typeof(IMVS_PF_FILTER_CONDITION_LIST));
        Print(typeof(IMVS_PF_SAVE_SOLUTION_INPUT));
        Print(typeof(IMVS_PF_IMPORT_MODULE_DATA));
        Print(typeof(IMVS_PF_IMPORT_MODULE_DATA_INPUT));
        Print(typeof(IMVS_PF_SOLUTION_VERSION_INFO));
        Print(typeof(IMVS_PF_PROCESS_INFO));
        Print(typeof(IMVS_PF_PROCESS_INFO_LIST));
        Print(typeof(IMVS_PF_CAMERA_PIC_INFO));
        Print(typeof(IMVS_PF_CAMERA_PIC_INFO_LIST));
        Print(typeof(IMVS_PF_FRONTEDWND_HANDLE_INFO));
        Print(typeof(IMVS_PF_FRONTEDWND_HANDLE_LIST));
        Print(typeof(IMVS_PF_IMAGE_DATA_INFO));
        Print(typeof(IMVS_PF_INPUT_IMAGE_INFO));
        Print(typeof(IMVS_PF_COMM_BINARY_DATA_INFO));
        Print(typeof(IMVS_PF_NORMAL_BINARY_DATA_INFO));
        Print(typeof(IMVS_PF_SET_BINARY_DATA_INFO));
        Print(typeof(IMVS_PF_GET_BINARY_DATA_LEN_INFO));
        Print(typeof(IMVS_PF_GET_BINARY_DATA_INFO));
        Print(typeof(IMVS_PF_IMPORT_PROCESS_INFO));
        return 0;
    }
}
