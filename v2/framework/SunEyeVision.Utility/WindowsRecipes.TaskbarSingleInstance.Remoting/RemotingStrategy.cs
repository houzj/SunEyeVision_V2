using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Ipc;
using System.Runtime.Serialization.Formatters;
using System.Security.Principal;
using System.Threading;

namespace SunEyeVision.Utility.TaskbarSingleInstance.Remoting;

public sealed class RemotingStrategy : ArgumentsDeliveryStrategy
{
	private class IPCRemoteService : MarshalByRefObject
	{
		private readonly RemotingStrategy strategy;

		public IPCRemoteService(RemotingStrategy strategy)
		{
			this.strategy = strategy;
		}

		public void DeliverArguments(string[] args)
		{
			if (Thread.CurrentPrincipal != null)
			{
				bool remoteIsAdmin = new WindowsPrincipal((WindowsIdentity)Thread.CurrentPrincipal.Identity).IsInRole(WindowsBuiltInRole.Administrator);
				strategy.NotifyArgumentsReceived(args, remoteIsAdmin);
			}
		}

		public override object InitializeLifetimeService()
		{
			return null;
		}
	}

	private const string RemoteServiceName = "SingleInstanceApplicationService";

	private IpcServerChannel channel;

	internal RemotingStrategy()
	{
	}

	protected override void OnInitializeFirstInstance(string applicationId)
	{
		BinaryServerFormatterSinkProvider binaryServerFormatterSinkProvider = new BinaryServerFormatterSinkProvider();
		binaryServerFormatterSinkProvider.TypeFilterLevel = TypeFilterLevel.Full;
		IDictionary dictionary = new Dictionary<string, string>();
		dictionary["name"] = applicationId;
		dictionary["portName"] = applicationId;
		dictionary["exclusiveAddressUse"] = "false";
		channel = new IpcServerChannel(dictionary, binaryServerFormatterSinkProvider);
		ChannelServices.RegisterChannel(channel, ensureSecurity: true);
		IPCRemoteService obj = new IPCRemoteService(this);
		RemotingServices.Marshal(obj, "SingleInstanceApplicationService");
	}

	protected override void OnDeliverArgumentsToFirstInstance(string applicationId, string[] args)
	{
		IpcClientChannel chnl = new IpcClientChannel();
		ChannelServices.RegisterChannel(chnl, ensureSecurity: true);
		string url = string.Format("ipc://{0}/{1}", applicationId, "SingleInstanceApplicationService");
		((IPCRemoteService)RemotingServices.Connect(typeof(IPCRemoteService), url))?.DeliverArguments(args);
	}

	protected override void OnCleanup()
	{
		if (channel != null)
		{
			ChannelServices.UnregisterChannel(channel);
			channel = null;
		}
		base.OnCleanup();
	}
}
