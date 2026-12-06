namespace ICSharpCode.WpfDesign.Designer.Services;

public interface ITransactionItem : IUndoAction
{
	void Do();

	void Undo();

	bool MergeWith(ITransactionItem other);
}
