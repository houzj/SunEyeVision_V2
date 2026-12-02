using System;
using SunEyeVision.Framework.Container.Extension;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container;

public static class ExtensionExtensions
{
	public static IUnityContainer AddExtension(this IUnityContainer container, IUnityContainerExtensionConfigurator extension)
	{
		return (((UnityContainer)container) ?? throw new ArgumentNullException("container")).AddExtension(extension);
	}

	public static object Configure(this IUnityContainer container, Type configurationInterface)
	{
		return (((UnityContainer)container) ?? throw new ArgumentNullException("container")).Configure(configurationInterface);
	}

	public static IUnityContainer AddNewExtension<TExtension>(this IUnityContainer container) where TExtension : UnityContainerExtension
	{
		TExtension extension = (container ?? throw new ArgumentNullException("container")).Resolve<TExtension>(new ResolverOverride[0]);
		return container.AddExtension(extension);
	}

	public static TConfigurator Configure<TConfigurator>(this IUnityContainer container) where TConfigurator : IUnityContainerExtensionConfigurator
	{
		return (TConfigurator)(container ?? throw new ArgumentNullException("container")).Configure(typeof(TConfigurator));
	}
}
