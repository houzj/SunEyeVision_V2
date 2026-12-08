# -*- coding: utf-8 -*-
"""脚本变量读写扩展（原厂 Logic/PyShellModule/libShTool.pyd 的等价实现）。

原厂 libShTool 是链接 python37.dll 的原生扩展，用平台 SDK 句柄直接读写模块端口。
本产品改由托管句柄对象承接同一组调用：函数名、参数顺序、返回类型与原厂保持一致，
因此 ShellOperate.py / ioHelper.py 以及用户脚本都无需改动。

句柄约定（由宿主注入，脚本不直接使用）：
    handle.Get(name)                    读端口当前值
    handle.Set(name, value)             写端口值
    handle.GetFields(name)              读组合类型端口字段（dict：字段名 -> 值）
    handle.SetFields(name, mapping)     写组合类型端口字段
    handle.GetGlobal(module_id, name)          读全局/局部变量
    handle.SetGlobal(module_id, name, value)   写全局/局部变量
    handle.GetGlobalFields(module_id, name)    读全局/局部组合变量字段
    handle.SetGlobalFields(module_id, name, m) 写全局/局部组合变量字段
    handle.Print(message)               输出调试信息到脚本编辑区
"""


def _name(param_name):
    """还原为裸变量名：调用方可能已按 %name% 形式包裹。"""
    text = str(param_name)
    if len(text) >= 2 and text[0] == "%" and text[-1] == "%":
        return text[1:-1]
    return text


def _managed_list(values):
    """转成托管 List<object>；托管句柄的数组参数按该类型接收（避免 Python list 的转换歧义）。"""
    from System.Collections.Generic import List
    from System import Object
    target = List[Object]()
    for item in values:
        target.Add(item)
    return target


def _write(handle, param_name, value):
    """按值类型选择写入方式：标量走类型化重载，数组走托管列表。"""
    name = _name(param_name)
    if isinstance(value, (list, tuple)):
        return handle.Set(name, _managed_list(value))
    if isinstance(value, (bytes, bytearray)):
        return handle.Set(name, _managed_list([item for item in value]))
    if isinstance(value, bool):
        return handle.Set(name, value)
    if isinstance(value, int):
        return handle.Set(name, int(value))
    if isinstance(value, float):
        return handle.Set(name, float(value))
    if isinstance(value, str):
        return handle.Set(name, str(value))
    raise TypeError("不支持的脚本变量值类型：" + type(value).__name__)


def _write_global(handle, module_id, param_name, value):
    name = _name(param_name)
    if isinstance(value, (list, tuple)):
        return handle.SetGlobal(int(module_id), name, _managed_list(value))
    if isinstance(value, int) and not isinstance(value, bool):
        return handle.SetGlobal(int(module_id), name, int(value))
    if isinstance(value, float):
        return handle.SetGlobal(int(module_id), name, float(value))
    if isinstance(value, str):
        return handle.SetGlobal(int(module_id), name, str(value))
    raise TypeError("不支持的全局变量值类型：" + type(value).__name__)


def _as_list(value):
    if value is None:
        return []
    if isinstance(value, (list, tuple)):
        return list(value)
    try:
        return [item for item in value]
    except TypeError:
        return [value]


def _fill(handle, param_name, data):
    """把组合类型端口的字段填进脚本侧数据对象。"""
    fields = handle.GetFields(_name(param_name))
    for key in fields:
        setattr(data, key, fields[key])
    return data


def _store(handle, param_name, data):
    """把脚本侧数据对象的字段写回组合类型端口。"""
    handle.SetFields(_name(param_name), data)


# ---- 调试输出 -------------------------------------------------------------

def PrintMsg(module_handle, message):
    return module_handle.Print(str(message))


# ---- 标量 -----------------------------------------------------------------

def GetIntValue(handle, param_name):
    value = handle.Get(_name(param_name))
    if isinstance(value, (list, tuple)):
        return [int(item) for item in value]
    return int(value)


def SetIntValue(handle, param_name, param_value):
    return _write(handle, param_name, param_value)


def GetIntArrayValue(handle, param_name):
    return _as_list(GetIntValue(handle, param_name))


def SetIntArrayValue(handle, param_name, param_value):
    return _write(handle, param_name, _as_list(param_value))


def GetFloatValue(handle, param_name):
    value = handle.Get(_name(param_name))
    if isinstance(value, (list, tuple)):
        return [float(item) for item in value]
    return float(value)


def SetFloatValue(handle, param_name, param_value):
    return _write(handle, param_name, param_value)


def GetFloatArrayValue(handle, param_name):
    return _as_list(GetFloatValue(handle, param_name))


def SetFloatArrayValue(handle, param_name, param_value):
    return _write(handle, param_name, _as_list(param_value))


def GetStringValue(handle, param_name):
    value = handle.Get(_name(param_name))
    if isinstance(value, (list, tuple)):
        return [str(item) for item in value]
    return str(value)


def SetStringValue(handle, param_name, param_value):
    return _write(handle, param_name, param_value)


def GetStringArrayValue(handle, param_name):
    return _as_list(GetStringValue(handle, param_name))


def SetStringArrayValue(handle, param_name, param_value):
    return _write(handle, param_name, _as_list(param_value))


def GetByteValue(handle, param_name):
    value = handle.Get(_name(param_name))
    if isinstance(value, (list, tuple)):
        return bytes(bytearray(int(item) & 0xFF for item in value))
    return int(value)


def SetByteValue(handle, param_name, param_value):
    return _write(handle, param_name, param_value)


def GetArrayValue(handle, param_name):
    return _as_list(handle.Get(_name(param_name)))


def SetArrayValue(handle, param_name, param_value):
    return _write(handle, param_name, _as_list(param_value))


# ---- 组合类型 -------------------------------------------------------------

def GetImageDataValue(handle, param_name, sub_names, data):
    return _fill(handle, param_name, data)


def SetImageDataValue(handle, param_name, sub_names, data):
    return _store(handle, param_name, data)


def GetRoiBoxValue(handle, param_name, sub_names, data):
    return _fill(handle, param_name, data)


def SetRoiBoxValue(handle, param_name, sub_names, data):
    return _store(handle, param_name, data)


def GetRoiAnnulusValue(handle, param_name, sub_names, data):
    return _fill(handle, param_name, data)


def SetRoiAnnulusValue(handle, param_name, sub_names, data):
    return _store(handle, param_name, data)


def GetRoiPolygonValue(handle, param_name, sub_names, data):
    return _fill(handle, param_name, data)


def SetRoiPolygonValue(handle, param_name, sub_names, data):
    return _store(handle, param_name, data)


def GetPointValue(handle, param_name, sub_names, data):
    return _fill(handle, param_name, data)


def SetPointValue(handle, param_name, sub_names, data):
    return _store(handle, param_name, data)


def GetLineValue(handle, param_name, sub_names, data):
    return _fill(handle, param_name, data)


def SetLineValue(handle, param_name, sub_names, data):
    return _store(handle, param_name, data)


def GetFixtureValue(handle, param_name, sub_names, data):
    return _fill(handle, param_name, data)


def SetFixtureValue(handle, param_name, sub_names, data):
    return _store(handle, param_name, data)


def GetCircleValue(handle, param_name, sub_names, data):
    return _fill(handle, param_name, data)


def SetCircleValue(handle, param_name, sub_names, data):
    return _store(handle, param_name, data)


def GetRectValue(handle, param_name, sub_names, data):
    return _fill(handle, param_name, data)


def SetRectValue(handle, param_name, sub_names, data):
    return _store(handle, param_name, data)


def GetEllipseValue(handle, param_name, sub_names, data):
    return _fill(handle, param_name, data)


def SetEllipseValue(handle, param_name, sub_names, data):
    return _store(handle, param_name, data)


def GetPointSetValue(handle, param_name, data):
    return _fill(handle, param_name, data)


def SetPointSetValue(handle, param_name, param_value):
    return _store(handle, param_name, param_value)


# ---- 全局变量 / 局部变量 ---------------------------------------------------

def GetGlobalSimpleVar(module_handle, module_id, param_name):
    value = module_handle.GetGlobal(int(module_id), _name(param_name))
    if isinstance(value, (list, tuple)):
        return list(value)
    return value


def SetGlobalSimpleVar(module_handle, module_id, param_name, data):
    return _write_global(module_handle, module_id, param_name, data)


def _get_global_object(module_handle, module_id, param_name, data):
    fields = module_handle.GetGlobalFields(int(module_id), _name(param_name))
    for key in fields:
        setattr(data, key, fields[key])
    return data


def _set_global_object(module_handle, module_id, param_name, data):
    return module_handle.SetGlobalFields(int(module_id), _name(param_name), data)


def GetGlobalPointSet(module_handle, module_id, param_name, data):
    return _get_global_object(module_handle, module_id, param_name, data)


def SetGlobalPointSet(module_handle, module_id, param_name, data):
    return _set_global_object(module_handle, module_id, param_name, data)


def GetGlobalImageData(module_handle, module_id, param_name, data):
    return _get_global_object(module_handle, module_id, param_name, data)


def SetGlobalImageData(module_handle, module_id, param_name, data):
    return _set_global_object(module_handle, module_id, param_name, data)


def GetGlobalRoiBox(module_handle, module_id, param_name, data):
    return _get_global_object(module_handle, module_id, param_name, data)


def SetGlobalRoiBox(module_handle, module_id, param_name, data):
    return _set_global_object(module_handle, module_id, param_name, data)


def GetGlobalCircle(module_handle, module_id, param_name, data):
    return _get_global_object(module_handle, module_id, param_name, data)


def SetGlobalCircle(module_handle, module_id, param_name, data):
    return _set_global_object(module_handle, module_id, param_name, data)


def GetGlobalPoint(module_handle, module_id, param_name, data):
    return _get_global_object(module_handle, module_id, param_name, data)


def SetGlobalPoint(module_handle, module_id, param_name, data):
    return _set_global_object(module_handle, module_id, param_name, data)


def GetGlobalLine(module_handle, module_id, param_name, data):
    return _get_global_object(module_handle, module_id, param_name, data)


def SetGlobalLine(module_handle, module_id, param_name, data):
    return _set_global_object(module_handle, module_id, param_name, data)


def GetGlobalRoiAnnulus(module_handle, module_id, param_name, data):
    return _get_global_object(module_handle, module_id, param_name, data)


def SetGlobalRoiAnnulus(module_handle, module_id, param_name, data):
    return _set_global_object(module_handle, module_id, param_name, data)


def GetGlobalRect(module_handle, module_id, param_name, data):
    return _get_global_object(module_handle, module_id, param_name, data)


def SetGlobalRect(module_handle, module_id, param_name, data):
    return _set_global_object(module_handle, module_id, param_name, data)


def GetGlobalEllipse(module_handle, module_id, param_name, data):
    return _get_global_object(module_handle, module_id, param_name, data)


def SetGlobalEllipse(module_handle, module_id, param_name, data):
    return _set_global_object(module_handle, module_id, param_name, data)


def GetGlobalRoiPolygon(module_handle, module_id, param_name, data):
    return _get_global_object(module_handle, module_id, param_name, data)


def SetGlobalRoiPolygon(module_handle, module_id, param_name, data):
    return _set_global_object(module_handle, module_id, param_name, data)


def GetGlobalFixture(module_handle, module_id, param_name, data):
    return _get_global_object(module_handle, module_id, param_name, data)


def SetGlobalFixture(module_handle, module_id, param_name, data):
    return _set_global_object(module_handle, module_id, param_name, data)


def GetGlobalArrayValue(module_handle, module_id, param_name):
    return _as_list(module_handle.GetGlobal(int(module_id), _name(param_name)))


def SetGlobalArrayValue(module_handle, module_id, param_name, data):
    return _write_global(module_handle, module_id, param_name, _as_list(data))
