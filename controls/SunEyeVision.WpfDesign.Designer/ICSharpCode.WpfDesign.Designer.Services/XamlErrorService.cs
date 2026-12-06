using System.Collections.ObjectModel;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.Services;

public class XamlErrorService : IXamlErrorSink
{
	public ObservableCollection<XamlError> Errors { get; private set; }

	public XamlErrorService()
	{
		Errors = new ObservableCollection<XamlError>();
	}

	public void ReportError(string message, int line, int column)
	{
		Errors.Add(new XamlError
		{
			Message = message,
			Line = line,
			Column = column
		});
	}
}
