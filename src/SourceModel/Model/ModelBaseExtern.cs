using System.Runtime.CompilerServices;

namespace SunEyeVision.SourceModel.Model;

public static class ModelBaseExtern
{
	public static bool SetProperty<T>(this ModelBase modelBasem, ref T storage, T value, [CallerMemberName] string propertyName = null)
	{
		if (object.Equals(storage, value))
		{
			return false;
		}
		storage = value;
		modelBasem.OnPropertyChanged(propertyName);
		return true;
	}
}
