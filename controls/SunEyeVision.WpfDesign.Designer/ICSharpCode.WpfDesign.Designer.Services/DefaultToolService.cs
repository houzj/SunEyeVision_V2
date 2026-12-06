using System;
using System.Windows.Media;

namespace ICSharpCode.WpfDesign.Designer.Services;

internal sealed class DefaultToolService : IToolService, IDisposable
{
	private ITool _currentTool;

	private IDesignPanel _designPanel;

	public HitTestFilterCallback DesignPanelHitTestFilterCallback
	{
		set
		{
			_designPanel.CustomHitTestFilterBehavior = value;
		}
	}

	public ITool PointerTool => ICSharpCode.WpfDesign.Designer.Services.PointerTool.Instance;

	public ITool CurrentTool
	{
		get
		{
			return _currentTool;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (_currentTool != value)
			{
				if (_designPanel != null)
				{
					_currentTool.Deactivate(_designPanel);
				}
				_currentTool = value;
				if (_designPanel != null)
				{
					_currentTool.Activate(_designPanel);
				}
				if (CurrentToolChanged != null)
				{
					CurrentToolChanged(this, EventArgs.Empty);
				}
			}
		}
	}

	public IDesignPanel DesignPanel => _designPanel;

	public event EventHandler CurrentToolChanged;

	public DefaultToolService(DesignContext context)
	{
		_currentTool = PointerTool;
		context.Services.RunWhenAvailable((IDesignPanel designPanel) =>
		{
			_designPanel = designPanel;
			_currentTool.Activate(designPanel);
		});
	}

	public void Dispose()
	{
		if (_designPanel != null)
		{
			_currentTool.Deactivate(_designPanel);
			_designPanel = null;
		}
	}
}
