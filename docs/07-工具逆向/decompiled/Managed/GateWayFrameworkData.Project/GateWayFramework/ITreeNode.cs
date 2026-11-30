namespace GateWayFramework;

public interface ITreeNode
{
	bool IsSelected { get; set; }

	bool IsExpanded { get; set; }

	ITreeNode Parent { get; set; }

	string NodeID { get; }
}
