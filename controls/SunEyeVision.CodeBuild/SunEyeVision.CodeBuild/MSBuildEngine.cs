using System.Collections.Generic;
using System.IO;

namespace SunEyeVision.CodeBuild;

public sealed class MSBuildEngine : IMSBuildEngine
{
	private const string CompileTaskNamesPath = "/SharpDevelop/MSBuildEngine/CompileTaskNames";

	private const string AdditionalTargetFilesPath = "/SharpDevelop/MSBuildEngine/AdditionalTargetFiles";

	private const string AdditionalLoggersPath = "/SharpDevelop/MSBuildEngine/AdditionalLoggers";

	private const string LoggerFiltersPath = "/SharpDevelop/MSBuildEngine/LoggerFilters";

	private const string AdditionalPropertiesPath = "/SharpDevelop/MSBuildEngine/AdditionalProperties";

	public IEnumerable<KeyValuePair<string, string>> GlobalBuildProperties
	{
		get
		{
			yield return new KeyValuePair<string, string>("SharpDevelopBinPath", Path.GetDirectoryName(typeof(MSBuildEngine).Assembly.Location));
			yield return new KeyValuePair<string, string>("BuildingSolutionFile", "true");
			yield return new KeyValuePair<string, string>("BuildingInsideVisualStudio", "true");
			AddInTreeNode node = AddInTree.GetTreeNode("/SharpDevelop/MSBuildEngine/AdditionalProperties", throwOnNotFound: false);
			if (node == null)
			{
				yield break;
			}
			foreach (Codon codon in node.Codons)
			{
				object obj = node.BuildChildItem(codon, null);
				if (obj != null)
				{
					string value = obj.ToString();
					yield return new KeyValuePair<string, string>(codon.Id, value);
				}
			}
		}
	}
}
