namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// Combines two extension servers using a logical AND.
/// </summary>
public sealed class LogicalAndExtensionServer<A, B> : DefaultExtensionServer where A : ExtensionServer where B : ExtensionServer
{
	private ExtensionServer _a;

	private ExtensionServer _b;

	/// <summary />
	protected override void OnInitialized()
	{
		base.OnInitialized();
		_a = Context.Services.ExtensionManager.GetExtensionServer(new ExtensionServerAttribute(typeof(A)));
		_b = Context.Services.ExtensionManager.GetExtensionServer(new ExtensionServerAttribute(typeof(B)));
		_a.ShouldApplyExtensionsInvalidated += OnShouldApplyExtensionsInvalidated;
		_b.ShouldApplyExtensionsInvalidated += OnShouldApplyExtensionsInvalidated;
	}

	private void OnShouldApplyExtensionsInvalidated(object sender, DesignItemCollectionEventArgs e)
	{
		ReapplyExtensions(e.Items);
	}

	/// <summary />
	public override bool ShouldApplyExtensions(DesignItem extendedItem)
	{
		return _a.ShouldApplyExtensions(extendedItem) && _b.ShouldApplyExtensions(extendedItem);
	}
}
