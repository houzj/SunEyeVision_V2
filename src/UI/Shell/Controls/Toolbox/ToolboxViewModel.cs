using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using SunEyeVision.Plugin.Infrastructure.Managers.Plugin;
using SunEyeVision.UI.Core;

namespace SunEyeVision.UI.Shell.Controls.Toolbox;

/// <summary>只展示当前正式载荷已经准入的工具；历史目录条目不再生成不可用占位项。</summary>
public sealed class ToolboxViewModel : ViewModelBase
{
    private readonly ToolDirectoryCatalog? _directory;
    private readonly ToolboxDisplayCatalog _catalog;
    private readonly DesktopToolAdmission _admission;
    private bool _compact = true, _popup;
    private string? _selected;
    private string _status = string.Empty;
    public string StatusMessage { get => _status; private set => SetProperty(ref _status, value); }
    public ObservableCollection<ToolCategory> Categories { get; } = new();
    public int AvailableToolCount => _admission.IsCurrent ? _admission.Directory.ToolIds.Count : 0;
    public ObservableCollection<ToolItem> AllTools => new(Categories.SelectMany(c => BuildCategory(c.Name, true)));
    public ObservableCollection<ToolItem> SelectedCategoryTools { get; } = new();
    public bool IsCompactMode
    {
        get => _compact;
        set { if (SetProperty(ref _compact, value)) { ClosePopup(); OnPropertyChanged(nameof(PreferredWidth)); OnPropertyChanged(nameof(DisplayModeIcon)); OnPropertyChanged(nameof(DisplayModeTooltip)); } }
    }
    public double PreferredWidth => IsCompactMode ? 52 : 230;
    public string DisplayModeIcon => IsCompactMode ? "»" : "«";
    public string DisplayModeTooltip => IsCompactMode ? "展开工具箱" : "收起工具箱";
    public bool IsCompactModePopupOpen { get => _popup; set => SetProperty(ref _popup, value); }
    public string? SelectedCategory
    {
        get => _selected;
        set
        {
            if (!SetProperty(ref _selected, value) && value == null) return;
            SelectedCategoryTools.Clear();
            var category = Categories.FirstOrDefault(c => c.Name == value);
            if (category != null) LoadCategory(category);
            foreach (var c in Categories) c.IsSelected = c.Name == value;
            IsCompactModePopupOpen = IsCompactMode && category != null;
        }
    }
    public ICommand ToggleDisplayModeCommand { get; }
    public ToolboxViewModel(DesktopToolAdmission admission)
    {
        _admission = admission ?? throw new ArgumentNullException(nameof(admission));
        _directory = admission.Directory;
        _catalog = ToolboxDisplayCatalog.Load();
        ToggleDisplayModeCommand = new RelayCommand(() => IsCompactMode = !IsCompactMode);
        foreach (var g in _catalog.Groups)
        {
            var c = new ToolCategory(g.Name, g.Icon, g.Name, 0, false) { HoverIcon = g.HoverIcon };
            c.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(ToolCategory.IsExpanded) && c.IsExpanded) LoadCategory(c); };
            Categories.Add(c);
            c.ToolCount = BuildCategory(c.Name, true).Count();
        }
    }
    /// <summary>分类默认排列，用于“通用方案”恢复原序（首次应用时快照，之后不再变化）。</summary>
    private readonly List<ToolCategory> _defaultOrder = new();

    /// <summary>
    /// 应用引导页选择的工具箱优先分类（对应原厂 ToolBoxData.ChangePriorityByInfo）：
    /// 目标分类排到最前；传 null 或空表示恢复默认顺序。
    /// </summary>
    public void ApplyPriorityPreset(string? categoryName)
    {
        if (Categories.Count == 0) return;
        if (_defaultOrder.Count == 0) _defaultOrder.AddRange(Categories);
        var ordered = _defaultOrder.Where(Categories.Contains).ToList();
        if (categoryName is { Length: > 0 })
        {
            var primary = Categories.FirstOrDefault(c => string.Equals(c.Name, categoryName, StringComparison.Ordinal));
            if (primary is not null)
            {
                ordered.Remove(primary);
                ordered.Insert(0, primary);
            }
        }
        for (var i = 0; i < ordered.Count; i++)
        {
            var index = Categories.IndexOf(ordered[i]);
            if (index != i) Categories.Move(index, i);
        }
    }
    public IReadOnlyList<ToolItem> GetCategoryTools(string name)
    {
        var category = Categories.FirstOrDefault(c => c.Name == name);
        if (category == null) return Array.Empty<ToolItem>();
        LoadCategory(category);
        return category.Tools?.ToArray() ?? Array.Empty<ToolItem>();
    }
    private void LoadCategory(ToolCategory category)
    {
        try { category.Tools = new ObservableCollection<ToolItem>(BuildCategory(category.Name, true)); StatusMessage = string.Empty; }
        catch (Exception ex) { category.Tools = new(); StatusMessage = "分类读取失败：" + ex.Message; }
        if (SelectedCategory == category.Name)
        {
            SelectedCategoryTools.Clear();
            foreach (var item in category.Tools) SelectedCategoryTools.Add(item);
        }
    }
    private IEnumerable<ToolItem> BuildCategory(string name, bool load)
    {
        var verified = _catalog.Entries.Where(e => e.MappingVerified && e.ToolId != null).Select(e => e.ToolId!).ToHashSet(StringComparer.Ordinal);
        foreach (var entry in _catalog.Entries.Where(e => e.Category == name))
        {
            var id = entry.ToolId ?? "catalog:" + entry.Id;
            var runtime = entry.MappingVerified && entry.ToolId != null ? _directory?.Find(entry.ToolId) : null;
            var error = !entry.MappingVerified ? (entry.ToolId == null ? "尚未实现" : "工具映射尚未核实") :
                _directory == null ? "运行目录不可用" : runtime == null ? "工具未部署或未准入" :
                runtime.Category != entry.Category ? "部署分类与已核实映射不一致" : null;
            if (error == null && load) error = CheckRuntime(runtime!);
            // 原厂工具箱列出目录里的全部模块，未就绪的置灰并标注原因；
            // 直接把未就绪条目丢弃会让用户看不到"原件有这个工具、我方还没实现"。
            if (error != null)
            {
                yield return new ToolItem(entry.Name, entry.Category, "generic", entry.Name, id)
                { CatalogIcon = entry.Icon, IsAvailable = false, LoadError = error };
                continue;
            }
            yield return new ToolItem(entry.Name, entry.Category, "generic", entry.Name, id)
            { CatalogIcon = entry.Icon, IsAvailable = true, LoadError = null,
              AvailabilityProbe = error == null && runtime != null ? () => CheckRuntime(runtime) == null : null,
              NodeIconKey = error == null && runtime != null ? () => CheckRuntime(runtime) == null ? _admission.Runtime.GetCatalog(runtime.Id)?.IconKey : null : null,
              NodeDisplayTypeProbe = error == null && runtime != null ? () => CheckRuntime(runtime) == null ? _admission.Runtime.GetCatalog(runtime.Id)?.NodeDisplayType : null : null };
        }
        if (_directory == null) yield break;
        foreach (var runtime in _directory.GetCategory(name).Where(t => !verified.Contains(t.Id)))
        {
            var error = load ? CheckRuntime(runtime) : "等待加载";
            if (error != null) continue;
            yield return new ToolItem(runtime.DisplayName + "（已部署，未匹配目录）", runtime.Category, runtime.Icon, runtime.Description, runtime.Id)
            { IsAvailable = true, LoadError = null,
              AvailabilityProbe = error == null ? () => CheckRuntime(runtime) == null : null,
              NodeIconKey = error == null ? () => CheckRuntime(runtime) == null ? _admission.Runtime.GetCatalog(runtime.Id)?.IconKey : null : null,
              NodeDisplayTypeProbe = error == null && runtime != null ? () => CheckRuntime(runtime) == null ? _admission.Runtime.GetCatalog(runtime.Id)?.NodeDisplayType : null : null };
        }
    }
    private string? CheckRuntime(DirectoryTool runtime)
    {
        try
        {
            if (!_admission.IsCurrent || !ReferenceEquals(_directory?.Find(runtime.Id), runtime)) return "运行目录已变化，请重新打开工具箱";
            var metadata = _admission.Runtime.GetCatalog(runtime.Id);
            if (!_admission.Runtime.Contains(runtime.Id)) return "工具运行组件未准入";
            return metadata == null || metadata.Category != runtime.Category ? "工具未成功注册" : null;
        }
        catch (Exception error) { return "工具加载失败：" + error.Message; }
    }
    public void ClosePopup() { IsCompactModePopupOpen = false; SelectedCategory = null; }
}
