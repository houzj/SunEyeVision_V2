using System;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Manifest;
using SunEyeVision.Plugin.Contracts.Results.Presentation;

namespace SunEyeVision.Tool.ImageSource.Runtime;

/// <summary>
/// 图像源的声明唯一真源。
/// <para>
/// 依据：原件 <c>ImageSourceModuleAlgorithm.xml</c>（20 项参数与默认值）与
/// <c>ImageSourceModuleAlgorithmTab.xml</c>（页签 <c>Tab_Basic Params</c> / <c>Tab_Trigger</c> / <c>Tab_Subscribe_File</c>）。
/// 参数 <c>Id</c> 使用本方设置字段身份（<c>ImageSourceFields</c>），标签与默认值沿用原件，
/// 避免同一参数出现两套 key。
/// </para>
/// </summary>
internal static class ImageSourceManifest
{
    private const string BasicSection = "图像输入";
    private const string TriggerSection = "采集触发";
    private const string SubscribeSection = "订阅目录";

    public static ToolManifest Value { get; } = Build();

    private static ToolManifest Build() => new(
        ImageSourceTool.Id,
        "图像源",
        "提供图像输入：本地图像、相机采集或订阅目录，输出当前图像与图像名称",
        "image-source",
        "Collection",
        0,
        new[]
        {
            // 原件 ImageSourceType=1（本地图像为默认来源）。
            new ToolParameterDeclaration(ImageSourceFields.SourceKind, "图像源类型", BasicSection, DataType.Text, "local",
                propertyName: nameof(ImageSourceSettings.SourceKind)),
            // 原件 ShowImageName=True。
            new ToolParameterDeclaration(ImageSourceFields.ShowImageName, "显示图像名称", BasicSection, DataType.Boolean, true,
                propertyName: nameof(ImageSourceSettings.ShowImageName)),
            // 原件 OutMono8=False。
            new ToolParameterDeclaration("output.mono8", "输出Mono8", BasicSection, DataType.Boolean, false,
                propertyName: nameof(ImageSourceSettings.OutputMono8)),
            // 原件 SolSaveImageData=False。
            new ToolParameterDeclaration(ImageSourceFields.SaveImages, "保存图像数据", BasicSection, DataType.Boolean, false,
                propertyName: nameof(ImageSourceSettings.SaveImages)),
            // 原件 AutoPlay=True。
            new ToolParameterDeclaration("local.auto-switch", "自动切换", TriggerSection, DataType.Boolean, true,
                propertyName: nameof(ImageSourceSettings.AutoSwitch)),
            // 原件 AutoStop=False。
            new ToolParameterDeclaration("local.stop-at-last", "最后一张停止", TriggerSection, DataType.Boolean, false,
                propertyName: nameof(ImageSourceSettings.StopAtLast)),
            // 原件 Interval=0。
            new ToolParameterDeclaration("trigger.interval", "采集间隔", TriggerSection, DataType.Integer, 0L,
                minimum: 0, maximum: int.MaxValue, step: 1, decimals: 0, storage: NumericStorage.Int32),
            // 原件 TriggerStringEnable=False。
            new ToolParameterDeclaration(ImageSourceFields.TriggerFilterEnabled, "启用触发过滤", TriggerSection, DataType.Boolean, false,
                propertyName: nameof(ImageSourceSettings.TriggerFilterEnabled)),
            // 原件 IsSubscribeFolderMode=False。
            new ToolParameterDeclaration(ImageSourceFields.SubscribeFolder, "订阅目录模式", SubscribeSection, DataType.Boolean, false,
                propertyName: nameof(ImageSourceSettings.SubscribeFolder)),
            // 原件 SubscribeFolderPath 为空。
            new ToolParameterDeclaration(ImageSourceFields.FolderPath, "订阅目录", SubscribeSection, DataType.Text, string.Empty,
                propertyName: nameof(ImageSourceSettings.FolderPath))
        },
        // 行端口沿用图像输出；原厂 Display.xml 只有 OutputImage 一个图像对象。
        new ToolResultDeclaration(null,
            new[]
            {
                new ToolResultField("image", "图像", TypeRef.ResourceOf(ResourceKind.Image), nullable: true),
                new ToolResultField("image-name", "图像名称", DataType.Text, nullable: true)
            },
            kind: ResultProjectionKind.PropertyList,
            shape: ToolResultShape.PropertyList,
            // 结果区图像下拉按原厂 Display.xml 的 OutputImage 命名。
            imageObjects: new[]
            {
                new ToolResultImageObject("image", "输出图像数据")
            }),
        new ToolDisplayDeclaration(Array.Empty<ToolDisplayItem>()),
        sections: new[]
        {
            new ToolSectionDeclaration("基本参数", "图像输入", sourceCategory: "Tab_Basic Params", canTriggerRun: true),
            new ToolSectionDeclaration("触发", "采集触发", sourceCategory: "Tab_Trigger", canTriggerRun: true),
            new ToolSectionDeclaration("订阅文件", "订阅目录", sourceCategory: "Tab_Subscribe_File", canTriggerRun: true)
        },
        nodeDisplayType: "IMAGE");
}
