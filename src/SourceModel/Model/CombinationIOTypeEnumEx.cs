using System.ComponentModel.DataAnnotations;

namespace SunEyeVision.SourceModel.Model;

public enum CombinationIOTypeEnumEx
{
	STEREOIMAGE,
	POINT3D,
	PLANE3D,
	FIXTURE3D,
	[Display(Name = "PATHPOINT3D")]
	PathPoint3D,
	PARACOE,
	[Display(Name = "MATRIX3")]
	Matrix3,
	LINE3D,
	[Display(Name = "RANGEATTRIBUTE")]
	RANGE_ATTRIBUTE,
	[Display(Name = "MATRIX4")]
	Matrix4,
	[Display(Name = "ARRAY5")]
	Array5,
	[Display(Name = "RGBDINNERPARAM")]
	RGBD_InnerParam,
	POINTCLOUD,
	PCDEXTINFO,
	[Display(Name = "EXTINFODATA")]
	ExtInfoData,
	NORM4,
	BOX3D,
	ROBOTVISION,
	POSEINFO
}
