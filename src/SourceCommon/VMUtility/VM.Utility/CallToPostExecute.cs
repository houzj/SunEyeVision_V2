using System;

namespace SunEyeVision.SourceCommon.VMUtility;

[Flags]
public enum CallToPostExecute
{
	Never = 0,
	WhenWorkItemCanceled = 1,
	WhenWorkItemNotCanceled = 2,
	Always = WhenWorkItemCanceled | WhenWorkItemNotCanceled
}
