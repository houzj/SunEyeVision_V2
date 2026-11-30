using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.ExternalCall.Common;
using SunEyeVision.SourceCommon.PlatformSDKCS;
using SunEyeVision.SourceModel.Model;

namespace SunEyeVision.SourceParameter.Variable;

/// <summary>
/// 托管实现的变量模块。
/// </summary>
/// <remarks>
/// 原件里 ID 13000 的变量模块由原厂插件 <c>GlobalVariableModuleCs.dll</c> 提供
/// （<c>ToolControl.xaml.cs:629</c> 以 <c>Assembly.LoadFile</c> 加载），本仓没有该插件，
/// 因此 <c>DecorateSource as IVarModule</c> 恒为 null，变量窗口无法取数。
/// 本类用 <see cref="ManagedModuleStore"/> 保存变量表，向变量窗口提供与原件同名同义的
/// <see cref="IVarModule"/> 实现。
/// 尚未实现的成员一律抛出 <see cref="NotSupportedException"/>，不返回默认值。
/// </remarks>
public sealed class ManagedVariableModule : VmModule, IVarModule
{
    /// <summary>原件全局变量模块 ID（<c>ToolControl.xaml.cs:72</c> <c>globalVarID = 13000</c>）。</summary>
    public const uint GlobalVariableModuleId = 13000u;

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

    private bool reportEnable;

    public event EventHandler VarValueReportEvent;

    public ManagedVariableModule()
        : this(GlobalVariableModuleId)
    {
    }

    public ManagedVariableModule(uint moduleId)
    {
        ID = moduleId;
        ManagedModuleStore.Register(moduleId);
        ManagedModuleStore.BinaryCommandSink = HandleBinaryCommand;
        SyncToStore();
    }

    /// <summary>处理导入/导出命令：路径以 UTF-8 定长字节写入，这里解码后按 <c>.gvar</c> 格式读写。</summary>
    private void HandleBinaryCommand(uint moduleId, string key, byte[] payload)
    {
        if (moduleId != ID)
        {
            throw new InvalidOperationException($"命令属于模块 {moduleId}，当前变量模块是 {ID}。");
        }
        var path = payload == null ? string.Empty : StringUtil.UTF8GetString(payload);
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new VmException(-536870911);
        }
        path = path.TrimEnd('\0');

        if (key == "GlobalValueExport")
        {
            GlobalVariableFile.Write(path, ID, GetVariables());
            return;
        }
        if (key == "GlobalValueImport")
        {
            var imported = GlobalVariableFile.Read(path);
            SetVariables(imported);
            return;
        }
        throw new NotSupportedException($"未知的变量命令：{key}");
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

    /// <summary>用宿主模型的变量清单重建变量表，并同步到参数存储。</summary>
    public void SetVariables(IEnumerable<(string Name, string Type, string Value, string Group, string Remark)> variables)
    {
        if (variables == null)
        {
            throw new ArgumentNullException(nameof(variables));
        }
        lock (gate)
        {
            entries.Clear();
            int index = 0;
            foreach ((string Name, string Type, string Value, string Group, string Remark) item in variables)
            {
                entries.Add(new VariableEntry
                {
                    Name = item.Name ?? string.Empty,
                    Type = string.IsNullOrEmpty(item.Type) ? "string" : item.Type,
                    Value = item.Value ?? string.Empty,
                    Group = item.Group ?? string.Empty,
                    Remark = item.Remark ?? string.Empty,
                    Guid = Guid.NewGuid().ToString("D"),
                    Index = index++
                });
            }
        }
        SyncToStore();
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

    private void SyncToStore()
    {
        lock (gate)
        {
            ManagedModuleStore.SetString(ID, "VarCount", entries.Count.ToString());
            int size = Marshal.SizeOf(typeof(VariableManager.IMVS_VARIABLE));
            List<string> groups = new List<string>();
            foreach (VariableEntry entry in entries)
            {
                if (!string.IsNullOrEmpty(entry.Group) && !groups.Contains(entry.Group))
                {
                    groups.Add(entry.Group);
                }
            }
            ManagedModuleStore.SetString(ID, "VarGroupInfo", string.Join("\v", groups));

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
            ManagedModuleStore.SetBytes(ID, "GlobalValueList", buffer);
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
        SyncToStore();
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
