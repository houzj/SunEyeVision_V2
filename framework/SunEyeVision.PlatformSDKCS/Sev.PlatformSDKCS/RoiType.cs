namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// ROI形状类型。
/// 枚举值证据：ModuleFrame/01644_18008bd00:16-53（1=image、2=box、3=annulus、4=polygon、
/// 5=linecaliper、6=circlecaliper、10=sectorcaliper、11=matrixcircle、0x80=multiple）；
/// 0xff 为条目流终止符（01649:380-386），非独立形状。
/// </summary>
public enum RoiType
{
	ROI_TYPE_IMAGE = 1,
	ROI_TYPE_BOX = 2,
	ROI_TYPE_ANNULUS = 3,
	ROI_TYPE_POLYGON = 4,
	ROI_TYPE_LINECALIPER = 5,
	ROI_TYPE_CIRCLECALIPER = 6,
	ROI_TYPE_SECTORCALIPER = 10,
	ROI_TYPE_MATRIXCIRCLE = 11,
	ROI_TYPE_MULTIPLE = 0x80
}
