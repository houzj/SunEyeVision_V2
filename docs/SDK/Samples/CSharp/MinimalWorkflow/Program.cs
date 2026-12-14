using System;
using SunEyeVision.PlatformSDKCS;

internal static class Program
{
    // 必须保持委托实例存活到 DestroyHandle 之后，避免回调被 GC 回收。
    private static delegateOutputCallBack _callback;

    private static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("用法：MinimalWorkflow <方案路径> <流程ID>");
            return 2;
        }

        string solutionPath = args[0];
        uint processId = uint.Parse(args[1]);

        IntPtr handle = IntPtr.Zero;
        int code = ServerSDKAPI.IMVS_PF_CreateHandle(ref handle);
        if (code != 0 || handle == IntPtr.Zero)
        {
            Console.Error.WriteLine($"CreateHandle 失败：0x{code:X8}");
            return code != 0 ? code : -1;
        }

        try
        {
            _callback = (info, user) =>
            {
                Console.WriteLine($"收到结果回调：pInfo=0x{info.ToInt64():X}");
            };
            code = ServerSDKAPI.IMVS_RegisterOutputPlatformInfoCallBack(handle, _callback, IntPtr.Zero);
            if (code != 0)
            {
                Console.Error.WriteLine($"注册回调失败：0x{code:X8}");
                return code;
            }

            code = ServerSDKAPI.IMVS_LoadSolution(handle, solutionPath, string.Empty);
            if (code != 0)
            {
                Console.Error.WriteLine($"加载方案失败：0x{code:X8}");
                return code;
            }

            code = ServerSDKAPI.IMVS_ExecuteOnce_V30(handle, processId, null, false);
            if (code != 0)
            {
                Console.Error.WriteLine($"执行失败：0x{code:X8}");
                return code;
            }

            return 0;
        }
        finally
        {
            ServerSDKAPI.IMVS_PF_DestroyHandle(handle);
        }
    }
}
