using SunEyeVision.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 分支字符「分支参数」页（原厂 ListParamStr，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/BranchStringCpmLControl/Apps.XmlParser.ParamTab/ListParamStr.cs）。
///
/// 行 = 后置模块 ID + 条件字符 + 调试模式；整表写成参数 ModuleInfoList = "{模块ID}#{条件字符}#{0|1}$" 重复
/// （ListParamStr.List2Str，ListParamStr.cs:123-140）。
/// 执行侧消费见 tools/SunEyeVision.Tool.BranchStringCpmL/BranchStringRouteLogic.cs。
/// </summary>
public class ListParamStr : NameValueItem
{
	private ObservableCollection<BranchStringRouteItem> _routes;

	private DelegateCommand _addRouteCommand;

	public ObservableCollection<BranchStringRouteItem> Routes
	{
		get
		{
			if (_routes == null)
			{
				_routes = new ObservableCollection<BranchStringRouteItem>();
			}
			return _routes;
		}
		set
		{
			if (_routes != value)
			{
				_routes = value;
				OnPropertyChanged("Routes");
			}
		}
	}

	public ICommand AddRouteCommand => _addRouteCommand ?? (_addRouteCommand = new DelegateCommand(AddRoute));

	public override void InniterBusiness()
	{
		base.InniterBusiness();
		GetParam();
	}

	public List<string> ModuleIdChoices
	{
		get
		{
			List<string> ids = new List<string>();
			SevModule module = GetSevModule();
			if (module == null)
			{
				return ids;
			}
			System.Collections.IList next = module.GetNextModules();
			if (next == null)
			{
				return ids;
			}
			foreach (object item in next)
			{
				if (item is SevModule nextModule)
				{
					ids.Add(nextModule.ID.ToString(CultureInfo.InvariantCulture));
				}
			}
			return ids;
		}
	}

	public override int SetParamUnit()
	{
		SevModule module = GetSevModule();
		if (module == null)
		{
			return 0;
		}
		StringBuilder builder = new StringBuilder();
		int index = 0;
		foreach (BranchStringRouteItem route in Routes)
		{
			index++;
			route.DisplayIndex = index.ToString(CultureInfo.InvariantCulture);
			if (string.IsNullOrWhiteSpace(route.ModuleId))
			{
				continue;
			}
			builder.Append(route.ToParamSegment());
			builder.Append('$');
		}
		module.Params[Name ?? "ModuleInfoList"] = builder.ToString();
		MyItemState = ItemState.Normal;
		return 0;
	}

	public void GetParam()
	{
		Routes.Clear();
		SevModule module = GetSevModule();
		if (module == null)
		{
			return;
		}
		string text;
		try
		{
			text = module.Params[Name ?? "ModuleInfoList"] as string ?? string.Empty;
		}
		catch (Exception)
		{
			text = string.Empty;
		}
		foreach (string segment in text.Split('$'))
		{
			if (segment.Length == 0)
			{
				continue;
			}
			string[] parts = segment.Split('#');
			if (parts.Length < 3)
			{
				continue;
			}
			BranchStringRouteItem route = new BranchStringRouteItem
			{
				ModuleId = parts[0],
				InputValue = parts[1],
				DebugMode = parts[2] == "1"
			};
			route.SetParentNode(this);
			Routes.Add(route);
		}
		MyItemState = ItemState.Normal;
	}

	public void RemoveRoute(BranchStringRouteItem route)
	{
		if (route == null || !Routes.Remove(route))
		{
			return;
		}
		SetParamUnit();
	}

	private void AddRoute()
	{
		if (Routes.Count >= 32)
		{
			throw new InvalidOperationException("分支字符最多配置 32 条路线");
		}
		BranchStringRouteItem route = new BranchStringRouteItem
		{
			ModuleId = string.Empty,
			InputValue = string.Empty,
			DebugMode = false
		};
		route.SetParentNode(this);
		Routes.Add(route);
	}
}
