using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.Xml;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer.Services;

namespace SunEyeVision.FrontendUI.Design.UnReDo;

internal sealed class PropertyChangeAction : ITransactionItem, IUndoAction
{
	private readonly object _newValue;

	private readonly object _oldValue;

	private readonly DesignItem _di;

	private readonly string _strPropertyName;

	public ICollection<DesignItem> AffectedElements => new DesignItem[1] { _di };

	public string Title => "Change Property";

	public PropertyChangeAction(DesignItem di, string strPropertyName, object oldValue, object newValue)
	{
		_di = di;
		_newValue = ((newValue is BaseNode baseNode) ? baseNode.Clone() : newValue);
		_oldValue = ((oldValue is BaseNode baseNode2) ? baseNode2.Clone() : oldValue);
		_strPropertyName = strPropertyName;
	}

	public void Do()
	{
		DesignItem di = _di;
		if (((di != null) ? di.View : null) != null)
		{
			DesignItem di2 = _di;
			if (di2 != null)
			{
				di2.View.SetPropertyValueByName(_strPropertyName, _newValue);
			}
		}
	}

	public void Undo()
	{
		DesignItem di = _di;
		if (((di != null) ? di.View : null) != null)
		{
			DesignItem di2 = _di;
			if (di2 != null)
			{
				di2.View.SetPropertyValueByName(_strPropertyName, _oldValue);
			}
		}
	}

	public bool MergeWith(ITransactionItem other)
	{
		return false;
	}
}
