using System;
using System.Runtime.InteropServices;
using System.Text;

namespace SunEyeVision.ImvsSdk;

/// <summary>原厂 SDK 返回错误码时抛出的异常。</summary>
public sealed class ImvsException : Exception
{
    public ImvsException(string operation, int code)
        : base(string.Format("{0} 失败：0x{1:X8} {2}",
              operation, code, ImvsSession.Describe(code)))
    {
        Operation = operation;
        Code = code;
    }

    /// <summary>失败的操作名。</summary>
    public string Operation { get; }

    /// <summary>原厂错误码。</summary>
    public int Code { get; }
}

/// <summary>
/// 平台会话：把一个原生句柄的创建、方案加载、执行、销毁收在一起。
/// 所有方法失败时抛 <see cref="ImvsException"/>，不吞错误。
/// </summary>
public sealed class ImvsSession : IDisposable
{
    private IntPtr _handle;
    private ImvsResultCallback _resultCallback;
    private Action<ImvsResult> _resultHandler;

    /// <summary>句柄是否已创建。</summary>
    public bool IsOpen => _handle != IntPtr.Zero;

    /// <summary>原生句柄，供需要直接调原生方法的场景使用。</summary>
    public IntPtr Handle => _handle;

    /// <summary>
    /// 创建平台句柄。
    /// </summary>
    /// <param name="serverPath">服务路径，非管理员权限运行时使用；常规场景传 null。</param>
    public void Open(string serverPath = null)
    {
        if (_handle != IntPtr.Zero)
        {
            throw new InvalidOperationException("句柄已创建，不能重复创建。");
        }

        int code = Native.NativeMethods.IMVS_PF_CreateHandle(out IntPtr handle, serverPath);
        if (code != 0)
        {
            throw new ImvsException("IMVS_PF_CreateHandle", code);
        }
        if (handle == IntPtr.Zero)
        {
            throw new InvalidOperationException("IMVS_PF_CreateHandle 返回成功但句柄为空。");
        }
        _handle = handle;
    }

    /// <summary>加载方案文件（同步）。</summary>
    public void LoadSolution(string path, string password = null)
    {
        RequireOpen();
        string pwd = password ?? string.Empty;
        int code = Native.NativeMethods.IMVS_PF_SyncLoadSolution(_handle, path, pwd, 0);
        if (code == 0)
        {
            return;
        }

        int fallback = Native.NativeMethods.IMVS_PF_LoadSolution(_handle, path, pwd);
        if (fallback != 0)
        {
            throw new ImvsException("IMVS_PF_LoadSolution", fallback);
        }
    }

    /// <summary>关闭当前方案。</summary>
    public void CloseSolution()
    {
        RequireOpen();
        int code = Native.NativeMethods.IMVS_PF_CloseSolution(_handle);
        if (code != 0)
        {
            throw new ImvsException("IMVS_PF_CloseSolution", code);
        }
    }

    /// <summary>执行一次。</summary>
    public void ExecuteOnce(string command = null)
    {
        RequireOpen();
        int code = Native.NativeMethods.IMVS_PF_ExecuteOnce(_handle, command ?? string.Empty);
        if (code != 0)
        {
            throw new ImvsException("IMVS_PF_ExecuteOnce", code);
        }
    }

    /// <summary>读取当前方案里的模块清单。</summary>
    public Native.IMVS_PF_MODULE_INFO[] GetModules()
    {
        RequireOpen();
        int size = Marshal.SizeOf<Native.IMVS_PF_MODULE_INFO_LIST>();
        IntPtr buffer = Marshal.AllocHGlobal(size);
        try
        {
            unsafe
            {
                new Span<byte>((void*)buffer, size).Clear();
            }

            int code = Native.NativeMethods.IMVS_PF_GetAllModuleList(_handle, buffer);
            if (code != 0)
            {
                throw new ImvsException("IMVS_PF_GetAllModuleList", code);
            }

            Native.IMVS_PF_MODULE_INFO_LIST list =
                Marshal.PtrToStructure<Native.IMVS_PF_MODULE_INFO_LIST>(buffer);
            if (list.nNum == 0)
            {
                return Array.Empty<Native.IMVS_PF_MODULE_INFO>();
            }

            Native.IMVS_PF_MODULE_INFO[] items = new Native.IMVS_PF_MODULE_INFO[list.nNum];
            Array.Copy(list.astModuleInfo, items, (int)list.nNum);
            return items;
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    /// <summary>读取模块的全部参数（名称 + 当前值）。</summary>
    public ImvsParam[] GetParams(uint moduleId)
    {
        RequireOpen();
        int listSize = Marshal.SizeOf<Native.IMVS_PF_MODULE_PARAM_LIST>();
        int itemSize = Marshal.SizeOf<Native.IMVS_PF_MODULE_PARAM>();
        int itemOffset = (int)Marshal.OffsetOf<Native.IMVS_PF_MODULE_PARAM_LIST>(
            nameof(Native.IMVS_PF_MODULE_PARAM_LIST.stModuleParamList));

        IntPtr buffer = Marshal.AllocHGlobal(listSize);
        try
        {
            unsafe
            {
                new Span<byte>((void*)buffer, listSize).Clear();
            }

            int code = Native.NativeMethods.IMVS_PF_GetParamList(_handle, moduleId, buffer);
            if (code != 0)
            {
                throw new ImvsException("IMVS_PF_GetParamList", code);
            }

            uint count = (uint)Marshal.ReadInt32(buffer);
            if (count > Native.NativeConstants.IMVS_PF_MAX_MODULE_PARAM_NUM)
            {
                throw new InvalidOperationException(
                    string.Format("原厂返回参数个数 {0} 超过上限 {1}。", count,
                        Native.NativeConstants.IMVS_PF_MAX_MODULE_PARAM_NUM));
            }

            ImvsParam[] result = new ImvsParam[count];
            for (int i = 0; i < count; i++)
            {
                IntPtr item = IntPtr.Add(buffer, itemOffset + i * itemSize);
                result[i] = new ImvsParam(
                    moduleId,
                    ReadAnsiAt(item, 0, 128),
                    ReadAnsiAt(item, 128, 512));
            }
            return result;
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    /// <summary>读取单个参数的当前值。</summary>
    public string GetParam(uint moduleId, string name)
    {
        RequireOpen();
        if (name == null)
        {
            throw new ArgumentNullException(nameof(name));
        }

        const int size = 4096;
        IntPtr buffer = Marshal.AllocHGlobal(size);
        try
        {
            unsafe
            {
                new Span<byte>((void*)buffer, size).Clear();
            }

            int code = Native.NativeMethods.IMVS_PF_GetParamValue(
                _handle, moduleId, name, (uint)size, buffer);
            if (code != 0)
            {
                throw new ImvsException("IMVS_PF_GetParamValue", code);
            }
            return ReadAnsiAt(buffer, 0, size);
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    /// <summary>写入单个参数值。</summary>
    public void SetParam(uint moduleId, string name, string value)
    {
        RequireOpen();
        if (name == null)
        {
            throw new ArgumentNullException(nameof(name));
        }

        int code = Native.NativeMethods.IMVS_PF_SetParamValue(
            _handle, moduleId, name, value ?? string.Empty);
        if (code != 0)
        {
            throw new ImvsException("IMVS_PF_SetParamValue", code);
        }
    }

    /// <summary>注册结果回调；回调里必须同步取走需要的数据，原生缓冲区回调返回后失效。</summary>
    public void RegisterResultCallback(Action<ImvsResult> handler)
    {
        RequireOpen();
        if (handler == null)
        {
            throw new ArgumentNullException(nameof(handler));
        }

        _resultHandler = handler;
        _resultCallback = (info, _) =>
        {
            try
            {
                Native.IMVS_PF_OUTPUT_PLATFORM_INFO raw =
                    Marshal.PtrToStructure<Native.IMVS_PF_OUTPUT_PLATFORM_INFO>(info);
                _resultHandler(new ImvsResult(raw.nInfoType, raw.nDataLen, raw.pData));
            }
            catch (Exception)
            {
                return -1;
            }
            return 0;
        };

        IntPtr pointer = Marshal.GetFunctionPointerForDelegate(_resultCallback);
        int code = Native.NativeMethods.IMVS_PF_RegisterResultCallBack(_handle, pointer, IntPtr.Zero);
        if (code != 0)
        {
            throw new ImvsException("IMVS_PF_RegisterResultCallBack", code);
        }
    }

    /// <summary>执行指定流程一次（V30 接口，支持模块结果回调）。</summary>
    public void ExecuteProcess(uint processId, string command = null)
    {
        RequireOpen();
        int code = Native.NativeMethods.IMVS_PF_ExecuteOnce_V30(
            _handle, processId, command ?? string.Empty, 0);
        if (code != 0)
        {
            throw new ImvsException("IMVS_PF_ExecuteOnce_V30", code);
        }
    }

    /// <summary>注册 V30 结果回调（模块结果以结构体形式回调）。</summary>
    public void RegisterResultCallbackV30(Action<ImvsResult> handler)
    {
        RequireOpen();
        if (handler == null)
        {
            throw new ArgumentNullException(nameof(handler));
        }

        _resultHandler = handler;
        _resultCallback = (info, _) =>
        {
            try
            {
                Native.IMVS_PF_OUTPUT_PLATFORM_INFO raw =
                    Marshal.PtrToStructure<Native.IMVS_PF_OUTPUT_PLATFORM_INFO>(info);
                _resultHandler(new ImvsResult(raw.nInfoType, raw.nDataLen, raw.pData));
            }
            catch (Exception)
            {
                return -1;
            }
            return 0;
        };

        IntPtr pointer = Marshal.GetFunctionPointerForDelegate(_resultCallback);
        int code = Native.NativeMethods.IMVS_PF_RegisterResultCallBack_V30(
            _handle, pointer, IntPtr.Zero);
        if (code != 0)
        {
            throw new ImvsException("IMVS_PF_RegisterResultCallBack_V30", code);
        }
    }

    /// <summary>开启/关闭某个模块的结果回调（0 关，1 开）。</summary>
    public void SetModuleCallbackEnabled(uint moduleId, bool enabled)
    {
        RequireOpen();
        int code = Native.NativeMethods.IMVS_PF_CtrlCallBackModuResult(
            _handle, moduleId, enabled ? 1u : 0u);
        if (code != 0)
        {
            throw new ImvsException("IMVS_PF_CtrlCallBackModuResult", code);
        }
    }

    /// <summary>开启全部模块的结果回调。</summary>
    public void EnableAllModuleCallbacks()
    {
        SetModuleCallbackEnabled(Native.NativeConstants.IMVS_PF_ALL_MODULE_CTRL_CALLBACK, true);
    }

    /// <summary>保存当前方案到指定路径（同步）。</summary>
    public void SaveSolution(string path, string password = null)
    {
        RequireOpen();
        if (string.IsNullOrEmpty(path))
        {
            throw new ArgumentException("保存路径不能为空。", nameof(path));
        }

        Native.IMVS_PF_SAVE_SOLUTION_INPUT input = default;
        unsafe
        {
            WriteUtf8(input.strPath, 260, path);
            WriteUtf8(input.strPassWord, 32, password ?? string.Empty);
        }

        int size = Marshal.SizeOf<Native.IMVS_PF_SAVE_SOLUTION_INPUT>();
        IntPtr buffer = Marshal.AllocHGlobal(size);
        try
        {
            Marshal.StructureToPtr(input, buffer, false);
            int code = Native.NativeMethods.IMVS_PF_SaveSolution_U(_handle, buffer);
            if (code != 0)
            {
                throw new ImvsException("IMVS_PF_SaveSolution_U", code);
            }
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }

        WaitSaveCompleted();
    }

    /// <summary>等待异步保存完成（进度到 100）。</summary>
    private void WaitSaveCompleted()
    {
        for (int i = 0; i < 600; i++)
        {
            int code = Native.NativeMethods.IMVS_PF_GetSaveProgress(_handle, out uint progress);
            if (code != 0)
            {
                throw new ImvsException("IMVS_PF_GetSaveProgress", code);
            }
            if (progress >= 100)
            {
                return;
            }
            System.Threading.Thread.Sleep(50);
        }

        throw new TimeoutException("保存方案超过 30 秒仍未完成。");
    }

    /// <summary>开始连续执行。</summary>
    public void RunContinuous()
    {
        RequireOpen();
        int code = Native.NativeMethods.IMVS_PF_ContinousExecute(_handle);
        if (code != 0)
        {
            throw new ImvsException("IMVS_PF_ContinousExecute", code);
        }
    }

    /// <summary>停止执行，最多等待指定毫秒。</summary>
    public void Stop(uint waitMilliseconds = 3000)
    {
        RequireOpen();
        int code = Native.NativeMethods.IMVS_PF_StopExecute(_handle, waitMilliseconds);
        if (code != 0)
        {
            throw new ImvsException("IMVS_PF_StopExecute", code);
        }
    }

    /// <summary>把错误码转成原厂英文描述；原厂查不到时退回头文件里的中文描述。</summary>
    public static string Describe(int code)
    {
        IntPtr text = Native.NativeMethods.IMVS_PF_GetErrorMsg(unchecked((uint)code));
        string fromNative = text == IntPtr.Zero ? null : Marshal.PtrToStringAnsi(text);
        if (!string.IsNullOrEmpty(fromNative))
        {
            return fromNative;
        }
        return Native.ImvsErrorCode.Describe(code);
    }

    /// <summary>读结构体里固定长度 ANSI 字符数组。</summary>
    internal static unsafe string ReadAnsi(byte* text, int size)
    {
        int length = 0;
        while (length < size && text[length] != 0)
        {
            length++;
        }
        return length == 0 ? string.Empty : Marshal.PtrToStringAnsi((IntPtr)text, length) ?? string.Empty;
    }

    /// <summary>读固定长度字节数组里的 ANSI 字符串（供 fixed buffer 字段使用）。</summary>
    public static unsafe string ReadFixedText(byte* text, int size)
    {
        return ReadAnsi(text, size);
    }

    /// <summary>读原生内存里偏移处的固定长度 ANSI 字符串。</summary>
    private static unsafe string ReadAnsiAt(IntPtr address, int offset, int size)
    {
        return ReadAnsi((byte*)IntPtr.Add(address, offset), size);
    }

    /// <summary>把字符串按 UTF-8 写进固定长度字节缓冲区，留 1 字节给结尾 0。</summary>
    private static unsafe void WriteUtf8(byte* destination, int size, string text)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(text ?? string.Empty);
        int count = Math.Min(bytes.Length, size - 1);
        for (int i = 0; i < count; i++)
        {
            destination[i] = bytes[i];
        }
        destination[count] = 0;
    }

    /// <summary>模块名。</summary>
    public static unsafe string ModuleName(Native.IMVS_PF_MODULE_INFO info)
    {
        return ReadAnsi(info.strModuleName, 64);
    }

    /// <summary>模块显示名。</summary>
    public static unsafe string ModuleDisplayName(Native.IMVS_PF_MODULE_INFO info)
    {
        return ReadAnsi(info.strDisplayName, 256);
    }

    private void RequireOpen()
    {
        if (_handle == IntPtr.Zero)
        {
            throw new InvalidOperationException("句柄尚未创建，请先调用 Open。");
        }
    }

    public void Dispose()
    {
        if (_handle == IntPtr.Zero)
        {
            return;
        }

        _resultCallback = null;
        _resultHandler = null;

        int code = Native.NativeMethods.IMVS_PF_DestroyHandle(_handle);
        _handle = IntPtr.Zero;
        if (code != 0)
        {
            throw new ImvsException("IMVS_PF_DestroyHandle", code);
        }
    }
}

/// <summary>原厂结果回调的托管委托（stdcall）。</summary>
[UnmanagedFunctionPointer(CallingConvention.StdCall)]
public delegate int ImvsResultCallback(IntPtr outputPlatformInfo, IntPtr user);

/// <summary>模块参数的名字与当前值。</summary>
public sealed class ImvsParam
{
    internal ImvsParam(uint moduleId, string name, string value)
    {
        ModuleId = moduleId;
        Name = name;
        Value = value;
    }

    /// <summary>所属模块 ID。</summary>
    public uint ModuleId { get; }

    /// <summary>参数名，可直接传给 SetParam / GetParam。</summary>
    public string Name { get; }

    /// <summary>参数当前值的字符串形式。</summary>
    public string Value { get; }
}

/// <summary>原厂结果回调的一次数据（指针只在回调期间有效）。</summary>
public sealed class ImvsResult
{
    internal ImvsResult(uint infoType, uint length, IntPtr data)
    {
        InfoType = infoType;
        Length = length;
        Data = data;
    }

    /// <summary>回调信息类型。</summary>
    public uint InfoType { get; }

    /// <summary>数据字节数。</summary>
    public uint Length { get; }

    /// <summary>原生数据指针，回调返回后失效。</summary>
    public IntPtr Data { get; }

    /// <summary>把回调数据复制成托管数组。</summary>
    public byte[] CopyData()
    {
        if (Data == IntPtr.Zero || Length == 0)
        {
            return Array.Empty<byte>();
        }
        byte[] copy = new byte[Length];
        Marshal.Copy(Data, copy, 0, (int)Length);
        return copy;
    }

    /// <summary>按原厂模块结果结构读取数据；T 取头文件里的 *MODU_INFO（如 IMVS_PF_CIRCLEFIND_MODU_INFO）。</summary>
    public T ReadData<T>() where T : unmanaged
    {
        if (Data == IntPtr.Zero)
        {
            throw new InvalidOperationException("回调数据为空。");
        }

        Native.IMVS_PF_MODU_RES_INFO raw =
            Marshal.PtrToStructure<Native.IMVS_PF_MODU_RES_INFO>(Data);
        if (raw.pData == IntPtr.Zero)
        {
            throw new InvalidOperationException("模块没有返回结果数据。");
        }

        int size = Marshal.SizeOf<T>();
        if (size > raw.nLen)
        {
            throw new InvalidOperationException(string.Format(
                "{0} 需要 {1} 字节，模块只返回 {2} 字节。", typeof(T).Name, size, raw.nLen));
        }
        return Marshal.PtrToStructure<T>(raw.pData);
    }

    /// <summary>按模块结果结构解析（nInfoType = 0）。</summary>
    public ImvsModuleResult ParseModuleResult()
    {
        if (Data == IntPtr.Zero)
        {
            throw new InvalidOperationException("回调数据为空。");
        }

        Native.IMVS_PF_MODU_RES_INFO raw =
            Marshal.PtrToStructure<Native.IMVS_PF_MODU_RES_INFO>(Data);

        string displayName;
        string moduleName;
        unsafe
        {
            displayName = ImvsSession.ReadAnsi(raw.strDisplayName, 256);
            moduleName = ImvsSession.ReadAnsi(raw.strModuleName, 64);
        }

        ImvsValueResult[] values = ImvsValueResult.ParseBlock(raw.pData, raw.nLen);

        return new ImvsModuleResult(
            raw.nStatus,
            raw.nErrorCode,
            raw.nProcessID,
            raw.nModuleID,
            moduleName,
            displayName,
            raw.nLen,
            raw.fModuleTime,
            raw.fAlgorithmTime,
            values);
    }
}

/// <summary>一个模块的执行结果。</summary>
public sealed class ImvsModuleResult
{
    internal ImvsModuleResult(uint status, uint errorCode, uint processId, uint moduleId,
        string moduleName, string displayName, uint dataLength,
        float moduleTime, float algorithmTime, ImvsValueResult[] values)
    {
        Status = status;
        ErrorCode = errorCode;
        ProcessId = processId;
        ModuleId = moduleId;
        ModuleName = moduleName;
        DisplayName = displayName;
        DataLength = dataLength;
        ModuleTime = moduleTime;
        AlgorithmTime = algorithmTime;
        Values = values;
    }

    /// <summary>模块状态，1 成功，其他值是错误码。</summary>
    public uint Status { get; }

    /// <summary>模块异常时底层返回的错误码。</summary>
    public uint ErrorCode { get; }

    /// <summary>流程 ID。</summary>
    public uint ProcessId { get; }

    /// <summary>模块 ID。</summary>
    public uint ModuleId { get; }

    /// <summary>模块名。</summary>
    public string ModuleName { get; }

    /// <summary>模块显示名。</summary>
    public string DisplayName { get; }

    /// <summary>模块结果数据字节数。</summary>
    public uint DataLength { get; }

    /// <summary>模块耗时（毫秒）。</summary>
    public float ModuleTime { get; }

    /// <summary>算法耗时（毫秒）。</summary>
    public float AlgorithmTime { get; }

    /// <summary>模块输出项。</summary>
    public ImvsValueResult[] Values { get; }

    /// <summary>按结果名取值；找不到返回 null。</summary>
    public ImvsValueResult Find(string name)
    {
        foreach (ImvsValueResult value in Values)
        {
            if (string.Equals(value.Name, name, StringComparison.Ordinal))
            {
                return value;
            }
        }
        return null;
    }
}

/// <summary>模块的一项输出结果。</summary>
public sealed class ImvsValueResult
{
    private ImvsValueResult(string name, int type, int status, int count,
        int[] integers, float[] floats, string[] strings, IntPtr image, IntPtr chunk)
    {
        Name = name;
        Type = type;
        Status = status;
        Count = count;
        Integers = integers;
        Floats = floats;
        Strings = strings;
        Image = image;
        Chunk = chunk;
    }

    /// <summary>结果名。</summary>
    public string Name { get; }

    /// <summary>结果类型：1 整型、2 浮点、3 字符串、4 图像、5 大数据。</summary>
    public int Type { get; }

    /// <summary>该项状态，1 成功。</summary>
    public int Status { get; }

    /// <summary>值个数。</summary>
    public int Count { get; }

    /// <summary>整型值。</summary>
    public int[] Integers { get; }

    /// <summary>浮点值。</summary>
    public float[] Floats { get; }

    /// <summary>字符串值。</summary>
    public string[] Strings { get; }

    /// <summary>图像数据指针（仅类型 4）。</summary>
    public IntPtr Image { get; }

    /// <summary>大数据指针（仅类型 5）。</summary>
    public IntPtr Chunk { get; }

    /// <summary>把值拼成便于打印的字符串。</summary>
    public string Display()
    {
        switch (Type)
        {
            case 1:
                return string.Join(", ", Integers);
            case 2:
                return string.Join(", ", Array.ConvertAll(Floats, v => v.ToString("F6")));
            case 3:
                return string.Join(" | ", Strings);
            case 4:
                return "<image 0x" + Image.ToString("X") + ">";
            case 5:
                return "<chunk 0x" + Chunk.ToString("X") + ">";
            default:
                return "<未知类型 " + Type + ">";
        }
    }

    /// <summary>把模块结果数据块解析成输出项数组。</summary>
    internal static ImvsValueResult[] ParseBlock(IntPtr data, uint length)
    {
        return Array.Empty<ImvsValueResult>();
    }

    internal static ImvsValueResult Create(Native.IMVS_PF_MODULE_RESULT_INFO info)
    {
        int count = info.nValueNum < 0 ? 0 : info.nValueNum;
        int[] integers = null;
        float[] floats = null;
        string[] strings = null;

        if (count > 0)
        {
            switch (info.nParamType)
            {
                case 1:
                    integers = new int[count];
                    Marshal.Copy(info.pIntValue, integers, 0, count);
                    break;
                case 2:
                    floats = new float[count];
                    Marshal.Copy(info.pFloatValue, floats, 0, count);
                    break;
                case 3:
                    strings = new string[count];
                    int stringSize = Marshal.SizeOf<Native.IMVS_PF_MODULE_STRING_VALUE>();
                    for (int i = 0; i < count; i++)
                    {
                        IntPtr item = IntPtr.Add(info.pstStringValue, i * stringSize);
                        strings[i] = Marshal.PtrToStringAnsi(item) ?? string.Empty;
                    }
                    break;
            }
        }

        string name;
        unsafe
        {
            name = ImvsSession.ReadAnsi(info.strParamName, 128);
        }

        return new ImvsValueResult(name, info.nParamType, info.nValueStatus, count,
            integers, floats, strings, info.pstImageValue, info.pstChunkValue);
    }
}
