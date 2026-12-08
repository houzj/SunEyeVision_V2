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
/// 分支「分支参数」页（原厂 ListParam，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/BranchModule_STDControl/Apps.XmlParser.ParamTab/ListParam.cs）。
///
/// 行 = 后置模块 ID + 条件输入值；整表写成参数 ModuleInfoList = "{模块ID}#{条件输入值}$" 重复
/// （ListParam.List2Str，ListParam.cs:140-164；读取为 Str2List，:109-138）。
/// 索引方式（按值/按位）由同页 RadioSelecter_Branch 写入参数 IndexUserSet，本类不重复落库。
/// 执行侧消费见 tools/SunEyeVision.Tool.BranchModule_STD/BranchRouteLogic.cs。
/// </summary>
public class ListParam : NameValueItem
{
	private ObservableCollection<BranchRouteItem> _routes;

	private DelegateCommand _addRouteCommand;

	public ObservableCollection<BranchRouteItem> Routes
	{
		get
		{
			if (_routes == null)
			{
				_routes = new ObservableCollection<BranchRouteItem>();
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

	/// <summary>选中的后置模块 ID（参数页下拉用；原厂从 GetNextModuleList 取，见 BranchModule_STDTool.cs:31）。</summary>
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

	/// <summary>整表写回 ModuleInfoList（空表写空串，与原厂 List2Str 一致）。</summary>
	public override int SetParamUnit()
	{
		SevModule module = GetSevModule();
		if (module == null)
		{
			return 0;
		}
		StringBuilder builder = new StringBuilder();
		int index = 0;
		foreach (BranchRouteItem route in Routes)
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
			if (parts.Length < 2)
			{
				continue;
			}
			BranchRouteItem route = new BranchRouteItem
			{
				ModuleId = parts[0],
				IndexValue = parts[1]
			};
			route.SetParentNode(this);
			Routes.Add(route);
		}
		MyItemState = ItemState.Normal;
	}

	public void RemoveRoute(BranchRouteItem route)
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
			// 原厂 SpModuleCheck 限制后置模块数 >= 32 即拒绝（BranchModule_STDTool.cs:21），参数页同口径。
			throw new InvalidOperationException("分支最多配置 32 条路线");
		}
		BranchRouteItem route = new BranchRouteItem
		{
			ModuleId = string.Empty,
			IndexValue = "0"
		};
		route.SetParentNode(this);
		Routes.Add(route);
	}
}
