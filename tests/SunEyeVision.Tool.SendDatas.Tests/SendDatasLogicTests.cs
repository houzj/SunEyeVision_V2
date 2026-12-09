using System;
using System.Collections.Generic;
using System.Text;
using SunEyeVision.Tool.SendDatas;
using Xunit;

namespace SunEyeVision.Tool.SendDatas.Tests;

public class SendDatasLogicTests
{
	private static Func<string, string> Params(Dictionary<string, string> values)
	{
		return key => values.TryGetValue(key, out string value) ? value : string.Empty;
	}

	private static Dictionary<string, string> MinimalParams(string outputType)
	{
		return new Dictionary<string, string>
		{
			{ "OutputType", outputType },
			{ "DataCenter", "12000+DataQueueModule" },
			{ "CommunicationModuleID", "11000+CommManagerModule#3#Serial" },
			{ "GlobalVar", string.Empty },
			{ "FunctionCode", "4" },
			{ "HexSend", "False" },
			{ "HexToHexSend", "False" },
			{ "EndEnable", "False" },
			{ "EndInfo", "0" },
			{ "SplitEnable", "False" },
			{ "SplitInfo", "," },
			{ "VisionDeviceType", "2" },
			{ "SendEventId", "-1" },
			{ "IODeviceID", string.Empty },
			{ "IOSendData8", "SendData1#SendData2" },
			{ "IgnoreErroneousDataEnable", "False" }
		};
	}

	[Fact]
	public void ParseRequest_ReadsDefaultsAndCommunicationPipe()
	{
		Dictionary<string, string> values = MinimalParams("1");
		values["Data1"] = "Data1#SendData1#1#0";
		values["Data2"] = "Data2#SendData2#0#0";

		SendDatasRequest request = SendDatasLogic.ParseRequest(Params(values));

		Assert.Equal(SendDataSource.Communication, request.Source);
		Assert.Equal(3, request.DeviceId);
		Assert.Equal("Serial", request.DeviceType);
		Assert.Equal(4, request.FunctionCode);
		Assert.False(request.HexSend);
		Assert.Equal(",", request.SplitInfo);
		Assert.Equal(2, request.QueueItems.Count);
		Assert.True(request.QueueItems[0].Added);
		Assert.False(request.QueueItems[1].Added);
	}

	[Fact]
	public void ParseRequest_AcceptsAllFiveOutputTypesAndRejectsUnknown()
	{
		foreach (string type in new[] { "0", "1", "2", "3", "4" })
		{
			Dictionary<string, string> values = MinimalParams(type);
			Assert.Equal((SendDataSource)int.Parse(type), SendDatasLogic.ParseRequest(Params(values)).Source);
		}

		Dictionary<string, string> invalid = MinimalParams("5");
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.ParseRequest(Params(invalid)));
	}

	[Fact]
	public void ParseRequest_RejectsMissingRequiredParams()
	{
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.ParseRequest(_ => null));

		Dictionary<string, string> values = MinimalParams("1");
		values["FunctionCode"] = string.Empty;
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.ParseRequest(Params(values)));

		values = MinimalParams("1");
		values["HexSend"] = "notabool";
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.ParseRequest(Params(values)));
	}

	[Fact]
	public void ParseCommunicationAddress_HandlesPipeAndBareForms()
	{
		Assert.Equal((0, string.Empty), SendDatasLogic.ParseCommunicationAddress(null));
		Assert.Equal((7, string.Empty), SendDatasLogic.ParseCommunicationAddress("7"));
		Assert.Equal((3, "Serial"), SendDatasLogic.ParseCommunicationAddress("11000+CommManagerModule#3#Serial"));
		Assert.Equal((5, "PLC"), SendDatasLogic.ParseCommunicationAddress("11000+CommManagerModule#5#PLC"));
		Assert.Equal((0, "Modbus"), SendDatasLogic.ParseCommunicationAddress("11000+CommManagerModule#x#Modbus"));
	}

	[Fact]
	public void IsBasicDevice_CoversSerialTcpAndUdpOnly()
	{
		Assert.True(SendDatasLogic.IsBasicDevice("Serial"));
		Assert.True(SendDatasLogic.IsBasicDevice("TCPClient"));
		Assert.True(SendDatasLogic.IsBasicDevice("TCPServer"));
		Assert.True(SendDatasLogic.IsBasicDevice("udp"));
		Assert.False(SendDatasLogic.IsBasicDevice("Modbus"));
		Assert.False(SendDatasLogic.IsBasicDevice("PLC"));
		Assert.False(SendDatasLogic.IsBasicDevice(null));
	}

	[Fact]
	public void BuildWriteKeys_UseNativePrefixes()
	{
		Assert.Equal("WriteString-3", SendDatasLogic.BuildCommunicationWriteKey(3, binary: false));
		Assert.Equal("WriteBytes-3", SendDatasLogic.BuildCommunicationWriteKey(3, binary: true));
		Assert.Equal("WriteInt-3", SendDatasLogic.BuildRegisterWriteKey(3, isFloat: false));
		Assert.Equal("WriteFloat-3", SendDatasLogic.BuildRegisterWriteKey(3, isFloat: true));
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.BuildCommunicationWriteKey(0, binary: false));
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.BuildRegisterWriteKey(-1, isFloat: true));
	}

	[Fact]
	public void ParseQueueItems_ReadsRowFormatAndRejectsBrokenRows()
	{
		Dictionary<string, string> values = new Dictionary<string, string>
		{
			{ "Data1", "Data1#SendData1#1#0" },
			{ "Data3", "Data3#SendData3#1#2" }
		};
		IReadOnlyList<SendDataItem> items = SendDatasLogic.ParseQueueItems(Params(values));
		Assert.Equal(2, items.Count);
		Assert.Equal("Data3", items[1].Name);
		Assert.Equal("SendData3", items[1].Filter);
		Assert.Equal(2, items[1].Index);

		values["Data2"] = "Data2#SendData2";
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.ParseQueueItems(Params(values)));

		values["Data2"] = "Data2#SendData2#1#abc";
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.ParseQueueItems(Params(values)));
	}

	[Fact]
	public void ParseGlobalVarItems_CarriesVariableAddress()
	{
		Dictionary<string, string> values = new Dictionary<string, string>
		{
			{ "GlobalVar1", "GlobalVar1#SendData1#1#3#13000+Result" },
			{ "GlobalVar2", "GlobalVar2#SendData2#0#0" }
		};
		IReadOnlyList<SendDataItem> items = SendDatasLogic.ParseGlobalVarItems(Params(values));
		Assert.Equal(2, items.Count);
		Assert.Equal("13000+Result", items[0].VariableAddress);
		Assert.Null(items[1].VariableAddress);
	}

	[Fact]
	public void ParseAddressAndBasicItems_ReadTheirOwnFieldCounts()
	{
		Dictionary<string, string> values = new Dictionary<string, string>
		{
			{ "ModbusItem1", "ModbusItem1#SendData1#1#40001" },
			{ "PLCItem1", "PLCItem1#SendData1#1#0" },
			{ "BasicItem1", "BasicItem1#SendData1#1" }
		};
		Assert.Equal(40001, SendDatasLogic.ParseAddressItems(Params(values), "ModbusItem")[0].Index);
		Assert.Equal(0, SendDatasLogic.ParseAddressItems(Params(values), "PLCItem")[0].Index);
		Assert.True(SendDatasLogic.ParseBasicItems(Params(values))[0].Added);

		values["BasicItem1"] = "BasicItem1#SendData1";
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.ParseBasicItems(Params(values)));
	}

	[Fact]
	public void AddedItems_FiltersAndSortsByRowOrdinal()
	{
		List<SendDataItem> items = new List<SendDataItem>
		{
			new SendDataItem { Name = "Data10", Added = true },
			new SendDataItem { Name = "Data2", Added = true },
			new SendDataItem { Name = "Data3", Added = false }
		};
		IReadOnlyList<SendDataItem> added = SendDatasLogic.AddedItems(items);
		Assert.Equal(2, added.Count);
		Assert.Equal("Data2", added[0].Name);
		Assert.Equal("Data10", added[1].Name);
		Assert.Empty(SendDatasLogic.AddedItems(null));
		Assert.Equal(3, SendDatasLogic.RowOrdinal("Data3"));
		Assert.Equal(16, SendDatasLogic.RowOrdinal("GlobalVar16"));
	}

	[Fact]
	public void BuildTextFrame_AppliesSplitAndEndInfo()
	{
		string joined = SendDatasLogic.BuildTextFrame(new[] { "A", "B" }, true, ",", false, "0");
		Assert.Equal("A,B", joined);

		string noSplit = SendDatasLogic.BuildTextFrame(new[] { "A", "B" }, false, ",", false, "0");
		Assert.Equal("AB", noSplit);

		Assert.Equal("A,B\r\n", SendDatasLogic.BuildTextFrame(new[] { "A", "B" }, true, ",", true, "3"));
		Assert.Equal("A\r", SendDatasLogic.BuildTextFrame(new[] { "A" }, true, ",", true, "1"));
		Assert.Equal("A\n", SendDatasLogic.BuildTextFrame(new[] { "A" }, true, ",", true, "2"));
		Assert.Equal(string.Empty, SendDatasLogic.BuildTextFrame(null, true, ",", false, "0"));
	}

	[Fact]
	public void BuildTextFrame_NormalizesEscapedSplitInfo()
	{
		Assert.Equal("A\r\nB", SendDatasLogic.BuildTextFrame(new[] { "A", "B" }, true, "\\r\\n", false, "0"));
		Assert.Equal("A_B", SendDatasLogic.BuildTextFrame(new[] { "A", "B" }, true, "_", false, "0"));
	}

	[Fact]
	public void BuildBinaryFrame_PacksHexStringIntFloatAndBytes()
	{
		byte[] hex = SendDatasLogic.BuildBinaryFrame(
			new[] { new SendFrameValue { Type = SendValueType.String, Text = "01 02" } }, false, "0");
		Assert.Equal(new byte[] { 0x01, 0x02 }, hex);

		byte[] payload = SendDatasLogic.BuildBinaryFrame(new[]
		{
			new SendFrameValue { Type = SendValueType.Int, Text = "258" },
			new SendFrameValue { Type = SendValueType.Float, Text = "1.5" },
			new SendFrameValue { Type = SendValueType.Byte, Bytes = new byte[] { 0xAA } }
		}, false, "0");
		Assert.Equal(9, payload.Length);
		Assert.Equal(BitConverter.GetBytes(258), new[] { payload[0], payload[1], payload[2], payload[3] });
		Assert.Equal(BitConverter.GetBytes(1.5f), new[] { payload[4], payload[5], payload[6], payload[7] });
		Assert.Equal(0xAA, payload[8]);

		byte[] withEnd = SendDatasLogic.BuildBinaryFrame(
			new[] { new SendFrameValue { Type = SendValueType.Byte, Bytes = new byte[] { 0x01 } } }, true, "3");
		Assert.Equal(new byte[] { 0x01, 0x0D, 0x0A }, withEnd);
	}

	[Fact]
	public void BuildBinaryFrame_RejectsUnparsableValues()
	{
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.BuildBinaryFrame(
			new[] { new SendFrameValue { Type = SendValueType.Int, Text = "abc" } }, false, "0"));
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.BuildBinaryFrame(
			new[] { new SendFrameValue { Type = SendValueType.Float, Text = "x" } }, false, "0"));
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.BuildBinaryFrame(
			new[] { new SendFrameValue { Type = SendValueType.Unknown } }, false, "0"));
	}

	[Fact]
	public void HexTextToBytes_AcceptsSeparatorsAndRejectsInvalidText()
	{
		Assert.Equal(new byte[] { 0x0A, 0xBC }, SendDatasLogic.HexTextToBytes("0A,BC"));
		Assert.Equal(new byte[] { 0x01, 0x02 }, SendDatasLogic.HexTextToBytes("01 02"));
		Assert.Empty(SendDatasLogic.HexTextToBytes(string.Empty));
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.HexTextToBytes("0G"));
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.HexTextToBytes("ABC"));
	}

	[Fact]
	public void BytesToHexText_FormatsUppercaseWithSpaces()
	{
		Assert.Equal("0A BC FF", SendDatasLogic.BytesToHexText(new byte[] { 0x0A, 0xBC, 0xFF }));
		Assert.Equal(string.Empty, SendDatasLogic.BytesToHexText(null));
	}

	[Fact]
	public void EnsureCommLength_EnforcesGetValueLenCfgLimit()
	{
		SendDatasLogic.EnsureCommLength(5120);
		Assert.Throws<InvalidOperationException>(() => SendDatasLogic.EnsureCommLength(5121));
	}

	[Fact]
	public void ResolveEndInfo_MapsEnumValues()
	{
		Assert.Equal(string.Empty, SendDatasLogic.ResolveEndInfo("0"));
		Assert.Equal("\r", SendDatasLogic.ResolveEndInfo("1"));
		Assert.Equal("\n", SendDatasLogic.ResolveEndInfo("2"));
		Assert.Equal("\r\n", SendDatasLogic.ResolveEndInfo("3"));
		Assert.Equal(string.Empty, SendDatasLogic.ResolveEndInfo(null));
	}
}
