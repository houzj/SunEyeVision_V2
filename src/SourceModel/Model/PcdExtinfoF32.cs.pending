namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 3D点云拓展信息
/// </summary>
public class PcdExtinfoF32
{
	/// <summary>
	/// 坐标系类型(MVB3D_PCD_COOR_TYPE)
	/// </summary>
	public int CoorType { get; set; }

	/// <summary>
	/// 尺寸标记
	/// </summary>
	public int flag_size { get; set; }

	/// <summary>
	/// 长度
	/// </summary>
	public float length { get; set; }

	/// <summary>
	/// 宽度
	/// </summary>
	public float width { get; set; }

	/// <summary>
	/// 高度标记
	/// </summary>
	public int flag_height { get; set; }

	/// <summary>
	/// 高度
	/// </summary>
	public float height { get; set; }

	/// <summary>
	/// 面积标记
	/// </summary>
	public int flag_area { get; set; }

	/// <summary>
	/// 点云面积
	/// </summary>
	public float area { get; set; }

	/// <summary>
	/// 密度标记
	/// </summary>
	public int flag_density { get; set; }

	/// <summary>
	/// 点云密度
	/// </summary>
	public float density { get; set; }

	/// <summary>
	/// 体积标记
	/// </summary>
	public int flag_volume { get; set; }

	/// <summary>
	/// 体积
	/// </summary>
	public float volume { get; set; }

	/// <summary>
	/// 中心点标记
	/// </summary>
	public int flag_center { get; set; }

	/// <summary>
	/// 中心点
	/// </summary>
	public PointF32 center { get; set; }

	/// <summary>
	/// 凸包标记
	/// </summary>
	public int flag_cvx { get; set; }

	/// <summary>
	/// 凸包点
	/// </summary>
	public PointF32[] cvx_hull { get; set; }

	/// <summary>
	/// 凸包点数
	/// </summary>
	public int cvx_pnt_num { get; set; }

	/// <summary>
	/// 外接矩标记
	/// </summary>
	public int flag_rect { get; set; }

	/// <summary>
	/// 外接矩角点
	/// </summary>
	public PointF32[] rect_pt { get; set; }

	/// <summary>
	/// 矩形度标记
	/// </summary>
	public int flag_rect_rat { get; set; }

	/// <summary>
	/// 矩形度
	/// </summary>
	public float rect_rat { get; set; }

	/// <summary>
	/// 平面标记
	/// </summary>
	public int flag_plane { get; set; }

	/// <summary>
	/// 平面方程
	/// </summary>
	public PlaneCoeF32 plane_coe { get; set; }

	/// <summary>
	/// 法向量标记
	/// </summary>
	public int flag_normal { get; set; }

	/// <summary>
	/// 法向量
	/// </summary>
	public VEC3F32 pcd_normal { get; set; }

	/// <summary>
	/// 坐标范围标记
	/// </summary>
	public int flag_range { get; set; }

	/// <summary>
	/// 坐标范围
	/// </summary>
	public AxisBox3DF32 range { get; set; }

	/// <summary>
	/// 包围盒标记
	/// </summary>
	public int flag_bbox { get; set; }

	/// <summary>
	/// 包围盒角点
	/// </summary>
	public PointF32[] bbox { get; set; }

	/// <summary>
	/// 内切圆标记
	/// </summary>
	public int flag_incircle { get; set; }

	/// <summary>
	/// 内切圆心
	/// </summary>
	public PointF32 incircle_center { get; set; }

	/// <summary>
	/// 内切圆长轴
	/// </summary>
	public float long_axis { get; set; }

	/// <summary>
	/// 内切圆短轴
	/// </summary>
	public float short_axis { get; set; }

	/// <summary>
	/// 外接圆标记
	/// </summary>
	public int flag_outcircle { get; set; }

	/// <summary>
	/// 外接圆心
	/// </summary>
	public PointF32 outcircle_center { get; set; }

	/// <summary>
	/// 外接圆半径
	/// </summary>
	public float outcircle_radius { get; set; }

	/// <summary>
	/// 位姿标记
	/// </summary>
	public int flag_pose { get; set; }

	/// <summary>
	/// 位姿
	/// </summary>
	/// MVB3D_RTMAT_F32
	public RtmatF32[] pose { get; set; }

	/// <summary>类别标记
	///
	/// </summary>
	public int flag_class { get; set; }

	/// <summary>
	/// 类别
	/// </summary>
	public int class_type { get; set; }

	/// <summary>
	/// 量纲标记
	/// </summary>
	public int flag_dimension { get; set; }

	/// <summary>
	/// 缩放系数（输出结果除以该系数后可还原回原结果）
	/// </summary>
	public float dimension_scale { get; set; }

	/// <summary>
	/// 保留字节
	/// </summary>
	public int[] nReserved { get; set; }

	/// <summary>
	/// PcdExtinfoF32 构造函数
	/// </summary>
	public PcdExtinfoF32()
	{
		CoorType = 1;
		center = new PointF32();
		cvx_hull = new PointF32[16]
		{
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32()
		};
		rect_pt = new PointF32[4]
		{
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32()
		};
		plane_coe = new PlaneCoeF32();
		pcd_normal = new VEC3F32();
		range = new AxisBox3DF32();
		bbox = new PointF32[8]
		{
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32(),
			new PointF32()
		};
		incircle_center = new PointF32();
		outcircle_center = new PointF32();
		pose = new RtmatF32[4]
		{
			new RtmatF32(),
			new RtmatF32(),
			new RtmatF32(),
			new RtmatF32()
		};
		nReserved = new int[16];
	}
}
