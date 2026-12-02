using System;
using System.Collections.ObjectModel;
using System.Linq.Expressions;

namespace SunEyeVision.Controls.Interface;

public interface IBuilder
{
	ObservableCollection<IUnRedoActionOperation> Actions { get; set; }

	void BuildPart(IUnRedoActionOperation unRedoOperation);

	void BuildParams(object dispatcher, Expression<Action> recover);

	void BuildDispalyName(string displayName);

	void BuildInStack(bool isUndoStack);

	void BuildOperType(IRootParam param);
}
