using System;
using System.Collections.Generic;
using System.Globalization;
using HalconDotNet;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ContourMatch;

/// <summary>
/// 轮廓匹配模块（原厂 Location/IMVSContourMatchModu）。
///
/// 原件模块类 IMVSContourMatchModuTool 带模型数据（IsContainsModel=true，模型上限 16），
/// 端口 31 入 / 58 出，参数 56 项；本类先承载「可建节点、出端口、参数页可开」的骨架，
/// 建模、算法与结果在后续批次接入，未实现前由基类保持「未实现执行入口」的明确报错。
/// </summary>
public class ContourMatchModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	// 模块名由基类写入（CreatModuleByInfo 另外再赋 StrModuleName），不要用可选参数，否则反射找不到构造。
	public ContourMatchModule(object param)
		: base(param, "ContourMatch")
	{
	}

	/// <summary>
	/// 模块创建完成后建立参数对象：原厂 <c>ContourMatchParam</c> 构造时即建立 ROI 管理器，
	/// 首次创建时把默认 ROI（全图）写进 <c>RoiType</c>、把「无屏蔽区」写进 <c>ExternRoiType</c>，
	/// 参数页的 ROI 区域才有可读数据。已存在（重开方案）时保持原值，不覆盖用户设置。
	/// </summary>
	protected override void OnModuleCreated()
	{
		ContourMatchParam contourParam = new ContourMatchParam(ID);
		if (!HasBinaryParam(contourParam.RoiManager.RoiName))
		{
			contourParam.RoiManager.SetDrawRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			contourParam.EnsureEmptyExternRoi();
		}
	}

	/// <summary>
	/// 执行：取输入图像 → 按 ROI 建模板 → 在当前图中查找 → 发布匹配结果。
	/// 参数语义对齐原厂 Algorithm.xml（MinScore / MaxMatchNum / MaxOverlap / AngleStart..End）；
	/// 模型暂按每次执行重建（模型持久化见后续批次），先打通执行链。
	/// </summary>
	public override void ExecuteModule()
	{
		ImageData image = Inputs["InputImage"]?.Children["InImage"]?.GetValue(ExecuteCount, 0) as ImageData;
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("轮廓匹配未取到输入图像（InputImage.InImage）");
		}

		double minScore = ParseDouble("MinScore", 0.5);
		int maxMatches = (int)ParseDouble("MaxMatchNum", 1);
		// 原厂 MaxOverlap 是百分比（Algorithm.xml 默认 50，界面 0–100）；HALCON find_shape_model
		// 的 MaxOverlap 要比例 0–1，直接传 50 会报 #1306（控制参数 6 非法）。这里做单位换算，
		// 参数语义仍按原厂（界面填百分比），只在算法边界转换。
		double maxOverlap = ParseDouble("MaxOverlap", 50) / 100.0;
		if (maxOverlap > 1.0)
		{
			maxOverlap = 1.0;
		}
		else if (maxOverlap < 0.0)
		{
			maxOverlap = 0.0;
		}
		double angleStart = ParseDouble("AngleStart", -45);
		double angleEnd = ParseDouble("AngleEnd", 45);

		// ROI：优先用输入端口，缺省则整幅图
		double roiX = ParseInputDouble("InputROI", "roicenterx", image.Width / 2.0);
		double roiY = ParseInputDouble("InputROI", "roicentery", image.Height / 2.0);
		double roiW = ParseInputDouble("InputROI", "roiwidth", 0);
		double roiH = ParseInputDouble("InputROI", "roiheight", 0);

		HObject halconImage = ContourMatchAlgorithm.ToHImage(image);
		List<ContourMatchResult> results;
		try
		{
			HTuple modelId = ContourMatchAlgorithm.CreateModel(halconImage, roiX, roiY, roiW, roiH, angleStart, angleEnd);
			try
			{
				results = ContourMatchAlgorithm.Find(halconImage, modelId, angleStart, angleEnd, minScore, maxMatches, maxOverlap);
			}
			finally
			{
				HOperatorSet.ClearShapeModel(modelId);
			}
		}
		finally
		{
			halconImage.Dispose();
		}

		SevIO output = Outputs["OutputImage"];
		PublishOutputValue(output.Children["MatchNum"], new object[] { results.Count });
		PublishOutputValue(output.Children["MatchStatus"], new object[] { results.Count > 0 });
		PublishOutputValue(output.Children["MatchBoxCenterX"], results.ConvertAll(p => (object)p.CenterX).ToArray());
		PublishOutputValue(output.Children["MatchBoxCenterY"], results.ConvertAll(p => (object)p.CenterY).ToArray());
		PublishOutputValue(output.Children["MatchBoxWidth"], results.ConvertAll(p => (object)p.Width).ToArray());
		PublishOutputValue(output.Children["MatchBoxHeight"], results.ConvertAll(p => (object)p.Height).ToArray());
		PublishOutputValue(output.Children["MatchBoxAngle"], results.ConvertAll(p => (object)p.AngleDeg).ToArray());
		PublishOutputValue(output.Children["MatchPointX"], results.ConvertAll(p => (object)p.CenterX).ToArray());
		PublishOutputValue(output.Children["MatchPointY"], results.ConvertAll(p => (object)p.CenterY).ToArray());
		PublishOutputValue(output.Children["MatchScale"], results.ConvertAll(p => (object)p.Scale).ToArray());
	}

	private double ParseDouble(string key, double fallback)
	{
		string text = Params[key];
		return string.IsNullOrWhiteSpace(text)
			? fallback
			: double.Parse(text, CultureInfo.InvariantCulture);
	}

	private double ParseInputDouble(string portName, string childName, double fallback)
	{
		SevIO port = Inputs[portName];
		object value = port?.Children[childName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}
}
