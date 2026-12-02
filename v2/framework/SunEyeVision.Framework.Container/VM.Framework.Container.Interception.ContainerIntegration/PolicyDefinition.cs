using System;
using System.Collections.Generic;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Policies;
using SunEyeVision.Framework.Container.Interception.Utilities;
using SunEyeVision.Framework.Container.Lifetime;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public class PolicyDefinition
{
	private delegate PolicyDefinition UpdateElements(string name);

	private readonly string _policyName;

	private readonly Interception _extension;

	private readonly List<ResolvedParameter> _rulesParameters;

	private readonly List<string> _handlersNames;

	public IUnityContainer Container => _extension.Container;

	public Interception Interception => _extension;

	internal PolicyDefinition(string policyName, Interception extension)
	{
		_policyName = policyName;
		_extension = extension;
		_rulesParameters = new List<ResolvedParameter>();
		_handlersNames = new List<string>();
		UpdateRuleDrivenPolicyInjection();
	}

	private PolicyDefinition UpdateRuleDrivenPolicyInjection()
	{
		IUnityContainer container = _extension.Container;
		string policyName = _policyName;
		InjectionMember[] array = new InjectionMember[1];
		object[] array2 = new object[3] { _policyName, null, null };
		object[] elementValues = _rulesParameters.ToArray();
		array2[1] = new ResolvedArrayParameter<IMatchingRule>(elementValues);
		array2[2] = _handlersNames.ToArray();
		array[0] = new InjectionConstructor(array2);
		container.RegisterType<InjectionPolicy, RuleDrivenPolicy>(policyName, array);
		return this;
	}

	private PolicyDefinition UpdateRulesParameters(string name)
	{
		_rulesParameters.Add(new ResolvedParameter<IMatchingRule>(name));
		return UpdateRuleDrivenPolicyInjection();
	}

	private PolicyDefinition UpdateHandlerNames(string name)
	{
		_handlersNames.Add(name);
		return UpdateRuleDrivenPolicyInjection();
	}

	private static string NewName()
	{
		return Guid.NewGuid().ToString();
	}

	public PolicyDefinition AddMatchingRule(string name)
	{
		return AddElement<IMatchingRule>(name, UpdateRulesParameters);
	}

	public PolicyDefinition AddMatchingRule(IMatchingRule instance)
	{
		return AddElement(instance, UpdateRulesParameters);
	}

	public PolicyDefinition AddMatchingRule(Type type, params InjectionMember[] injectionMembers)
	{
		return AddElement<IMatchingRule>(type, NewName(), null, injectionMembers, UpdateRulesParameters);
	}

	public PolicyDefinition AddMatchingRule(Type type, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
	{
		return AddElement<IMatchingRule>(type, NewName(), lifetimeManager, injectionMembers, UpdateRulesParameters);
	}

	public PolicyDefinition AddMatchingRule(Type type, string name, params InjectionMember[] injectionMembers)
	{
		return AddElement<IMatchingRule>(type, name, null, injectionMembers, UpdateRulesParameters);
	}

	public PolicyDefinition AddMatchingRule(Type type, string name, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
	{
		return AddElement<IMatchingRule>(type, name, lifetimeManager, injectionMembers, UpdateRulesParameters);
	}

	public PolicyDefinition AddMatchingRule<TMatchingRule>(params InjectionMember[] injectionMembers) where TMatchingRule : IMatchingRule
	{
		return AddElement<IMatchingRule, TMatchingRule>(NewName(), null, injectionMembers, UpdateRulesParameters);
	}

	public PolicyDefinition AddMatchingRule<TMatchingRule>(LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers) where TMatchingRule : IMatchingRule
	{
		return AddElement<IMatchingRule, TMatchingRule>(NewName(), lifetimeManager, injectionMembers, UpdateRulesParameters);
	}

	public PolicyDefinition AddMatchingRule<TMatchingRule>(string name, params InjectionMember[] injectionMembers) where TMatchingRule : IMatchingRule
	{
		return AddElement<IMatchingRule, TMatchingRule>(name, null, injectionMembers, UpdateRulesParameters);
	}

	public PolicyDefinition AddMatchingRule<TMatchingRule>(string name, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers) where TMatchingRule : IMatchingRule
	{
		return AddElement<IMatchingRule, TMatchingRule>(name, lifetimeManager, injectionMembers, UpdateRulesParameters);
	}

	public PolicyDefinition AddCallHandler(string name)
	{
		return AddElement<ICallHandler>(name, UpdateHandlerNames);
	}

	public PolicyDefinition AddCallHandler(ICallHandler instance)
	{
		return AddElement(instance, UpdateHandlerNames);
	}

	public PolicyDefinition AddCallHandler(Type type, params InjectionMember[] injectionMembers)
	{
		return AddElement<ICallHandler>(type, NewName(), null, injectionMembers, UpdateHandlerNames);
	}

	public PolicyDefinition AddCallHandler(Type type, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
	{
		return AddElement<ICallHandler>(type, NewName(), lifetimeManager, injectionMembers, UpdateHandlerNames);
	}

	public PolicyDefinition AddCallHandler(Type type, string name, params InjectionMember[] injectionMembers)
	{
		return AddElement<ICallHandler>(type, name, null, injectionMembers, UpdateHandlerNames);
	}

	public PolicyDefinition AddCallHandler(Type type, string name, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
	{
		return AddElement<ICallHandler>(type, name, lifetimeManager, injectionMembers, UpdateHandlerNames);
	}

	public PolicyDefinition AddCallHandler<TCallHandler>(params InjectionMember[] injectionMembers) where TCallHandler : ICallHandler
	{
		return AddElement<ICallHandler, TCallHandler>(NewName(), null, injectionMembers, UpdateHandlerNames);
	}

	public PolicyDefinition AddCallHandler<TCallHandler>(LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers) where TCallHandler : ICallHandler
	{
		return AddElement<ICallHandler, TCallHandler>(NewName(), lifetimeManager, injectionMembers, UpdateHandlerNames);
	}

	public PolicyDefinition AddCallHandler<TCallHandler>(string name, params InjectionMember[] injectionMembers) where TCallHandler : ICallHandler
	{
		return AddElement<ICallHandler, TCallHandler>(name, null, injectionMembers, UpdateHandlerNames);
	}

	public PolicyDefinition AddCallHandler<TCallHandler>(string name, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers) where TCallHandler : ICallHandler
	{
		return AddElement<ICallHandler, TCallHandler>(name, lifetimeManager, injectionMembers, UpdateHandlerNames);
	}

	private PolicyDefinition AddElement<T>(string name, UpdateElements update)
	{
		Guard.ArgumentNotNull(name, "name");
		return update(name);
	}

	private PolicyDefinition AddElement<T>(T instance, UpdateElements update)
	{
		Guard.ArgumentNotNull(instance, "instance");
		string name = NewName();
		Container.RegisterInstance(name, instance);
		return update(name);
	}

	private PolicyDefinition AddElement<T>(Type type, string name, LifetimeManager lifetimeManager, InjectionMember[] injectionMembers, UpdateElements update)
	{
		Guard.ArgumentNotNullOrEmpty(name, "name");
		Guard.ArgumentNotNull(type, "type");
		Guard.TypeIsAssignable(typeof(T), type, "type");
		Guard.ArgumentNotNull(injectionMembers, "injectionMembers");
		Container.RegisterType(typeof(T), type, name, (ITypeLifetimeManager)lifetimeManager, injectionMembers);
		return update(name);
	}

	private PolicyDefinition AddElement<T, TElement>(string name, LifetimeManager lifetimeManager, InjectionMember[] injectionMembers, UpdateElements update) where TElement : T
	{
		return AddElement<T>(typeof(TElement), name, lifetimeManager, injectionMembers, update);
	}
}
