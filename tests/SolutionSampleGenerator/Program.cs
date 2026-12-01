using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using SunEyeVision.Application;
using SunEyeVision.Domain.Persistence;
using SunEyeVision.Domain.Workflows;
using SunEyeVision.Plugin.Runtime;

// 一次性样例生成器：造一份自研格式（Schema 5–8）的方案文件，用于验证原厂画布投影。
// 用法：SolutionSampleGenerator <输出 .Sev 路径>
// 前置：环境变量 S2_PRODUCT_ROOT 指向 Release 载荷目录。

string outputPath = args.Length > 0
    ? Path.GetFullPath(args[0])
    : Path.Combine(AppContext.BaseDirectory, "sample.Sev");
string productRoot = Environment.GetEnvironmentVariable("S2_PRODUCT_ROOT")
    ?? throw new InvalidOperationException("必须显式指定 S2_PRODUCT_ROOT 正式载荷目录。");

string directory = Path.GetDirectoryName(outputPath)!;
Directory.CreateDirectory(directory);

RuntimeDirectorySnapshot runtime = new ReleasePayloadAuthority(productRoot).PrepareRuntimeDirectory();
using var manager = new DocumentSessionManager(runtime);
DocumentSession session = manager.CreateNew("样例方案");
WorkflowDefinition flow = session.GetWorkflows().Single();

var addDraft = session.PrepareGraphEdit(flow.Id);
NodeDefinition source = session.CreateNode(addDraft, "ImageLoad", new CanvasPoint(120, 120));
NodeDefinition blob = session.CreateNode(addDraft, "BlobAnalysis", new CanvasPoint(380, 200));
session.CommitGraphEdit(addDraft, "建节点");

var linkDraft = session.PrepareGraphEdit(flow.Id);
linkDraft.AddConnection(new ConnectionDefinition(
    Guid.NewGuid().ToString("N"), source.Id, blob.Id, "RightPort", "LeftPort"));
session.CommitGraphEdit(linkDraft, "连线");

var types = new FrozenVariableTypeCatalog(Array.Empty<KeyValuePair<string, string>>());
session.SaveAs(outputPath, Path.Combine(directory, "backup"), directory, types, new JsonSerializerOptions(), _ => null);
Console.WriteLine(outputPath);
