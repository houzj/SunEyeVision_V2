using System;
using System.Collections;

namespace SunEyeVision.SourceModel.Model;

public class VmConstantIO : VmIO
{
	public override IEnumerable Value
	{
		get
		{
			return TypeName switch
			{
				"int" => (IEnumerable)new int[1] { Convert.ToInt32(name) }, 
				"float" => new float[1] { Convert.ToSingle(name) }, 
				"string" => new string[1] { name }, 
				"byte" => new byte[1] { Convert.ToByte(name) }, 
				"double" => new double[1] { (int)Convert.ToByte(name) }, 
				_ => null, 
			};
		}
		set
		{
		}
	}
}
