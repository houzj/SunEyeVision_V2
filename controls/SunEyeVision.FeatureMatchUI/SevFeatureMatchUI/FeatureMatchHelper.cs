using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using SunEyeVision.Controls.RenderInterface;
using SunEyeVision.Data;
using SunEyeVision.PcUi.ImageView;
using SunEyeVision.Log;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 模型辅助操作（原厂 VM.ModuleControl.FeatureMatchHelper 中本面板用到的方法）。
///
/// 原厂 <c>RefreshModelImageData</c> 按 ROI 外接范围裁剪原图、重采样成 98px 的 RGB24 缩略图，
/// 再把 <c>PointsData</c> 的边缘点画成绿点（反编译
/// <c>VM.ModuleControl.FeatureMatchHelper.RefreshModelImageData</c>，程序集
/// <c>Applications\myLibs\VM.ModuleControl.dll</c>）。这里按同一算法实现，只把 ROI 类型换成本方接口。
/// </summary>
internal static class FeatureMatchHelper
{
	/// <summary>取模型轮廓点；原厂即转发到模型数据自身的虚方法（子类可覆盖）。</summary>
	public static int GetOutLinePoints(FeaturepatMatchDialogDataBase featurepatMatchData)
	{
		return featurepatMatchData.GetOutLinePoints();
	}

	/// <summary>
	/// 按当前模型数据生成缩略图（ROI 外接范围裁剪 + 98px 重采样 + 边缘点绿点），与原厂同算法。
	/// </summary>
	public static void RefreshModelImageData(FeaturepatMatchDialogDataBase model, bool isMarkFind = false)
	{
		if (model == null || model.CurImageDataA == null)
		{
			return;
		}
		ImageData source = model.CurImageDataA;
		if (source.ImageBuffer == null || source.Width <= 0 || source.Height <= 0)
		{
			return;
		}

		double minX = source.Width;
		double minY = source.Height;
		double maxX = 0.0;
		double maxY = 0.0;
		bool hasIncludeRoi = false;
		if (model.ItemsData != null)
		{
			foreach (IROI item in model.ItemsData)
			{
				if (item is IROISign sign && sign.Sign == false)
				{
					continue;
				}
				GetRoiBounds(item, ref minX, ref minY, ref maxX, ref maxY);
				hasIncludeRoi = true;
			}
		}
		if (!hasIncludeRoi)
		{
			minX = 0.0;
			minY = 0.0;
			maxX = source.Width;
			maxY = source.Height;
		}
		minX = Math.Max(minX, 0.0);
		minY = Math.Max(minY, 0.0);
		maxX = Math.Min(maxX, source.Width);
		maxY = Math.Min(maxY, source.Height);
		int cropWidth = (int)(maxX - minX);
		int cropHeight = (int)(maxY - minY);
		if (cropWidth <= 0 || cropHeight <= 0)
		{
			return;
		}

		int thumbWidth;
		int thumbHeight;
		double aspect = (double)cropHeight / cropWidth;
		if (isMarkFind)
		{
			if (aspect <= 17.0 / 24.0)
			{
				thumbWidth = 336;
				thumbHeight = (int)(thumbWidth * aspect + 0.5);
			}
			else
			{
				thumbHeight = 238;
				thumbWidth = (int)(thumbHeight / aspect + 0.5);
			}
		}
		else if (aspect <= 1.0)
		{
			thumbWidth = 98;
			thumbHeight = (int)(thumbWidth * aspect) + 1;
		}
		else
		{
			thumbHeight = 98;
			thumbWidth = (int)(thumbHeight / aspect) + 1;
		}
		if (thumbWidth <= 0 || thumbHeight <= 0)
		{
			return;
		}

		byte[] buffer = new byte[thumbWidth * thumbHeight * 3];
		for (int row = 0; row < thumbHeight; row++)
		{
			int sourceRow = (int)(minY + (double)row / thumbHeight * cropHeight);
			for (int column = 0; column < thumbWidth; column++)
			{
				int sourceColumn = (int)(minX + (double)column / thumbWidth * cropWidth);
				byte value = source.ImageBuffer[sourceRow * source.Width + sourceColumn];
				int target = 3 * (row * thumbWidth + column);
				buffer[target] = value;
				buffer[target + 1] = value;
				buffer[target + 2] = value;
			}
		}
		foreach (MVBPATMATCH_EDGEPOINT_OUT point in model.PointsData)
		{
			int column = (int)((point.x - minX) / cropWidth * thumbWidth + 0.5);
			int row = (int)((point.y - minY) / cropHeight * thumbHeight + 0.5);
			SetGreenPixel(buffer, thumbWidth, thumbHeight, column, row);
			SetGreenPixel(buffer, thumbWidth, thumbHeight, column, row + 1);
			SetGreenPixel(buffer, thumbWidth, thumbHeight, column + 1, row);
			SetGreenPixel(buffer, thumbWidth, thumbHeight, column + 1, row + 1);
		}

		model.ModelImageData = new ImageData
		{
			ImageBuffer = buffer,
			Width = thumbWidth,
			Height = thumbHeight,
			PixelFormat = PixelFormats.Rgb24
		};
		LogHelper.Info($"模型缩略图已生成：{thumbWidth}x{thumbHeight}，边缘点 {model.PointsData.Count} 个");
	}

	/// <summary>ROI 外接范围累加：矩形按角度求旋转后包围盒，圆/扇环取外半径，多边形取顶点。</summary>
	private static void GetRoiBounds(IROI item, ref double minX, ref double minY, ref double maxX, ref double maxY)
	{
		switch (item)
		{
			case IRectROI rect:
			{
				RotateTransform transform = new RotateTransform(rect.Angle)
				{
					CenterX = rect.CenterPoint.X,
					CenterY = rect.CenterPoint.Y
				};
				Rect bounds = transform.TransformBounds(new Rect(
					rect.CenterPoint.X - rect.Width / 2.0,
					rect.CenterPoint.Y - rect.Height / 2.0,
					rect.Width,
					rect.Height));
				GetWiderPoint(bounds.X, bounds.Y, ref minX, ref minY, ref maxX, ref maxY);
				GetWiderPoint(bounds.X + bounds.Width, bounds.Y + bounds.Height, ref minX, ref minY, ref maxX, ref maxY);
				break;
			}
			case ISectorROI sector:
				GetWiderPoint(sector.CenterPoint.X - sector.Radius, sector.CenterPoint.Y - sector.Radius, ref minX, ref minY, ref maxX, ref maxY);
				GetWiderPoint(sector.CenterPoint.X + sector.Radius, sector.CenterPoint.Y + sector.Radius, ref minX, ref minY, ref maxX, ref maxY);
				break;
			case ICircleROI circle:
				GetWiderPoint(circle.CenterPoint.X - circle.Radius, circle.CenterPoint.Y - circle.Radius, ref minX, ref minY, ref maxX, ref maxY);
				GetWiderPoint(circle.CenterPoint.X + circle.Radius, circle.CenterPoint.Y + circle.Radius, ref minX, ref minY, ref maxX, ref maxY);
				break;
			case IPolygonROI polygon:
				if (polygon.PolygonPoints == null)
				{
					break;
				}
				foreach (Point point in polygon.PolygonPoints)
				{
					GetWiderPoint(point.X, point.Y, ref minX, ref minY, ref maxX, ref maxY);
				}
				break;
		}
	}

	private static void GetWiderPoint(double x, double y, ref double minX, ref double minY, ref double maxX, ref double maxY)
	{
		if (x < minX)
		{
			minX = x;
		}
		if (y < minY)
		{
			minY = y;
		}
		if (x > maxX)
		{
			maxX = x;
		}
		if (y > maxY)
		{
			maxY = y;
		}
	}

	private static void SetGreenPixel(byte[] imageBuffer, int width, int height, int column, int row)
	{
		if (column < 0 || row < 0 || column >= width || row >= height)
		{
			return;
		}
		int index = 3 * (row * width + column);
		imageBuffer[index] = 0;
		imageBuffer[index + 1] = byte.MaxValue;
		imageBuffer[index + 2] = 0;
	}

	/// <summary>模型大对象深拷贝（原厂同名方法：图像缓冲、模型图、掩膜、模型数据、边缘点）。</summary>
	public static void DeepCopyModelBigData(FeaturepatMatchDialogDataBase curModelData, FeaturepatMatchDialogDataBase tempData)
	{
		if (curModelData == null || tempData == null)
		{
			return;
		}
		int length = curModelData.CurImageDataA.Height * curModelData.CurImageDataA.Width;
		tempData.CurImageDataA.ImageBuffer = new byte[length];
		Buffer.BlockCopy(curModelData.CurImageDataA.ImageBuffer, 0, tempData.CurImageDataA.ImageBuffer, 0, length);
		if (curModelData.ModelImageData != null)
		{
			tempData.ModelImageData = new ImageData();
			int num = curModelData.ModelImageData.Height * curModelData.ModelImageData.Width * 3;
			tempData.ModelImageData.ImageBuffer = new byte[num];
			Buffer.BlockCopy(curModelData.ModelImageData.ImageBuffer, 0, tempData.ModelImageData.ImageBuffer, 0, num);
			tempData.ModelImageData.Height = curModelData.ModelImageData.Height;
			tempData.ModelImageData.Width = curModelData.ModelImageData.Width;
			tempData.ModelImageData.PixelFormat = curModelData.ModelImageData.PixelFormat;
		}
		if (curModelData.otherMask != null)
		{
			tempData.otherMask = new byte[length];
			Buffer.BlockCopy(curModelData.otherMask, 0, tempData.otherMask, 0, length);
		}
		if (curModelData.ModelData != null)
		{
			tempData.ModelData = new byte[curModelData.ModelData.Length];
			Buffer.BlockCopy(curModelData.ModelData, 0, tempData.ModelData, 0, curModelData.ModelData.Length);
		}
		tempData.PointsData = new ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT>();
		foreach (MVBPATMATCH_EDGEPOINT_OUT point in curModelData.PointsData)
		{
			tempData.PointsData.Add(point);
		}
	}

	/// <summary>
	/// 模型版本适配。原厂在版本为空（旧版模型）时按 HikImageView 设计宽度做一次坐标缩放；
	/// 本项目不考虑旧文件兼容（方案持久化走自有格式），此处只更新版本号并通知界面刷新。
	/// </summary>
	public static void AdaptVersion(FeaturepatMatchDialogDataBase featurepatMatchDialogData)
	{
		if (featurepatMatchDialogData == null)
		{
			return;
		}
		featurepatMatchDialogData.NotifyPropertyChanged("ItemsData");
		featurepatMatchDialogData.NotifyPropertyChanged("FixPointX");
		featurepatMatchDialogData.NotifyPropertyChanged("FixPointY");
		featurepatMatchDialogData.version = FeaturepatMatchDialogDataBase.curVersion;
	}
}
