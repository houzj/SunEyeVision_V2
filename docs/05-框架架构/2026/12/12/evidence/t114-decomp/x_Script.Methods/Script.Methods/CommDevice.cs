using System;
using Script.Algorithm;

namespace Script.Methods;

public class CommDevice : CommDeviceBase
{
	public DeviceAddress GetAddress(int addressID)
	{
		DeviceAddress deviceAddress = new DeviceAddress();
		deviceAddress.AddressID = addressID;
		deviceAddress.ModuleID = ModuleID;
		deviceAddress.DeviceID = DeviceID;
		deviceAddress.datatype = EnumValueType.TypeString;
		deviceAddress.objAlgorithm = objAlgorithm;
		return deviceAddress;
	}

	public override int SendData(string data, DataType dataType = DataType.StringType)
	{
		if (string.IsNullOrEmpty(data))
		{
			return -1;
		}
		string param = $"WriteString-{DeviceID}";
		datatype = EnumValueType.TypeString;
		return SetValue(param, data);
	}

	public override int SendData(byte[] databytes, DataType dataType = DataType.ByteType)
	{
		if (databytes == null || databytes.Length == 0)
		{
			return -1;
		}
		string param = $"WriteBytes-{DeviceID}";
		string paramValue = Convert.ToBase64String(databytes);
		datatype = EnumValueType.TypeByte;
		return SetValue(param, paramValue);
	}
}
