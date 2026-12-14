using System;
using Script.Algorithm;

namespace Script.Methods;

public class DeviceAddress : CommDeviceBase
{
	public override int SendData(string strSend, DataType dataType)
	{
		string param = $"{GetSendPrefixString(dataType)}-{DeviceID}#{AddressID}";
		return SetValue(param, strSend);
	}

	public override int SendData(byte[] databytes, DataType dataType = DataType.ByteType)
	{
		string param = $"{GetSendPrefixString(dataType)}-{DeviceID}#{AddressID}";
		string paramValue = Convert.ToBase64String(databytes);
		return SetValue(param, paramValue);
	}

	private string GetSendPrefixString(DataType dataType)
	{
		string text = "Write";
		switch (dataType)
		{
		case DataType.IntType:
			text += "Int";
			datatype = EnumValueType.TypeInt;
			break;
		case DataType.FloatType:
			text += "Float";
			datatype = EnumValueType.TypeFloat;
			break;
		case DataType.StringType:
			text += "String";
			datatype = EnumValueType.TypeString;
			break;
		case DataType.ByteType:
			text += "Bytes";
			datatype = EnumValueType.TypeByte;
			break;
		}
		return text;
	}
}
