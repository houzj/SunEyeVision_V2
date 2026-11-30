using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.Shell.Shell;

public static class ShellKnownFolders
{
	public static ShellKnownFolder ApplicationData => ShellKnownFolderFactory.FromCanonicalName("AppData");

	public static ShellKnownFolder Computer => ShellKnownFolderFactory.FromCanonicalName("MyComputerFolder");

	public static ShellKnownFolder Desktop => ShellKnownFolderFactory.FromCanonicalName("Desktop");

	public static ShellKnownFolder Documents => Personal;

	public static ShellKnownFolder Downloads => ShellKnownFolderFactory.FromCanonicalName("Downloads");

	public static ShellKnownFolder Favorites => ShellKnownFolderFactory.FromCanonicalName("Favorites");

	public static ShellKnownFolder Games => ShellKnownFolderFactory.FromCanonicalName("Games");

	public static ShellKnownFolder GameTasks => ShellKnownFolderFactory.FromCanonicalName("GameTasks");

	public static ShellKnownFolder HomeGroup => ShellKnownFolderFactory.FromCanonicalName("HomeGroupFolder");

	public static ShellKnownFolder HomeGroupCurrentUser => ShellKnownFolderFactory.FromCanonicalName("HomeGroupCurrentUserFolder");

	public static ShellKnownFolder Libraries => ShellKnownFolderFactory.FromCanonicalName("Libraries");

	public static ShellKnownFolder Links => ShellKnownFolderFactory.FromCanonicalName("Links");

	public static ShellKnownFolder LocalApplicationData => ShellKnownFolderFactory.FromCanonicalName("Local AppData");

	public static ShellKnownFolder Music => ShellKnownFolderFactory.FromCanonicalName("My Music");

	public static ShellKnownFolder Network => ShellKnownFolderFactory.FromCanonicalName("NetworkPlacesFolder");

	public static ShellKnownFolder NetworkSortcuts => ShellKnownFolderFactory.FromCanonicalName("NetHood");

	public static ShellKnownFolder OneDrive => ShellKnownFolderFactory.FromCanonicalName("OneDrive");

	public static ShellKnownFolder OneDriveCameraRoll => ShellKnownFolderFactory.FromCanonicalName("SkyDriveCameraRoll");

	public static ShellKnownFolder OneDriveDocuments => ShellKnownFolderFactory.FromCanonicalName("SkyDriveDocuments");

	public static ShellKnownFolder OneDrivePictures => ShellKnownFolderFactory.FromCanonicalName("SkyDrivePictures");

	public static ShellKnownFolder Personal => ShellKnownFolderFactory.FromCanonicalName("Personal");

	public static ShellKnownFolder Pictures => ShellKnownFolderFactory.FromCanonicalName("My Pictures");

	public static ShellKnownFolder Playlists => ShellKnownFolderFactory.FromCanonicalName("Playlists");

	public static ShellKnownFolder Printers => ShellKnownFolderFactory.FromCanonicalName("PrintersFolder");

	public static ShellKnownFolder Profile => ShellKnownFolderFactory.FromCanonicalName("Profile");

	public static ShellKnownFolder ProgramData => ShellKnownFolderFactory.FromCanonicalName("Common AppData");

	public static ShellKnownFolder Programs => ShellKnownFolderFactory.FromCanonicalName("Programs");

	public static ShellKnownFolder Public => ShellKnownFolderFactory.FromCanonicalName("Public");

	public static ShellKnownFolder PublicDesktop => ShellKnownFolderFactory.FromCanonicalName("Common Desktop");

	public static ShellKnownFolder PublicDocuments => ShellKnownFolderFactory.FromCanonicalName("Common Documents");

	public static ShellKnownFolder PublicDownloads => ShellKnownFolderFactory.FromCanonicalName("CommonDownloads");

	public static ShellKnownFolder PublicGameTasks => ShellKnownFolderFactory.FromCanonicalName("PublicGameTasks");

	public static ShellKnownFolder PublicLibraries => ShellKnownFolderFactory.FromCanonicalName("PublicLibraries");

	public static ShellKnownFolder PublicMusic => ShellKnownFolderFactory.FromCanonicalName("CommonMusic");

	public static ShellKnownFolder PublicPictures => ShellKnownFolderFactory.FromCanonicalName("CommonPictures");

	public static ShellKnownFolder PublicVideos => ShellKnownFolderFactory.FromCanonicalName("CommonVideo");

	public static ShellKnownFolder RecycleBin => ShellKnownFolderFactory.FromCanonicalName("RecycleBinFolder");

	public static ShellKnownFolder SavedGames => ShellKnownFolderFactory.FromCanonicalName("SavedGames");

	public static ShellKnownFolder Searches => ShellKnownFolderFactory.FromCanonicalName("Searches");

	public static ShellKnownFolder SearchHistory => ShellKnownFolderFactory.FromCanonicalName("SearchHistoryFolder");

	public static ShellKnownFolder SearchHome => ShellKnownFolderFactory.FromCanonicalName("SearchHomeFolder");

	public static ShellKnownFolder SendTo => ShellKnownFolderFactory.FromCanonicalName("SendTo");

	public static ShellKnownFolder Startup => ShellKnownFolderFactory.FromCanonicalName("Startup");

	public static ShellKnownFolder UserProfiles => ShellKnownFolderFactory.FromCanonicalName("UserProfiles");

	public static ShellKnownFolder UserProfile => ShellKnownFolderFactory.FromCanonicalName("UsersFilesFolder");

	public static ShellKnownFolder Videos => ShellKnownFolderFactory.FromCanonicalName("My Video");

	public static IEnumerable<ShellKnownFolder> EnumerateKnownFolders()
	{
		return ShellKnownFolderFactory.GetAllFolders();
	}
}
