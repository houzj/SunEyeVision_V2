using System;

namespace SunEyeVision.CodeBuild;

public interface IAnalyticsMonitor
{
	IAnalyticsMonitorTrackedFeature TrackFeature(Type featureClass, string featureName = null, string activationMethod = null);
}
