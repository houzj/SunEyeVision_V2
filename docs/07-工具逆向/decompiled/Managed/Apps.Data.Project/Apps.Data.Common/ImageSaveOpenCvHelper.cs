using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Apps.Data.ShapeDefine;
using HikExternalCall.Common;
using HikPcUI.ImageView;
using HikVision.Utility;
using OpenCvSharp;

namespace Apps.Data.Common;

public static class ImageSaveOpenCvHelper
{
	public struct IMVS_PATMATCH_POINT_INFO
	{
		public float MatchOutlineX;

		public float MatchOutlineY;

		public float MatchOutlineScore;

		public int MatchOutlineIndex;
	}

	public static int SaveImageCompressionRatio;

	private static readonly TaskFactory factory;

	public static event EventHandler<ErrorEventArgs> ErrorEvent;

	static ImageSaveOpenCvHelper()
	{
		SaveImageCompressionRatio = 70;
		factory = null;
		factory = new TaskFactory(new LimitedConcurrencyLevelTaskScheduler(1));
	}

	public static void SaveRawImage(string saveName, ImageData imageData)
	{
		SaveRawImage(new { saveName, imageData });
	}

	public static void SaveRawImageSyn(string saveName, ImageData imageData)
	{
		SaveRawImage(new { saveName, imageData });
	}

	private static void SaveRawImage(dynamic o)
	{
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected Obj, but got Unknown
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Expected Obj, but got Unknown
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		string text = o.saveName;
		ImageData imageData = o.imageData;
		try
		{
			if (!RegexCheckHelper.ImagePathCheck(text))
			{
				throw new Exception("错误码(40000),存图路径错误");
			}
			if (imageData.ImageBuffer == null && !string.IsNullOrEmpty(imageData.MemoryAddress))
			{
				imageData.ImageBuffer = GetImageBufferByFileName(imageData.MemoryAddress, imageData.Width, imageData.Height, imageData.PixelFormat);
			}
			if (imageData.ImageBuffer == null || imageData.ImageBuffer.Length == 0)
			{
				throw new Exception("保存图像：错误码(40001),无图像数据");
			}
			if (imageData.Width * imageData.Height != imageData.ImageBuffer.Length && imageData.PixelFormat == PixelFormats.Gray8)
			{
				throw new Exception("保存图像：错误码(40002),图像数据长度错误");
			}
			if (imageData.PixelFormat == PixelFormats.Gray8)
			{
				Mat val = new Mat(imageData.Height, imageData.Width, MatType.CV_8UC1, (Array)imageData.ImageBuffer, 0L);
				try
				{
					val.ImWrite(text, GetImageEncoding(text));
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			else if (imageData.PixelFormat == PixelFormats.Rgb24)
			{
				Mat val2 = new Mat(imageData.Height, imageData.Width, MatType.CV_8UC3, (Array)imageData.ImageBuffer, 0L);
				try
				{
					Mat val3 = val2.CvtColor((ColorConversionCodes)4, 0);
					val3.ImWrite(text, GetImageEncoding(text));
					((DisposableObject)val3).Dispose();
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			ErrorEvent?.Invoke(null, new ErrorEventArgs(ex));
			throw ex;
		}
		stopwatch.Stop();
		Console.WriteLine(stopwatch.ElapsedMilliseconds + " 原图耗时");
	}

	public static void SaveRoiImageSyn(string saveName, ImageData imageData, List<object> shapesSource, Image controlImage)
	{
		factory.StartNew(SaveRoiImage, new { saveName, imageData, shapesSource, controlImage }, TaskCreationOptions.PreferFairness);
	}

	public static void SaveRoiImage(string saveName, ImageData imageData, List<object> shapesSource, byte[] controlImage)
	{
		SaveRoiImage(new { saveName, imageData, shapesSource, controlImage });
	}

	public static void SaveRoiImage(string saveName, ImageData imageData, List<object> shapesSource, List<object> TextSource, bool GraphRateMatchView = false)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0b4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b81: Expected Obj, but got Unknown
		//IL_0cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ad: Unknown result type (might be due to invalid IL or missing references)
		Mat val = null;
		Mat val2 = null;
		Mat val3 = new Mat();
		Mat val4 = new Mat();
		float num = 1f;
		try
		{
			if (TextSource != null && GraphRateMatchView)
			{
				num = 1f / (float)HikImageView.GetRatioBySourceWidth((double)imageData.Width);
			}
			if (!RegexCheckHelper.ImagePathCheck(saveName))
			{
				throw new Exception("错误码(40000),存图路径错误");
			}
			if (imageData == null)
			{
				throw new Exception("保存图像：错误码(40001),无图像数据");
			}
			if (imageData.ImageBuffer == null && !string.IsNullOrEmpty(imageData.MemoryAddress))
			{
				imageData.ImageBuffer = GetImageBufferByFileName(imageData.MemoryAddress, imageData.Width, imageData.Height, imageData.PixelFormat);
			}
			if (imageData.ImageBuffer == null || imageData.ImageBuffer.Length == 0)
			{
				throw new Exception("保存图像：错误码(40001),无图像数据");
			}
			if (imageData.Width * imageData.Height != imageData.ImageBuffer.Length && imageData.PixelFormat == PixelFormats.Gray8)
			{
				throw new Exception("保存图像：错误码(40002),图像数据长度错误");
			}
			val = bytesToMat(imageData.ImageBuffer, imageData.Width, imageData.Height, imageData.PixelFormat);
			if (shapesSource != null)
			{
				float num2 = 0f;
				List<object> list = new List<object>();
				foreach (object item in shapesSource)
				{
					if (item is List<object>)
					{
						list.Add(item);
					}
					else if (item is IList)
					{
						List<object> list2 = new List<object>();
						foreach (object item2 in item as IList)
						{
							list2.Add(item2);
						}
						list.Add(list2);
					}
					else
					{
						list.Add(item);
					}
				}
				foreach (object item3 in list)
				{
					if (!(item3 is List<object>) || (item3 as List<object>).Count <= 0)
					{
						continue;
					}
					Type type = (item3 as List<object>)[0].GetType();
					if (type == typeof(Text))
					{
						foreach (object item4 in item3 as List<object>)
						{
							Text text = item4 as Text;
							text.CenterX = text.PositionX;
							text.CenterY = text.PositionY;
							if (text.CenterX == 0f && text.CenterY == 0f)
							{
								text.CenterY += num2;
								int num3 = val.DrawText(text, num);
								num2 += (float)num3;
							}
							else
							{
								int num4 = val.DrawText(text, num);
							}
						}
					}
					else if (type == typeof(Circle))
					{
						foreach (object item5 in item3 as List<object>)
						{
							Circle circle = item5 as Circle;
							val.DrawCircle(circle, (int)Math.Ceiling(circle.StrokeThickness * num));
						}
					}
					else if (type == typeof(Arc))
					{
						foreach (object item6 in item3 as List<object>)
						{
							Arc arc = item6 as Arc;
							val.DrawArc(arc, (int)Math.Ceiling(arc.StrokeThickness * num));
						}
					}
					else if (type == typeof(Line))
					{
						foreach (object item7 in item3 as List<object>)
						{
							Line line = item7 as Line;
							if (line.IsThroughLine)
							{
								val.DrawThroughLine(line, (int)Math.Ceiling(line.StrokeThickness * num));
							}
							else
							{
								val.DrawLine(line, (int)Math.Ceiling(line.StrokeThickness * num));
							}
						}
					}
					else if (type == typeof(Apps.Data.ShapeDefine.Rect))
					{
						foreach (object item8 in item3 as List<object>)
						{
							Apps.Data.ShapeDefine.Rect rect = item8 as Apps.Data.ShapeDefine.Rect;
							val.DrawRect(rect, (int)Math.Ceiling(rect.StrokeThickness * num));
						}
					}
					else if (type == typeof(Apps.Data.ShapeDefine.Point))
					{
						foreach (object item9 in item3 as List<object>)
						{
							Apps.Data.ShapeDefine.Point point = item9 as Apps.Data.ShapeDefine.Point;
							int color = (point.Color & 0xFFFFFF) | ((int)(point.Opacity * 255f) << 24);
							val.DrawPoint(point.CenterX, point.CenterY, color);
						}
					}
					else if (type == typeof(Outlinepoint))
					{
						List<byte[]> list3 = new List<byte[]>();
						List<int> list4 = new List<int>();
						List<int> externPoint_Buffer_NgColor = new List<int>();
						List<float> list5 = new List<float>();
						foreach (object item10 in item3 as List<object>)
						{
							int colorA = (item10 as Shape).ColorA;
							float opacityA = (item10 as Shape).OpacityA;
							Outlinepoint outlinepoint = item10 as Outlinepoint;
							if (outlinepoint.OutLineInfo != null)
							{
								if (outlinepoint.OutLineInfo.IsMemory)
								{
									list3.Add(outlinepoint.OutLineInfo.GetData());
								}
								else
								{
									list3.Add(outlinepoint.OutLineInfo.pData);
								}
								list4.Add(colorA);
								list5.Add(opacityA);
							}
						}
						DrawOutLinePoint(val, list3, list4, externPoint_Buffer_NgColor, list5);
					}
					else if (type == typeof(SimpleRect))
					{
						List<object> list6 = item3 as List<object>;
						foreach (object item11 in list6)
						{
							if (item11 is SimpleRect simpleRect)
							{
								Apps.Data.ShapeDefine.Rect rect2 = new Apps.Data.ShapeDefine.Rect();
								rect2.CenterX = simpleRect.CenterX;
								rect2.CenterY = simpleRect.CenterY;
								rect2.Width = simpleRect.Width;
								rect2.Height = simpleRect.Height;
								rect2.Angle = simpleRect.Angle;
								rect2.Opacity = simpleRect.Opacity;
								rect2.Color = simpleRect.Color;
								rect2.StrokeThickness = simpleRect.StrokeThickness;
								val.DrawRect(rect2);
							}
						}
					}
					else if (type == typeof(MicroPoint))
					{
						int count = (item3 as List<object>).Count;
						for (int i = 0; i < count; i++)
						{
							MicroPoint microPoint = (item3 as List<object>)[i] as MicroPoint;
							int nColor = (microPoint.Color & 0xFFFFFF) | ((int)(microPoint.Opacity * 255f) << 24);
							val.Circle((int)microPoint.CenterX, (int)microPoint.CenterY, 1, new Scalar((double)(int)CvGetColorFromInt(nColor).B, (double)(int)CvGetColorFromInt(nColor).G, (double)(int)CvGetColorFromInt(nColor).R), 1, (LineTypes)8, 0);
						}
					}
					else if (type == typeof(Coordinate))
					{
						foreach (object item12 in item3 as List<object>)
						{
							Coordinate coordinate = item12 as Coordinate;
							DrawAxis("X", val, coordinate.CenterX, coordinate.CenterY, coordinate.CoorDXVecX, coordinate.CoorDXVecY, coordinate.Color);
							DrawAxis("Y", val, coordinate.CenterX, coordinate.CenterY, coordinate.CoorDYVecX, coordinate.CoorDYVecY, coordinate.Color);
						}
					}
					else if (type == typeof(Apps.Data.ShapeDefine.Path))
					{
						DrawPath(val, item3);
					}
					else if ((type.IsValueType || type == typeof(string)) && item3 != null && (item3 as List<object>).Count == 1)
					{
						string text2 = (item3 as List<object>)[0].ToString();
						Text text3 = new Text
						{
							Content = text2.ToString(),
							CenterX = 0f,
							CenterY = 0f,
							Color = -10027264,
							FontSize = 10,
							Opacity = 1f
						};
						text3.CenterY += num2;
						int num5 = val.DrawText(text3, num);
						num2 += (float)num5;
					}
				}
			}
			if (TextSource != null)
			{
				int width = imageData.Width;
				int num6 = (int)((double)imageData.Height * 0.2);
				int num7 = num6;
				int num8 = width;
				if (TextSource.Count > 2 && TextSource[0] is int && TextSource[1] is int)
				{
					num7 = (int)TextSource[0];
					num8 = (int)TextSource[1];
				}
				num6 = Convert.ToInt32(Convert.ToSingle(num7) * (Convert.ToSingle(imageData.Width) / Convert.ToSingle(num8)));
				Size val5 = new Size(num8, num7);
				val2 = new Mat(val5, MatType.CV_8UC3, new Scalar(56.0, 56.0, 56.0));
				foreach (object item13 in TextSource)
				{
					if (!(item13 is List<object>) || (item13 as List<object>).Count <= 0)
					{
						continue;
					}
					Type type2 = (item13 as List<object>)[0].GetType();
					if (!(type2 == typeof(Text)))
					{
						continue;
					}
					foreach (object item14 in item13 as List<object>)
					{
						Text text4 = item14 as Text;
						if (text4.Tips == "OKNGControl" && text4.CenterY + (float)(text4.FontSize / 2) < (float)num6)
						{
							text4.CenterY += text4.FontSize;
						}
						int num9 = val2.DrawText(text4);
					}
				}
				Cv2.Resize(InputArray.op_Implicit(val2), OutputArray.op_Implicit(val2), new Size(width, num6), 0.0, 0.0, (InterpolationFlags)1);
				Cv2.VConcat(InputArray.op_Implicit(val), InputArray.op_Implicit(val2), OutputArray.op_Implicit(val4));
				val4.ImWrite(saveName, GetImageEncoding(saveName));
			}
			else
			{
				val.ImWrite(saveName, GetImageEncoding(saveName));
			}
		}
		catch (Exception ex)
		{
			ErrorEvent?.Invoke(null, new ErrorEventArgs(ex));
			throw ex;
		}
		finally
		{
			if (val != null)
			{
				((DisposableObject)val).Dispose();
			}
			if (val2 != null)
			{
				((DisposableObject)val2).Dispose();
			}
			if (val3 != null)
			{
				((DisposableObject)val3).Dispose();
			}
			if (val4 != null)
			{
				((DisposableObject)val4).Dispose();
			}
		}
	}

	private static void SaveRoiImage(dynamic o)
	{
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected Obj, but got Unknown
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected Obj, but got Unknown
		//IL_0cf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab6: Unknown result type (might be due to invalid IL or missing references)
		string text = o.saveName;
		ImageData imageData = o.imageData;
		byte[] array = o.controlImage;
		List<object> list = o.shapesSource;
		Mat val = null;
		Mat val2 = null;
		Mat val3 = new Mat();
		Mat val4 = new Mat();
		float num = 1f;
		try
		{
			if (array != null)
			{
				val2 = Mat.FromImageData(array, (ImreadModes)1);
				num = 1f / (float)HikImageView.GetRatioBySourceWidth((double)imageData.Width);
			}
			if (!RegexCheckHelper.ImagePathCheck(text))
			{
				throw new Exception("错误码(40000),存图路径错误");
			}
			if (imageData.ImageBuffer == null && !string.IsNullOrEmpty(imageData.MemoryAddress))
			{
				imageData.ImageBuffer = GetImageBufferByFileName(imageData.MemoryAddress, imageData.Width, imageData.Height, imageData.PixelFormat);
			}
			if (imageData.ImageBuffer == null || imageData.ImageBuffer.Length == 0)
			{
				throw new Exception("保存图像：错误码(40001),无图像数据");
			}
			if (imageData.Width * imageData.Height != imageData.ImageBuffer.Length && imageData.PixelFormat == PixelFormats.Gray8)
			{
				throw new Exception("保存图像：错误码(40002),图像数据长度错误");
			}
			val = bytesToMat(imageData.ImageBuffer, imageData.Width, imageData.Height, imageData.PixelFormat);
			if (list != null)
			{
				float num2 = 0f;
				List<object> list2 = new List<object>();
				foreach (object item in list)
				{
					if (item is List<object>)
					{
						list2.Add(item);
					}
					else if (item is IList)
					{
						List<object> list3 = new List<object>();
						foreach (object item2 in item as IList)
						{
							list3.Add(item2);
						}
						list2.Add(list3);
					}
					else
					{
						list2.Add(new List<object> { item });
					}
				}
				foreach (object item3 in list2)
				{
					if (!(item3 is List<object>) || (item3 as List<object>).Count <= 0)
					{
						continue;
					}
					Type type = (item3 as List<object>)[0].GetType();
					if (type == typeof(Text))
					{
						foreach (object item4 in item3 as List<object>)
						{
							Text text2 = item4 as Text;
							text2.CenterX = text2.PositionX;
							text2.CenterY = text2.PositionY;
							if (text2.CenterX == 0f && text2.CenterY == 0f)
							{
								text2.CenterY += num2;
								int num3 = val.DrawText(text2, num);
								num2 += (float)num3;
							}
							else
							{
								int num4 = val.DrawText(text2, num);
							}
						}
					}
					else if (type == typeof(Circle))
					{
						foreach (object item5 in item3 as List<object>)
						{
							Circle circle = item5 as Circle;
							val.DrawCircle(circle);
						}
					}
					else if (type == typeof(Arc))
					{
						foreach (object item6 in item3 as List<object>)
						{
							Arc arc = item6 as Arc;
							val.DrawArc(arc, (int)Math.Ceiling(arc.StrokeThickness * num));
						}
					}
					else if (type == typeof(Line))
					{
						foreach (object item7 in item3 as List<object>)
						{
							Line line = item7 as Line;
							if (line.IsThroughLine)
							{
								val.DrawThroughLine(line);
							}
							else
							{
								val.DrawLine(line);
							}
						}
					}
					else if (type == typeof(Apps.Data.ShapeDefine.Rect))
					{
						foreach (object item8 in item3 as List<object>)
						{
							Apps.Data.ShapeDefine.Rect oriRect = item8 as Apps.Data.ShapeDefine.Rect;
							val.DrawRect(oriRect);
						}
					}
					else if (type == typeof(Apps.Data.ShapeDefine.Point))
					{
						foreach (object item9 in item3 as List<object>)
						{
							Apps.Data.ShapeDefine.Point point = item9 as Apps.Data.ShapeDefine.Point;
							int color = (point.Color & 0xFFFFFF) | ((int)(point.Opacity * 255f) << 24);
							val.DrawPoint(point.CenterX, point.CenterY, color);
						}
					}
					else if (type == typeof(Outlinepoint))
					{
						List<byte[]> list4 = new List<byte[]>();
						List<int> list5 = new List<int>();
						List<int> externPoint_Buffer_NgColor = new List<int>();
						List<float> list6 = new List<float>();
						foreach (object item10 in item3 as List<object>)
						{
							int colorA = (item10 as Shape).ColorA;
							float opacityA = (item10 as Shape).OpacityA;
							Outlinepoint outlinepoint = item10 as Outlinepoint;
							if (outlinepoint.OutLineInfo != null)
							{
								if (outlinepoint.OutLineInfo.IsMemory)
								{
									list4.Add(outlinepoint.OutLineInfo.GetData());
								}
								else
								{
									list4.Add(outlinepoint.OutLineInfo.pData);
								}
								list5.Add(colorA);
								list6.Add(opacityA);
							}
						}
						DrawOutLinePoint(val, list4, list5, externPoint_Buffer_NgColor, list6);
					}
					else if (type == typeof(SimpleRect))
					{
						List<object> list7 = item3 as List<object>;
						foreach (object item11 in list7)
						{
							if (item11 is SimpleRect simpleRect)
							{
								Apps.Data.ShapeDefine.Rect rect = new Apps.Data.ShapeDefine.Rect();
								rect.CenterX = simpleRect.CenterX;
								rect.CenterY = simpleRect.CenterY;
								rect.Width = simpleRect.Width;
								rect.Height = simpleRect.Height;
								rect.Angle = simpleRect.Angle;
								rect.Opacity = simpleRect.Opacity;
								rect.Color = simpleRect.Color;
								rect.StrokeThickness = simpleRect.StrokeThickness;
								val.DrawRect(rect);
							}
						}
					}
					else if (type == typeof(MicroPoint))
					{
						int count = (item3 as List<object>).Count;
						for (int i = 0; i < count; i++)
						{
							MicroPoint microPoint = (item3 as List<object>)[i] as MicroPoint;
							int nColor = (microPoint.Color & 0xFFFFFF) | ((int)(microPoint.Opacity * 255f) << 24);
							val.Circle((int)microPoint.CenterX, (int)microPoint.CenterY, 1, new Scalar((double)(int)CvGetColorFromInt(nColor).B, (double)(int)CvGetColorFromInt(nColor).G, (double)(int)CvGetColorFromInt(nColor).R), 1, (LineTypes)8, 0);
						}
					}
					else if (type == typeof(Coordinate))
					{
						foreach (object item12 in item3 as List<object>)
						{
							Coordinate coordinate = item12 as Coordinate;
							DrawAxis("X", val, coordinate.CenterX, coordinate.CenterY, coordinate.CoorDXVecX, coordinate.CoorDXVecY, coordinate.Color);
							DrawAxis("Y", val, coordinate.CenterX, coordinate.CenterY, coordinate.CoorDYVecX, coordinate.CoorDYVecY, coordinate.Color);
						}
					}
					else if (type == typeof(Apps.Data.ShapeDefine.Path))
					{
						DrawPath(val, item3);
					}
					else if ((type.IsValueType || type == typeof(string)) && item3 != null && (item3 as List<object>).Count == 1)
					{
						string text3 = (item3 as List<object>)[0].ToString();
						Text text4 = new Text
						{
							Content = text3.ToString(),
							CenterX = 0f,
							CenterY = 0f,
							Color = -10027264,
							FontSize = 10,
							Opacity = 1f
						};
						text4.CenterY += num2;
						int num5 = val.DrawText(text4, num);
						num2 += (float)num5;
					}
				}
			}
			if (array != null)
			{
				float num6 = (float)imageData.Width / (float)val2.Width;
				int width = imageData.Width;
				int num7 = (int)((float)val2.Height * num6);
				Size val5 = new Size(width, num7);
				Cv2.Resize(InputArray.op_Implicit(val2), OutputArray.op_Implicit(val3), val5, 0.0, 0.0, (InterpolationFlags)1);
				Cv2.VConcat(InputArray.op_Implicit(val), InputArray.op_Implicit(val3), OutputArray.op_Implicit(val4));
				val4.ImWrite(text, (int[])null);
			}
			else
			{
				val.ImWrite(text, (int[])null);
			}
		}
		catch (Exception ex)
		{
			ErrorEvent?.Invoke(null, new ErrorEventArgs(ex));
			throw ex;
		}
		finally
		{
			if (val != null)
			{
				((DisposableObject)val).Dispose();
			}
			if (val2 != null)
			{
				((DisposableObject)val2).Dispose();
			}
			if (val3 != null)
			{
				((DisposableObject)val3).Dispose();
			}
			if (val4 != null)
			{
				((DisposableObject)val4).Dispose();
			}
		}
	}

	public static void DrawLine(this Mat img, Line line, int thickness = 2)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (img != null)
		{
			if (thickness < 1)
			{
				thickness = 1;
			}
			Point val = new Point((double)line.StartLineX, (double)line.StartLineY);
			Point val2 = new Point((double)line.EndLineX, (double)line.EndLineY);
			Cv2.Line(InputOutputArray.op_Implicit(img), val, val2, new Scalar((double)(int)CvGetColorFromInt(line.Color).B, (double)(int)CvGetColorFromInt(line.Color).G, (double)(int)CvGetColorFromInt(line.Color).R), thickness, (LineTypes)8, 0);
		}
	}

	public static void DrawThroughLine(this Mat img, Line line, int thickness = 2)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (img != null)
		{
			if (thickness < 1)
			{
				thickness = 1;
			}
			int width = img.Width;
			int height = img.Height;
			if (CalBoderPoint(new System.Windows.Point(line.StartLineX, line.StartLineY), new System.Windows.Point(line.EndLineX, line.EndLineY), width, height, out var borderPoint, out var borderPoint2))
			{
				Point val = new Point(borderPoint.X, borderPoint.Y);
				Point val2 = new Point(borderPoint2.X, borderPoint2.Y);
				Cv2.Line(InputOutputArray.op_Implicit(img), val, val2, new Scalar((double)(int)CvGetColorFromInt(line.Color).B, (double)(int)CvGetColorFromInt(line.Color).G, (double)(int)CvGetColorFromInt(line.Color).R), thickness, (LineTypes)8, 0);
			}
		}
	}

	public static void DrawPoint(this Mat img, float CenterX, float CenterY, int color)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (img != null)
		{
			double num = 3.0;
			int num2 = 2;
			Cv2.Line(InputOutputArray.op_Implicit(img), new Point((double)CenterX, (double)CenterY - num), new Point((double)CenterX, (double)CenterY + num), new Scalar((double)(int)CvGetColorFromInt(color).B, (double)(int)CvGetColorFromInt(color).G, (double)(int)CvGetColorFromInt(color).R), num2, (LineTypes)8, 0);
			Cv2.Line(InputOutputArray.op_Implicit(img), new Point((double)CenterX - num, (double)CenterY), new Point((double)CenterX + num, (double)CenterY), new Scalar((double)(int)CvGetColorFromInt(color).B, (double)(int)CvGetColorFromInt(color).G, (double)(int)CvGetColorFromInt(color).R), num2, (LineTypes)8, 0);
		}
	}

	public static void DrawRect(this Mat img, Apps.Data.ShapeDefine.Rect oriRect, int thickness = 2)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (img != null)
		{
			if (thickness < 1)
			{
				thickness = 1;
			}
			RotatedRect val = new RotatedRect(new Point2f(oriRect.CenterX, oriRect.CenterY), new Size2f(oriRect.Width, oriRect.Height), oriRect.Angle);
			Point2f[] array = val.Points();
			for (int i = 0; i < 4; i++)
			{
				Cv2.Line(InputOutputArray.op_Implicit(img), new Point((double)array[i].X, (double)array[i].Y), new Point((double)array[(i + 1) % 4].X, (double)array[(i + 1) % 4].Y), new Scalar((double)(int)CvGetColorFromInt(oriRect.Color).B, (double)(int)CvGetColorFromInt(oriRect.Color).G, (double)(int)CvGetColorFromInt(oriRect.Color).R), thickness, (LineTypes)8, 0);
			}
		}
	}

	public static int DrawText(this Mat img, Text text, float Radio = 1f)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (img == null)
		{
			return result;
		}
		if (text.PositionX > (float)img.Width || text.PositionY > (float)img.Height)
		{
			return result;
		}
		if (text.Content == (string)(Application.Current.TryFindResource("Lang_ModuleErr") ?? "模块执行异常"))
		{
			return result;
		}
		result = (int)((float)text.FontSize * Radio);
		DrawMultiLineText(img, new Point((double)text.CenterX, (double)text.CenterY), new Scalar((double)(int)CvGetColorFromInt(text.Color).B, (double)(int)CvGetColorFromInt(text.Color).G, (double)(int)CvGetColorFromInt(text.Color).R), (int)((float)text.FontSize * Radio), text.Content, text.Width, text.Height);
		return result;
	}

	public static void DrawCircle(this Mat img, Circle circle, int thickness = 2)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (img != null)
		{
			if (thickness < 1)
			{
				thickness = 1;
			}
			float num = 0f;
			if (circle.MajorRadius == circle.MinorRadius)
			{
				Cv2.Circle(InputOutputArray.op_Implicit(img), new Point((double)circle.CenterX, (double)circle.CenterY), (int)circle.MajorRadius, new Scalar((double)(int)CvGetColorFromInt(circle.Color).B, (double)(int)CvGetColorFromInt(circle.Color).G, (double)(int)CvGetColorFromInt(circle.Color).R), thickness, (LineTypes)8, 0);
			}
			else
			{
				Cv2.Ellipse(InputOutputArray.op_Implicit(img), new RotatedRect(Point2f.op_Implicit(new Point((double)circle.CenterX, (double)circle.CenterY)), new Size2f(circle.MajorRadius * 2f, circle.MinorRadius * 2f), num), new Scalar((double)(int)CvGetColorFromInt(circle.Color).B, (double)(int)CvGetColorFromInt(circle.Color).G, (double)(int)CvGetColorFromInt(circle.Color).R), thickness, (LineTypes)8);
			}
		}
	}

	public static void DrawArc(this Mat img, Arc arc, int thickness = 2)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (img != null)
		{
			if (thickness < 1)
			{
				thickness = 1;
			}
			Point val = new Point((double)arc.CenterX, (double)arc.CenterY);
			Size val2 = new Size((double)arc.MajorRadius, (double)arc.MinorRadius);
			Cv2.Ellipse(InputOutputArray.op_Implicit(img), val, val2, (double)arc.Angle, (double)arc.StartAngle, (double)arc.EndAngle, new Scalar((double)(int)CvGetColorFromInt(arc.Color).B, (double)(int)CvGetColorFromInt(arc.Color).G, (double)(int)CvGetColorFromInt(arc.Color).R), thickness, (LineTypes)8, 0);
		}
	}

	public static void DrawArrowLine(this Mat img, Line arrowLine)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (img != null)
		{
			Cv2.ArrowedLine(InputOutputArray.op_Implicit(img), new Point((double)arrowLine.StartLineX, (double)arrowLine.StartLineY), new Point((double)arrowLine.EndLineX, (double)arrowLine.EndLineY), new Scalar((double)(int)CvGetColorFromInt(arrowLine.Color).B, (double)(int)CvGetColorFromInt(arrowLine.Color).G, (double)(int)CvGetColorFromInt(arrowLine.Color).R), (int)arrowLine.StrokeThickness, (LineTypes)8, 0, 0.1);
		}
	}

	public static Mat bytesToMat(byte[] bytes, int width, int height, PixelFormat PixelFormat)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		if (PixelFormat == PixelFormats.Gray8)
		{
			Mat val = new Mat(height, width, MatType.CV_8UC1, (Array)bytes, 0L);
			return val.CvtColor((ColorConversionCodes)8, 0);
		}
		if (PixelFormat == PixelFormats.Rgb24)
		{
			Mat val2 = new Mat(height, width, MatType.CV_8UC3, (Array)bytes, 0L);
			return val2.CvtColor((ColorConversionCodes)4, 0);
		}
		return null;
	}

	public static byte[] MatToBytes(Mat AllImg)
	{
		int num = (int)(AllImg.Total() * AllImg.ElemSize());
		byte[] array = new byte[num];
		Buffer.BlockCopy(ExternalCallHelper.IntPtr2Bytes(AllImg.Data, num), 0, array, 0, num);
		return array;
	}

	private static int[] GetImageEncoding(string path)
	{
		string text = path.Substring(path.LastIndexOf("."));
		int[] array = new int[4];
		if (text.ToLower() == ".bmp")
		{
			return null;
		}
		if (text.ToLower() == ".jpg" || text.ToLower() == ".jpeg")
		{
			array[0] = 1;
			array[1] = SaveImageCompressionRatio;
			return array;
		}
		if (text.ToLower() == ".png")
		{
			array[0] = 16;
			array[1] = SaveImageCompressionRatio;
			return array;
		}
		return null;
	}

	private static System.Drawing.Color CvGetColorFromInt(int nColor)
	{
		if (Convert.ToByte((nColor >> 24) & 0xFF) == 0)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(Convert.ToByte(255), Convert.ToByte((nColor >> 16) & 0xFF), Convert.ToByte((nColor >> 8) & 0xFF), Convert.ToByte(nColor & 0xFF)));
			return System.Drawing.Color.FromArgb(solidColorBrush.Color.A, solidColorBrush.Color.R, solidColorBrush.Color.G, solidColorBrush.Color.B);
		}
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(Convert.ToByte((nColor >> 24) & 0xFF), Convert.ToByte((nColor >> 16) & 0xFF), Convert.ToByte((nColor >> 8) & 0xFF), Convert.ToByte(nColor & 0xFF)));
		return System.Drawing.Color.FromArgb(solidColorBrush2.Color.A, solidColorBrush2.Color.R, solidColorBrush2.Color.G, solidColorBrush2.Color.B);
	}

	private static void DrawMultiLineText(Mat img, Point pt, Scalar scalar, int size, string str, float width, float height)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if (str == "" || str == null)
		{
			return;
		}
		if (size < 1)
		{
			size = 1;
		}
		if (str.Length > 4000)
		{
			str = str.Substring(0, 4000);
		}
		if (width == 0f && height == 0f)
		{
			Cv2.PutTextZh(InputOutputArray.op_Implicit(img), str, pt, size, scalar, "微软雅黑", false, false);
			return;
		}
		Size textSize = GetTextSize(str, size);
		float num = (float)textSize.Width / width;
		int num2 = (int)Math.Ceiling(num);
		int num3 = (int)(width / (float)textSize.Width * (float)str.Length);
		int num4 = 0;
		for (int i = 0; i < num2; i++)
		{
			if (i == num2 - 1)
			{
				Cv2.PutTextZh(InputOutputArray.op_Implicit(img), str.Substring(num4), pt, size, scalar, "微软雅黑", false, false);
				num4 += num3;
			}
			else
			{
				Cv2.PutTextZh(InputOutputArray.op_Implicit(img), str.Substring(num4, num3), pt, size, scalar, "微软雅黑", false, false);
				num4 += num3;
			}
			pt.Y += textSize.Height;
		}
	}

	private static Size GetTextSize(string Text, double Size)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Size /= 1.3333333;
		FormattedText formattedText = new FormattedText(Text, Thread.CurrentThread.CurrentCulture, FlowDirection.LeftToRight, new Typeface("微软雅黑"), Size, System.Windows.Media.Brushes.White);
		return new Size(formattedText.Width, formattedText.Height);
	}

	private static bool CalBoderPoint(System.Windows.Point pt1, System.Windows.Point pt2, int Width, int Height, out System.Windows.Point borderPoint1, out System.Windows.Point borderPoint2)
	{
		borderPoint1 = default;
		borderPoint2 = default;
		if (pt1.X == pt2.X && pt1.Y == pt2.Y)
		{
			return false;
		}
		if (pt1.X == pt2.X)
		{
			borderPoint1.X = pt1.X;
			borderPoint1.Y = 0.0;
			borderPoint2.X = pt1.X;
			borderPoint2.Y = Height;
		}
		else if (pt1.Y == pt2.Y)
		{
			borderPoint1.X = 0.0;
			borderPoint1.Y = pt1.Y;
			borderPoint2.X = Width;
			borderPoint2.Y = pt1.Y;
		}
		else
		{
			System.Windows.Point[] array = new System.Windows.Point[4];
			int[] array2 = new int[4] { 1, 1, 1, 1 };
			double num = 0.0;
			double num2 = 0.0;
			num = (pt1.Y - pt2.Y) / (pt1.X - pt2.X);
			num2 = pt2.Y - num * pt2.X;
			array[0].X = 0.0;
			array[0].Y = (int)num2;
			if (array[0].Y < 0.0 || array[0].Y > (double)Height)
			{
				array2[0] = 0;
			}
			array[1].X = Width;
			array[1].Y = (int)(num * array[1].X + num2);
			if (array[1].Y < 0.0 || array[1].Y > (double)Height)
			{
				array2[1] = 0;
			}
			array[2].Y = 0.0;
			array[2].X = (int)((array[2].Y - num2) / num);
			if (array[2].X < 0.0 || array[2].X > (double)Width)
			{
				array2[2] = 0;
			}
			array[3].Y = Height;
			array[3].X = (int)((array[3].Y - num2) / num);
			if (array[3].X < 0.0 || array[3].X > (double)Width)
			{
				array2[3] = 0;
			}
			int num3 = 0;
			for (int i = 0; i < 4; i++)
			{
				if (array2[i] == 1)
				{
					switch (num3)
					{
					case 0:
						borderPoint1.X = array[i].X;
						borderPoint1.Y = array[i].Y;
						num3++;
						break;
					case 1:
						borderPoint2.X = array[i].X;
						borderPoint2.Y = array[i].Y;
						break;
					}
				}
			}
		}
		return true;
	}

	public static byte[] GetImageBufferByFileName(string fileName, int nWidth, int nHeight, PixelFormat npixelFormats)
	{
		int num = 16;
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		byte[] result = null;
		try
		{
			byte[] array = new byte[4];
			uint num2 = (uint)array.Length;
			intPtr2 = MemoryHelper.OpenFileMapping(4, false, fileName);
			if (intPtr2 == IntPtr.Zero)
			{
				throw new Exception();
			}
			intPtr = MemoryHelper.MapViewOfFile(intPtr2, 4, 0, 0, new IntPtr(num2));
			if (intPtr == IntPtr.Zero)
			{
				throw new Exception();
			}
			Marshal.Copy(intPtr, array, 0, array.Length);
			if (intPtr != IntPtr.Zero)
			{
				MemoryHelper.UnmapViewOfFile(intPtr);
			}
			int num3 = BitConverter.ToInt32(array, 0);
			if (num3 < 0)
			{
				throw new Exception();
			}
			if (npixelFormats == PixelFormats.Gray8)
			{
				if (num3 != nWidth * nHeight)
				{
					throw new Exception();
				}
			}
			else if (num3 != nWidth * nHeight * 3)
			{
				throw new Exception();
			}
			num2 = (uint)(num3 + num);
			intPtr = MemoryHelper.MapViewOfFile(intPtr2, 4, 0, 0, new IntPtr(num2));
			if (intPtr == IntPtr.Zero)
			{
				throw new Exception();
			}
			result = ExternalCallHelper.IntPtr2Bytes(intPtr + num, num3);
		}
		catch (Exception)
		{
			result = null;
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				MemoryHelper.UnmapViewOfFile(intPtr);
			}
			if (intPtr2 != IntPtr.Zero)
			{
				MemoryHelper.CloseHandle(intPtr2);
			}
		}
		return result;
	}

	public static void SetEventEmpty()
	{
		if (ErrorEvent != null)
		{
			ErrorEvent = null;
		}
	}

	private static void DrawAxis(string content, Mat source, float centerX, float centerY, float coorDXVecX, float coorDXVecY, int color)
	{
		Vector vector = new Vector(coorDXVecX, coorDXVecY);
		vector.Normalize();
		if (!double.IsNaN(vector.X) && !double.IsNaN(vector.Y))
		{
			float num = (float)((double)source.Width * 0.05);
			System.Windows.Point point = new System.Windows.Point(centerX, centerY) + vector * num;
			Line line = new Line();
			line.StartLineX = centerX;
			line.StartLineY = centerY;
			line.EndLineX = (float)point.X;
			line.EndLineY = (float)point.Y;
			line.StrokeThickness = 1f;
			line.Color = color;
			source.DrawArrowLine(line);
			Text text = new Text();
			text.CenterX = line.EndLineX;
			text.CenterY = line.EndLineY;
			text.Content = content;
			text.Color = color;
			text.FontSize = 7;
			int num2 = 0;
			source.DrawText(text);
		}
	}

	private static void DrawPath(Mat source, object shapes)
	{
		int count = (shapes as List<object>).Count;
		for (int i = 0; i < count; i++)
		{
			Apps.Data.ShapeDefine.Path path = (shapes as List<object>)[i] as Apps.Data.ShapeDefine.Path;
			float centerX = path.CenterX;
			float centerY = path.CenterY;
			if (i + 1 < count)
			{
				Apps.Data.ShapeDefine.Path path2 = (shapes as List<object>)[i + 1] as Apps.Data.ShapeDefine.Path;
				Line line = new Line();
				line.StartLineX = centerX;
				line.StartLineY = centerY;
				line.EndLineX = path2.CenterX;
				line.EndLineY = path2.CenterY;
				line.StrokeThickness = 1f;
				line.Color = path2.Color;
				source.DrawArrowLine(line);
			}
			int num = (int)(path.Opacity * 255f) << 24;
			int color = (path.Color & 0xFFFFFF) | num;
			source.DrawPoint(centerX, centerY, color);
		}
	}

	private unsafe static void DrawOutLinePoint(Mat image, List<byte[]> ExternPoint_Buffer, List<int> ExternPoint_Buffer_OkColor, List<int> ExternPoint_Buffer_NgColor, List<float> ExternPoint_Buffer_Opacity)
	{
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		int num = 65280;
		int num2 = 16776960;
		float num3 = 1f;
		if (ExternPoint_Buffer == null)
		{
			return;
		}
		int num4 = Marshal.SizeOf<IMVS_PATMATCH_POINT_INFO>();
		int num14 = default;
		for (int i = 0; i < ExternPoint_Buffer.Count; i++)
		{
			int num5 = ((ExternPoint_Buffer_OkColor.Count > i) ? (ExternPoint_Buffer_OkColor[i] & 0xFFFFFF) : num);
			int num6 = ((ExternPoint_Buffer_NgColor.Count > i) ? (ExternPoint_Buffer_NgColor[i] & 0xFFFFFF) : num2);
			float num7 = ((ExternPoint_Buffer_Opacity.Count > i) ? ExternPoint_Buffer_Opacity[i] : num3);
			int num8 = (int)(num7 * 255f) << 24;
			int num9 = num8 | num5;
			int num10 = num8 | num6;
			int num11 = num8 | 0xFF0000;
			byte[] array = ExternPoint_Buffer[i];
			if (array == null)
			{
				continue;
			}
			int num12 = array.Length;
			fixed (byte* ptr = array)
			{
				IMVS_PATMATCH_POINT_INFO* ptr2 = (IMVS_PATMATCH_POINT_INFO*)ptr;
				int num13 = num12 / num4;
				int* ptr3 = &num14;
				for (int j = 0; j < num13; j++)
				{
					int num15 = (int)ptr2->MatchOutlineX;
					if (num15 < 0 || num15 > image.Width)
					{
						ptr2++;
						continue;
					}
					int num16 = (int)ptr2->MatchOutlineY;
					if (num16 < 0 || num16 > image.Height)
					{
						ptr2++;
						continue;
					}
					switch ((int)ptr2->MatchOutlineScore)
					{
					case 0:
						*ptr3 = num9;
						break;
					case 1:
						*ptr3 = num10;
						break;
					default:
						*ptr3 = num11;
						break;
					}
					ptr2++;
					image.Circle(num15, num16, 1, new Scalar((double)(int)CvGetColorFromInt(*ptr3).B, (double)(int)CvGetColorFromInt(*ptr3).G, (double)(int)CvGetColorFromInt(*ptr3).R), 1, (LineTypes)8, 0);
				}
			}
		}
	}
}
