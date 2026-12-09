namespace SunEyeVision.CodeBuild;

public static class AddInTree
{
	public static AddInTreeNode GetTreeNode(string path, bool throwOnNotFound = true)
	{
		return ServiceSingleton.GetRequiredService<IAddInTree>().GetTreeNode(path, throwOnNotFound);
	}
}
