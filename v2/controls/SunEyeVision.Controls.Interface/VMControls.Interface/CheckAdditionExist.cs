using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;

namespace SunEyeVision.Controls.Interface;

public class CheckAdditionExist
{
	public static bool IsExistAddition;

	static CheckAdditionExist()
	{
		IsExistAddition = false;
		string text = ConfigurationManager.AppSettings["AdditionPath"];
		if (!string.IsNullOrEmpty(text))
		{
			string text2 = AppDomain.CurrentDomain.BaseDirectory + text;
			if (File.Exists(text2))
			{
				Assembly assembly = Assembly.LoadFrom(text2);
				Type typeto = assembly.GetTypes().FirstOrDefault((Type c) => c.GetInterfaces().Contains(typeof(IAdditionService)));
				Ioc.Set(typeof(IAdditionService), typeto);
				IsExistAddition = true;
			}
		}
		else
		{
			IsExistAddition = false;
		}
	}
}
