using System.Collections.ObjectModel;
using SunEyeVision.AppInterface;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 图像拼接标定的动态输入容器：把模块 Input 分类下有值的图像端口列成「图像来源」列表。
///
/// 原厂：<c>Apps.XmlParser.ParamTab.IMVSImgStitchCalibModuDynamicIO</c>
/// （artifacts/decomp/stitch/control/Apps.XmlParser.ParamTab/IMVSImgStitchCalibModuDynamicIO.cs:7-62）。
/// 类型名由 GetCategoryOperation 按「模块类型名 + DynamicIO」反射创建
/// （framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/GetCategoryOperation.cs:36），
/// 因此名称必须保持 IMVSImgStitchCalibModuDynamicIO，不能改成中性名。
/// 与基类差异有两处：只收集 IMAGE 端口（基类会连 FirstImageFlag 这类 int 端口一起列出来），上限 100 行；
/// 新建的端口一律强制可见（IsAddForceIO=true）。
/// </summary>
public class IMVSImgStitchCalibModuDynamicIO : DynamicIOContainer<ImgStitchDynamicIO>
{
	private const string IMAGE_TYPE_NAME = "IMAGE";

	private ObservableCollection<object> _ItemsA = null;

	public override int MaxItemCount => 100;

	public override ObservableCollection<object> ItemsA
	{
		get
		{
			if (_ItemsA == null)
			{
				_ItemsA = new ObservableCollection<object>();
				if (DataSource != null)
				{
					int num = 0;
					foreach (SevIO targetSevIO in TargetSevIOs)
					{
						if (targetSevIO.TypeName == IMAGE_TYPE_NAME)
						{
							ImgStitchDynamicIO imgStitchDynamicIO = new ImgStitchDynamicIO();
							imgStitchDynamicIO.IoDataSource = targetSevIO;
							if (targetSevIO.CustomVisibleA)
							{
								num++;
								imgStitchDynamicIO.IndexA = num.ToString();
							}
							imgStitchDynamicIO.SetParentNode(this);
							_ItemsA.Add(imgStitchDynamicIO);
						}
					}
					UpdateCanDelete();
				}
			}
			return _ItemsA;
		}
		set
		{
			if (_ItemsA != value)
			{
				_ItemsA = value;
				OnPropertyChanged("ItemsA");
			}
		}
	}

	public IMVSImgStitchCalibModuDynamicIO(string name, IOwner dataSorce)
		: base(name, dataSorce)
	{
		SetParentNode(AlgorithmItems);
		IsAddForceIO = true;
	}
}
