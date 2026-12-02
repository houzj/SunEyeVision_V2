using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using SunEyeVision.Data.ShapeDefine;
using SunEyeVision.AppInterface;
using SunEyeVision.ExternalCall.Common;
using SunEyeVision.Utility;

namespace SunEyeVision.Data.Common;

public class ImageSaveHelper
{
	public struct IMVS_PATMATCH_POINT_INFO
	{
		public float MatchOutlineX;

		public float MatchOutlineY;

		public float MatchOutlineScore;

		public int MatchOutlineIndex;
	}

	private static ColorPalette tempPalette;

	private static readonly TaskFactory factory;

	public static bool bUpdateFinish { get; set; }

	public static event EventHandler<ErrorEventArgs> ErrorEvent;

	static ImageSaveHelper()
	{
		factory = null;
		factory = new TaskFactory(new LimitedConcurrencyLevelTaskScheduler(1));
		using (Bitmap bitmap = new Bitmap(1, 1, System.Drawing.Imaging.PixelFormat.Format8bppIndexed))
		{
			tempPalette = bitmap.Palette;
		}
		for (int i = 0; i < 256; i++)
		{
			tempPalette.Entries[i] = System.Drawing.Color.FromArgb(i, i, i);
		}
	}

	public static void SetEventEmpty()
	{
		if (ErrorEvent != null)
		{
			ErrorEvent = null;
		}
	}

	public static void SaveRawImage(string saveName, ImageData imageData)
	{
		factory.StartNew(SaveRawImage, new { saveName, imageData }, TaskCreationOptions.PreferFairness);
	}

	public static void SaveRawImageSyn(string saveName, ImageData imageData)
	{
		SaveRawImage(new { saveName, imageData });
	}

	private static void SaveRawImage(dynamic o)
	{
		string text = o.saveName;
		ImageData imageData = o.imageData;
		Bitmap bitmap = null;
		try
		{
			if (!RegexCheckHelper.ImagePathCheck(text))
			{
				throw new Exception("存图路径错误");
			}
			if (imageData.ImageBuffer == null && !string.IsNullOrEmpty(imageData.MemoryAddress))
			{
				imageData.ImageBuffer = GetImageBufferByFileName(imageData.MemoryAddress, imageData.Width, imageData.Height, imageData.PixelFormat);
			}
			if (imageData.ImageBuffer == null || imageData.ImageBuffer.Length == 0)
			{
				throw new Exception("保存图像：无图像数据");
			}
			if (imageData.Width * imageData.Height != imageData.ImageBuffer.Length)
			{
				throw new Exception("保存图像：图像数据长度错误");
			}
			bitmap = GetGrayBitmapFromGrayData(imageData.ImageBuffer, imageData.Width, imageData.Height);
			bitmap?.Save(text);
		}
		catch (Exception exception)
		{
			ErrorEvent?.Invoke(null, new ErrorEventArgs(exception));
		}
		finally
		{
			bitmap?.Dispose();
		}
	}

	public static Bitmap GetGrayBitmapFromGrayData(byte[] rawValues, int width, int height)
	{
		Bitmap bitmap = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format8bppIndexed);
		int stride = bitmapData.Stride;
		IntPtr scan = bitmapData.Scan0;
		int num = 0;
		for (int i = 0; i < height; i++)
		{
			Marshal.Copy(rawValues, num, scan, width);
			num += width;
			scan += stride;
		}
		bitmap.UnlockBits(bitmapData);
		bitmap.Palette = tempPalette;
		return bitmap;
	}

	private static Bitmap Get24RgbBitmap(byte[] imageBuffer, int width, int height)
	{
		byte[] array = new byte[imageBuffer.Length * 3];
		for (int i = 0; i < imageBuffer.Length; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				array[3 * i + j] = imageBuffer[i];
			}
		}
		Bitmap bitmap = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
		int stride = bitmapData.Stride;
		IntPtr scan = bitmapData.Scan0;
		int num = 0;
		for (int k = 0; k < height; k++)
		{
			Marshal.Copy(array, num, scan, 3 * width);
			num += 3 * width;
			scan += stride;
		}
		bitmap.UnlockBits(bitmapData);
		return bitmap;
	}

	public static void SaveRoiImage(string saveName, ImageData imageData, List<object> shapesSource, Image controlImage)
	{
		factory.StartNew(SaveRoiImage, new { saveName, imageData, shapesSource, controlImage }, TaskCreationOptions.PreferFairness);
	}

	private static void SaveRoiImage(dynamic o)
	{
		string text = o.saveName;
		ImageData imageData = o.imageData;
		Image image = o.controlImage;
		List<object> list = o.shapesSource;
		Bitmap bitmap = null;
		Bitmap bitmap2 = null;
		Graphics graphics = null;
		Graphics graphics2 = null;
		try
		{
			if (!RegexCheckHelper.ImagePathCheck(text))
			{
				throw new Exception("存图路径错误");
			}
			if (imageData.ImageBuffer == null && !string.IsNullOrEmpty(imageData.MemoryAddress))
			{
				imageData.ImageBuffer = GetImageBufferByFileName(imageData.MemoryAddress, imageData.Width, imageData.Height, imageData.PixelFormat);
			}
			if (imageData.ImageBuffer == null || imageData.ImageBuffer.Length == 0)
			{
				throw new Exception("保存图像：无图像数据");
			}
			if (imageData.Width * imageData.Height != imageData.ImageBuffer.Length)
			{
				throw new Exception("保存图像：图像数据长度错误");
			}
			bitmap = Get24RgbBitmap(imageData.ImageBuffer, imageData.Width, imageData.Height);
			graphics = Graphics.FromImage(bitmap);
			if (list != null)
			{
				foreach (object item in list)
				{
					if (!(item is List<object>) || (item as List<object>).Count <= 0)
					{
						continue;
					}
					Type type = (item as List<object>)[0].GetType();
					if (type == typeof(Text))
					{
						float lastY = 0f;
						foreach (object item2 in item as List<object>)
						{
							Text text2 = item2 as Text;
							DrawText(graphics, bitmap, text2, ref lastY);
						}
					}
					else if (type == typeof(Circle))
					{
						foreach (object item3 in item as List<object>)
						{
							Circle circle = item3 as Circle;
							DrawCircle(graphics, circle);
						}
					}
					else if (type == typeof(Line))
					{
						foreach (object item4 in item as List<object>)
						{
							Line line = item4 as Line;
							DrawLine(graphics, line);
						}
					}
					else if (type == typeof(SunEyeVision.Data.ShapeDefine.Rect))
					{
						foreach (object item5 in item as List<object>)
						{
							SunEyeVision.Data.ShapeDefine.Rect rect = item5 as SunEyeVision.Data.ShapeDefine.Rect;
							DrawRect(graphics, bitmap, rect);
						}
					}
					else if (type == typeof(SunEyeVision.Data.ShapeDefine.Point))
					{
						foreach (object item6 in item as List<object>)
						{
							SunEyeVision.Data.ShapeDefine.Point point = item6 as SunEyeVision.Data.ShapeDefine.Point;
							int color = (ImageSaveOpenCvHelper.XmlColorToInt(point.Color) & 0xFFFFFF) | ((int)(point.Opacity * 255.0) << 24);
							DrawPoint(graphics, point.CenterX, point.CenterY, color);
						}
					}
					else if (type == typeof(Outlinepoint))
					{
						List<byte[]> list2 = new List<byte[]>();
						List<int> list3 = new List<int>();
						List<int> externPoint_Buffer_NgColor = new List<int>();
						List<double> list4 = new List<double>();
						foreach (object item7 in item as List<object>)
						{
							string colorA = (item7 as Shape).ColorA;
							double opacityA = (item7 as Shape).OpacityA;
							Outlinepoint outlinepoint = item7 as Outlinepoint;
							if (outlinepoint.OutLineInfo != null)
							{
								list2.Add(outlinepoint.OutLineInfo.GetData());
								list3.Add(ImageSaveOpenCvHelper.XmlColorToInt(colorA));
								list4.Add(opacityA);
							}
						}
						DrawOutLinePoint(bitmap, list2, list3, externPoint_Buffer_NgColor, list4);
					}
					else if (type == typeof(SimpleRect))
					{
						List<IRect> shapeList = item as List<IRect>;
						DrawSimpleRect(graphics, shapeList);
					}
					else if (type == typeof(MicroPoint))
					{
						int count = (item as List<object>).Count;
						for (int i = 0; i < count; i++)
						{
							MicroPoint microPoint = (item as List<object>)[i] as MicroPoint;
							int nColor = (ImageSaveOpenCvHelper.XmlColorToInt(microPoint.Color) & 0xFFFFFF) | ((int)(microPoint.Opacity * 255.0) << 24);
							using SolidBrush solidBrush = GetColorFromInt(nColor);
							bitmap.SetPixel((int)microPoint.CenterX, (int)microPoint.CenterY, solidBrush.Color);
						}
					}
					else if (type == typeof(Coordinate))
					{
						foreach (object item8 in item as List<object>)
						{
							Coordinate coordinate = item8 as Coordinate;
							DrawAxis("X", graphics, bitmap, coordinate.CenterX, coordinate.CenterY, coordinate.CoorDXVecX, coordinate.CoorDXVecY, ImageSaveOpenCvHelper.XmlColorToInt(coordinate.Color));
							DrawAxis("Y", graphics, bitmap, coordinate.CenterX, coordinate.CenterY, coordinate.CoorDYVecX, coordinate.CoorDYVecY, ImageSaveOpenCvHelper.XmlColorToInt(coordinate.Color));
						}
					}
					else if (type == typeof(SunEyeVision.Data.ShapeDefine.Path))
					{
						DrawPath(graphics, bitmap, item);
					}
				}
			}
			if (image != null)
			{
				float num = (float)imageData.Width / (float)image.Width;
				int width = imageData.Width;
				int height = imageData.Height + (int)((float)image.Height * num);
				bitmap2 = new Bitmap(width, height);
				graphics2 = Graphics.FromImage(bitmap2);
				graphics2.FillRectangle(System.Drawing.Brushes.White, new Rectangle(0, 0, width, height));
				graphics2.DrawImage(bitmap, 0, 0, bitmap.Width, bitmap.Height);
				graphics2.DrawImage(image, 0f, bitmap.Height, imageData.Width, (float)image.Height * num);
				bitmap.Dispose();
				image.Dispose();
				bitmap2.Save(text);
			}
			else
			{
				bitmap.Save(text);
			}
		}
		catch (Exception exception)
		{
			ErrorEvent?.Invoke(null, new ErrorEventArgs(exception));
		}
		finally
		{
			image?.Dispose();
			bitmap?.Dispose();
			bitmap2?.Dispose();
			graphics?.Dispose();
			graphics2?.Dispose();
		}
	}

	private static void DrawAxis(string content, Graphics g, Bitmap image, float centerX, float centerY, float coorDXVecX, float coorDXVecY, int color)
	{
		System.Drawing.Pen pen = new System.Drawing.Pen(GetColorFromInt(color));
		Vector vector = new Vector(coorDXVecX, coorDXVecY);
		vector.Normalize();
		if (!double.IsNaN(vector.X) && !double.IsNaN(vector.Y))
		{
			float num = (float)((double)image.Width * 0.05);
			System.Windows.Point point = new System.Windows.Point(centerX, centerY) + vector * num;
			AdjustableArrowCap customEndCap = new AdjustableArrowCap(10f, 10f, isFilled: false);
			pen.CustomEndCap = customEndCap;
			g.DrawLine(pen, centerX, centerY, (float)point.X, (float)point.Y);
			float num2 = 7f;
			float num3 = (float)content.Length * num2;
			float x = (float)point.X;
			float y = (float)point.Y;
			float width = (float)content.Length * (num2 + 40f);
			float height = num2 + 40f;
			RectangleF layoutRectangle = new RectangleF(x, y, width, height);
			Font font = new Font("微软雅黑", num2, System.Drawing.FontStyle.Bold);
			System.Drawing.Brush colorFromInt = GetColorFromInt(color);
			g.DrawString(content, font, colorFromInt, layoutRectangle);
		}
	}

	private static void DrawPath(Graphics g, Bitmap image, object shapes)
	{
		float num = 0.8f;
		int count = (shapes as List<object>).Count;
		for (int i = 0; i < count; i++)
		{
			SunEyeVision.Data.ShapeDefine.Path path = (shapes as List<object>)[i] as SunEyeVision.Data.ShapeDefine.Path;
			float centerX = path.CenterX;
			float centerY = path.CenterY;
			if (i + 1 < count)
			{
				SunEyeVision.Data.ShapeDefine.Path path2 = (shapes as List<object>)[i + 1] as SunEyeVision.Data.ShapeDefine.Path;
				double num2 = path2.CenterX - centerX;
				double num3 = path2.CenterY - centerY;
				CreateLineE(g, (double)centerX + (double)(1f - num) * num2, (double)centerY + (double)(1f - num) * num3, (double)centerX + num2 * (double)num, (double)centerY + (double)num * num3, ImageSaveOpenCvHelper.XmlColorToInt(path2.Color), null, needLabel: true, path.Opacity, singleDir: true);
			}
			int num4 = (int)(path.Opacity * 255.0) << 24;
			int color = (ImageSaveOpenCvHelper.XmlColorToInt(path.Color) & 0xFFFFFF) | num4;
			DrawPoint(g, centerX, centerY, color);
		}
	}

	private static void CreateLineE(Graphics g, double fStartX, double fStartY, double fEndX, double fEndY, int nColor, string tips, bool needLabel, double opacity, bool singleDir = false)
	{
		float x = (float)(fStartX + 0.5);
		float y = (float)(fStartY + 0.5);
		float x2 = (float)(fEndX + 0.5);
		float y2 = (float)(fEndY + 0.5);
		System.Drawing.Pen pen = new System.Drawing.Pen(GetColorFromInt(nColor));
		if (needLabel)
		{
			AdjustableArrowCap customEndCap = new AdjustableArrowCap(10f, 10f, isFilled: true);
			pen.CustomEndCap = customEndCap;
		}
		g.DrawLine(pen, x, y, x2, y2);
	}

	private static void DrawSimpleRect(Graphics g, List<IRect> shapeList)
	{
		if (shapeList == null || shapeList.Count <= 0)
		{
			return;
		}
		foreach (IRect shape in shapeList)
		{
			int num = (int)shape.CenterX;
			int num2 = (int)shape.CenterY;
			int num3 = (int)shape.Width;
			int num4 = (int)shape.Height;
			System.Windows.Point point = new System.Windows.Point(num - num3 / 2, num2 - num4 / 2);
			System.Windows.Point point2 = new System.Windows.Point(point.X + (double)num3, point.Y);
			System.Windows.Point point3 = new System.Windows.Point(point2.X, point.Y + (double)num4);
			System.Windows.Point point4 = new System.Windows.Point(point.X, point3.Y);
			RotateTransform rotateTransform = new RotateTransform();
			rotateTransform.Angle = shape.Angle;
			if (rotateTransform.Angle != 0.0)
			{
				point = rotateTransform.Transform(point);
				point2 = rotateTransform.Transform(point2);
				point3 = rotateTransform.Transform(point3);
				point4 = rotateTransform.Transform(point4);
			}
			g.DrawPolygon(points: new System.Drawing.Point[4]
			{
				new System.Drawing.Point((int)point.X, (int)point.Y),
				new System.Drawing.Point((int)point2.X, (int)point2.Y),
				new System.Drawing.Point((int)point3.X, (int)point3.Y),
				new System.Drawing.Point((int)point4.X, (int)point4.Y)
			}, pen: new System.Drawing.Pen(System.Drawing.Color.Blue));
		}
	}

	private unsafe static void DrawOutLinePoint(Bitmap image, List<byte[]> ExternPoint_Buffer, List<int> ExternPoint_Buffer_OkColor, List<int> ExternPoint_Buffer_NgColor, List<double> ExternPoint_Buffer_Opacity)
	{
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
			double num7 = ((ExternPoint_Buffer_Opacity.Count > i) ? ExternPoint_Buffer_Opacity[i] : ((double)num3));
			int num8 = (int)(num7 * 255.0) << 24;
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
					using SolidBrush solidBrush = GetColorFromInt(*ptr3);
					image.SetPixel(num15, num16, solidBrush.Color);
				}
			}
		}
	}

	private static void DrawPoint(Graphics g, float CenterX, float CenterY, int color)
	{
		System.Drawing.Pen pen = new System.Drawing.Pen(GetColorFromInt(color));
		g.DrawLine(pen, new System.Drawing.Point((int)CenterX, (int)CenterY - 3), new System.Drawing.Point((int)CenterX, (int)CenterY + 3));
		g.DrawLine(pen, new System.Drawing.Point((int)CenterX - 3, (int)CenterY), new System.Drawing.Point((int)CenterX + 3, (int)CenterY));
	}

	private static void DrawRect(Graphics g, Bitmap image, SunEyeVision.Data.ShapeDefine.Rect rect)
	{
		if (!((double)rect.Width < 1E-06) && !((double)rect.Height < 1E-06))
		{
			System.Drawing.Pen pen = new System.Drawing.Pen(GetColorFromInt(ImageSaveOpenCvHelper.XmlColorToInt(rect.Color)));
			float num = rect.CenterX - rect.Width / 2f;
			float num2 = rect.CenterY - rect.Height / 2f;
			Rectangle rect2 = new Rectangle((int)num, (int)num2, (int)rect.Width, (int)rect.Height);
			PointF[] lpfs = null;
			Rect2Pointfs(rect2, rect.Angle, out lpfs);
			g.DrawPolygon(pen, lpfs);
		}
	}

	private static void Rect2Pointfs(Rectangle rect, float angle, out PointF[] lpfs)
	{
		using GraphicsPath graphicsPath = new GraphicsPath();
		System.Drawing.Point point = new System.Drawing.Point(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
		graphicsPath.AddRectangle(rect);
		double num = (double)angle * (Math.PI / 180.0);
		float m = (float)Math.Cos(num);
		float m2 = (float)Math.Sin(num);
		float m3 = 0f - (float)Math.Sin(num);
		float m4 = (float)Math.Cos(num);
		float dx = (float)((double)point.X * (1.0 - Math.Cos(num)) + (double)point.Y * Math.Sin(num));
		float dy = (float)((double)point.Y * (1.0 - Math.Cos(num)) - (double)point.X * Math.Sin(num));
		graphicsPath.Transform(new System.Drawing.Drawing2D.Matrix(m, m2, m3, m4, dx, dy));
		lpfs = graphicsPath.PathPoints;
	}

	private static void DrawLine(Graphics g, Line line)
	{
		System.Drawing.Pen pen = new System.Drawing.Pen(GetColorFromInt(ImageSaveOpenCvHelper.XmlColorToInt(line.Color)), (float)line.StrokeThickness);
		if (line.IsDashed)
		{
			pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Custom;
			pen.DashPattern = new float[2] { 1f, 1f };
		}
		g.DrawLine(pen, line.StartLineX, line.StartLineY, line.EndLineX, line.EndLineY);
	}

	private static void DrawCircle(Graphics g, Circle circle)
	{
		System.Drawing.Pen pen = new System.Drawing.Pen(GetColorFromInt(ImageSaveOpenCvHelper.XmlColorToInt(circle.Color)));
		float x = circle.CenterX - circle.MajorRadius;
		float y = circle.CenterY - circle.MinorRadius;
		g.DrawEllipse(pen, x, y, circle.MajorRadius * 2f, circle.MinorRadius * 2f);
	}

	private static void DrawText(Graphics g, Bitmap image, Text text, ref float lastY)
	{
		if (!(text.PositionX > (float)image.Width) && !(text.PositionY > (float)image.Height) && !(text.Content == ResourceHelper.FindResoure("Lang_ModuleErr", "模块执行异常")))
		{
			string content = text.Content;
			float num = (float)image.Width * 0.01f;
			if ((float)text.FontSize > num)
			{
				num = text.FontSize;
			}
			if (num < 10f || num > 1000f)
			{
				num = 10f;
			}
			Font font = new Font("微软雅黑", num);
			SizeF sizeF = g.MeasureString(content, font);
			float positionX = text.PositionX;
			float y = text.PositionY + lastY;
			float width = sizeF.Width;
			float height = sizeF.Height;
			lastY += height;
			RectangleF layoutRectangle = new RectangleF(positionX, y, width, height);
			System.Drawing.Brush colorFromInt = GetColorFromInt(ImageSaveOpenCvHelper.XmlColorToInt(text.Color));
			g.DrawString(content, font, colorFromInt, layoutRectangle);
		}
	}

	private static SolidBrush GetColorFromInt(int nColor)
	{
		if (Convert.ToByte((nColor >> 24) & 0xFF) == 0)
		{
			return new SolidBrush(System.Drawing.Color.FromArgb(Convert.ToByte(255), Convert.ToByte((nColor >> 16) & 0xFF), Convert.ToByte((nColor >> 8) & 0xFF), Convert.ToByte(nColor & 0xFF)));
		}
		return new SolidBrush(System.Drawing.Color.FromArgb(Convert.ToByte((nColor >> 24) & 0xFF), Convert.ToByte((nColor >> 16) & 0xFF), Convert.ToByte((nColor >> 8) & 0xFF), Convert.ToByte(nColor & 0xFF)));
	}

	public static byte[] GetImageBufferByFileName(string fileName, int nWidth, int nHeight, System.Windows.Media.PixelFormat npixelFormats)
	{
		int num = 16;
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		byte[] result = null;
		try
		{
			byte[] array = new byte[4];
			uint num2 = (uint)array.Length;
			intPtr2 = MemoryHelper.OpenFileMapping(4, bInheritHandle: false, fileName);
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
}
