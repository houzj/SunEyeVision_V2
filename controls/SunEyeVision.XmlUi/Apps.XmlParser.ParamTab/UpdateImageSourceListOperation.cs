using System;
using SunEyeVision.Localization;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 拼接数目变化时刷新「图像来源」列表的操作。
///
/// 原厂：<c>Apps.XmlParser.ParamTab.UpdateImageSourceListOperation</c>
/// （artifacts/decomp/stitch/control/Apps.XmlParser.ParamTab/UpdateImageSourceListOperation.cs:6-103）。
/// 由声明 XML 的 CustomVisible 触发器按名字构造（OperationManager 用
/// OperationManager 所在命名空间 + OperationName 反射），因此类名与构造函数签名不能改。
/// 两个来源：ImgStitchInteger 自己变化时把数目与硬拼接标志推给 ImageSourceList；
/// ImageSourceList 自身变化时直接刷新端口列表。
/// </summary>
public class UpdateImageSourceListOperation : IOperation
{
	private const string MODEL_IMAGE_NUM_NAME = "ImageNum";

	private const string HARD_IMAGE_NUM_NAME = "HardImageNum";

	public string TargetName = "";

	private bool _Working = false;

	public Setter Executor { get; set; }

	public bool Working => _Working;

	public UpdateImageSourceListOperation(string TName)
	{
		TargetName = TName;
	}

	public void GetOriginalValue()
	{
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		if (parentNode == null)
		{
			return;
		}
		if (parentNode.NameA != TargetName)
		{
			if (Params.Length <= 1)
			{
				throw new Exception(AppLocalizationService.GetLang(parentNode.Name)
					+ AppLocalizationService.GetLang("缺少参数") + " :" + AppLocalizationService.GetLang(Executor.OperationName));
			}
			if (!parentNode.CustomVisibleA)
			{
				return;
			}
			int num;
			if (Params[1] is bool)
			{
				// 布尔型参数（例如切换可见性）没有数值，用整数项自己的当前值。
				num = parentNode is Integer integer ? integer.CurValueA : 0;
			}
			else
			{
				num = (int)Params[1];
			}
			if (!(parentNode.GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot))
			{
				return;
			}
			if (algorithmTabRoot.FindBaseNodeByName("ImageSourceList") is ImageSourceList imageSourceList)
			{
				imageSourceList.IsHardStitch = parentNode.NameA.Equals(HARD_IMAGE_NUM_NAME);
				imageSourceList.ImageNumberA = num;
			}
			if (parentNode.NameA.Equals(MODEL_IMAGE_NUM_NAME)
				&& algorithmTabRoot.FindBaseNodeByName("ImageMatrix") is NumberMultiply numberMultiply
				&& numberMultiply.Product != num)
			{
				numberMultiply.LeftValueA = 1;
				numberMultiply.RightValueA = 1;
			}
		}
		else
		{
			(parentNode as ImageSourceList)?.UpdateImageList();
		}
	}

	public void ReOperate()
	{
	}
}
