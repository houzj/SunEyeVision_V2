using System;

namespace SunEyeVision.WpfCustomPlot.Draw;

public class LineFormula
{
	public static bool CalLineFormula(float x, float y, float r, out float A, out float B, out float C)
	{
		A = 0f;
		B = 0f;
		C = 0f;
		if (r > 180f || r < -180f)
		{
			return false;
		}
		if (r == 0f || r == 180f || r == -180f)
		{
			A = 0f;
			B = 1f;
			C = 0f - y;
		}
		else if (r == 90f || r == -90f)
		{
			A = 1f;
			B = 0f;
			C = 0f - x;
		}
		else
		{
			float num = (A = (float)Math.Tan((double)(r / 180f) * Math.PI));
			B = -1f;
			C = y - x * num;
		}
		return true;
	}

	public static bool CalLineFormula(float x1, float y1, float x2, float y2, out float A, out float B, out float C)
	{
		A = 0f;
		B = 0f;
		C = 0f;
		if (x1 == x2 && y1 == y2)
		{
			return false;
		}
		A = y2 - y1;
		B = x1 - x2;
		C = y1 * x2 - x1 * y2;
		return true;
	}

	public static bool CalLineCorner(float A1, float B1, float C1, float A2, float B2, float C2, out float x, out float y)
	{
		x = 0f;
		y = 0f;
		if (B2 * A1 == A2 * B1)
		{
			return false;
		}
		y = (A2 * C1 - A1 * C2) / (A1 * B2 - A2 * B1);
		x = (B1 * C2 - B2 * C1) / (A1 * B2 - A2 * B1);
		return true;
	}

	public static bool CalLineXByY(float A, float B, float C, float y, out float x)
	{
		x = ((0f - B) * y - C) / A;
		return true;
	}
}
