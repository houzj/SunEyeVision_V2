using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SunEyeVision.Plugin.Contracts.ParameterDeclarations;

/// <summary>
/// 把原厂声明资产（AlgorithmTab + 公共组）编译成参数页契约：
/// 解析、组展开、默认值收集与编译一次完成，工具只提供资产与语言解析器。
/// 对应原厂「模块给数据、平台装配」的分工，工具不再各自重复这套编排。
/// </summary>
public static class ParameterPageCompiler
{
    public static CompiledParameterPage Compile(
        Stream algorithmTab,
        string algorithmTabSource,
        Stream groups,
        string groupSource,
        ParameterLocalization? localization=null)
    {
        ArgumentNullException.ThrowIfNull(algorithmTab);
        ArgumentNullException.ThrowIfNull(groups);
        ArgumentException.ThrowIfNullOrWhiteSpace(algorithmTabSource);
        ArgumentException.ThrowIfNullOrWhiteSpace(groupSource);

        var file=ParameterDeclarationParser.Parse(algorithmTab,algorithmTabSource);
        var catalog=ParameterDeclarationParser.ParseGroups(groups,groupSource);
        var expanded=ParameterGroupLibrary.Expand(file,catalog);
        return ParameterDeclarationCompiler.Compile(expanded,localization,Defaults(expanded));
    }

    /// <summary>
    /// 原厂把默认值写在每个控件的 <c>DefaultValue</c>/<c>CurValue</c> 上，
    /// 编译器要求单独传入，因此从同一份声明里收集；区间容器取两端子项。
    /// </summary>
    public static IReadOnlyDictionary<string,string?> Defaults(ParameterDeclarationFile file)
    {
        ArgumentNullException.ThrowIfNull(file);
        var values=new Dictionary<string,string?>(StringComparer.Ordinal);
        void Walk(IEnumerable<ParameterDeclarationElement> elements)
        {
            foreach(var element in elements)
                switch(element)
                {
                    case NumberDeclarationElement number: values[number.Name]=number.DefaultValue??number.CurValue; break;
                    case BooleanDeclarationElement boolean: values[boolean.Name]=boolean.DefaultValue??boolean.CurValue; break;
                    case EnumerationDeclarationElement enumeration: values[enumeration.Name]=enumeration.DefaultValue??enumeration.CurValue; break;
                    case SelectorDeclarationElement selector: values[selector.Name]=selector.DefaultValue??selector.CurValue; break;
                    case RangeDeclarationElement range: Walk(range.Bounds); break;
                    case CategoryDeclarationElement category: Walk(category.Elements); break;
                }
        }
        foreach(var tab in file.Tabs)
            foreach(var category in tab.Categories)
                Walk(category.Elements);
        return values;
    }
}
