using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Events;
using SunEyeVision.Framework.Container.Exceptions;
using SunEyeVision.Framework.Container.Extension;
using SunEyeVision.Framework.Container.Factories;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Lifetime;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Processors;
using SunEyeVision.Framework.Container.Registration;
using SunEyeVision.Framework.Container.Resolution;
using SunEyeVision.Framework.Container.Storage;
using SunEyeVision.Framework.Container.Strategies;

namespace SunEyeVision.Framework.Container;

[DebuggerDisplay("{DebugName()}")]
[DebuggerTypeProxy(typeof(UnityContainerDebugProxy))]
[CLSCompliant(true)]
[SecuritySafeCritical]
public class UnityContainer : IUnityContainer, IDisposable
{
	private class ContainerContext : ExtensionContext, IPolicyList
	{
		private readonly object syncRoot = new object();

		private readonly UnityContainer _container;

		public override IUnityContainer Container => _container;

		public override IStagedStrategyChain<BuilderStrategy, UnityBuildStage> Strategies => _container._strategies;

		public override IStagedStrategyChain<MemberProcessor, BuilderStage> BuildPlanStrategies => _container._processors;

		public override IPolicyList Policies { get; }

		public override ILifetimeContainer Lifetime => _container.LifetimeContainer;

		public override event EventHandler<RegisterEventArgs> Registering
		{
			add
			{
				_container.Registering += value;
			}
			remove
			{
				_container.Registering -= value;
			}
		}

		public override event EventHandler<RegisterInstanceEventArgs> RegisteringInstance
		{
			add
			{
				_container.RegisteringInstance += value;
			}
			remove
			{
				_container.RegisteringInstance -= value;
			}
		}

		public override event EventHandler<ChildContainerCreatedEventArgs> ChildContainerCreated
		{
			add
			{
				_container.ChildContainerCreated += value;
			}
			remove
			{
				_container.ChildContainerCreated -= value;
			}
		}

		public ContainerContext(UnityContainer container)
		{
			_container = container ?? throw new ArgumentNullException("container");
			Policies = this;
		}

		public virtual void ClearAll()
		{
		}

		public virtual object Get(Type type, Type policyInterface)
		{
			return _container.GetPolicy(type, "ALL", policyInterface);
		}

		public virtual object Get(Type type, string name, Type policyInterface)
		{
			return _container.GetPolicy(type, name, policyInterface);
		}

		public virtual void Set(Type type, Type policyInterface, object policy)
		{
			_container.SetPolicy(type, "ALL", policyInterface, policy);
		}

		public virtual void Set(Type type, string name, Type policyInterface, object policy)
		{
			_container.SetPolicy(type, name, policyInterface, policy);
		}

		public virtual void Clear(Type type, string name, Type policyInterface)
		{
		}
	}

	internal class UnityContainerDebugProxy
	{
		private readonly IUnityContainer _container;

		public string Id { get; }

		public IEnumerable<IContainerRegistration> Registrations => _container.Registrations;

		public UnityContainerDebugProxy(IUnityContainer container)
		{
			_container = container;
			Id = container.GetHashCode().ToString();
		}
	}

	internal delegate object GetPolicyDelegate(Type type, string name, Type policyInterface);

	internal delegate void SetPolicyDelegate(Type type, string name, Type policyInterface, object policy);

	internal delegate void ClearPolicyDelegate(Type type, string name, Type policyInterface);

	private class RegistrationContext : IPolicyList
	{
		private readonly InternalRegistration _registration;

		private readonly UnityContainer _container;

		private readonly Type _type;

		private readonly string _name;

		internal RegistrationContext(UnityContainer container, Type type, string name, InternalRegistration registration)
		{
			_registration = registration;
			_container = container;
			_type = type;
			_name = name;
		}

		public object Get(Type type, Type policyInterface)
		{
			if (_type != type)
			{
				return _container.GetPolicy(type, "ALL", policyInterface);
			}
			return _registration.Get(policyInterface);
		}

		public object Get(Type type, string name, Type policyInterface)
		{
			if (_type != type || _name != name)
			{
				return _container.GetPolicy(type, name, policyInterface);
			}
			return _registration.Get(policyInterface);
		}

		public void Set(Type type, Type policyInterface, object policy)
		{
			if (_type != type)
			{
				_container.SetPolicy(type, "ALL", policyInterface, policy);
			}
			else
			{
				_registration.Set(policyInterface, policy);
			}
		}

		public void Set(Type type, string name, Type policyInterface, object policy)
		{
			if (_type != type || _name != name)
			{
				_container.SetPolicy(type, name, policyInterface, policy);
			}
			else
			{
				_registration.Set(policyInterface, policy);
			}
		}

		public void Clear(Type type, string name, Type policyInterface)
		{
			if (_type != type || _name != name)
			{
				_container.ClearPolicy(type, name, policyInterface);
			}
			else
			{
				_registration.Clear(policyInterface);
			}
		}
	}

	[DebuggerDisplay("RegisteredType={RegisteredType?.Name},    Name={Name},    MappedTo={RegisteredType == MappedToType ? string.Empty : MappedToType?.Name ?? string.Empty},    {LifetimeManager?.GetType()?.Name}")]
	private struct ContainerRegistrationStruct : IContainerRegistration
	{
		public Type RegisteredType { get; internal set; }

		public string Name { get; internal set; }

		public Type MappedToType { get; internal set; }

		public LifetimeManager LifetimeManager { get; internal set; }
	}

	internal ResolveDelegateFactory _buildStrategy = OptimizingFactory;

	private static Func<Exception, string> CreateMessage = (Exception ex) => $"Resolution failed with error: {ex.Message}\n\nFor more detailed information run Unity in debug mode: new UnityContainer().AddExtension(new Diagnostic())";

	private readonly UnityContainer _root;

	private readonly UnityContainer _parent;

	internal readonly LifetimeContainer LifetimeContainer;

	private List<IUnityContainerExtensionConfigurator> _extensions;

	private LifetimeManager _typeLifetimeManager;

	private LifetimeManager _factoryLifetimeManager;

	private LifetimeManager _instanceLifetimeManager;

	private readonly ContainerContext _context;

	private StagedStrategyChain<BuilderStrategy, UnityBuildStage> _strategies;

	private StagedStrategyChain<MemberProcessor, BuilderStage> _processors;

	private BuilderStrategy[] _strategiesChain;

	private MemberProcessor[] _processorsChain;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal Func<Type, string, IPolicySet> GetRegistration;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal Func<Type, string, InternalRegistration, IPolicySet> Register;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal GetPolicyDelegate GetPolicy;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal SetPolicyDelegate SetPolicy;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal ClearPolicyDelegate ClearPolicy;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Func<Type, string, IPolicySet> _get;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal Func<Type, string, bool> _isExplicitlyRegistered;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Func<Type, string, Type, IPolicySet> _getGenericRegistration;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal Func<Type, bool> IsTypeExplicitlyRegistered;

	private static readonly ContainerLifetimeManager _containerManager = new ContainerLifetimeManager();

	internal Action<UnityContainer> SetDefaultPolicies = (UnityContainer container) =>
	{
		container.Defaults = new InternalRegistration(typeof(BuilderContext.ExecutePlanDelegate), container.ContextExecutePlan);
		FieldProcessor fieldProcessor = new FieldProcessor(container.Defaults);
		MethodProcessor methodProcessor = new MethodProcessor(container.Defaults, container);
		PropertyProcessor propertyProcessor = new PropertyProcessor(container.Defaults);
		ConstructorProcessor constructorProcessor = new ConstructorProcessor(container.Defaults, container);
		container._processors = new StagedStrategyChain<MemberProcessor, BuilderStage>
		{
			{
				constructorProcessor,
				BuilderStage.Creation
			},
			{
				fieldProcessor,
				BuilderStage.Fields
			},
			{
				propertyProcessor,
				BuilderStage.Properties
			},
			{
				methodProcessor,
				BuilderStage.Methods
			}
		};
		container._processors.Invalidated += (object s, EventArgs e) =>
		{
			container._processorsChain = container._processors.ToArray();
		};
		container._processorsChain = container._processors.ToArray();
		container.Defaults.Set(typeof(ResolveDelegateFactory), new ResolveDelegateFactory(OptimizingFactory));
		container.Defaults.Set(typeof(ISelect<ConstructorInfo>), constructorProcessor);
		container.Defaults.Set(typeof(ISelect<FieldInfo>), fieldProcessor);
		container.Defaults.Set(typeof(ISelect<PropertyInfo>), propertyProcessor);
		container.Defaults.Set(typeof(ISelect<MethodInfo>), methodProcessor);
		if (container._registrations != null)
		{
			container.Set(null, null, container.Defaults);
		}
	};

	private const string LifetimeManagerInUse = "The lifetime manager is already registered. WithLifetime managers cannot be reused, please create a new one.";

	private Action<Type, Type> TypeValidator;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private const int ContainerInitialCapacity = 37;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private const int ListToHashCutPoint = 8;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public const string All = "ALL";

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal const int HashMask = int.MaxValue;

	internal IPolicySet Defaults;

	private readonly object _syncRoot = new object();

	private LinkedNode<Type, object> _validators;

	private Registrations _registrations;

	internal LifetimeManager TypeLifetimeManager
	{
		get
		{
			return _typeLifetimeManager ?? _parent.TypeLifetimeManager;
		}
		set
		{
			_typeLifetimeManager = value;
		}
	}

	internal LifetimeManager FactoryLifetimeManager
	{
		get
		{
			return _factoryLifetimeManager ?? _parent.FactoryLifetimeManager;
		}
		set
		{
			_factoryLifetimeManager = value;
		}
	}

	internal LifetimeManager InstanceLifetimeManager
	{
		get
		{
			return _instanceLifetimeManager ?? _parent.InstanceLifetimeManager;
		}
		set
		{
			_instanceLifetimeManager = value;
		}
	}

	IUnityContainer IUnityContainer.Parent => _parent;

	public IEnumerable<IContainerRegistration> Registrations
	{
		get
		{
			QuickSet<Type> set = new QuickSet<Type>();
			set.Add(NamedType.GetHashCode(typeof(IUnityContainer), null), typeof(IUnityContainer));
			yield return new ContainerRegistrationStruct
			{
				RegisteredType = typeof(IUnityContainer),
				MappedToType = typeof(UnityContainer),
				LifetimeManager = _containerManager
			};
			for (UnityContainer container = this; container != null; container = container._parent)
			{
				if (container._registrations != null)
				{
					Registrations registrations = container._registrations;
					for (int i = 0; i < registrations.Count; i++)
					{
						IRegistry<string, IPolicySet> value = registrations.Entries[i].Value;
						Type type = registrations.Entries[i].Key;
						IRegistry<string, IPolicySet> registry = value;
						if (registry == null)
						{
							yield break;
						}
						if (!(registry is LinkedRegistry linkedRegistry))
						{
							if (!(registry is HashRegistry hashRegistry))
							{
								yield break;
							}
							HashRegistry hashRegistry2 = hashRegistry;
							int count = hashRegistry2.Count;
							HashRegistry.Entry[] nodes = hashRegistry2.Entries;
							for (int j = 0; j < count; j++)
							{
								string key = nodes[j].Key;
								if (nodes[j].Value is ContainerRegistration containerRegistration && set.Add(NamedType.GetHashCode(type, key), type))
								{
									yield return new ContainerRegistrationStruct
									{
										RegisteredType = type,
										Name = key,
										LifetimeManager = containerRegistration.LifetimeManager,
										MappedToType = containerRegistration.Type
									};
								}
							}
							continue;
						}
						LinkedRegistry linkedRegistry2 = linkedRegistry;
						for (LinkedNode<string, IPolicySet> node = linkedRegistry2; node != null; node = node.Next)
						{
							if (node.Value is ContainerRegistration containerRegistration2 && set.Add(NamedType.GetHashCode(type, node.Key), type))
							{
								yield return new ContainerRegistrationStruct
								{
									RegisteredType = type,
									Name = node.Key,
									LifetimeManager = containerRegistration2.LifetimeManager,
									MappedToType = containerRegistration2.Type
								};
							}
						}
					}
				}
			}
		}
	}

	private ResolveDelegate<BuilderContext> ExecutePlan { get; set; } = delegate(ref BuilderContext context)
	{
		int num = -1;
		BuilderStrategy[] buildChain = ((InternalRegistration)context.Registration).BuildChain;
		try
		{
			while (!context.BuildComplete && ++num < buildChain.Length)
			{
				buildChain[num].PreBuildUp(ref context);
			}
			while (--num >= 0)
			{
				buildChain[num].PostBuildUp(ref context);
			}
		}
		catch (Exception ex)
		{
			context.RequiresRecovery?.Recover();
			if (!(ex.InnerException is InvalidRegistrationException) && !(ex is InvalidRegistrationException) && !(ex is ObjectDisposedException) && !(ex is MemberAccessException) && !(ex is MakeGenericTypeFailedException) && !(ex is TargetInvocationException))
			{
				throw;
			}
			throw new ResolutionFailedException(context.RegistrationType, context.Name, CreateMessage(ex), ex);
		}
		return context.Existing;
	};

	internal BuilderContext.ExecutePlanDelegate ContextExecutePlan { get; set; } = delegate(BuilderStrategy[] chain, ref BuilderContext context)
	{
		int num = -1;
		try
		{
			while (!context.BuildComplete && ++num < chain.Length)
			{
				chain[num].PreBuildUp(ref context);
			}
			while (--num >= 0)
			{
				chain[num].PostBuildUp(ref context);
			}
		}
		catch when (context.RequiresRecovery != null)
		{
			context.RequiresRecovery.Recover();
			throw;
		}
		return context.Existing;
	};

	internal BuilderContext.ResolvePlanDelegate ContextResolvePlan { get; set; } = delegate(ref BuilderContext context, ResolveDelegate<BuilderContext> resolver)
	{
		return resolver(ref context);
	};

	private event EventHandler<RegisterEventArgs> Registering;

	private event EventHandler<RegisterInstanceEventArgs> RegisteringInstance;

	private event EventHandler<ChildContainerCreatedEventArgs> ChildContainerCreated;

	private static string CreateDiagnosticMessage(Exception ex)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ex.Message);
		stringBuilder.AppendLine("_____________________________________________________");
		stringBuilder.AppendLine("Exception occurred while:");
		foreach (DictionaryEntry datum in ex.Data)
		{
			stringBuilder.AppendLine(DataToString(datum.Value));
		}
		return stringBuilder.ToString();
	}

	private static string DataToString(object value)
	{
		if (value != null)
		{
			if (value is ParameterInfo parameterInfo)
			{
				ParameterInfo parameterInfo2 = parameterInfo;
				return $"    for parameter:  {parameterInfo2.Name}";
			}
			if (value is ConstructorInfo constructorInfo)
			{
				ConstructorInfo constructorInfo2 = constructorInfo;
				string arg = string.Join(", ", from p in constructorInfo2.GetParameters()
					select $"{p.ParameterType.Name} {p.Name}");
				return $"   on constructor:  {constructorInfo2.DeclaringType.Name}({arg})";
			}
			if (value is MethodInfo methodInfo)
			{
				MethodInfo methodInfo2 = methodInfo;
				string arg2 = string.Join(", ", from p in methodInfo2.GetParameters()
					select $"{p.ParameterType.Name} {p.Name}");
				return $"        on method:  {methodInfo2.Name}({arg2})";
			}
			if (value is PropertyInfo propertyInfo)
			{
				PropertyInfo propertyInfo2 = propertyInfo;
				return $"    for property:   {propertyInfo2.Name}";
			}
			if (value is FieldInfo fieldInfo)
			{
				FieldInfo fieldInfo2 = fieldInfo;
				return $"       for field:   {fieldInfo2.Name}";
			}
			if (value is Type type)
			{
				Type type2 = type;
				return $"\n• while resolving:  {type2.Name}";
			}
			if (value is Tuple<Type, string> tuple)
			{
				Tuple<Type, string> tuple2 = tuple;
				return $"\n• while resolving:  {tuple2.Item1.Name} registered with name: {tuple2.Item2}";
			}
			if (value is Tuple<Type, Type> tuple3)
			{
				Tuple<Type, Type> tuple4 = tuple3;
				return $"        mapped to:  {tuple4.Item1?.Name}";
			}
		}
		return value.ToString();
	}

	private string DebugName()
	{
		int num = (_registrations?.Keys ?? Enumerable.Empty<Type>()).SelectMany((Type t) => _registrations[t].Values).OfType<ContainerRegistration>().Count();
		if (_parent == null)
		{
			return $"Container[{num}]";
		}
		return _parent.DebugName() + $".Child[{num}]";
	}

	private UnityContainer(UnityContainer parent)
	{
		LifetimeContainer = new LifetimeContainer(this);
		_context = new ContainerContext(this);
		_parent = parent ?? throw new ArgumentNullException("parent");
		_parent.LifetimeContainer.Add(this);
		_root = _parent._root;
		SetDefaultPolicies = parent.SetDefaultPolicies;
		_get = _parent._get;
		_getGenericRegistration = _parent._getGenericRegistration;
		_isExplicitlyRegistered = _parent._isExplicitlyRegistered;
		IsTypeExplicitlyRegistered = _parent.IsTypeExplicitlyRegistered;
		GetRegistration = (Type t, string n) => _parent.GetRegistration(t, n);
		Register = CreateAndSetOrUpdate;
		GetPolicy = parent.GetPolicy;
		SetPolicy = CreateAndSetPolicy;
		ClearPolicy = delegate
		{
		};
		_strategies = _parent._strategies;
		_strategiesChain = _parent._strategiesChain;
		_strategies.Invalidated += OnStrategiesChanged;
		SetDefaultPolicies(this);
	}

	internal static void SetDiagnosticPolicies(UnityContainer container)
	{
		container.ContextExecutePlan = ContextValidatingExecutePlan;
		container.ContextResolvePlan = ContextValidatingResolvePlan;
		container.ExecutePlan = container.ExecuteValidatingPlan;
		container.Defaults = new InternalRegistration(typeof(BuilderContext.ExecutePlanDelegate), container.ContextExecutePlan);
		if (container._registrations != null)
		{
			container.Set(null, null, container.Defaults);
		}
		FieldDiagnostic fieldDiagnostic = new FieldDiagnostic(container.Defaults);
		MethodDiagnostic methodDiagnostic = new MethodDiagnostic(container.Defaults, container);
		PropertyDiagnostic propertyDiagnostic = new PropertyDiagnostic(container.Defaults);
		ConstructorDiagnostic constructorDiagnostic = new ConstructorDiagnostic(container.Defaults, container);
		container._processors = new StagedStrategyChain<MemberProcessor, BuilderStage>
		{
			{
				constructorDiagnostic,
				BuilderStage.Creation
			},
			{
				fieldDiagnostic,
				BuilderStage.Fields
			},
			{
				propertyDiagnostic,
				BuilderStage.Properties
			},
			{
				methodDiagnostic,
				BuilderStage.Methods
			}
		};
		container._processors.Invalidated += (object s, EventArgs e) =>
		{
			container._processorsChain = container._processors.ToArray();
		};
		container._processorsChain = container._processors.ToArray();
		container.Defaults.Set(typeof(ResolveDelegateFactory), container._buildStrategy);
		container.Defaults.Set(typeof(ISelect<ConstructorInfo>), constructorDiagnostic);
		container.Defaults.Set(typeof(ISelect<FieldInfo>), fieldDiagnostic);
		container.Defaults.Set(typeof(ISelect<PropertyInfo>), propertyDiagnostic);
		container.Defaults.Set(typeof(ISelect<MethodInfo>), methodDiagnostic);
		InternalRegistration internalRegistration = new InternalRegistration();
		internalRegistration.Set(typeof(Func<Type, InjectionMember, ConstructorInfo>), Validating.ConstructorSelector);
		internalRegistration.Set(typeof(Func<Type, InjectionMember, MethodInfo>), Validating.MethodSelector);
		internalRegistration.Set(typeof(Func<Type, InjectionMember, FieldInfo>), Validating.FieldSelector);
		internalRegistration.Set(typeof(Func<Type, InjectionMember, PropertyInfo>), Validating.PropertySelector);
		container._validators = internalRegistration;
		container.TypeValidator = (Type typeFrom, Type typeTo) =>
		{
			if (null != typeFrom && typeFrom != null && !typeFrom.IsGenericType && null != typeTo && !typeTo.IsGenericType && !typeFrom.IsAssignableFrom(typeTo))
			{
				throw new ArgumentException($"The type {typeTo} cannot be assigned to variables of type {typeFrom}.");
			}
			if (null != typeFrom && null != typeTo && typeFrom.IsGenericType && typeTo.IsArray && typeFrom.GetGenericTypeDefinition() == typeof(IEnumerable<>))
			{
				throw new ArgumentException("Type mapping of IEnumerable<T> to array T[] is not supported.");
			}
			if (null == typeFrom && typeTo.IsInterface)
			{
				throw new ArgumentException($"The type {typeTo} is an interface and can not be constructed.");
			}
		};
		if (container._registrations != null)
		{
			container.Set(null, null, container.Defaults);
		}
	}

	private void CreateAndSetPolicy(Type type, string name, Type policyInterface, object policy)
	{
		lock (GetRegistration)
		{
			if (_registrations == null)
			{
				SetupChildContainerBehaviors();
			}
		}
		Set(type, name, policyInterface, policy);
	}

	private IPolicySet CreateAndSetOrUpdate(Type type, string name, InternalRegistration registration)
	{
		lock (GetRegistration)
		{
			if (_registrations == null)
			{
				SetupChildContainerBehaviors();
			}
		}
		return AddOrUpdate(type, name, registration);
	}

	private void SetupChildContainerBehaviors()
	{
		lock (_syncRoot)
		{
			if (_registrations == null)
			{
				_registrations = new Registrations(37);
				Set(null, null, Defaults);
				Register = AddOrUpdate;
				GetPolicy = Get;
				SetPolicy = Set;
				ClearPolicy = Clear;
				GetRegistration = GetDynamicRegistration;
				_get = (Type type, string name) => Get(type, name) ?? _parent._get(type, name);
				_getGenericRegistration = GetOrAddGeneric;
				IsTypeExplicitlyRegistered = IsTypeTypeExplicitlyRegisteredLocally;
				_isExplicitlyRegistered = IsExplicitlyRegisteredLocally;
			}
		}
	}

	private void OnStrategiesChanged(object sender, EventArgs e)
	{
		_strategiesChain = _strategies.ToArray();
		if (_parent != null && _registrations == null)
		{
			SetupChildContainerBehaviors();
		}
	}

	private BuilderStrategy[] GetBuilders(Type type, InternalRegistration registration)
	{
		return (from strategy in _strategiesChain.ToArray()
			where strategy.RequiredToBuildType((IUnityContainer)this, type, registration, (InjectionMember[])null)
			select strategy).ToArray();
	}

	internal Type GetFinalType(Type argType)
	{
		Type type = argType;
		while (null != type)
		{
			TypeInfo typeInfo = type.GetTypeInfo();
			Type type2;
			if (typeInfo.IsGenericType)
			{
				if (IsTypeExplicitlyRegistered(type))
				{
					return type;
				}
				Type genericTypeDefinition = typeInfo.GetGenericTypeDefinition();
				if (IsTypeExplicitlyRegistered(genericTypeDefinition))
				{
					return genericTypeDefinition;
				}
				type2 = typeInfo.GenericTypeArguments[0];
				if (IsTypeExplicitlyRegistered(type2))
				{
					return type2;
				}
			}
			else
			{
				if (!type.IsArray)
				{
					return type;
				}
				type2 = type.GetElementType();
				if (IsTypeExplicitlyRegistered(type2))
				{
					return type2;
				}
			}
			type = type2;
		}
		return argType;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposing)
		{
			return;
		}
		List<Exception> list = null;
		try
		{
			GetPolicy = (Type type, string name, Type policyInterface) =>
			{
				throw new ObjectDisposedException($"{DebugName()}");
			};
			_strategies.Invalidated -= OnStrategiesChanged;
			_parent?.LifetimeContainer.Remove(this);
			LifetimeContainer.Dispose();
		}
		catch (Exception item)
		{
			list = new List<Exception> { item };
		}
		if (_extensions != null)
		{
			foreach (IDisposable item3 in _extensions.OfType<IDisposable>().ToList())
			{
				try
				{
					item3.Dispose();
				}
				catch (Exception item2)
				{
					if (list == null)
					{
						list = new List<Exception>();
					}
					list.Add(item2);
				}
			}
			_extensions = null;
		}
		lock (GetRegistration)
		{
			_registrations = new Registrations(1);
		}
		if (list != null && list.Count == 1)
		{
			throw list[0];
		}
		if (list == null || list.Count <= 1)
		{
			return;
		}
		throw new AggregateException(list);
	}

	IUnityContainer IUnityContainer.RegisterType(Type typeFrom, Type typeTo, string name, ITypeLifetimeManager lifetimeManager, InjectionMember[] injectionMembers)
	{
		Type registeredType = typeFrom ?? typeTo;
		if (null == registeredType)
		{
			throw new ArgumentNullException("typeTo");
		}
		TypeValidator?.Invoke(typeFrom, typeTo);
		try
		{
			LifetimeManager lifetimeManager2 = ((lifetimeManager != null) ? ((LifetimeManager)lifetimeManager) : TypeLifetimeManager.CreateLifetimePolicy());
			if (lifetimeManager2.InUse)
			{
				throw new InvalidOperationException("The lifetime manager is already registered. WithLifetime managers cannot be reused, please create a new one.");
			}
			UnityContainer unityContainer = ((lifetimeManager2 is SingletonLifetimeManager) ? _root : this);
			ContainerRegistration registration = new ContainerRegistration(_validators, typeTo, lifetimeManager2, injectionMembers);
			if (lifetimeManager2 is ContainerControlledLifetimeManager containerControlledLifetimeManager)
			{
				containerControlledLifetimeManager.Scope = unityContainer;
			}
			if (unityContainer.Register(registeredType, name, registration) is ContainerRegistration { LifetimeManager: IDisposable lifetimeManager3 })
			{
				unityContainer.LifetimeContainer.Remove(lifetimeManager3);
				lifetimeManager3.Dispose();
			}
			if (lifetimeManager2 is IDisposable item)
			{
				unityContainer.LifetimeContainer.Add(item);
			}
			if (injectionMembers != null && injectionMembers.Length != 0)
			{
				InjectionMember[] array = injectionMembers;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].AddPolicies<BuilderContext, ContainerRegistration>(registeredType, typeTo, name, ref registration);
				}
			}
			registration.BuildChain = (from strategy in _strategiesChain.ToArray()
				where strategy.RequiredToBuildType(this, registeredType, registration, injectionMembers)
				select strategy).ToArray();
			unityContainer.Registering?.Invoke(this, new RegisterEventArgs(registeredType, typeTo, name, lifetimeManager2));
		}
		catch (Exception ex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(ex.Message);
			stringBuilder.AppendLine();
			List<string> list = new List<string>();
			string arg = ((!(null == typeFrom)) ? $"{typeFrom?.Name},{typeTo?.Name}" : typeTo?.Name);
			if (name != null)
			{
				list.Add($" '{name}'");
			}
			if (lifetimeManager != null && !(lifetimeManager is TransientLifetimeManager))
			{
				list.Add(lifetimeManager.ToString());
			}
			if (injectionMembers != null && injectionMembers.Length != 0)
			{
				list.Add(string.Join(" ,", injectionMembers.Select((InjectionMember m) => m.ToString())));
			}
			stringBuilder.AppendLine(string.Format("  Error in:  RegisterType<{0}>({1})", arg, string.Join(", ", list)));
			throw new InvalidOperationException(stringBuilder.ToString(), ex);
		}
		return this;
	}

	IUnityContainer IUnityContainer.RegisterInstance(Type type, string name, object instance, IInstanceLifetimeManager lifetimeManager)
	{
		Type type2 = instance?.GetType();
		Type type3 = type ?? type2;
		LifetimeManager lifetimeManager2 = ((lifetimeManager != null) ? ((LifetimeManager)lifetimeManager) : InstanceLifetimeManager.CreateLifetimePolicy());
		try
		{
			if (null == type3)
			{
				throw new InvalidOperationException(string.Format("At least one of Type arguments '{0}' or '{1}' must be not 'null'", "type", "instance"));
			}
			if (lifetimeManager2.InUse)
			{
				throw new InvalidOperationException("The lifetime manager is already registered. WithLifetime managers cannot be reused, please create a new one.");
			}
			lifetimeManager2.SetValue(instance, LifetimeContainer);
			UnityContainer unityContainer = ((lifetimeManager2 is SingletonLifetimeManager) ? _root : this);
			ContainerRegistration registration = new ContainerRegistration(null, type2, lifetimeManager2);
			if (lifetimeManager2 is ContainerControlledLifetimeManager containerControlledLifetimeManager)
			{
				containerControlledLifetimeManager.Scope = unityContainer;
			}
			if (unityContainer.Register(type3, name, registration) is ContainerRegistration { LifetimeManager: IDisposable lifetimeManager3 })
			{
				unityContainer.LifetimeContainer.Remove(lifetimeManager3);
				lifetimeManager3.Dispose();
			}
			if (lifetimeManager2 is IDisposable item)
			{
				unityContainer.LifetimeContainer.Add(item);
			}
			registration.BuildChain = (from strategy in _strategiesChain.ToArray()
				where strategy.RequiredToResolveInstance(this, registration)
				select strategy).ToArray();
			unityContainer.RegisteringInstance?.Invoke(this, new RegisterInstanceEventArgs(type3, instance, name, lifetimeManager2));
		}
		catch (Exception innerException)
		{
			List<string> list = new List<string>();
			if (name != null)
			{
				list.Add($" '{name}'");
			}
			if (lifetimeManager != null && !(lifetimeManager is TransientLifetimeManager))
			{
				list.Add(lifetimeManager.ToString());
			}
			throw new InvalidOperationException(string.Format("Error in  RegisterInstance<{0}>({1})", type3?.Name, string.Join(", ", list)), innerException);
		}
		return this;
	}

	public IUnityContainer RegisterFactory(Type type, string name, Func<IUnityContainer, Type, string, object> factory, IFactoryLifetimeManager lifetimeManager)
	{
		LifetimeManager lifetimeManager2 = ((lifetimeManager != null) ? ((LifetimeManager)lifetimeManager) : FactoryLifetimeManager.CreateLifetimePolicy());
		if (null == type)
		{
			throw new ArgumentNullException("type");
		}
		if (factory == null)
		{
			throw new ArgumentNullException("factory");
		}
		if (lifetimeManager2.InUse)
		{
			throw new InvalidOperationException("The lifetime manager is already registered. WithLifetime managers cannot be reused, please create a new one.");
		}
		UnityContainer unityContainer = ((lifetimeManager2 is SingletonLifetimeManager) ? _root : this);
		InjectionFactory injectionFactory = new InjectionFactory(factory);
		InjectionMember[] injectionMembers = new InjectionMember[1] { injectionFactory };
		ContainerRegistration registration = new ContainerRegistration(_validators, type, lifetimeManager2, injectionMembers);
		if (lifetimeManager2 is ContainerControlledLifetimeManager containerControlledLifetimeManager)
		{
			containerControlledLifetimeManager.Scope = unityContainer;
		}
		if (unityContainer.Register(type, name, registration) is ContainerRegistration { LifetimeManager: IDisposable lifetimeManager3 })
		{
			unityContainer.LifetimeContainer.Remove(lifetimeManager3);
			lifetimeManager3.Dispose();
		}
		if (lifetimeManager2 is IDisposable item)
		{
			unityContainer.LifetimeContainer.Add(item);
		}
		injectionFactory.AddPolicies<BuilderContext, ContainerRegistration>(type, type, name, ref registration);
		registration.BuildChain = (from strategy in _strategiesChain.ToArray()
			where strategy.RequiredToBuildType(this, type, registration, injectionMembers)
			select strategy).ToArray();
		unityContainer.Registering?.Invoke(this, new RegisterEventArgs(type, type, name, lifetimeManager2));
		return this;
	}

	bool IUnityContainer.IsRegistered(Type type, string name)
	{
		if ((object)"ALL" != name)
		{
			return _isExplicitlyRegistered(type, name);
		}
		return IsTypeExplicitlyRegistered(type);
	}

	object IUnityContainer.Resolve(Type type, string name, params ResolverOverride[] overrides)
	{
		if (null == type)
		{
			throw new ArgumentNullException("type");
		}
		InternalRegistration internalRegistration = (InternalRegistration)GetRegistration(type, name);
		UnityContainer unityContainer = ((internalRegistration.Get(typeof(LifetimeManager)) is ContainerControlledLifetimeManager containerControlledLifetimeManager) ? ((UnityContainer)containerControlledLifetimeManager.Scope) : this);
		BuilderContext context = new BuilderContext
		{
			List = new PolicyList(),
			Lifetime = unityContainer.LifetimeContainer,
			Overrides = ((overrides != null && overrides.Length == 0) ? null : overrides),
			Registration = internalRegistration,
			RegistrationType = type,
			Name = name,
			ExecutePlan = ContextExecutePlan,
			ResolvePlan = ContextResolvePlan,
			Type = ((internalRegistration is ContainerRegistration containerRegistration) ? containerRegistration.Type : type)
		};
		return unityContainer.ExecutePlan(ref context);
	}

	object IUnityContainer.BuildUp(Type type, object existing, string name, params ResolverOverride[] overrides)
	{
		if (null == type)
		{
			throw new ArgumentNullException("type");
		}
		if (existing != null && TypeValidator != null)
		{
			TypeValidator(type, existing.GetType());
		}
		InternalRegistration internalRegistration = (InternalRegistration)GetRegistration(type, name);
		UnityContainer unityContainer = ((internalRegistration.Get(typeof(LifetimeManager)) is ContainerControlledLifetimeManager containerControlledLifetimeManager) ? ((UnityContainer)containerControlledLifetimeManager.Scope) : this);
		BuilderContext context = new BuilderContext
		{
			List = new PolicyList(),
			Lifetime = unityContainer.LifetimeContainer,
			Existing = existing,
			Overrides = ((overrides != null && overrides.Length == 0) ? null : overrides),
			Registration = internalRegistration,
			RegistrationType = type,
			Name = name,
			ExecutePlan = ContextExecutePlan,
			ResolvePlan = ContextResolvePlan,
			Type = ((internalRegistration is ContainerRegistration containerRegistration) ? containerRegistration.Type : type)
		};
		return ExecutePlan(ref context);
	}

	IUnityContainer IUnityContainer.CreateChildContainer()
	{
		UnityContainer unityContainer = new UnityContainer(this);
		ChildContainerCreated?.Invoke(this, new ChildContainerCreatedEventArgs(unityContainer._context));
		return unityContainer;
	}

	public UnityContainer()
	{
		_root = this;
		LifetimeContainer = new LifetimeContainer(this);
		_typeLifetimeManager = TransientLifetimeManager.Instance;
		_factoryLifetimeManager = TransientLifetimeManager.Instance;
		_instanceLifetimeManager = new ContainerControlledLifetimeManager();
		_registrations = new Registrations(37);
		_context = new ContainerContext(this);
		_get = Get;
		_getGenericRegistration = GetOrAddGeneric;
		_isExplicitlyRegistered = IsExplicitlyRegisteredLocally;
		IsTypeExplicitlyRegistered = IsTypeTypeExplicitlyRegisteredLocally;
		GetRegistration = GetOrAdd;
		Register = AddOrUpdate;
		GetPolicy = Get;
		SetPolicy = Set;
		ClearPolicy = Clear;
		_strategies = new StagedStrategyChain<BuilderStrategy, UnityBuildStage>
		{
			{
				new ArrayResolveStrategy(typeof(UnityContainer).GetTypeInfo().GetDeclaredMethod("ResolveArray"), typeof(UnityContainer).GetTypeInfo().GetDeclaredMethod("ResolveGenericArray")),
				UnityBuildStage.Enumerable
			},
			{
				new BuildKeyMappingStrategy(),
				UnityBuildStage.TypeMapping
			},
			{
				new LifetimeStrategy(),
				UnityBuildStage.Lifetime
			},
			{
				new BuildPlanStrategy(),
				UnityBuildStage.Creation
			}
		};
		_strategies.Invalidated += OnStrategiesChanged;
		_strategiesChain = _strategies.ToArray();
		SetDefaultPolicies(this);
		Set(typeof(Func<>), "ALL", typeof(LifetimeManager), new PerResolveLifetimeManager());
		Set(typeof(Func<>), "ALL", typeof(ResolveDelegateFactory), new ResolveDelegateFactory(DeferredFuncResolverFactory.DeferredResolveDelegateFactory));
		Set(typeof(Lazy<>), "ALL", typeof(ResolveDelegateFactory), new ResolveDelegateFactory(GenericLazyResolverFactory.GetResolver));
		Set(typeof(IEnumerable<>), "ALL", typeof(ResolveDelegateFactory), EnumerableResolver.Factory);
		((IUnityContainer)this).RegisterInstance(typeof(IUnityContainer), (string)null, (object)this, (IInstanceLifetimeManager)_containerManager);
	}

	public IUnityContainer AddExtension(IUnityContainerExtensionConfigurator extension)
	{
		lock (LifetimeContainer)
		{
			if (_extensions == null)
			{
				_extensions = new List<IUnityContainerExtensionConfigurator>();
			}
			_extensions.Add(extension ?? throw new ArgumentNullException("extension"));
		}
		(extension as UnityContainerExtension)?.InitializeExtension(_context);
		return this;
	}

	public object Configure(Type configurationInterface)
	{
		return _extensions?.FirstOrDefault((IUnityContainerExtensionConfigurator ex) => configurationInterface.IsAssignableFrom(ex.GetType()));
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private bool IsExplicitlyRegisteredLocally(Type type, string name)
	{
		int num = (type?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num2 = num % _registrations.Buckets.Length;
		for (int num3 = _registrations.Buckets[num2]; num3 >= 0; num3 = _registrations.Entries[num3].Next)
		{
			ref Registrations.Entry reference = ref _registrations.Entries[num3];
			if (reference.HashCode == num && !(reference.Key != type))
			{
				if (!(reference.Value?[name] is ContainerRegistration))
				{
					return ((IUnityContainer)_parent)?.IsRegistered(type, name) ?? false;
				}
				return true;
			}
		}
		return ((IUnityContainer)_parent)?.IsRegistered(type, name) ?? false;
	}

	private bool IsTypeTypeExplicitlyRegisteredLocally(Type type)
	{
		int num = (type?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num2 = num % _registrations.Buckets.Length;
		for (int num3 = _registrations.Buckets[num2]; num3 >= 0; num3 = _registrations.Entries[num3].Next)
		{
			ref Registrations.Entry reference = ref _registrations.Entries[num3];
			if (reference.HashCode == num && !(reference.Key != type))
			{
				if (!reference.Value.Values.Any((IPolicySet v) => v is ContainerRegistration))
				{
					return _parent?.IsTypeExplicitlyRegistered(type) ?? false;
				}
				return true;
			}
		}
		return _parent?.IsTypeExplicitlyRegistered(type) ?? false;
	}

	internal bool RegistrationExists(Type type, string name)
	{
		IPolicySet policySet = null;
		IPolicySet policySet2 = null;
		int num = (type?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		for (UnityContainer unityContainer = this; unityContainer != null; unityContainer = unityContainer._parent)
		{
			if (unityContainer._registrations != null)
			{
				int num2 = num % unityContainer._registrations.Buckets.Length;
				for (int num3 = unityContainer._registrations.Buckets[num2]; num3 >= 0; num3 = unityContainer._registrations.Entries[num3].Next)
				{
					ref Registrations.Entry reference = ref unityContainer._registrations.Entries[num3];
					if (reference.HashCode == num && !(reference.Key != type))
					{
						IRegistry<string, IPolicySet> value = reference.Value;
						if (value[name] != null)
						{
							return true;
						}
						if (policySet == null)
						{
							policySet = value["ALL"];
						}
						if (name != null && policySet2 == null)
						{
							policySet2 = value[null];
						}
					}
				}
			}
		}
		if (policySet != null)
		{
			return true;
		}
		if (policySet2 != null)
		{
			return true;
		}
		if ((object)type != null && !type.IsGenericType)
		{
			return false;
		}
		type = type?.GetGenericTypeDefinition();
		num = (type?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		for (UnityContainer unityContainer2 = this; unityContainer2 != null; unityContainer2 = unityContainer2._parent)
		{
			if (unityContainer2._registrations != null)
			{
				int num4 = num % unityContainer2._registrations.Buckets.Length;
				for (int num5 = unityContainer2._registrations.Buckets[num4]; num5 >= 0; num5 = unityContainer2._registrations.Entries[num5].Next)
				{
					ref Registrations.Entry reference2 = ref unityContainer2._registrations.Entries[num5];
					if (reference2.HashCode == num && !(reference2.Key != type))
					{
						IRegistry<string, IPolicySet> value2 = reference2.Value;
						if (value2[name] != null)
						{
							return true;
						}
						if (policySet == null)
						{
							policySet = value2["ALL"];
						}
						if (name != null && policySet2 == null)
						{
							policySet2 = value2[null];
						}
					}
				}
			}
		}
		if (policySet != null)
		{
			return true;
		}
		return policySet2 != null;
	}

	private static RegistrationSet GetRegistrations(UnityContainer container)
	{
		RegistrationSet registrationSet = ((container._parent != null) ? GetRegistrations(container._parent) : new RegistrationSet());
		if (container._registrations == null)
		{
			return registrationSet;
		}
		int length = container._registrations.Count;
		Registrations.Entry[] entries = container._registrations.Entries;
		for (int i = ((container._parent == null) ? GetStartIndex() : 0); i < length; i++)
		{
			ref Registrations.Entry reference = ref entries[i];
			IRegistry<string, IPolicySet> value = reference.Value;
			if (value != null)
			{
				if (value is LinkedRegistry linkedRegistry)
				{
					for (LinkedNode<string, IPolicySet> linkedNode = linkedRegistry; linkedNode != null; linkedNode = linkedNode.Next)
					{
						if (linkedNode.Value is ContainerRegistration registration)
						{
							registrationSet.Add(reference.Key, linkedNode.Key, registration);
						}
					}
					continue;
				}
				if (value is HashRegistry hashRegistry)
				{
					int count = hashRegistry.Count;
					HashRegistry.Entry[] entries2 = hashRegistry.Entries;
					for (int j = 0; j < count; j++)
					{
						ref HashRegistry.Entry reference2 = ref entries2[j];
						if (reference2.Value is ContainerRegistration registration2)
						{
							registrationSet.Add(reference.Key, reference2.Key, registration2);
						}
					}
					continue;
				}
			}
			throw new InvalidOperationException("Unknown type of registry");
		}
		return registrationSet;
		int GetStartIndex()
		{
			int num = -1;
			while (++num < length)
			{
				if (!(typeof(IUnityContainer) != container._registrations.Entries[num].Key))
				{
					return num;
				}
			}
			return 0;
		}
	}

	private static RegistrationSet GetRegistrations(UnityContainer container, params Type[] types)
	{
		RegistrationSet registrationSet = ((container._parent != null) ? GetRegistrations(container._parent, types) : new RegistrationSet());
		if (container._registrations == null)
		{
			return registrationSet;
		}
		foreach (Type type in types)
		{
			IRegistry<string, IPolicySet> registry = container.Get(type);
			if (registry?.Values == null)
			{
				continue;
			}
			IRegistry<string, IPolicySet> registry2 = registry;
			if (registry2 != null)
			{
				if (registry2 is LinkedRegistry linkedRegistry)
				{
					for (LinkedNode<string, IPolicySet> linkedNode = linkedRegistry; linkedNode != null; linkedNode = linkedNode.Next)
					{
						if (linkedNode.Value is ContainerRegistration registration)
						{
							registrationSet.Add(type, linkedNode.Key, registration);
						}
					}
					continue;
				}
				if (registry2 is HashRegistry hashRegistry)
				{
					int count = hashRegistry.Count;
					HashRegistry.Entry[] entries = hashRegistry.Entries;
					for (int j = 0; j < count; j++)
					{
						ref HashRegistry.Entry reference = ref entries[j];
						if (reference.Value is ContainerRegistration registration2)
						{
							registrationSet.Add(type, reference.Key, registration2);
						}
					}
					continue;
				}
			}
			throw new InvalidOperationException("Unknown type of registry");
		}
		return registrationSet;
	}

	private static RegistrationSet GetNamedRegistrations(UnityContainer container, params Type[] types)
	{
		RegistrationSet registrationSet = ((container._parent != null) ? GetNamedRegistrations(container._parent, types) : new RegistrationSet());
		if (container._registrations == null)
		{
			return registrationSet;
		}
		foreach (Type type in types)
		{
			IRegistry<string, IPolicySet> registry = container.Get(type);
			if (registry?.Values == null)
			{
				continue;
			}
			IRegistry<string, IPolicySet> registry2 = registry;
			if (registry2 != null)
			{
				if (registry2 is LinkedRegistry linkedRegistry)
				{
					for (LinkedNode<string, IPolicySet> linkedNode = linkedRegistry; linkedNode != null; linkedNode = linkedNode.Next)
					{
						if (linkedNode.Value is ContainerRegistration registration && !string.IsNullOrEmpty(linkedNode.Key))
						{
							registrationSet.Add(type, linkedNode.Key, registration);
						}
					}
					continue;
				}
				if (registry2 is HashRegistry hashRegistry)
				{
					int count = hashRegistry.Count;
					HashRegistry.Entry[] entries = hashRegistry.Entries;
					for (int j = 0; j < count; j++)
					{
						ref HashRegistry.Entry reference = ref entries[j];
						if (reference.Value is ContainerRegistration registration2 && !string.IsNullOrEmpty(reference.Key))
						{
							registrationSet.Add(type, reference.Key, registration2);
						}
					}
					continue;
				}
			}
			throw new InvalidOperationException("Unknown type of registry");
		}
		return registrationSet;
	}

	private IRegistry<string, IPolicySet> Get(Type type)
	{
		int num = (type?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num2 = num % _registrations.Buckets.Length;
		for (int num3 = _registrations.Buckets[num2]; num3 >= 0; num3 = _registrations.Entries[num3].Next)
		{
			ref Registrations.Entry reference = ref _registrations.Entries[num3];
			if (reference.HashCode == num && !(reference.Key != type))
			{
				return reference.Value;
			}
		}
		return null;
	}

	internal IPolicySet AppendNew(Type type, string name, InternalRegistration registration)
	{
		int num = 0;
		int num2 = (type?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num3 = num2 % _registrations.Buckets.Length;
		lock (_syncRoot)
		{
			int num4 = _registrations.Buckets[num3];
			while (num4 >= 0)
			{
				ref Registrations.Entry reference = ref _registrations.Entries[num4];
				if (reference.HashCode != num2 || reference.Key != type)
				{
					num++;
					num4 = _registrations.Entries[num4].Next;
					continue;
				}
				if (reference.Value is HashRegistry registry)
				{
					reference.Value = new LinkedRegistry(registry);
				}
				(reference.Value as LinkedRegistry).Append(name, registration);
				return null;
			}
			if (_registrations.RequireToGrow || 8 < num)
			{
				_registrations = new Registrations(_registrations);
				num3 = num2 % _registrations.Buckets.Length;
			}
			ref Registrations.Entry reference2 = ref _registrations.Entries[_registrations.Count];
			reference2.HashCode = num2;
			reference2.Next = _registrations.Buckets[num3];
			reference2.Key = type;
			reference2.Value = new LinkedRegistry(name, registration);
			_registrations.Buckets[num3] = _registrations.Count++;
			return null;
		}
	}

	private IPolicySet AddOrUpdate(Type type, string name, InternalRegistration registration)
	{
		int num = 0;
		int num2 = (type?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num3 = num2 % _registrations.Buckets.Length;
		lock (_syncRoot)
		{
			int num4 = _registrations.Buckets[num3];
			while (num4 >= 0)
			{
				ref Registrations.Entry reference = ref _registrations.Entries[num4];
				if (reference.HashCode != num2 || reference.Key != type)
				{
					num++;
					num4 = _registrations.Entries[num4].Next;
					continue;
				}
				IRegistry<string, IPolicySet> registry = reference.Value;
				if (registry.RequireToGrow)
				{
					registry = ((registry is HashRegistry dictionary) ? new HashRegistry(dictionary) : new HashRegistry(16, (LinkedRegistry)registry));
					_registrations.Entries[num4].Value = registry;
				}
				return registry.SetOrReplace(name, registration);
			}
			if (_registrations.RequireToGrow || 8 < num)
			{
				_registrations = new Registrations(_registrations);
				num3 = num2 % _registrations.Buckets.Length;
			}
			ref Registrations.Entry reference2 = ref _registrations.Entries[_registrations.Count];
			reference2.HashCode = num2;
			reference2.Next = _registrations.Buckets[num3];
			reference2.Key = type;
			reference2.Value = new LinkedRegistry(name, registration);
			_registrations.Buckets[num3] = _registrations.Count++;
			return null;
		}
	}

	private IPolicySet GetOrAdd(Type type, string name)
	{
		int num = 0;
		int num2 = (type?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num3 = num2 % _registrations.Buckets.Length;
		for (int num4 = _registrations.Buckets[num3]; num4 >= 0; num4 = _registrations.Entries[num4].Next)
		{
			ref Registrations.Entry reference = ref _registrations.Entries[num4];
			if (reference.HashCode == num2 && !(reference.Key != type))
			{
				IPolicySet policySet = reference.Value?[name];
				if (policySet != null)
				{
					return policySet;
				}
			}
		}
		lock (_syncRoot)
		{
			int num5 = _registrations.Buckets[num3];
			while (num5 >= 0)
			{
				ref Registrations.Entry reference2 = ref _registrations.Entries[num5];
				if (reference2.HashCode != num2 || reference2.Key != type)
				{
					num++;
					num5 = _registrations.Entries[num5].Next;
					continue;
				}
				IRegistry<string, IPolicySet> registry = reference2.Value;
				if (registry.RequireToGrow)
				{
					registry = ((registry is HashRegistry dictionary) ? new HashRegistry(dictionary) : new HashRegistry(16, (LinkedRegistry)registry));
					_registrations.Entries[num5].Value = registry;
				}
				return registry.GetOrAdd(name, () => CreateRegistration(type, name));
			}
			if (_registrations.RequireToGrow || 8 < num)
			{
				_registrations = new Registrations(_registrations);
				num3 = num2 % _registrations.Buckets.Length;
			}
			IPolicySet policySet2 = CreateRegistration(type, name);
			ref Registrations.Entry reference3 = ref _registrations.Entries[_registrations.Count];
			reference3.HashCode = num2;
			reference3.Next = _registrations.Buckets[num3];
			reference3.Key = type;
			reference3.Value = new LinkedRegistry(name, policySet2);
			_registrations.Buckets[num3] = _registrations.Count++;
			return policySet2;
		}
	}

	private IPolicySet GetOrAddGeneric(Type type, string name, Type definition)
	{
		int num = 0;
		InternalRegistration factory = null;
		int num2 = (definition?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num3 = num2 % _registrations.Buckets.Length;
		for (int num4 = _registrations.Buckets[num3]; num4 >= 0; num4 = _registrations.Entries[num4].Next)
		{
			ref Registrations.Entry reference = ref _registrations.Entries[num4];
			if (reference.HashCode == num2 && !(reference.Key != definition) && (factory = (InternalRegistration)(reference.Value?[name])) != null)
			{
				break;
			}
		}
		if (factory == null && _parent != null)
		{
			return _parent._getGenericRegistration(type, name, definition);
		}
		num2 = (type?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		num3 = num2 % _registrations.Buckets.Length;
		lock (_syncRoot)
		{
			int num5 = _registrations.Buckets[num3];
			while (num5 >= 0)
			{
				ref Registrations.Entry reference2 = ref _registrations.Entries[num5];
				if (reference2.HashCode != num2 || reference2.Key != type)
				{
					num++;
					num5 = _registrations.Entries[num5].Next;
					continue;
				}
				IRegistry<string, IPolicySet> registry = reference2.Value;
				if (registry.RequireToGrow)
				{
					registry = ((registry is HashRegistry dictionary) ? new HashRegistry(dictionary) : new HashRegistry(16, (LinkedRegistry)registry));
					_registrations.Entries[num5].Value = registry;
				}
				return registry.GetOrAdd(name, () => CreateRegistration(type, name, factory));
			}
			if (_registrations.RequireToGrow || 8 < num)
			{
				_registrations = new Registrations(_registrations);
				num3 = num2 % _registrations.Buckets.Length;
			}
			IPolicySet policySet = CreateRegistration(type, name, factory);
			ref Registrations.Entry reference3 = ref _registrations.Entries[_registrations.Count];
			reference3.HashCode = num2;
			reference3.Next = _registrations.Buckets[num3];
			reference3.Key = type;
			reference3.Value = new LinkedRegistry(name, policySet);
			_registrations.Buckets[num3] = _registrations.Count++;
			return policySet;
		}
	}

	private IPolicySet Get(Type type, string name)
	{
		int num = (type?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num2 = num % _registrations.Buckets.Length;
		for (int num3 = _registrations.Buckets[num2]; num3 >= 0; num3 = _registrations.Entries[num3].Next)
		{
			ref Registrations.Entry reference = ref _registrations.Entries[num3];
			if (reference.HashCode == num && !(reference.Key != type))
			{
				return reference.Value?[name];
			}
		}
		return null;
	}

	private void Set(Type type, string name, IPolicySet value)
	{
		int num = (type?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num2 = num % _registrations.Buckets.Length;
		int num3 = 0;
		lock (_syncRoot)
		{
			int num4 = _registrations.Buckets[num2];
			while (num4 >= 0)
			{
				ref Registrations.Entry reference = ref _registrations.Entries[num4];
				if (reference.HashCode != num || reference.Key != type)
				{
					num3++;
					num4 = _registrations.Entries[num4].Next;
					continue;
				}
				IRegistry<string, IPolicySet> registry = reference.Value;
				if (registry.RequireToGrow)
				{
					registry = ((registry is HashRegistry dictionary) ? new HashRegistry(dictionary) : new HashRegistry(16, (LinkedRegistry)registry));
					_registrations.Entries[num4].Value = registry;
				}
				registry[name] = value;
				return;
			}
			if (_registrations.RequireToGrow || 8 < num3)
			{
				_registrations = new Registrations(_registrations);
				num2 = num % _registrations.Buckets.Length;
			}
			ref Registrations.Entry reference2 = ref _registrations.Entries[_registrations.Count];
			reference2.HashCode = num;
			reference2.Next = _registrations.Buckets[num2];
			reference2.Key = type;
			reference2.Value = new LinkedRegistry(name, value);
			_registrations.Buckets[num2] = _registrations.Count++;
		}
	}

	private object Get(Type type, string name, Type policyInterface)
	{
		object obj = null;
		int num = (type?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num2 = num % _registrations.Buckets.Length;
		for (int num3 = _registrations.Buckets[num2]; num3 >= 0; num3 = _registrations.Entries[num3].Next)
		{
			ref Registrations.Entry reference = ref _registrations.Entries[num3];
			if (reference.HashCode == num && !(reference.Key != type))
			{
				obj = reference.Value?[name]?.Get(policyInterface);
				break;
			}
		}
		object obj2 = obj;
		if (obj2 == null)
		{
			UnityContainer parent = _parent;
			if (parent == null)
			{
				return null;
			}
			obj2 = parent.GetPolicy(type, name, policyInterface);
		}
		return obj2;
	}

	private void Set(Type type, string name, Type policyInterface, object policy)
	{
		int num = 0;
		int num2 = (type?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num3 = num2 % _registrations.Buckets.Length;
		lock (_syncRoot)
		{
			int num4 = _registrations.Buckets[num3];
			while (num4 >= 0)
			{
				ref Registrations.Entry reference = ref _registrations.Entries[num4];
				if (reference.HashCode != num2 || reference.Key != type)
				{
					num++;
					num4 = _registrations.Entries[num4].Next;
					continue;
				}
				IRegistry<string, IPolicySet> registry = reference.Value;
				IPolicySet policySet = registry[name];
				if (policySet != null)
				{
					policySet.Set(policyInterface, policy);
					return;
				}
				if (registry.RequireToGrow)
				{
					registry = ((registry is HashRegistry dictionary) ? new HashRegistry(dictionary) : new HashRegistry(16, (LinkedRegistry)registry));
					_registrations.Entries[num4].Value = registry;
				}
				registry.GetOrAdd(name, () => CreateRegistration(type, policyInterface, policy));
				return;
			}
			if (_registrations.RequireToGrow || 8 < num)
			{
				_registrations = new Registrations(_registrations);
				num3 = num2 % _registrations.Buckets.Length;
			}
			IPolicySet value = CreateRegistration(type, policyInterface, policy);
			ref Registrations.Entry reference2 = ref _registrations.Entries[_registrations.Count];
			reference2.HashCode = num2;
			reference2.Next = _registrations.Buckets[num3];
			reference2.Key = type;
			reference2.Value = new LinkedRegistry(name, value);
			_registrations.Buckets[num3] = _registrations.Count++;
		}
	}

	private void Clear(Type type, string name, Type policyInterface)
	{
		int num = (type?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num2 = num % _registrations.Buckets.Length;
		for (int num3 = _registrations.Buckets[num2]; num3 >= 0; num3 = _registrations.Entries[num3].Next)
		{
			ref Registrations.Entry reference = ref _registrations.Entries[num3];
			if (reference.HashCode == num && !(reference.Key != type))
			{
				reference.Value?[name]?.Clear(policyInterface);
				break;
			}
		}
	}

	private IPolicySet GetDynamicRegistration(Type type, string name)
	{
		IPolicySet policySet = _get(type, name);
		if (policySet != null)
		{
			return policySet;
		}
		TypeInfo typeInfo = type.GetTypeInfo();
		if (typeInfo.IsGenericType)
		{
			return GetOrAddGeneric(type, name, typeInfo.GetGenericTypeDefinition());
		}
		return _root.GetOrAdd(type, name);
	}

	private IPolicySet CreateRegistration(Type type, string name, InternalRegistration factory)
	{
		InternalRegistration internalRegistration = new InternalRegistration(type, name);
		if (factory != null)
		{
			internalRegistration.InjectionMembers = factory.InjectionMembers;
			internalRegistration.Map = factory.Map;
			if (factory.Get(typeof(LifetimeManager)) is IFactoryLifetimeManager factoryLifetimeManager)
			{
				LifetimeManager policy = factoryLifetimeManager.CreateLifetimePolicy();
				internalRegistration.Set(typeof(LifetimeManager), policy);
			}
		}
		internalRegistration.BuildChain = GetBuilders(type, internalRegistration);
		return internalRegistration;
	}

	private IPolicySet CreateRegistration(Type type, string name)
	{
		InternalRegistration internalRegistration = new InternalRegistration(type, name);
		if (type.GetTypeInfo().IsGenericType)
		{
			InternalRegistration internalRegistration2 = (InternalRegistration)_get(type.GetGenericTypeDefinition(), name);
			if (internalRegistration2 != null)
			{
				internalRegistration.InjectionMembers = internalRegistration2.InjectionMembers;
				internalRegistration.Map = internalRegistration2.Map;
			}
		}
		internalRegistration.BuildChain = GetBuilders(type, internalRegistration);
		return internalRegistration;
	}

	private IPolicySet CreateRegistration(Type type, Type policyInterface, object policy)
	{
		InternalRegistration internalRegistration = new InternalRegistration(policyInterface, policy);
		internalRegistration.BuildChain = GetBuilders(type, internalRegistration);
		return internalRegistration;
	}

	internal IEnumerable<TElement> ResolveEnumerable<TElement>(Func<Type, string, InternalRegistration, object> resolve, string name)
	{
		RegistrationSet set = GetRegistrations(this, typeof(TElement));
		for (int i = 0; i < set.Count; i++)
		{
			TElement val;
			try
			{
				if (set[i].RegisteredType.IsGenericTypeDefinition)
				{
					InternalRegistration arg = (InternalRegistration)GetRegistration(typeof(TElement), set[i].Name);
					val = (TElement)resolve(typeof(TElement), set[i].Name, arg);
				}
				else
				{
					val = (TElement)resolve(typeof(TElement), set[i].Name, set[i].Registration);
				}
			}
			catch (MakeGenericTypeFailedException)
			{
				continue;
			}
			catch (ArgumentException ex2) when (ex2.InnerException is TypeLoadException)
			{
				continue;
			}
			yield return val;
		}
		if (set.Count == 0)
		{
			TElement val;
			try
			{
				IPolicySet policySet = GetRegistration(typeof(TElement), name);
				val = (TElement)resolve(typeof(TElement), name, (InternalRegistration)policySet);
			}
			catch
			{
				yield break;
			}
			yield return val;
		}
	}

	internal IEnumerable<TElement> ResolveEnumerable<TElement>(Func<Type, string, InternalRegistration, object> resolve, Type generic, string name)
	{
		RegistrationSet set = GetRegistrations(this, typeof(TElement), generic);
		for (int i = 0; i < set.Count; i++)
		{
			TElement val;
			try
			{
				if (set[i].Registration is ContainerRegistration && set[i].RegisteredType.IsGenericTypeDefinition)
				{
					InternalRegistration arg = (InternalRegistration)GetRegistration(typeof(TElement), set[i].Name);
					val = (TElement)resolve(typeof(TElement), set[i].Name, arg);
				}
				else
				{
					val = (TElement)resolve(typeof(TElement), set[i].Name, set[i].Registration);
				}
			}
			catch (MakeGenericTypeFailedException)
			{
				continue;
			}
			catch (ArgumentException ex2) when (ex2.InnerException is TypeLoadException)
			{
				continue;
			}
			yield return val;
		}
		if (set.Count == 0)
		{
			TElement val;
			try
			{
				IPolicySet policySet = GetRegistration(typeof(TElement), name);
				val = (TElement)resolve(typeof(TElement), name, (InternalRegistration)policySet);
			}
			catch
			{
				yield break;
			}
			yield return val;
		}
	}

	internal static object ResolveArray<TElement>(ref BuilderContext context)
	{
		Type typeFromHandle = typeof(TElement);
		Type type = (typeFromHandle.IsGenericType ? typeFromHandle.GetGenericTypeDefinition() : typeFromHandle);
		RegistrationSet registrations = ((type == typeFromHandle) ? GetNamedRegistrations((UnityContainer)context.Container, typeFromHandle) : GetNamedRegistrations((UnityContainer)context.Container, typeFromHandle, type));
		return ResolveRegistrations<TElement>(ref context, registrations).ToArray();
	}

	private static IList<TElement> ResolveRegistrations<TElement>(ref BuilderContext context, RegistrationSet registrations)
	{
		Type typeFromHandle = typeof(TElement);
		List<TElement> list = new List<TElement>();
		for (int i = 0; i < registrations.Count; i++)
		{
			ref RegistrationSet.Entry reference = ref registrations[i];
			try
			{
				if (reference.RegisteredType.IsGenericTypeDefinition)
				{
					list.Add((TElement)context.Resolve(typeFromHandle, reference.Name));
				}
				else
				{
					list.Add((TElement)context.Resolve(typeFromHandle, reference.Name, reference.Registration));
				}
			}
			catch (MakeGenericTypeFailedException)
			{
			}
			catch (ArgumentException ex2) when (ex2.InnerException is TypeLoadException)
			{
			}
		}
		return list;
	}

	internal static object ResolveGenericArray<TElement>(ref BuilderContext context, Type type)
	{
		Type type2 = (type.IsGenericType ? type.GetGenericTypeDefinition() : type);
		RegistrationSet registrations = ((type2 == type) ? GetNamedRegistrations((UnityContainer)context.Container, type) : GetNamedRegistrations((UnityContainer)context.Container, type, type2));
		return ResolveGenericRegistrations<TElement>(ref context, registrations).ToArray();
	}

	private static IList<TElement> ResolveGenericRegistrations<TElement>(ref BuilderContext context, RegistrationSet registrations)
	{
		List<TElement> list = new List<TElement>();
		for (int i = 0; i < registrations.Count; i++)
		{
			ref RegistrationSet.Entry reference = ref registrations[i];
			try
			{
				list.Add((TElement)context.Resolve(typeof(TElement), reference.Name));
			}
			catch (MakeGenericTypeFailedException)
			{
			}
			catch (InvalidOperationException ex2) when (ex2.InnerException is InvalidRegistrationException)
			{
			}
		}
		return list;
	}

	private static ResolveDelegate<BuilderContext> OptimizingFactory(ref BuilderContext context)
	{
		int counter = 3;
		Type type = context.Type;
		IPolicySet registration = context.Registration;
		ResolveDelegate<BuilderContext> seed = null;
		MemberProcessor[] chain = ((UnityContainer)context.Container)._processorsChain;
		MemberProcessor[] array = chain;
		foreach (MemberProcessor memberProcessor in array)
		{
			seed = memberProcessor.GetResolver(type, registration, seed);
		}
		return delegate(ref BuilderContext c)
		{
			if (Interlocked.Decrement(ref counter) == 0)
			{
				Task.Run(() =>
				{
					List<Expression> list = new List<Expression>();
					MemberProcessor[] array2 = chain;
					for (int j = 0; j < array2.Length; j++)
					{
						foreach (Expression expression2 in array2[j].GetExpressions(type, registration))
						{
							list.Add(expression2);
						}
					}
					list.Add(BuilderContextExpression.Existing);
					Expression<ResolveDelegate<BuilderContext>> expression = Expression.Lambda<ResolveDelegate<BuilderContext>>(Expression.Block(list), new ParameterExpression[1] { IResolveContextExpression<BuilderContext>.Context });
					registration.Set(typeof(ResolveDelegate<BuilderContext>), expression.Compile());
				});
			}
			return seed?.Invoke(ref c);
		};
	}

	internal ResolveDelegate<BuilderContext> CompilingFactory(ref BuilderContext context)
	{
		List<Expression> list = new List<Expression>();
		Type type = context.Type;
		IPolicySet registration = context.Registration;
		MemberProcessor[] processorsChain = _processorsChain;
		for (int i = 0; i < processorsChain.Length; i++)
		{
			foreach (Expression expression in processorsChain[i].GetExpressions(type, registration))
			{
				list.Add(expression);
			}
		}
		list.Add(BuilderContextExpression.Existing);
		return Expression.Lambda<ResolveDelegate<BuilderContext>>(Expression.Block(list), new ParameterExpression[1] { IResolveContextExpression<BuilderContext>.Context }).Compile();
	}

	internal ResolveDelegate<BuilderContext> ResolvingFactory(ref BuilderContext context)
	{
		ResolveDelegate<BuilderContext> resolveDelegate = null;
		Type type = context.Type;
		IPolicySet registration = context.Registration;
		MemberProcessor[] processorsChain = _processorsChain;
		for (int i = 0; i < processorsChain.Length; i++)
		{
			resolveDelegate = processorsChain[i].GetResolver(type, registration, resolveDelegate);
		}
		return resolveDelegate;
	}

	private object ExecuteValidatingPlan(ref BuilderContext context)
	{
		int num = -1;
		BuilderStrategy[] buildChain = ((InternalRegistration)context.Registration).BuildChain;
		try
		{
			while (!context.BuildComplete && ++num < buildChain.Length)
			{
				buildChain[num].PreBuildUp(ref context);
			}
			while (--num >= 0)
			{
				buildChain[num].PostBuildUp(ref context);
			}
		}
		catch (Exception ex)
		{
			context.RequiresRecovery?.Recover();
			IDictionary data = ex.Data;
			object key = Guid.NewGuid();
			object value;
			if (context.Name != null)
			{
				value = ((context.RegistrationType == context.Type) ? ((object)new Tuple<Type, string>(context.Type, context.Name)) : ((object)new Tuple<Type, Type, string>(context.RegistrationType, context.Type, context.Name)));
			}
			else
			{
				value = ((context.RegistrationType == context.Type) ? ((object)context.Type) : ((object)new Tuple<Type, Type>(context.RegistrationType, context.Type)));
			}
			data.Add(key, value);
			string message = CreateDiagnosticMessage(ex);
			throw new ResolutionFailedException(context.RegistrationType, context.Name, message, ex);
		}
		return context.Existing;
	}

	internal static object ContextValidatingExecutePlan(BuilderStrategy[] chain, ref BuilderContext context)
	{
		int num = -1;
		object obj = GetPerResolveValue(context.Parent, context.RegistrationType, context.Name);
		if (obj != null)
		{
			return obj;
		}
		try
		{
			while (!context.BuildComplete && ++num < chain.Length)
			{
				chain[num].PreBuildUp(ref context);
			}
			while (--num >= 0)
			{
				chain[num].PostBuildUp(ref context);
			}
		}
		catch (Exception ex)
		{
			context.RequiresRecovery?.Recover();
			IDictionary data = ex.Data;
			object key = Guid.NewGuid();
			object value;
			if (context.Name != null)
			{
				value = ((context.RegistrationType == context.Type) ? ((object)new Tuple<Type, string>(context.Type, context.Name)) : ((object)new Tuple<Type, Type, string>(context.RegistrationType, context.Type, context.Name)));
			}
			else
			{
				value = ((context.RegistrationType == context.Type) ? ((object)context.Type) : ((object)new Tuple<Type, Type>(context.RegistrationType, context.Type)));
			}
			data.Add(key, value);
			throw;
		}
		return context.Existing;
		unsafe static object GetPerResolveValue(IntPtr parent, Type registrationType, string name)
		{
			if (IntPtr.Zero == parent)
			{
				return null;
			}
			BuilderContext builderContext = Unsafe.AsRef<BuilderContext>(parent.ToPointer());
			if (registrationType != builderContext.RegistrationType || name != builderContext.Name)
			{
				return GetPerResolveValue(builderContext.Parent, registrationType, name);
			}
			object obj2 = ((LifetimeManager)builderContext.Get(typeof(LifetimeManager)))?.GetValue();
			if (LifetimeManager.NoValue != obj2)
			{
				return obj2;
			}
			throw new InvalidOperationException($"Circular reference for Type: {builderContext.Type}, Name: {builderContext.Name}", new CircularDependencyException(builderContext.Type, builderContext.Name));
		}
	}

	internal unsafe static object ContextValidatingResolvePlan(ref BuilderContext thisContext, ResolveDelegate<BuilderContext> resolver)
	{
		if (resolver == null)
		{
			throw new ArgumentNullException("resolver");
		}
		IntPtr parent = thisContext.Parent;
		while (IntPtr.Zero != parent)
		{
			BuilderContext builderContext = Unsafe.AsRef<BuilderContext>(parent.ToPointer());
			if (thisContext.RegistrationType == builderContext.RegistrationType && thisContext.Name == builderContext.Name)
			{
				throw new CircularDependencyException(thisContext.Type, thisContext.Name);
			}
			parent = builderContext.Parent;
		}
		BuilderContext context = new BuilderContext
		{
			Lifetime = thisContext.Lifetime,
			Registration = thisContext.Registration,
			RegistrationType = thisContext.Type,
			Name = thisContext.Name,
			Type = thisContext.Type,
			ExecutePlan = thisContext.ExecutePlan,
			ResolvePlan = thisContext.ResolvePlan,
			List = thisContext.List,
			Overrides = thisContext.Overrides,
			DeclaringType = thisContext.Type,
			Parent = new IntPtr(Unsafe.AsPointer(ref thisContext))
		};
		return resolver(ref context);
	}
}
