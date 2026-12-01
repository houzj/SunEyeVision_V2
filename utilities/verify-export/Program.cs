using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Manifest;

// 与 ImageSourceOutput.Display 的真实结构一致：图像节点带 数据/宽/高/格式 四个子字段。
var nodes = OutputDisplayNode.Freeze(new[]
{
    new OutputDisplayNode("Image", "图像", new[]
    {
        new OutputDisplayNode("ImageData", "图像数据"),
        new OutputDisplayNode("ImageWidth", "图像宽度"),
        new OutputDisplayNode("ImageHeight", "图像高度"),
        new OutputDisplayNode("ImageFormat", "图像像素格式"),
    }),
    new OutputDisplayNode("FrameId", "帧号"),
    new OutputDisplayNode("ModuleStatus", "模块状态", displayInResultPanel: false)
});

string xml = ManifestXmlExporter.ToDisplayXml(nodes);
Console.WriteLine(xml);
