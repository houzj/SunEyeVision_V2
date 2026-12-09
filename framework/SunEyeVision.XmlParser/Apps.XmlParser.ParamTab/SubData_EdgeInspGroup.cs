namespace SunEyeVision.XmlParser.ParamTab;

public class SubData_EdgeInspGroup : SubData
{
	private bool _IsOpenDetail;

	private Tab _SourceTab;

	public SubModuleInfo info { get; set; }

	public bool IsOpenDetail
	{
		get
		{
			return _IsOpenDetail;
		}
		set
		{
			if (_IsOpenDetail != value)
			{
				_IsOpenDetail = value;
				OnPropertyChanged("IsOpenDetail");
			}
		}
	}

	public Tab SourceTab
	{
		get
		{
			return _SourceTab;
		}
		set
		{
			if (_SourceTab != value)
			{
				if (value == null && _SourceTab != null)
				{
					_SourceTab.DoFinish();
				}
				_SourceTab = value;
				OnPropertyChanged("SourceTab");
			}
		}
	}

	protected override void DeleteCommandCmdExecute()
	{
		base.DeleteCommandCmdExecute();
		// 行与列表控件解耦：AddList_EdgeInspGroup / AddList_ImageStitch 共用本行类型，
		// 命令与动态输入清理走 AddList 的虚方法（原先强转 AddList_EdgeInspGroup，图像拼接删行会空引用）。
		if (!(GetParentNode() is AddList addList))
		{
			return;
		}
		if (info?.AlgorithmRoot != null)
		{
			foreach (ROISelecter rOISelecter in info.AlgorithmRoot.ROISelecters)
			{
				rOISelecter.NormalizeROIList.Clear();
			}
		}
		if (addList.ApplyListCommand(AddListCommandValue.DeletePrefix + info.HashCode) == 0)
		{
			addList.RemoveListItemIo(info.HashCode);
		}
	}

	public void SetListSource(SubModuleInfo source, int index)
	{
		if (source == null)
		{
			SourceTab = null;
		}
		else if (source.AlgorithmItems != null && source.AlgorithmItems.Tabs != null)
		{
			if (source.AlgorithmItems.Tabs.Count > index)
			{
				SourceTab = source.AlgorithmItems.Tabs[index] as Tab;
			}
			else
			{
				SourceTab = null;
			}
		}
	}
}
