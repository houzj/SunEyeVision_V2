using System;
using SunEyeVision.Core;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("用法: SolProbe <方案文件> [输出文件]");
            return 2;
        }

        SevSolutionFileStore.SolutionFile file = SevSolutionPackageCodec.Read(args[0]);
        Dump("原始 " + args[0], file);

        // 可选：--set 参数名=新值，用于验证"改一个参数"后保存只动对应字节。
        for (int i = 2; i < args.Length - 1; i++)
        {
            if (args[i] != "--set")
            {
                continue;
            }
            string[] pair = args[i + 1].Split('=');
            if (pair.Length != 2)
            {
                Console.WriteLine("--set 格式应为 名称=值");
                return 2;
            }
            bool applied = false;
            foreach (SevSolutionFileStore.ModuleNode procedure in file.Procedures)
            {
                foreach (SevSolutionFileStore.ModuleNode child in procedure.Children)
                {
                    if (child.Params.ContainsKey(pair[0]))
                    {
                        Console.WriteLine("改参数: [" + child.Name + "] " + pair[0]
                            + " : " + child.Params[pair[0]] + " -> " + pair[1]);
                        child.Params[pair[0]] = pair[1];
                        applied = true;
                    }
                }
            }
            if (!applied)
            {
                Console.WriteLine("未找到参数: " + pair[0]);
            }
        }

        if (args.Length > 1)
        {
            SevSolutionPackageCodec.Write(file, args[1]);
            Console.WriteLine();
            Console.WriteLine("已写出: " + args[1]);

            SevSolutionFileStore.SolutionFile again = SevSolutionPackageCodec.Read(args[1]);
            Console.WriteLine();
            Dump("回读 " + args[1], again);

            Console.WriteLine();
            Console.WriteLine("=== 往返一致性 ===");
            Console.WriteLine("流程数: " + file.Procedures.Count + " -> " + again.Procedures.Count);
            Console.WriteLine("连线数: " + file.Connections.Count + " -> " + again.Connections.Count);
        }
        return 0;
    }

    private static void Dump(string label, SevSolutionFileStore.SolutionFile file)
    {
        Console.WriteLine("=== " + label + " ===");
        Console.WriteLine("方案: " + file.SolutionName + "  版本: " + file.ProductVersion);
        Console.WriteLine("流程 " + file.Procedures.Count + " 个:");
        foreach (SevSolutionFileStore.ModuleNode procedure in file.Procedures)
        {
            Console.WriteLine(string.Format("  [{0}] {1}  子模块 {2} 个", procedure.Id, procedure.Name, procedure.Children.Count));
            foreach (SevSolutionFileStore.ModuleNode child in procedure.Children)
            {
                Console.WriteLine(string.Format("    [{0}] {1,-22} 参数 {2} 个  界面参数 {3} 个",
                    child.Id, child.Name, child.Params.Count, child.UiParams.Count));
                int shown = 0;
                foreach (System.Collections.Generic.KeyValuePair<string, string> pair in child.Params)
                {
                    if (shown++ >= 6)
                    {
                        break;
                    }
                    Console.WriteLine(string.Format("        {0} = {1}", pair.Key, pair.Value));
                }
            }
        }
        Console.WriteLine("连线 " + file.Connections.Count + " 条:");
        foreach (SevSolutionFileStore.ConnectionNode connection in file.Connections)
        {
            Console.WriteLine(string.Format("  {0}.{1} -> {2}.{3}",
                connection.SrcModuleId, connection.SrcPort ?? "?", connection.DstModuleId, connection.DstPort ?? "?"));
        }
    }
}
