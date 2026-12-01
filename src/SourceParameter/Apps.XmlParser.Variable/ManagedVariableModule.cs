using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.ExternalCall.Common;
using SunEyeVision.SourceCommon.PlatformSDKCS;
using SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;
using SunEyeVision.SourceModel.Model;

namespace SunEyeVision.SourceParameter.Variable;

/// <summary>
/// 托管实现的变量模块。
/// </summary>
/// <remarks>
/// 原件里 ID 13000 的变量模块由原厂插件 <c>GlobalVariableModuleCs.dll</c> 提供
/// （<c>ToolControl.xaml.cs:629</c> 以 <c>Assembly.LoadFile</c> 加载），本仓没有该插件，
/// 因此 <c>DecorateSource as IVarModule</c> 恒为 null，变量窗口无法取数。
/// 本类在托管内核 <see cref="PlatformKernel"/> 登记 13000 模块，向变量窗口提供与原件同名同义的
/// <see cref="IVarModule"/> 实现；变量表经内核参数（<c>VarCount</c>/<c>VarGroupInfo</c>/<c>GlobalValueList</c>）
/// 对外可见。原厂 <c>VariableManager</c> 写端的每个命令参数都在这里落地，协议以其写端源码为准：
/// <c>AddVar</c>（<c>IMVS_VARIABLE</c>，VariableManager.cs:949-975）、<c>ModifyVar</c>（<c>IMVS_MODIFY_VAR</c>，
/// :1137-1293/1420-1543/1774-1960）、<c>DeleteVar</c>（:1019）、<c>AddGroup</c>/<c>DeleteGroup</c>/
/// <c>ReNameGroup</c>/<c>VarGroupInfo</c>（:1636-1670、GlobalVariableDialog.SetVarGroupMsg:1908-1928）、
/// <c>GlobalScipt-&lt;变量名&gt;</c>（:1762-1771）；导入/导出命令见 <see cref="ExportCommandParam"/>。
/// 尚未实现的成员一律抛出 <see cref="NotSupportedException"/> 或返回原厂错误码，不返回默认值。
/// </remarks>
public sealed class ManagedVariableModule : VmModule, IVarModule
{
    /// <summary>原件全局变量模块 ID（<c>ToolControl.xaml.cs:72</c> <c>globalVarID = 13000</c>）。</summary>
    public const uint GlobalVariableModuleId = 13000u;

    /// <summary>原厂变量模块的导出命令参数名（<c>GlobalVariableModule.dll</c> 反编译，<c>GlobalValueExport.c</c>）。</summary>
    public const string ExportCommandParam = "GlobalValueExport";

    /// <summary>原厂变量模块的导入命令参数名（同上）。</summary>
    public const string ImportCommandParam = "GlobalValueImport";

    /// <summary>新增变量命令（<c>VariableManager.AddVar</c>，VariableManager.cs:975）。</summary>
    public const string AddVarCommandParam = "AddVar";

    /// <summary>修改变量命令（<c>VariableManager</c> 各 Modify* 方法）。</summary>
    public const string ModifyVarCommandParam = "ModifyVar";

    /// <summary>删除变量命令（<c>VariableManager.DeleteVar</c>，VariableManager.cs:1019）。</summary>
    public const string DeleteVarCommandParam = "DeleteVar";

    /// <summary>变量条数参数（<c>VariableManager.GetAllVar</c>，VariableManager.cs:1026）。</summary>
    public const string VarCountParam = "VarCount";

    /// <summary>分组清单参数，读取端按 '\v' 切分（VariableManager.cs:1556）。</summary>
    public const string VarGroupInfoParam = "VarGroupInfo";

    /// <summary>新增分组命令（VariableManager.cs:1642）。</summary>
    public const string AddGroupCommandParam = "AddGroup";

    /// <summary>删除分组命令（VariableManager.cs:1651）。</summary>
    public const string DeleteGroupCommandParam = "DeleteGroup";

    /// <summary>分组改名命令，值为 "旧名\v新名"（VariableManager.cs:1660）。</summary>
    public const string RenameGroupCommandParam = "ReNameGroup";

    /// <summary>变量值参数前缀，参数名为 前缀 + 变量名（VariableManager.cs:1769-1771）。</summary>
    public const string ScriptValueParamPrefix = "GlobalScipt-";

    private sealed class VariableEntry
    {
        public string Name = string.Empty;

        public string Type = "string";

        public string Value = string.Empty;

        public string Group = string.Empty;

        public string Remark = string.Empty;

        public string Guid = string.Empty;

        public int Index;

        public bool CommEnable;
    }

    private readonly object gate = new object();

    private readonly List<VariableEntry> entries = new List<VariableEntry>();

    private readonly List<string> groups = new List<string>();

    private bool reportEnable;

    public event EventHandler VarValueReportEvent;

    public ManagedVariableModule()
        : this(GlobalVariableModuleId)
    {
    }

    public ManagedVariableModule(uint moduleId)
    {
        ID = moduleId;
        PlatformKernel.RegisterModule(moduleId, HandleBinaryParam, HandleStringParam);
        SyncToKernel();
    }

    /// <summary>
    /// 处理二进制命令参数。载荷结构体里的指针只在调用期间有效（<c>ModuleManager.SetBinaryData</c>
    /// 调用返回后即释放），因此必须在本处理器内同步解引用。返回原厂错误码（0 成功）。
    /// </summary>
    private int HandleBinaryParam(string paramName, byte[] payload)
    {
        if (paramName == ExportCommandParam || paramName == ImportCommandParam)
        {
            return HandleImportExport(paramName, payload);
        }
        lock (gate)
        {
            if (paramName == AddVarCommandParam)
            {
                return HandleAddVar(payload);
            }
            if (paramName == ModifyVarCommandParam)
            {
                return HandleModifyVar(payload);
            }
            if (paramName != null && paramName.StartsWith(ScriptValueParamPrefix, StringComparison.Ordinal))
            {
                // 超过 256 字节的字符串值走二进制参数（VariableManager.cs:1771），载荷即 UTF-8 文本。
                return HandleSetValue(paramName.Substring(ScriptValueParamPrefix.Length), "string", payload == null ? null : StringUtil.UTF8GetString(payload), IntPtr.Zero, 0);
            }
        }
        return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
    }

    /// <summary>
    /// 处理字符串命令参数。返回原厂错误码（0 成功）；参数名不属于本模块命令时返回
    /// <c>IMVS_EC_MODULE_PARAM_NOT_SUPPORT</c>，不落回通用参数表。
    /// </summary>
    private int HandleStringParam(string paramName, string value)
    {
        lock (gate)
        {
            switch (paramName)
            {
                case DeleteVarCommandParam:
                    return HandleDeleteVar(value);
                case VarGroupInfoParam:
                    return HandleSetGroupInfo(value);
                case AddGroupCommandParam:
                    return HandleAddGroup(value);
                case DeleteGroupCommandParam:
                    return HandleDeleteGroup(value);
                case RenameGroupCommandParam:
                    return HandleRenameGroup(value);
            }
            if (paramName != null && paramName.StartsWith(ScriptValueParamPrefix, StringComparison.Ordinal))
            {
                return HandleSetValue(paramName.Substring(ScriptValueParamPrefix.Length), "string", value, IntPtr.Zero, 0);
            }
        }
        return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
    }

    /// <summary>
    /// 变量窗口关闭后注销内核登记。每次打开窗口都会新建一个变量模块实例，
    /// 不注销会让下一次打开因「模块已在托管内核登记」而失败。
    /// </summary>
    public void Close()
    {
        if (PlatformKernel.IsModuleRegistered(ID))
        {
            PlatformKernel.UnregisterModule(ID);
        }
    }

    private int HandleImportExport(string paramName, byte[] payload)
    {
        string path = payload == null ? string.Empty : StringUtil.UTF8GetString(payload);
        if (string.IsNullOrWhiteSpace(path))
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        path = path.TrimEnd('\0');

        if (paramName == ExportCommandParam)
        {
            GlobalVariableFile.Write(path, ID, GetVariables());
            return 0;
        }
        List<(string Name, string Type, string Value, string Group, string Remark)> imported = GlobalVariableFile.Read(path);
        SetVariables(imported);
        return 0;
    }

    private int HandleAddVar(byte[] payload)
    {
        int size = Marshal.SizeOf(typeof(VariableManager.IMVS_VARIABLE));
        if (payload == null || payload.Length != size)
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        VariableManager.IMVS_VARIABLE variable = ExternalCallHelper.BytesToStruct<VariableManager.IMVS_VARIABLE>(payload, 0, size);
        string name = StringUtil.UTF8GetString(variable.chszValueName);
        string type = StringUtil.UTF8GetString(variable.chszValueType);
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(type))
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        if (entries.Any((VariableEntry e) => string.Equals(e.Name, name, StringComparison.Ordinal)))
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        string group = StringUtil.UTF8GetString(variable.chsGroupInfo);
        entries.Add(new VariableEntry
        {
            Name = name,
            Type = type,
            Value = StringUtil.UTF8GetString(variable.chszValue),
            Group = group,
            Remark = StringUtil.UTF8GetString(variable.chszRemark),
            Guid = StringUtil.UTF8GetString(variable.chszGuid),
            Index = entries.Count,
            CommEnable = variable.bCommEnable
        });
        if (!string.IsNullOrEmpty(group) && !groups.Contains(group))
        {
            groups.Add(group);
        }
        SyncToKernel();
        return 0;
    }

    private int HandleDeleteVar(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        VariableEntry entry = entries.FirstOrDefault((VariableEntry e) => string.Equals(e.Name, name, StringComparison.Ordinal));
        if (entry == null)
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        entries.Remove(entry);
        Reindex();
        SyncToKernel();
        return 0;
    }

    private int HandleModifyVar(byte[] payload)
    {
        int size = Marshal.SizeOf(typeof(VariableManager.IMVS_MODIFY_VAR));
        if (payload == null || payload.Length != size)
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        VariableManager.IMVS_MODIFY_VAR modify = ExternalCallHelper.BytesToStruct<VariableManager.IMVS_MODIFY_VAR>(payload, 0, size);
        VariableEntry entry = entries.FirstOrDefault((VariableEntry e) => string.Equals(e.Name, StringUtil.UTF8GetString(modify.chszVarName), StringComparison.Ordinal));
        if (entry == null)
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        string changeValue = StringUtil.UTF8GetString(modify.chszChangeValue);
        switch (modify.enumAction)
        {
            case VariableManager.MODIFYACTION.VAR_NAME:
                if (string.IsNullOrEmpty(changeValue) || entries.Any((VariableEntry e) => e != entry && string.Equals(e.Name, changeValue, StringComparison.Ordinal)))
                {
                    return ImvsSdkDefine.IMVS_EC_PARAM;
                }
                entry.Name = changeValue;
                break;
            case VariableManager.MODIFYACTION.VAR_TYPE:
                if (string.IsNullOrEmpty(changeValue))
                {
                    return ImvsSdkDefine.IMVS_EC_PARAM;
                }
                entry.Type = changeValue;
                break;
            case VariableManager.MODIFYACTION.VAR_REMARK:
                entry.Remark = changeValue;
                break;
            case VariableManager.MODIFYACTION.VAR_COMMENABLE:
                entry.CommEnable = string.Equals(changeValue, "true", StringComparison.OrdinalIgnoreCase);
                break;
            case VariableManager.MODIFYACTION.VAR_VALUE:
                return HandleSetValue(entry.Name, changeValue, null, modify.pBinaryValue, (int)modify.nValueNum);
            case VariableManager.MODIFYACTION.VAR_INDEX:
            case VariableManager.MODIFYACTION.VAR_SETTOP:
                return HandleMove(entry, modify.enumAction == VariableManager.MODIFYACTION.VAR_SETTOP, changeValue);
            case VariableManager.MODIFYACTION.VAR_LINKMODULE:
            case VariableManager.MODIFYACTION.VAR_LINKMODULEBYPARAM:
                // 链接模块关系由内核绑定表（IMVS_SetModuleParamBinding / IMVS_GetBindGlobalVarParam）承载，
                // 变量条目本身不保存；本命令在模块侧无状态可改。
                return 0;
            default:
                return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
        }
        SyncToKernel();
        return 0;
    }

    /// <summary>
    /// 写变量值：<c>VAR_VALUE</c> 的 <c>chszChangeValue</c> 是类型标签，数值经 <c>pBinaryValue</c> 传入
    /// （VariableManager.cs:1774-1960）；<c>GlobalScipt-*</c> 以 <paramref name="directValue"/> 直接传字符串值。
    /// </summary>
    private int HandleSetValue(string varName, string typeTag, string directValue, IntPtr binaryValue, int valueNum)
    {
        VariableEntry entry = entries.FirstOrDefault((VariableEntry e) => string.Equals(e.Name, varName, StringComparison.Ordinal));
        if (entry == null)
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        string value;
        if (binaryValue == IntPtr.Zero)
        {
            if (directValue == null)
            {
                return ImvsSdkDefine.IMVS_EC_PARAM;
            }
            value = directValue;
        }
        else
        {
            if (valueNum < 1)
            {
                return ImvsSdkDefine.IMVS_EC_PARAM;
            }
            switch (typeTag)
            {
                case "int":
                    value = Marshal.ReadInt32(binaryValue).ToString();
                    break;
                case "float":
                    value = Marshal.PtrToStructure(binaryValue, typeof(float)).ToString();
                    break;
                case "string":
                    VariableManager.ByteDataArray first = ExternalCallHelper.IntPtr2Structures<VariableManager.ByteDataArray>(binaryValue, 1)[0];
                    byte[] bytes = new byte[first.nDataLen];
                    Marshal.Copy(first.pData, bytes, 0, bytes.Length);
                    value = StringUtil.UTF8GetString(bytes);
                    break;
                default:
                    // 字节/图像/子变量值不在标量变量模型内，显式拒绝而不是写入假值。
                    return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
            }
        }
        entry.Value = value;
        SyncToKernel();
        return 0;
    }

    private int HandleMove(VariableEntry entry, bool setTop, string changeValue)
    {
        int target;
        if (setTop)
        {
            // 置顶载荷为 "{起始序号}_{目标序号}"（VariableManager.cs:1540）。
            string[] parts = changeValue.Split('_');
            if (parts.Length != 2 || !int.TryParse(parts[0], out target))
            {
                return ImvsSdkDefine.IMVS_EC_PARAM;
            }
        }
        else if (!int.TryParse(changeValue, out target))
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        if (target < 0 || target >= entries.Count)
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        entries.Remove(entry);
        entries.Insert(target, entry);
        Reindex();
        SyncToKernel();
        return 0;
    }

    private int HandleSetGroupInfo(string value)
    {
        // 读取端按 '\v' 切分（VariableManager.cs:1556），窗口下发端按 '\r' 拼接
        // （GlobalVariableDialog.xaml.cs:1915）；原厂模块两种分隔都接受属推断项，这里按两种分隔都解析。
        groups.Clear();
        foreach (string group in value.Split('\v', '\r', '\n'))
        {
            if (!string.IsNullOrEmpty(group) && !groups.Contains(group))
            {
                groups.Add(group);
            }
        }
        SyncToKernel();
        return 0;
    }

    private int HandleAddGroup(string groupName)
    {
        if (string.IsNullOrEmpty(groupName))
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        if (!groups.Contains(groupName))
        {
            groups.Add(groupName);
        }
        SyncToKernel();
        return 0;
    }

    private int HandleDeleteGroup(string groupName)
    {
        if (string.IsNullOrEmpty(groupName))
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        groups.Remove(groupName);
        SyncToKernel();
        return 0;
    }

    private int HandleRenameGroup(string value)
    {
        string[] parts = value.Split('\v');
        if (parts.Length != 2 || string.IsNullOrEmpty(parts[0]) || string.IsNullOrEmpty(parts[1]))
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        int index = groups.IndexOf(parts[0]);
        if (index < 0)
        {
            return ImvsSdkDefine.IMVS_EC_PARAM;
        }
        groups[index] = parts[1];
        foreach (VariableEntry entry in entries)
        {
            if (string.Equals(entry.Group, parts[0], StringComparison.Ordinal))
            {
                entry.Group = parts[1];
            }
        }
        SyncToKernel();
        return 0;
    }

    private void Reindex()
    {
        for (int i = 0; i < entries.Count; i++)
        {
            entries[i].Index = i;
        }
    }

    /// <summary>变量条数（供宿主比对与调试）。</summary>
    public int VariableCount
    {
        get
        {
            lock (gate)
            {
                return entries.Count;
            }
        }
    }

    /// <summary>用宿主模型的变量清单重建变量表，并同步到内核参数。</summary>
    public void SetVariables(IEnumerable<(string Name, string Type, string Value, string Group, string Remark)> variables)
    {
        if (variables == null)
        {
            throw new ArgumentNullException(nameof(variables));
        }
        lock (gate)
        {
            entries.Clear();
            groups.Clear();
            int index = 0;
            foreach ((string Name, string Type, string Value, string Group, string Remark) item in variables)
            {
                string group = item.Group ?? string.Empty;
                entries.Add(new VariableEntry
                {
                    Name = item.Name ?? string.Empty,
                    Type = string.IsNullOrEmpty(item.Type) ? "string" : item.Type,
                    Value = item.Value ?? string.Empty,
                    Group = group,
                    Remark = item.Remark ?? string.Empty,
                    Guid = Guid.NewGuid().ToString("D"),
                    Index = index++
                });
                if (!string.IsNullOrEmpty(group) && !groups.Contains(group))
                {
                    groups.Add(group);
                }
            }
        }
        SyncToKernel();
    }

    /// <summary>读取当前变量表（供宿主写回模型）。</summary>
    public IReadOnlyList<(string Name, string Type, string Value, string Group, string Remark)> GetVariables()
    {
        lock (gate)
        {
            List<(string, string, string, string, string)> list = new List<(string, string, string, string, string)>(entries.Count);
            foreach (VariableEntry entry in entries)
            {
                list.Add((entry.Name, entry.Type, entry.Value, entry.Group, entry.Remark));
            }
            return list;
        }
    }

    private void SyncToKernel()
    {
        lock (gate)
        {
            PlatformKernel.SetModuleStringParam(ID, VarCountParam, entries.Count.ToString());
            PlatformKernel.SetModuleStringParam(ID, VarGroupInfoParam, string.Join("\v", groups));

            int size = Marshal.SizeOf(typeof(VariableManager.IMVS_VARIABLE));
            byte[] buffer = new byte[size * entries.Count];
            for (int i = 0; i < entries.Count; i++)
            {
                VariableEntry entry = entries[i];
                VariableManager.IMVS_VARIABLE variable = new VariableManager.IMVS_VARIABLE
                {
                    nIndex = entry.Index,
                    chszGuid = StringUtil.UTF8GetFixLenBytes(entry.Guid, 36),
                    bCommEnable = entry.CommEnable,
                    chszValueName = StringUtil.UTF8GetFixLenBytes(entry.Name, 256),
                    chszValueType = StringUtil.UTF8GetFixLenBytes(entry.Type.ToLowerInvariant(), 16),
                    chszValue = StringUtil.UTF8GetFixLenBytes(entry.Value, 256),
                    chszRemark = StringUtil.UTF8GetFixLenBytes(entry.Remark, 256),
                    chsGroupInfo = StringUtil.UTF8GetFixLenBytes(entry.Group, 256)
                };
                byte[] one = ExternalCallHelper.StructToBytes(variable, size);
                Buffer.BlockCopy(one, 0, buffer, i * size, size);
            }
            PlatformKernel.SetModuleBinaryParam(ID, "GlobalValueList", buffer);
        }
    }

    private VariableEntry Require(string varName)
    {
        lock (gate)
        {
            foreach (VariableEntry entry in entries)
            {
                if (string.Equals(entry.Name, varName, StringComparison.Ordinal))
                {
                    return entry;
                }
            }
        }
        throw new VmException(-536870911);
    }

    private void SetScalarValue(string varName, string type, string value)
    {
        VariableEntry entry = Require(varName);
        if (!string.Equals(entry.Type, type, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"变量 \"{varName}\" 的类型为 {entry.Type}，不能用 {type} 赋值。");
        }
        lock (gate)
        {
            entry.Value = value;
        }
        SyncToKernel();
    }

    private static NotSupportedException Unsupported(string member, string reason)
    {
        return new NotSupportedException($"托管变量模块尚未实现 {member}：{reason}");
    }

    bool IVarModule.VarValueReportEnable
    {
        set
        {
            reportEnable = value;
        }
    }

    void IVarModule.VarValueReport(object obj)
    {
        if (reportEnable)
        {
            VarValueReportEvent?.Invoke(this, EventArgs.Empty);
        }
    }

    void IVarModule.SetVarInt(string varName, int[] intList)
    {
        if (intList == null || intList.Length == 0)
        {
            throw new VmException(-536870911);
        }
        SetScalarValue(varName, "int", intList[0].ToString());
    }

    void IVarModule.SetVarFloat(string varName, float[] floatList)
    {
        if (floatList == null || floatList.Length == 0)
        {
            throw new VmException(-536870911);
        }
        SetScalarValue(varName, "float", floatList[0].ToString());
    }

    void IVarModule.SetVarString(string varName, string[] stringList)
    {
        if (stringList == null || stringList.Length == 0)
        {
            throw new VmException(-536870911);
        }
        SetScalarValue(varName, "string", stringList[0] ?? string.Empty);
    }

    void IVarModule.SetVarByte(string varName, ByteArrayData stBytesData)
    {
        throw Unsupported(nameof(IVarModule.SetVarByte), "字节数组变量的托管存储尚未实现");
    }

    void IVarModule.SetVarImage(string varName, ImageBaseData stImageData)
    {
        throw Unsupported(nameof(IVarModule.SetVarImage), "图像变量需要图像内存管理，不在首批范围内");
    }

    void IVarModule.SetVarPoint(string varName, List<PointF> pointList)
    {
        throw Unsupported(nameof(IVarModule.SetVarPoint), "点集变量的托管存储尚未实现");
    }

    void IVarModule.SetVarBox(string varName, List<RectBox> stRoiBox)
    {
        throw Unsupported(nameof(IVarModule.SetVarBox), "矩形框变量的托管存储尚未实现");
    }

    void IVarModule.SetVarAnnulus(string varName, List<Annulus> stAnnulus)
    {
        throw Unsupported(nameof(IVarModule.SetVarAnnulus), "圆环变量的托管存储尚未实现");
    }

    void IVarModule.SetVarEllipse(string varName, List<Ellipse> stEllipse)
    {
        throw Unsupported(nameof(IVarModule.SetVarEllipse), "椭圆变量的托管存储尚未实现");
    }

    void IVarModule.SetVarLine(string varName, List<Line> stLine)
    {
        throw Unsupported(nameof(IVarModule.SetVarLine), "直线变量的托管存储尚未实现");
    }

    void IVarModule.SetVarRect(string varName, List<RectF> stRectF)
    {
        throw Unsupported(nameof(IVarModule.SetVarRect), "矩形变量的托管存储尚未实现");
    }

    void IVarModule.SetVarFixture(string varName, List<Fixture> stFixture)
    {
        throw Unsupported(nameof(IVarModule.SetVarFixture), "位置修正变量的托管存储尚未实现");
    }

    void IVarModule.SetVarPolygon(string varName, List<Polygon> stPolygon)
    {
        throw Unsupported(nameof(IVarModule.SetVarPolygon), "多边形变量的托管存储尚未实现");
    }

    IntDataArray IVarModule.GetVarInt(string varName)
    {
        throw Unsupported(nameof(IVarModule.GetVarInt), "按端口读回整型的通道尚未接入");
    }

    FloatDataArray IVarModule.GetVarFloat(string varName)
    {
        throw Unsupported(nameof(IVarModule.GetVarFloat), "按端口读回浮点的通道尚未接入");
    }

    string[] IVarModule.GetVarString(string varName)
    {
        VariableEntry entry = Require(varName);
        return new[] { entry.Value };
    }

    ByteArrayData IVarModule.GetVarByte(string varName)
    {
        throw Unsupported(nameof(IVarModule.GetVarByte), "按端口读回字节数组的通道尚未接入");
    }

    ImageBaseData IVarModule.GetVarImage(string varName)
    {
        throw Unsupported(nameof(IVarModule.GetVarImage), "读回图像变量需要图像内存管理，不在首批范围内");
    }

    List<PointF> IVarModule.GetVarPoint(string varName)
    {
        throw Unsupported(nameof(IVarModule.GetVarPoint), "按端口读回点集的通道尚未接入");
    }

    List<Line> IVarModule.GetVarLine(string varName)
    {
        throw Unsupported(nameof(IVarModule.GetVarLine), "按端口读回直线的通道尚未接入");
    }

    List<Ellipse> IVarModule.GetVarEllipse(string varName)
    {
        throw Unsupported(nameof(IVarModule.GetVarEllipse), "按端口读回椭圆的通道尚未接入");
    }

    List<RectBox> IVarModule.GetVarBox(string varName)
    {
        throw Unsupported(nameof(IVarModule.GetVarBox), "按端口读回矩形框的通道尚未接入");
    }

    List<RectF> IVarModule.GetVarRect(string varName)
    {
        throw Unsupported(nameof(IVarModule.GetVarRect), "按端口读回矩形的通道尚未接入");
    }

    List<Annulus> IVarModule.GetVarAnnulus(string varName)
    {
        throw Unsupported(nameof(IVarModule.GetVarAnnulus), "按端口读回圆环的通道尚未接入");
    }

    List<Fixture> IVarModule.GetVarFixture(string varName)
    {
        throw Unsupported(nameof(IVarModule.GetVarFixture), "按端口读回位置修正的通道尚未接入");
    }

    List<Polygon> IVarModule.GetVarPolygon(string varName)
    {
        throw Unsupported(nameof(IVarModule.GetVarPolygon), "按端口读回多边形的通道尚未接入");
    }
}
