using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading;
using Opc.Ua;
using Opc.Ua.Client;
using Opc.Ua.Configuration;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// OPC UA 会话载体。
/// <para>
/// OPC UA 是应用层协议，不走「发字节-收字节」：<c>ReadData</c> 在分派驱动之前会先取一个传输实例
/// （<c>SevGatewayRuntime.ReadData</c> 先 <c>GetTransport</c> 再 <c>driver.Read</c>），
/// 因此这里把「传输」实现为会话句柄：<see cref="Open"/> 建立 UA 会话，<see cref="ReadNode"/> 供驱动按节点读值；
/// 裸发送 <see cref="SendCore"/> 显式拒绝，避免把 UA 报文当自由字节流用。
/// </para>
/// <para>
/// 新增能力，非原厂对标：原厂通信网关不支持 OPC UA。设计见
/// docs/01-方案设计/2026/12/08/OPCUA客户端接入方案-20261208-132234.html。
/// </para>
/// </summary>
internal sealed class SevOpcUaTransport : SevGatewayTransport
{
	private readonly string _endpointUrl;
	private readonly int _securityPolicy;
	private readonly int _securityMode;
	private readonly bool _useUserName;
	private readonly string _userName;
	private readonly string _password;
	private readonly int _sessionTimeoutMs;
	private readonly string _applicationName;
	private readonly bool _autoAcceptUntrusted;

	private ApplicationConfiguration _configuration;
	private Session _session;

	internal SevOpcUaTransport(string endpointUrl, int securityPolicy, int securityMode,
		bool useUserName, string userName, string password, int sessionTimeoutMs, int requestTimeoutMs,
		string applicationName, bool autoAcceptUntrusted)
	{
		_endpointUrl = endpointUrl;
		_securityPolicy = securityPolicy <= 0 ? 1 : securityPolicy;
		_securityMode = securityMode <= 0 ? 1 : securityMode;
		_useUserName = useUserName;
		_userName = userName;
		_password = password;
		_sessionTimeoutMs = Math.Clamp(sessionTimeoutMs, 1000, 3600000);
		RequestTimeoutMs = Math.Clamp(requestTimeoutMs, 200, 60000);
		_applicationName = string.IsNullOrEmpty(applicationName) ? "SunEyeVisionOpcUaClient" : applicationName;
		_autoAcceptUntrusted = autoAcceptUntrusted;
	}

	/// <summary>单次 Read 服务超时（毫秒）。</summary>
	internal int RequestTimeoutMs { get; }

	internal override void Open()
	{
		lock (Sync)
		{
			if (IsOpen && _session != null)
			{
				return;
			}
			if (string.IsNullOrEmpty(_endpointUrl))
			{
				throw new InvalidOperationException("EndpointUrl 为空，无法建立 OPC UA 会话。");
			}
			_configuration = BuildConfiguration();
			_configuration.Validate(ApplicationType.Client).GetAwaiter().GetResult();

			bool useSecurity = _securityPolicy != 1;
			EndpointDescription description = CoreClientUtils.SelectEndpoint(_configuration, _endpointUrl, useSecurity);
			if (description == null)
			{
				throw new InvalidOperationException($"无法从 {_endpointUrl} 获取端点描述（服务端未响应或地址错误）。");
			}
			ConfiguredEndpoint endpoint = new ConfiguredEndpoint(null, description,
				EndpointConfiguration.Create(_configuration));
			endpoint.Description.SecurityMode = MapSecurityMode(_securityMode);
			if (useSecurity)
			{
				endpoint.Description.SecurityPolicyUri = MapSecurityPolicy(_securityPolicy);
			}

			IUserIdentity identity = _useUserName
				? new UserIdentity(_userName ?? string.Empty, Encoding.UTF8.GetBytes(_password ?? string.Empty))
				: (IUserIdentity)new UserIdentity(new AnonymousIdentityToken());

			_session = Session.Create(_configuration, endpoint, false, _applicationName,
				(uint)_sessionTimeoutMs, identity, null, CancellationToken.None).GetAwaiter().GetResult();
			SetOpen(true);
			LogHelper.objLog.Info($"[网关 OPC UA] 会话已建立 {_endpointUrl}（安全策略={_securityPolicy} 模式={_securityMode}）");
		}
	}

	internal override void Close()
	{
		lock (Sync)
		{
			if (_session != null)
			{
				try
				{
					_session.CloseAsync(CancellationToken.None).GetAwaiter().GetResult();
				}
				catch (Exception ex)
				{
					LogHelper.objLog.Error($"[网关 OPC UA] 关闭会话异常：{ex.Message}");
				}
				_session.Dispose();
				_session = null;
			}
			SetOpen(false);
		}
	}

	/// <summary>OPC UA 没有自由字节发送语义；调用即说明调用链用错了，直接拒绝。</summary>
	protected override void SendCore(byte[] data)
	{
		throw new NotSupportedException("OPC UA 会话不支持裸字节发送，请使用按 NodeId 读写。");
	}

	/// <summary>按 NodeId 读一次值（Read 服务）。失败抛出，由驱动转成错误码与日志。</summary>
	internal DataValue ReadNode(string nodeIdText, int timeoutMs)
	{
		Session session = _session;
		if (session == null || !IsOpen)
		{
			throw new InvalidOperationException("OPC UA 会话未建立。");
		}
		NodeId nodeId = NodeId.Parse(nodeIdText);
		ReadValueIdCollection nodes = new ReadValueIdCollection
		{
			new ReadValueId { NodeId = nodeId, AttributeId = Attributes.Value }
		};
		int effective = timeoutMs > 0 ? timeoutMs : RequestTimeoutMs;
		ReadResponse response = session.ReadAsync(null, 0, TimestampsToReturn.Neither, nodes, CancellationToken.None)
			.WaitAsync(TimeSpan.FromMilliseconds(effective))
			.GetAwaiter()
			.GetResult();
		if (response?.Results == null || response.Results.Count == 0)
		{
			throw new InvalidOperationException($"节点 {nodeIdText} 读取无返回结果。");
		}
		return response.Results[0];
	}

	/// <summary>
	/// 浏览指定节点的子节点（Forward + HierarchicalReferences + IncludeSubtypes），
	/// 自动用 BrowseNext 取完所有分页。返回每项 <c>nodeId\t browseName \t nodeClass</c>，
	/// 供界面拼地址空间树；失败抛出，由调用方转成错误码。
	/// </summary>
	internal string[] BrowseChildren(string nodeIdText, out string error)
	{
		error = null;
		Session session = _session;
		if (session == null || !IsOpen)
		{
			error = "OPC UA 会话未建立";
			return null;
		}
		if (string.IsNullOrEmpty(nodeIdText))
		{
			error = "NodeId 为空";
			return null;
		}
		NodeId nodeId = NodeId.Parse(nodeIdText);
		BrowseDescriptionCollection nodesToBrowse = new BrowseDescriptionCollection
		{
			new BrowseDescription
			{
				NodeId = nodeId,
				BrowseDirection = BrowseDirection.Forward,
				ReferenceTypeId = ReferenceTypeIds.HierarchicalReferences,
				IncludeSubtypes = true,
				NodeClassMask = 0,
				ResultMask = (uint)BrowseResultMask.All
			}
		};
		int effective = RequestTimeoutMs;
		List<string> items = new List<string>();
		try
		{
			BrowseResponse response = session.BrowseAsync(null, null, 0, nodesToBrowse, CancellationToken.None)
				.WaitAsync(TimeSpan.FromMilliseconds(effective))
				.GetAwaiter()
				.GetResult();
			if (response?.Results == null || response.Results.Count == 0)
			{
				error = $"浏览 {nodeIdText} 无返回结果";
				return null;
			}
			BrowseResult result = response.Results[0];
			if (StatusCode.IsBad(result.StatusCode))
			{
				error = $"浏览 {nodeIdText} 失败，状态码 {result.StatusCode}";
				return null;
			}
			AppendReferences(result.References, items);

			// 分页：OPC UA 用 ContinuationPoint 续取，取完后必须 release（release=true 且不带数据）。
			byte[] continuation = result.ContinuationPoint;
			int guard = 0;
			while (continuation != null && continuation.Length > 0 && guard++ < 64)
			{
				ByteStringCollection points = new ByteStringCollection { continuation };
				BrowseNextResponse next = session.BrowseNextAsync(null, false, points, CancellationToken.None)
					.WaitAsync(TimeSpan.FromMilliseconds(effective))
					.GetAwaiter()
					.GetResult();
				if (next?.Results == null || next.Results.Count == 0)
				{
					break;
				}
				BrowseResult nextResult = next.Results[0];
				if (StatusCode.IsBad(nextResult.StatusCode))
				{
					break;
				}
				AppendReferences(nextResult.References, items);
				continuation = nextResult.ContinuationPoint;
			}
			return items.ToArray();
		}
		catch (Exception ex)
		{
			error = ex.Message;
			return null;
		}
	}

	/// <summary>
	/// 按地址配置的数据类型把文本值写入节点（Write 服务）。
	/// 文本来自界面的 int/float/string 输入或发送测试；这里负责转成对应的 UA Variant，
	/// 因此 Bool / Int16 / Double / 数组等都能写，而界面不必为每种 UA 类型各做一套输入。
	/// 节点不可写（AccessLevel 不含 CurrentWrite）时服务器会返回 Bad，按失败处理。
	/// </summary>
	internal int WriteNode(string nodeIdText, string textValue, int valueType, int arrayLength, out string error)
	{
		error = null;
		Session session = _session;
		if (session == null || !IsOpen)
		{
			error = "OPC UA 会话未建立";
			return -100;
		}
		Variant variant;
		if (!SevOpcUaValueCodec.TryParseValue(textValue, valueType, arrayLength, out object parsed, out error))
		{
			return -101;
		}
		// Variant(object) 按 CLR 类型推断 BuiltinType；数组走数组推断，无需在此逐类型分支。
		variant = new Variant(parsed);
		try
		{
			NodeId nodeId = NodeId.Parse(nodeIdText);
			WriteValueCollection nodesToWrite = new WriteValueCollection
			{
				new WriteValue
				{
					NodeId = nodeId,
					AttributeId = Attributes.Value,
					Value = new DataValue(variant)
				}
			};
			WriteResponse response = session.WriteAsync(null, nodesToWrite, CancellationToken.None)
				.WaitAsync(TimeSpan.FromMilliseconds(RequestTimeoutMs))
				.GetAwaiter()
				.GetResult();
			if (response?.Results == null || response.Results.Count == 0)
			{
				error = $"写 {nodeIdText} 无返回结果";
				return -102;
			}
			if (StatusCode.IsBad(response.Results[0]))
			{
				error = $"写 {nodeIdText} 失败，状态码 {response.Results[0]}";
				return -103;
			}
			return 0;
		}
		catch (Exception ex)
		{
			error = ex.Message;
			return -104;
		}
	}

	/// <summary>
	/// 读节点元数据：DataType（映射为地址的 ValueType）、ValueRank（是否数组）、AccessLevel（可读/可写）、
	/// DisplayName 与 Description。用于调试列表的类型/权限列，以及新建地址时自动填类型。
	/// 任一项读失败不影响其它项（各自按缺失处理），整体失败才返回错误码。
	/// </summary>
	internal int ReadNodeInfo(string nodeIdText, out int valueType, out int arrayLength,
		out string accessLevelText, out string displayName, out string description, out string error)
	{
		valueType = 0;
		arrayLength = 1;
		accessLevelText = string.Empty;
		displayName = string.Empty;
		description = string.Empty;
		error = null;
		Session session = _session;
		if (session == null || !IsOpen)
		{
			error = "OPC UA 会话未建立";
			return -100;
		}
		try
		{
			NodeId nodeId = NodeId.Parse(nodeIdText);
			ReadValueIdCollection nodes = new ReadValueIdCollection
			{
				new ReadValueId { NodeId = nodeId, AttributeId = Attributes.DataType },
				new ReadValueId { NodeId = nodeId, AttributeId = Attributes.ValueRank },
				new ReadValueId { NodeId = nodeId, AttributeId = Attributes.ArrayDimensions },
				new ReadValueId { NodeId = nodeId, AttributeId = Attributes.AccessLevel },
				new ReadValueId { NodeId = nodeId, AttributeId = Attributes.DisplayName },
				new ReadValueId { NodeId = nodeId, AttributeId = Attributes.Description }
			};
			ReadResponse response = session.ReadAsync(null, 0, TimestampsToReturn.Neither, nodes, CancellationToken.None)
				.WaitAsync(TimeSpan.FromMilliseconds(RequestTimeoutMs))
				.GetAwaiter()
				.GetResult();
			if (response?.Results == null || response.Results.Count < nodes.Count)
			{
				error = $"读 {nodeIdText} 元数据无返回";
				return -101;
			}
			valueType = MapDataTypeToValueType(response.Results[0].Value);
			int valueRank = response.Results[1].Value is int rank ? rank : -1;
			// UA 的 ValueRank：-1=标量，0=OneOrMoreDimensions（数组），1+=固定维数。
			// 因此只有 -1 才是标量；0 与 >=1 都按数组处理。
			if (valueRank != -1)
			{
				// 优先用 ArrayDimensions 的元素数；服务器未给维度（常见）时用 -1 表示
				// 「是数组、长度未知」，界面据此显示 Double[] 并按实际输入元素个数写入。
				uint[] dimensions = response.Results[2].Value as uint[];
				arrayLength = dimensions != null && dimensions.Length == 1 && dimensions[0] > 0
					? (int)dimensions[0]
					: -1;
			}
			if (response.Results[3].Value is byte accessLevel)
			{
				accessLevelText = DescribeAccessLevel(accessLevel);
			}
			displayName = ToLocalizedText(response.Results[4].Value);
			description = ToLocalizedText(response.Results[5].Value);
			return 0;
		}
		catch (Exception ex)
		{
			error = ex.Message;
			return -102;
		}
	}

	/// <summary>UA 标准数据类型节点（i=1..25）映射到地址 ValueType 编号。</summary>
	private static int MapDataTypeToValueType(object dataType)
	{
		if (!(dataType is NodeId typeNode))
		{
			return SevOpcUaValueCodec.TypeByteString;
		}
		switch (Convert.ToInt64(typeNode.Identifier))
		{
			case 1: // Boolean
				return SevOpcUaValueCodec.TypeBool;
			case 2: // SByte
			case 4: // Int16
				return SevOpcUaValueCodec.TypeInt16;
			case 3: // Byte
			case 5: // UInt16
				return SevOpcUaValueCodec.TypeUInt16;
			case 6: // Int32
				return SevOpcUaValueCodec.TypeInt32;
			case 7: // UInt32
				return SevOpcUaValueCodec.TypeUInt32;
			case 10: // Float
				return SevOpcUaValueCodec.TypeFloat;
			case 8: // Int64
			case 9: // UInt64
			case 11: // Double
				return SevOpcUaValueCodec.TypeDouble;
			case 12: // String
			case 13: // DateTime
			case 14: // Guid
				return SevOpcUaValueCodec.TypeString;
			default: // ByteString / 结构体 / 枚举等
				return SevOpcUaValueCodec.TypeByteString;
		}
	}

	private static string DescribeAccessLevel(byte accessLevel)
	{
		bool readable = (accessLevel & 0x01) != 0;
		bool writable = (accessLevel & 0x02) != 0;
		if (readable && writable)
		{
			return "CurrentReadOrWrite";
		}
		if (writable)
		{
			return "CurrentWrite";
		}
		return readable ? "CurrentRead" : "None";
	}

	private static string ToLocalizedText(object value)
	{
		if (value is LocalizedText text)
		{
			return text.Text ?? string.Empty;
		}
		return value?.ToString() ?? string.Empty;
	}

	private static void AppendReferences(ReferenceDescriptionCollection references, List<string> items)
	{
		if (references == null)
		{
			return;
		}
		foreach (ReferenceDescription reference in references)
		{
			string browseName = reference.BrowseName != null ? reference.BrowseName.ToString() : string.Empty;
			// NodeId 用 ExpandedNodeId.ToString()：带命名空间索引，可直接回填到地址参数。
			items.Add($"{reference.NodeId}\t{browseName}\t{reference.NodeClass}");
		}
	}

	private ApplicationConfiguration BuildConfiguration()
	{
		string pkiRoot = "pki";
		ApplicationConfiguration configuration = new ApplicationConfiguration
		{
			ApplicationName = _applicationName,
			ApplicationUri = $"urn:{Dns.GetHostName()}:{_applicationName}",
			ApplicationType = ApplicationType.Client,
			SecurityConfiguration = new SecurityConfiguration
			{
				ApplicationCertificate = new CertificateIdentifier
				{
					StoreType = "Directory",
					StorePath = pkiRoot + "\\own",
					SubjectName = _applicationName
				},
				TrustedPeerCertificates = new CertificateTrustList
				{
					StoreType = "Directory",
					StorePath = pkiRoot + "\\trusted"
				},
				TrustedIssuerCertificates = new CertificateTrustList
				{
					StoreType = "Directory",
					StorePath = pkiRoot + "\\issuer"
				},
				RejectedCertificateStore = new CertificateTrustList
				{
					StoreType = "Directory",
					StorePath = pkiRoot + "\\rejected"
				},
				AutoAcceptUntrustedCertificates = _autoAcceptUntrusted,
				AddAppCertToTrustedStore = true
			},
			TransportConfigurations = new TransportConfigurationCollection(),
			TransportQuotas = new TransportQuotas { OperationTimeout = RequestTimeoutMs },
			ClientConfiguration = new ClientConfiguration { DefaultSessionTimeout = _sessionTimeoutMs }
		};
		configuration.CertificateValidator.CertificateValidation += OnCertificateValidation;
		return configuration;
	}

	private void OnCertificateValidation(CertificateValidator sender, CertificateValidationEventArgs e)
	{
		// 调试开关：仅在设备参数开启接受未受信证书时放行，默认不掩盖证书问题。
		if (_autoAcceptUntrusted)
		{
			e.Accept = true;
		}
	}

	private static MessageSecurityMode MapSecurityMode(int mode)
	{
		switch (mode)
		{
			case 2:
				return MessageSecurityMode.Sign;
			case 3:
				return MessageSecurityMode.SignAndEncrypt;
			default:
				return MessageSecurityMode.None;
		}
	}

	private static string MapSecurityPolicy(int policy)
	{
		switch (policy)
		{
			case 2:
				return SecurityPolicies.Basic256Sha256;
			case 3:
				return SecurityPolicies.Aes128_Sha256_RsaOaep;
			case 4:
				return SecurityPolicies.Aes256_Sha256_RsaPss;
			default:
				return SecurityPolicies.None;
		}
	}
}
