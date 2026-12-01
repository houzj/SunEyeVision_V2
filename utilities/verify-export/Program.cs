using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Manifest;

var nodes = OutputDisplayNode.Freeze(new[]
{
    new OutputDisplayNode("Image", "图像", new[]
    {
        new OutputDisplayNode("ImageData", "图像数据"),
        new OutputDisplayNode("ImageWidth", "图像宽度"),
    }),
    new OutputDisplayNode("FrameId", "帧号"),
    new OutputDisplayNode("ModuleStatus", "模块状态", displayInResultPanel: false)
});

string xml = ManifestXmlExporter.ToDisplayXml(nodes);
Console.WriteLine(xml);
string path = ManifestXmlExporter.WriteDisplayXml(nodes, Path.Combine(Path.GetTempPath(), "syv-export"), "Display.xml");
Console.WriteLine("WROTE: " + path);
