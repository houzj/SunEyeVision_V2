using System;
using System.Reflection;
using Script.Algorithm;

namespace Script.Support;

public class HikScriptSupport : BaseScriptSupport
{
	public static MyAlgorithm Algorithm = new MyAlgorithm();

	public override bool StartAppdomain(string outputAssembly, int nModuleid, Assembly scriptAssembly)
	{
		try
		{
			objSetup = new AppDomainSetup();
			objSetup.LoaderOptimization = LoaderOptimization.MultiDomain;
			objSetup.ApplicationBase = AppDomain.CurrentDomain.BaseDirectory;
			objAppDomain = AppDomain.CreateDomain("myAppdomain", null, objSetup);
			objRemoteLoader = (RemoteLoaderFactory)objAppDomain.CreateInstance(Assembly.GetExecutingAssembly().GetName().FullName, typeof(RemoteLoaderFactory).FullName).Unwrap();
			if (objRemoteLoader != null)
			{
				bool flag = objRemoteLoader.CreateInstanceFromByte(outputAssembly, "UserScript", null);
				if (flag)
				{
					objAppDomain.SetData("MyAlgorithm", Algorithm);
					objRemoteLoader.SetObjData();
				}
				return flag;
			}
			LogHelper.Error("StartAppdomain error: CreateInstance failed", nModuleid);
			return false;
		}
		catch (Exception ex)
		{
			LogHelper.Error("StartAppdomain is exception:" + ex.ToString(), nModuleid);
			return false;
		}
	}
}
