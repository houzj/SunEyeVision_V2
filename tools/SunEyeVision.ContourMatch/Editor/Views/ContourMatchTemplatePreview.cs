using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Tool.ContourMatch.Runtime;
using Point2 = SunEyeVision.Plugin.Contracts.Point2;

namespace SunEyeVision.Tool.ContourMatch.Wpf.Views;

/// <summary>
/// 模板列表的 98×98 缩略图。
///
/// 原厂右侧预览的 ImageSource 来自 ModelImageData，而不是裸的 CurImageDataA：
/// RefreshModelImageData 之后模型轮廓已经叠加到缩略图上。
/// 这里用同一份训练图像 + HALCON 模型轮廓生成只读缩略图，
/// 避免「列表已更新但右侧仍是旧图/空图」。
/// </summary>
internal static class ContourMatchTemplatePreview
{
    /// <summary>原厂右侧预览图边长（featurematchconfigpanal.xaml:210 Width/Height=98）。</summary>
    internal const int PreviewEdge = 98;

    /// <summary>生成缩略图；调用方负责在无图时回退到默认图。</summary>
    internal static BitmapSource Build(ContourMatchTemplate template, byte[] pixels, Point fallbackCenter)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(pixels);

        var width = template.ImageWidth;
        var height = template.ImageHeight;
        var source = BitmapSource.Create(width, height, 96, 96, PixelFormats.Gray8, null, pixels, width);
        source.Freeze();

        var points = template.ReadOutlinePoints();
        var pose = template.PreviewPose;
        var column = pose?.Column ?? fallbackCenter.X;
        var row = pose?.Row ?? fallbackCenter.Y;
        var angle = pose?.Angle ?? 0d;
        var sx = pose?.ScaleX ?? 1d;
        var sy = pose?.ScaleY ?? 1d;
        var cos = Math.Cos(angle);
        var sin = Math.Sin(angle);
        Point Map(Point2 p) => new(
            column + cos * sx * p.X - sin * sy * p.Y,
            row + sin * sx * p.X + cos * sy * p.Y);

        var mapped = points.Select(Map).ToArray();
        var minX = mapped.Length == 0 ? 0 : mapped.Min(p => p.X);
        var minY = mapped.Length == 0 ? 0 : mapped.Min(p => p.Y);
        var maxX = mapped.Length == 0 ? width : mapped.Max(p => p.X);
        var maxY = mapped.Length == 0 ? height : mapped.Max(p => p.Y);
        var padding = Math.Max(4d, Math.Max(maxX - minX, maxY - minY) * 0.08d);
        var cropX = Math.Clamp((int)Math.Floor(minX - padding), 0, Math.Max(0, width - 1));
        var cropY = Math.Clamp((int)Math.Floor(minY - padding), 0, Math.Max(0, height - 1));
        var cropRight = Math.Clamp((int)Math.Ceiling(maxX + padding), cropX + 1, width);
        var cropBottom = Math.Clamp((int)Math.Ceiling(maxY + padding), cropY + 1, height);
        var cropWidth = Math.Max(1, cropRight - cropX);
        var cropHeight = Math.Max(1, cropBottom - cropY);
        var cropped = new CroppedBitmap(source, new Int32Rect(cropX, cropY, cropWidth, cropHeight));
        cropped.Freeze();

        // 原厂 RefreshModelImageData：先按 98 长边等比缩图，再在缩略图坐标里逐点写绿点。
        // 若先画点再整体缩小，点会被一起缩到看不见。
        var ratio = Math.Min(1d, PreviewEdge / (double)Math.Max(cropWidth, cropHeight));
        var targetWidth = Math.Max(1, (int)Math.Round(cropWidth * ratio));
        var targetHeight = Math.Max(1, (int)Math.Round(cropHeight * ratio));
        var scaled = new TransformedBitmap(cropped,
            new ScaleTransform((double)targetWidth / cropWidth, (double)targetHeight / cropHeight));
        scaled.Freeze();

        var visual = new DrawingVisual();
        RenderOptions.SetBitmapScalingMode(visual, BitmapScalingMode.NearestNeighbor);
        using (var dc = visual.RenderOpen())
        {
            dc.DrawImage(scaled, new Rect(0, 0, targetWidth, targetHeight));
            // 原厂 RefreshPoints 逐点绘制 MicroPoint，不把相邻点连成折线；
            // 连线会让缩略图比窗口显示出更多细节。
            var brush = new SolidColorBrush(Color.FromRgb(0x66, 0xFF, 0x00));
            brush.Freeze();
            foreach (var point in mapped)
            {
                var x = (point.X - cropX) * targetWidth / cropWidth;
                var y = (point.Y - cropY) * targetHeight / cropHeight;
                dc.DrawRectangle(brush, null, new Rect(x, y, 2, 2));
            }
        }

        var bitmap = new RenderTargetBitmap(targetWidth, targetHeight, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        bitmap.Freeze();
        return bitmap;
    }

    /// <summary>训练样本的检测框/掩膜中心；解码失败时退回图像中心。</summary>
    internal static Point TrainingCenter(string trainingPayload, int width, int height)
    {
        try
        {
            var document = TemplateTrainingCodec.Decode(trainingPayload);
            var centers = RoiDocumentValue.Items(document, RoiDocumentValue.Inspection)
                .Concat(RoiDocumentValue.Items(document, RoiDocumentValue.Mask))
                .Select(item => item.Get<RecordValue>("shape"))
                .Select(shape =>
                {
                    if (shape.Get<string>("kind") == "polygon")
                    {
                        var vertices = shape.Get<SequenceValue>("vertices").Cast<RecordValue>()
                            .Select(p => new Point(p.Get<double>("x"), p.Get<double>("y"))).ToArray();
                        return vertices.Length == 0
                            ? new Point(width / 2d, height / 2d)
                            : new Point((vertices.Min(p => p.X) + vertices.Max(p => p.X)) / 2d,
                                (vertices.Min(p => p.Y) + vertices.Max(p => p.Y)) / 2d);
                    }
                    var center = shape.Get<RecordValue>("center");
                    return new Point(center.Get<double>("x"), center.Get<double>("y"));
                }).ToArray();
            return centers.Length == 0
                ? new Point(width / 2d, height / 2d)
                : new Point(centers.Average(p => p.X), centers.Average(p => p.Y));
        }
        catch (Exception)
        {
            return new Point(width / 2d, height / 2d);
        }
    }
}
