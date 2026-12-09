using System;
using System.IO;
using SunEyeVision.Tool.ScaleTransform;
using Xunit;

namespace SunEyeVision.Tool.ScaleTransform.Tests;

public class ScaleTransformLogicTests
{
	private static readonly float[] Case1 = { 1f, 0f, 100f, 0f, 1f, 100f, 0f, 0f, 1f };
	private static readonly float[] Case2 = { 2f, -2f, 0f, 2f, 2f, 0f, 0f, 0f, 1f };

	[Fact]
	public void PixelScale_FromCalibMatrix()
	{
		Assert.Equal(1.0, ScaleTransformAlgorithm.PixelScale(ScaleTransformAlgorithm.ParseMatrix(Case1, "case1")), 6);
		Assert.Equal(2.828427, ScaleTransformAlgorithm.PixelScale(ScaleTransformAlgorithm.ParseMatrix(Case2, "case2")), 5);
	}

	[Fact]
	public void DistanceConversion_PhyEqualsPixTimesScale()
	{
		double scale = ScaleTransformAlgorithm.PixelScale(ScaleTransformAlgorithm.ParseMatrix(Case2, "case2"));
		double phy = 10.0 * scale;
		Assert.Equal(28.28427, phy, 4);
	}

	[Fact]
	public void ParseMatrix_RejectsNonAffineAndWrongLength()
	{
		Assert.Throws<InvalidOperationException>(() => ScaleTransformAlgorithm.ParseMatrix(new float[8], "len8"));
		Assert.Throws<InvalidOperationException>(() =>
			ScaleTransformAlgorithm.ParseMatrix(new float[] { 1f, 0f, 0f, 0f, 1f, 0f, 0.5f, 0f, 1f }, "non-affine"));
	}

	[Fact]
	public void LoadMatrixFile_RejectsXml()
	{
		string directory = Path.Combine(Path.GetTempPath(), "suneye-scaletransform-" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(directory);
		try
		{
			string xml = Path.Combine(directory, "calib.xml");
			File.WriteAllText(xml, "<ParamRoot/>");
			Assert.Throws<InvalidOperationException>(() => ScaleTransformModule.LoadMatrixFile(xml));

			string wrongSize = Path.Combine(directory, "calib.iwcal");
			File.WriteAllBytes(wrongSize, new byte[35]);
			Assert.Throws<InvalidOperationException>(() => ScaleTransformModule.LoadMatrixFile(wrongSize));
		}
		finally
		{
			Directory.Delete(directory, true);
		}
	}
}
