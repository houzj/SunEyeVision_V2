using Script.Algorithm;

namespace Script.Methods;

public interface ISetData
{
	int SetHandle(long input, long output);

	void SetAlgorithm(IAlgorithm algorithm);

	void SetAlgorithmData(string key, object objData);

	void Clear();
}
