using System;
using System.IO;
using SunEyeVision.Tool.CalibTransform;
using Xunit;

namespace SunEyeVision.Tool.CalibTransform.Tests;

public class CalibTransformLogicTests
{
	// 实机样本 case1_translate100.iwcal：纯平移 +100（artifacts/vm-evidence/calib-matrix-findings.md §3）
	private static readonly float[] Case1 = { 1f, 0f, 100f, 0f, 1f, 100f, 0f, 0f, 1f };
	// 实机样本 case2_rot45_s2.828.iwcal：旋转 45° + 尺度 sqrt(8)
	private static readonly float[] Case2 = { 2f, -2f, 0f, 2f, 2f, 0f, 0f, 0f, 1f };

	[Fact]
	public void TransformPoint_UsesRowMajorHomogeneousWithTranslationInThirdColumn()
	{
		double[] matrix = CalibTransformAlgorithm.ParseMatrix(Case1, "case1");
		CalibTransformAlgorithm.TransformPoint(matrix, 12.5, -4.0, out double x, out double y);
		Assert.Equal(112.5, x, 6);
		Assert.Equal(96.0, y, 6);
	}

	[Fact]
	public void Invert_ThenForward_RestoresPoint()
	{
		double[] matrix = CalibTransformAlgorithm.ParseMatrix(Case2, "case2");
		double[] inverse = CalibTransformAlgorithm.Invert(matrix);
		CalibTransformAlgorithm.TransformPoint(matrix, 3.0, 7.0, out double worldX, out double worldY);
		CalibTransformAlgorithm.TransformPoint(inverse, worldX, worldY, out double backX, out double backY);
		Assert.Equal(3.0, backX, 5);
		Assert.Equal(7.0, backY, 5);
	}

	[Fact]
	public void PixelScale_IsPhysicalUnitsPerPixel()
	{
		Assert.Equal(1.0, CalibTransformAlgorithm.PixelScale(CalibTransformAlgorithm.ParseMatrix(Case1, "case1")), 6);
		Assert.Equal(2.828427, CalibTransformAlgorithm.PixelScale(CalibTransformAlgorithm.ParseMatrix(Case2, "case2")), 5);
	}

	[Fact]
	public void Decompose_MatchesDocumentedInverseConvention()
	{
		// 实机结果表：x/y比例=2.828427、平移=0、旋转=-0.7853982(-45°)、尺度=0.3535533、斜切=0
		CalibTransformAlgorithm.Decompose(CalibTransformAlgorithm.ParseMatrix(Case2, "case2"),
			out double tx, out double ty, out double rotate, out double scale, out double skew, out double aspect);
		Assert.Equal(0.0, tx, 5);
		Assert.Equal(0.0, ty, 5);
		Assert.Equal(-45.0, rotate, 4);
		Assert.Equal(0.3535533, scale, 5);
		Assert.Equal(0.0, skew, 4);
		Assert.Equal(1.0, aspect, 5);

		// case1：平移列 +100 的逆变换偏移为 -100
		CalibTransformAlgorithm.Decompose(CalibTransformAlgorithm.ParseMatrix(Case1, "case1"),
			out double tx1, out double ty1, out double rotate1, out double scale1, out _, out _);
		Assert.Equal(-100.0, tx1, 5);
		Assert.Equal(-100.0, ty1, 5);
		Assert.Equal(0.0, rotate1, 5);
		Assert.Equal(1.0, scale1, 6);
	}

	[Fact]
	public void ParseMatrix_RejectsWrongLengthAndNonAffineThirdRow()
	{
		Assert.Throws<InvalidOperationException>(() =>
			CalibTransformAlgorithm.ParseMatrix(new float[] { 1f, 0f, 0f, 1f }, "bad-length"));
		Assert.Throws<InvalidOperationException>(() =>
			CalibTransformAlgorithm.ParseMatrix(new float[] { 1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 2f }, "bad-affine"));
	}

	[Fact]
	public void Invert_RejectsSingularLinearBlock()
	{
		double[] singular = { 1, 2, 0, 2, 4, 0, 0, 0, 1 };
		Assert.Throws<InvalidOperationException>(() => CalibTransformAlgorithm.Invert(singular));
	}

	[Fact]
	public void LoadMatrixFile_Reads36ByteIwcalAndRejectsOtherFormats()
	{
		string directory = Path.Combine(Path.GetTempPath(), "suneye-calibtransform-" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(directory);
		try
		{
			string iwcal = Path.Combine(directory, "case1.iwcal");
			byte[] bytes = new byte[36];
			for (int i = 0; i < 9; i++)
			{
				BitConverter.GetBytes(i == 2 || i == 5 ? 100f : (i == 0 || i == 4 || i == 8 ? 1f : 0f))
					.CopyTo(bytes, i * 4);
			}
			File.WriteAllBytes(iwcal, bytes);
			double[] matrix = CalibTransformModule.LoadMatrixFile(iwcal);
			Assert.Equal(100.0, matrix[2], 6);
			Assert.Equal(100.0, matrix[5], 6);

			string xml = Path.Combine(directory, "case1.xml");
			File.WriteAllText(xml, "<ParamRoot/>");
			Assert.Throws<InvalidOperationException>(() => CalibTransformModule.LoadMatrixFile(xml));
		}
		finally
		{
			Directory.Delete(directory, true);
		}
	}
}
