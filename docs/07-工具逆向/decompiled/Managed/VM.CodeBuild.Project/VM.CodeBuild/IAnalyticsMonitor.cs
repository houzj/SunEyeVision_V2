using System;

namespace VM.CodeBuild;

public interface IAnalyticsMonitor
{
	IAnalyticsMonitorTrackedFeature TrackFeature(Type featureClass, string featureName = null, string activationMethod = null);
}
