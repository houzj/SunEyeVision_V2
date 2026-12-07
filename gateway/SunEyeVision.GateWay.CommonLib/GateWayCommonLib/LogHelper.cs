using System;
using System.IO;
using System.Reflection;
using SunEyeVision.BaseLog;
using SunEyeVision.BaseLog.Config;
using SunEyeVision.BaseLog.Repository;

namespace SunEyeVision.GateWay.CommonLib;

public class LogHelper
{
	private static ILog _objLog;

	public static ILog objLog
	{
		get
		{
			if (_objLog == null)
			{
				// 原件网关是独立程序，配置放在 GateWay\Apps.BaseLog.config（紧随 GateWayCommonLib.dll）；
				// 本产品网关与宿主同进程，日志配置统一在 <程序目录>\Config\SunEyeVision.BaseLog.config，
				// 且宿主已配置过同一仓库，这里只复用、不重复 Configure（重复配置会重建 appender）。
				ILoggerRepository repository = LogManager.GetRepository(Assembly.GetExecutingAssembly());
				if (!repository.Configured)
				{
					XmlConfigurator.ConfigureAndWatch(new FileInfo(Path.Combine(AppContext.BaseDirectory, "Config", "SunEyeVision.BaseLog.config")));
				}
				_objLog = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
			}
			return _objLog;
		}
	}
}
