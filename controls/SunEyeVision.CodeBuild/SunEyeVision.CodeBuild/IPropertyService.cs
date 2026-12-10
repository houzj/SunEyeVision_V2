using System.ComponentModel;
using SunEyeVision.CodeBuild.Define;

namespace SunEyeVision.CodeBuild;

[SDService("SD.PropertyService")]
public interface IPropertyService : INotifyPropertyChanged
{
	DirectoryName ConfigDirectory { get; }

	DirectoryName DataDirectory { get; }

	Properties MainPropertiesContainer { get; }

	T Get<T>(string key, T defaultValue);

	Properties NestedProperties(string key);

	void Set<T>(string key, T value);

	void Save();

	Properties LoadExtraProperties(string key);

	void SaveExtraProperties(string key, Properties p);
}
