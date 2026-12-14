using System;
using System.Collections.Generic;

namespace Script.Methods;

public class CommDeviceBase : ModuleBase
{
	public int IsUtf8 = 1;

	public ValueType datatype;

	public Dictionary<int, string> DictDataType = new Dictionary<int, string>
	{
		{ 1, "TCPClient" },
		{ 2, "TCPServer" },
		{ 3, "UDP" },
		{ 4, "Serial" },
		{ 5, "IO" },
		{ 6, "PLC" },
		{ 7, "Modbus" }
	};

	public int DeviceID { get; set; }

	public int AddressID { get; set; }

	public override int SetValue(string param, string paramValue)
	{
		return objAlgorithm.SetObjectValueForModule(ModuleID, param, paramValue, (int)(object)datatype);
	}

	public virtual int SendData(string data, DataType dataType = DataType.StringType)
	{
		return 0;
	}

	public virtual int SendData(byte[] databytes, DataType dataType = DataType.ByteType)
	{
		return 0;
	}
}
