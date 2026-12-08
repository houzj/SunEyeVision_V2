using System.Collections.Generic;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 逻辑运算数据行（原厂 AndDynamicIO，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/AndModuleControl/Apps.XmlParser.ParamTab/AndDynamicIO.cs）。
/// 每行绑定一个 int/float 动态输入（AndInput{序号}）。
/// </summary>
public class AndDynamicIO : DynamicIO
{
	public string DisplayIndex;

	public List<string> SelectValueBasicTypes => new List<string> { "int", "float" };

	public string DisplayIndexA
	{
		get => DisplayIndex;
		set
		{
			if (DisplayIndex != value)
			{
				DisplayIndex = value;
				OnPropertyChanged("DisplayIndexA");
			}
		}
	}

	public override int SetParamUnit()
	{
		// 行变化后整表回写 AndText（原厂 AndDynamicIO.SetParamUnit）。
		(GetParentNode() as AndModuleDynamicIO)?.WriteAndText();
		return 0;
	}
}
