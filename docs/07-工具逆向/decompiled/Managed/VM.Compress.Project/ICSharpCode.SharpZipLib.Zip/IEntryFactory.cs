using ICSharpCode.SharpZipLib.Core;

namespace ICSharpCode.SharpZipLib.Zip;

public interface IEntryFactory
{
	INameTransform NameTransform { get; set; }

	ZipEntry MakeFileEntry(string fileName);

	ZipEntry MakeDirectoryEntry(string directoryName);
}
