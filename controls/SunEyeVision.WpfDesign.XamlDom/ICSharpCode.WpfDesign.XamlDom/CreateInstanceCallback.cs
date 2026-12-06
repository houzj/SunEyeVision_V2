using System;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Delegate used for XamlParserSettings.CreateInstanceCallback.
/// </summary>
public delegate object CreateInstanceCallback(Type type, object[] arguments);
