using System;
using System.Collections.Generic;
using SunEyeVision.Tool.ReadDatas;
using Xunit;

namespace SunEyeVision.Tool.ReadDatas.Tests;

public class ReadDatasLogicTests
{
	[Fact]
	public void ParseRequest_UsesDefaultsAndParsesCommunicationDevice()
	{
		Dictionary<string, string> values = new Dictionary<string, string>
		{
			{ "OutputType", "1" },
			{ "RowNum", "3" },
			{ "CommunicationModuleID", "5" },
			{ "HexReceive", "False" },
			{ "DataCenter", "12000+DataQueueModule" },
			{ "GlobalVarId", "" },
			{ "LocalVarId", "" }
		};

		ReadDatasRequest request = ReadDatasLogic.ParseRequest(key => values.TryGetValue(key, out string value) ? value : null);

		Assert.Equal(ReadDataSource.Communication, request.Source);
		Assert.Equal(5, request.DeviceId);
		Assert.Equal(3, request.RowNum);
		Assert.False(request.HexReceive);
		Assert.Equal("12000+DataQueueModule", request.DataCenter);
	}

	[Fact]
	public void ParseRequest_AllowsDataQueueAndGlobalVariableSources()
	{
		Dictionary<string, string> values = new Dictionary<string, string>
		{
			{ "OutputType", "0" },
			{ "RowNum", "1" },
			{ "CommunicationModuleID", "" },
			{ "HexReceive", "0" },
			{ "DataCenter", "12000+DataQueueModule" }
		};
		Assert.Equal(ReadDataSource.DataQueue,
			ReadDatasLogic.ParseRequest(key => values.TryGetValue(key, out string value) ? value : null).Source);

		values["OutputType"] = "2";
		Assert.Equal(ReadDataSource.GlobalVariable,
			ReadDatasLogic.ParseRequest(key => values.TryGetValue(key, out string value) ? value : null).Source);
	}

	[Fact]
	public void ParseRequest_RejectsMissingOrOutOfRangeParams()
	{
		Assert.Throws<InvalidOperationException>(() => ReadDatasLogic.ParseRequest(_ => null));

		Dictionary<string, string> values = new Dictionary<string, string>
		{
			{ "OutputType", "1" },
			{ "RowNum", "0" },
			{ "CommunicationModuleID", "5" },
			{ "HexReceive", "False" }
		};
		Assert.Throws<InvalidOperationException>(
			() => ReadDatasLogic.ParseRequest(key => values.TryGetValue(key, out string value) ? value : null));

		values["RowNum"] = "257";
		Assert.Throws<InvalidOperationException>(
			() => ReadDatasLogic.ParseRequest(key => values.TryGetValue(key, out string value) ? value : null));
	}

	[Fact]
	public void ParseRequest_RejectsUnconfiguredCommunicationDevice()
	{
		Dictionary<string, string> values = new Dictionary<string, string>
		{
			{ "OutputType", "1" },
			{ "RowNum", "1" },
			{ "CommunicationModuleID", "0" },
			{ "HexReceive", "False" }
		};
		Assert.Throws<InvalidOperationException>(
			() => ReadDatasLogic.ParseRequest(key => values.TryGetValue(key, out string value) ? value : null));
	}

	[Fact]
	public void BuildCommunicationKeys_UsesAddressPlaceholderThenFallback()
	{
		IReadOnlyList<string> keys = ReadDatasLogic.BuildCommunicationKeys(7);
		Assert.Equal(new[] { "ReadData-7#-1", "ReadData-7" }, keys);
		Assert.Throws<InvalidOperationException>(() => ReadDatasLogic.BuildCommunicationKeys(0));
	}

	[Fact]
	public void BuildReceiveSize_MultipliesRowsAndRejectsOutOfRange()
	{
		Assert.Equal(3072, ReadDatasLogic.BuildReceiveSize(3));
		Assert.Throws<InvalidOperationException>(() => ReadDatasLogic.BuildReceiveSize(0));
		Assert.Throws<InvalidOperationException>(() => ReadDatasLogic.BuildReceiveSize(257));
	}

	[Fact]
	public void TrimPayload_RemovesTrailingZeroPadding()
	{
		byte[] result = ReadDatasLogic.TrimPayload(new byte[] { 1, 2, 3, 0, 0 });
		Assert.Equal(new byte[] { 1, 2, 3 }, result);
		Assert.Empty(ReadDatasLogic.TrimPayload(new byte[] { 0, 0 }));
		Assert.Empty(ReadDatasLogic.TrimPayload(null));
	}

	[Fact]
	public void ParseOutputFilter_ParsesCommunicationQueueAndGlobalVarRows()
	{
		ReadFilterInfo communication = ReadDatasLogic.ParseOutputFilter(
			"1:FilterId#Out0#Out0#string#1#0#RW#1#0:3#11000+CommManagerModule:tcpclient",
			"12000+DataQueueModule");
		Assert.Equal(ReadDataSource.Communication, communication.Source);
		Assert.Equal(3, communication.DeviceId);

		ReadFilterInfo plc = ReadDatasLogic.ParseOutputFilter(
			"11+2:FilterId#Out0#Out0#string#1#0#RW#1#0:4#11000+CommManagerModule:plc",
			"12000+DataQueueModule");
		Assert.Equal(ReadDataSource.Communication, plc.Source);
		Assert.Equal(4, plc.DeviceId);
		Assert.Equal(2, plc.AddressIndex);

		ReadFilterInfo queue = ReadDatasLogic.ParseOutputFilter(
			"0:FilterId#Out0#Out0#string#1#0#RW#1#0:2:0",
			"12000+DataQueueModule");
		Assert.Equal(ReadDataSource.DataQueue, queue.Source);
		Assert.Equal(12000, queue.QueueModuleId);
		Assert.Equal(2, queue.QueueIndex);

		ReadFilterInfo variable = ReadDatasLogic.ParseOutputFilter(
			"2:FilterId#Out0#Out0#string#1#0#RW#1#0:5#13000+GlobalVariableModule:0",
			"12000+DataQueueModule");
		Assert.Equal(ReadDataSource.GlobalVariable, variable.Source);
		Assert.Equal(5, variable.GlobalVarIndex);
	}

	[Fact]
	public void ParseOutputFilter_ReturnsNullWhenUnconfigured()
	{
		Assert.Null(ReadDatasLogic.ParseOutputFilter(null, "12000+DataQueueModule"));
		Assert.Null(ReadDatasLogic.ParseOutputFilter(string.Empty, "12000+DataQueueModule"));
	}

	[Fact]
	public void BuildDataQueueKey_UsesNativePrefix()
	{
		Assert.Equal("DataQueue-2", ReadDatasLogic.BuildDataQueueKey(2));
		Assert.Throws<InvalidOperationException>(() => ReadDatasLogic.BuildDataQueueKey(0));
	}

	[Fact]
	public void NormalizePayload_KeepsRawWhenHexReceiveFalse()
	{
		byte[] result = ReadDatasLogic.NormalizePayload(new byte[] { 0x01, 0xAB, 0 }, false);
		Assert.Equal(new byte[] { 0x01, 0xAB }, result);
	}

	[Fact]
	public void NormalizePayload_DecodesHexTextWhenHexReceiveTrue()
	{
		byte[] result = ReadDatasLogic.NormalizePayload(
			System.Text.Encoding.ASCII.GetBytes("01 02 0xAB,FF\r\n"), true);
		Assert.Equal(new byte[] { 0x01, 0x02, 0xAB, 0xFF }, result);
	}

	[Fact]
	public void NormalizePayload_RejectsInvalidHexText()
	{
		Assert.Throws<InvalidOperationException>(() => ReadDatasLogic.NormalizePayload(
			System.Text.Encoding.ASCII.GetBytes("01 0G"), true));
		Assert.Throws<InvalidOperationException>(() => ReadDatasLogic.NormalizePayload(
			System.Text.Encoding.ASCII.GetBytes("ABC"), true));
	}

	[Fact]
	public void ParseRequest_ParsesPipeAddressWrittenByParamPage()
	{
		// 参数页 EnumerationCommunication.GetPipeAddress 写的是「节点ID+模块名#设备序号#设备类型」，
		// 不是裸整数；旧实现按 int 解析会让 OutputType=1 在真实方案里直接失败。
		Dictionary<string, string> values = new Dictionary<string, string>
		{
			{ "OutputType", "1" },
			{ "RowNum", "1" },
			{ "CommunicationModuleID", "11000+CommManagerModule#3#Serial" },
			{ "HexReceive", "False" },
			{ "DataCenter", "" },
			{ "GlobalVarId", "" },
			{ "LocalVarId", "" }
		};

		ReadDatasRequest request = ReadDatasLogic.ParseRequest(key => values.TryGetValue(key, out string value) ? value : null);

		Assert.Equal(ReadDataSource.Communication, request.Source);
		Assert.Equal(3, request.DeviceId);
		Assert.Equal(new[] { "ReadData-3#-1", "ReadData-3" }, ReadDatasLogic.BuildCommunicationKeys(request.DeviceId));
	}

	[Fact]
	public void ParseRequest_RejectsPipeAddressWithoutDeviceIndex()
	{
		Dictionary<string, string> values = new Dictionary<string, string>
		{
			{ "OutputType", "1" },
			{ "RowNum", "1" },
			{ "CommunicationModuleID", "11000+CommManagerModule#abc#Serial" },
			{ "HexReceive", "False" }
		};

		Assert.Throws<InvalidOperationException>(
			() => ReadDatasLogic.ParseRequest(key => values.TryGetValue(key, out string value) ? value : null));
	}
}
