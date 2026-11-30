using System;
using System.Windows;

using SunEyeVision.SourceCommon.Localization;

namespace SunEyeVision.SourceCommon.GateWay.Localization;

public class RenderingEventManager : WeakEventManager
{
	private static RenderingEventManager CurrentManager
	{
		get
		{
			Type typeFromHandle = typeof(RenderingEventManager);
			RenderingEventManager renderingEventManager = (RenderingEventManager)WeakEventManager.GetCurrentManager(typeFromHandle);
			if (renderingEventManager == null)
			{
				renderingEventManager = new RenderingEventManager();
				WeakEventManager.SetCurrentManager(typeFromHandle, renderingEventManager);
			}
			return renderingEventManager;
		}
	}

	public static void AddListener(IWeakEventListener listener)
	{
		CurrentManager.ProtectedAddListener(null, listener);
	}

	public static void RemoveListener(IWeakEventListener listener)
	{
		CurrentManager.ProtectedRemoveListener(null, listener);
	}

	protected sealed override void StartListening(object source)
	{
		AppLocalizationService.LanguageChangeEvent = (EventHandler<EventArgs>)Delegate.Combine(AppLocalizationService.LanguageChangeEvent, new EventHandler<EventArgs>(OnCompositionTargetRendering));
	}

	protected sealed override void StopListening(object source)
	{
		AppLocalizationService.LanguageChangeEvent = (EventHandler<EventArgs>)Delegate.Remove(AppLocalizationService.LanguageChangeEvent, new EventHandler<EventArgs>(OnCompositionTargetRendering));
	}

	private void OnCompositionTargetRendering(object sender, EventArgs e)
	{
		DeliverEvent(null, null);
	}
}
