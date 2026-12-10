using System;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.CircleFit;

/// <summary>
/// 圆拟合模块（原厂 ImageGeneration/IMVSCircleFitModu）。
///
/// 端口与参数声明沿用原厂包（IMVSCircleFitModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：点集输入（PointX/PointY 数组）→ 代数初值/加权迭代/离群点剔除 → 圆心/半径 + 逐点匹配结果。
/// 参数键与原生模块一致：InitType / WeightFunc / MaxIters / RejectNum / RejectDist（IMVSCircleFitModuAlgorithm.xml）。
/// 输入点数不足（&lt;3）不抛异常：按原厂结果定义输出 FitStatus=0、几何字段为 0，流程按正常结果继续。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class CircleFitModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public CircleFitModule(object param)
		: base(param, "IMVSCircleFitModu")
	{
	}

	public override void ExecuteModule()
	{
		ValidateImageInputIntegrity(); // 原厂 GetInputImage 输入完整性校验（图像不参与拟合）
		double[] xs = ReadInputArray("PointX");
		double[] ys = ReadInputArray("PointY");
		if (xs.Length != ys.Length)
		{
			throw new InvalidOperationException($"圆拟合输入点数不一致：PointX={xs.Length}、PointY={ys.Length}");
		}

		CircleFitOptions options = new CircleFitOptions
		{
			InitType = ReadInt("InitType"),
			WeightFunc = ReadInt("WeightFunc"),
			MaxIters = ReadInt("MaxIters"),
			RejectNum = ReadInt("RejectNum"),
			RejectDist = ReadDouble("RejectDist")
		};

		CircleFitResult result = CircleFitAlgorithm.Run(xs, ys, options);

		// 隐藏输出组（OutputCircle）：服务端同样写这两个字段，供下游按“圆”订阅。
		PublishFloat("Radius", result.Radius);
		PublishFloat("CenterX", result.CenterX);
		PublishFloat("CenterY", result.CenterY);

		// 输出圆环（OutputCircleAnnulus）：整圆，内径 0、起始角度 0、角度范围 360。
		PublishFloat("CircleCenterX", result.CenterX);
		PublishFloat("CircleCenterY", result.CenterY);
		PublishFloat("CircleInnerRadius", 0.0);
		PublishFloat("CircleRadius", result.Radius);
		PublishFloat("CircleStartAngle", 0.0);
		PublishFloat("CircleAngleExtend", result.IsValid ? 360.0 : 0.0);

		PublishFloatArray("FitPointX", xs);
		PublishFloatArray("FitPointY", ys);
		PublishFloat("FitScore", result.Score);
		PublishInt("FitStatus", result.IsValid ? 1 : 0);
		PublishInt("FitPointNum", result.InputCount);
		PublishFloatArray("FitDist", result.Dist);
		PublishIntArray("FitUsedPoint", result.Used);
		PublishInt("FitUsedPointNum", result.UsedCount);
	}

	private double[] ReadInputArray(string portName)
	{
		SevIO io = Inputs[portName];
		if (io == null)
		{
			throw new InvalidOperationException($"圆拟合缺少输入端口 {portName}（检查 IMVSCircleFitModu.xml 声明）");
		}
		int count = io.GetCurValueCount();
		if (count == 0)
		{
			if (io.RelateIO == null)
			{
				throw new InvalidOperationException($"圆拟合输入 {portName} 未连接");
			}
			// 端口声明为标量 float，上游可能只给单值：按单元素点处理，不静默丢弃。
			object single = io.GetValue(ExecuteCount, 0);
			if (single == null)
			{
				return Array.Empty<double>();
			}
			return new[] { Convert.ToDouble(single, CultureInfo.InvariantCulture) };
		}
		double[] values = new double[count];
		for (int i = 0; i < count; i++)
		{
			object value = io.GetValue(ExecuteCount, i);
			if (value == null)
			{
				throw new InvalidOperationException($"圆拟合输入 {portName} 第 {i} 个数据在本次执行无值");
			}
			values[i] = Convert.ToDouble(value, CultureInfo.InvariantCulture);
		}
		return values;
	}

	private void PublishFloat(string portName, double value)
	{
		SevIO io = RequireOutput(portName);
		PublishOutputValue(io, new object[] { (float)value });
	}

	private void PublishInt(string portName, int value)
	{
		SevIO io = RequireOutput(portName);
		PublishOutputValue(io, new object[] { value });
	}

	private void PublishFloatArray(string portName, double[] values)
	{
		SevIO io = RequireOutput(portName);
		object[] payload = new object[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			payload[i] = (float)values[i];
		}
		PublishOutputValue(io, payload);
	}

	private void PublishIntArray(string portName, int[] values)
	{
		SevIO io = RequireOutput(portName);
		object[] payload = new object[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			payload[i] = values[i];
		}
		PublishOutputValue(io, payload);
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException($"圆拟合缺少输出端口 {portName}（检查 IMVSCircleFitModu.xml 声明）");
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"圆拟合缺少参数 {key}（检查 IMVSCircleFitModuAlgorithm.xml 声明）");
		}
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"圆拟合参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key), MidpointRounding.AwayFromZero);
	}
}
