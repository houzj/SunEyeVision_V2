# -*- coding: utf-8 -*-
"""脚本变量访问辅助（原厂 Logic/PyShellModule/ioHelper.py 的等价实现）。

用法与原厂一致：

    from ioHelper import *

    def Process(data) -> int:
        moduleVar = IoHelper(data, INIT_MODULE_VAR)
        globalVar = IoHelper(data, INIT_GLOBAL_VAR)
        width = moduleVar.width + 100
        moduleVar.out0 = width / 2 + 20
        return 0

输入变量只读，输出变量写入后由宿主在脚本结束时统一回传。
"""

from ShellOperate import *
from 组合数据类型字段定义 import *

INT_MAX = 2147483647
INT_MIN = -2147483647 - 1

FLT_MAX = 3.402823466e38
FLT_MIN = -3.402823466e38

INIT_MODULE_VAR = 0
INIT_GLOBAL_VAR = 1
INIT_LOCAL_VAR = 2

# 是否打印调试信息
debug_print = False

_sop = ShOperate()

# 本次执行创建的 IoHelper 实例（脚本结束时由宿主统一回传输出变量）
_instances = []


def InitValue(data):
    return _sop.InitValue(data)


def flush_all():
    """把所有活动的 IoHelper 实例的输出变量回传到模块端口。"""
    for helper in list(_instances):
        helper._release()


def DebugMsg(data):
    if debug_print:
        return _sop.PrintMsg(data)


def PrintMsg(msg):
    return _sop.PrintMsg(msg)


# 变量类型 -> 期望的 Python 类型（用于输出变量类型校验）
dict_type = {
    'int': "int", 'int[]': "int",
    'float': "float", 'float[]': "float",
    'string': "str", 'string[]': "str",
    'byte': "bytes",
    'IMAGE': "ImageData",
    'ROIBOX': "RoiBox",
    'ROIANNULUS': "RoiAnnulus",
    'ROIPOLYGON': "RoiPolygon",
    'POINT': "Point",
    'LINE': "Line",
    'FIXTURE': "Fixture",
    'CIRCLE': "Circle",
    'ANNULUS': "RoiAnnulus",
    'POLYGON': "RoiPolygon",
    'Rect': "Rect",
    'RECT': "Rect",
    'ELLIPSE': "ELLIPSE",
    'pointset': "PointSet",
}

# 组合类型 -> 读取方法名后缀
_OBJECT_TYPES = {
    'IMAGE': 'ImageDataValue',
    'ROIBOX': 'RoiBoxValue',
    'ROIANNULUS': 'RoiAnnulusValue',
    'ROIPOLYGON': 'RoiPolygonValue',
    'ANNULUS': 'RoiAnnulusValue',
    'POLYGON': 'RoiPolygonValue',
    'POINT': 'PointValue',
    'LINE': 'LineValue',
    'FIXTURE': 'FixtureValue',
    'CIRCLE': 'CircleValue',
    'Rect': 'RectValue',
    'RECT': 'RectValue',
    'ELLIPSE': 'EllipseValue',
    'pointset': 'PointSetValue',
}

_SCALAR_TYPES = ('int', 'int[]', 'float', 'float[]', 'string', 'string[]', 'byte')


def _normalize(var_table):
    """把 {"%name%": {"type": .., "value": ..}} 归一为 {"name": {...}}。"""
    result = {}
    if not var_table:
        return result
    for key in var_table:
        result[str(key).strip("%")] = var_table[key]
    return result


def _make_object(var_type):
    type_name = dict_type.get(var_type)
    if type_name is None:
        return None
    return globals()[type_name]()


def checkVarType(vars, expect_type) -> bool:
    if isinstance(vars, list):
        for item in vars:
            if False == isinstance(item, expect_type):
                return False
        return True
    return isinstance(vars, expect_type)


def CheckVarValid(vars) -> bool:
    if isinstance(vars, list):
        for item in vars:
            if isinstance(item, int) and not isinstance(item, bool):
                if item > INT_MAX or item < INT_MIN:
                    return False
            elif isinstance(item, float):
                if item > FLT_MAX or item < FLT_MIN:
                    return False
        return True
    if isinstance(vars, int) and not isinstance(vars, bool):
        return INT_MIN <= vars <= INT_MAX
    if isinstance(vars, float):
        return FLT_MIN <= vars <= FLT_MAX
    return True


class IoHelper(object):
    """模块变量 / 全局变量 / 局部变量访问对象。

    模块变量按属性访问（moduleVar.in0 / moduleVar.out0 = 1）；
    全局变量与局部变量按 GetValue/SetValue 访问。
    """

    def __init__(self, data, init_type):
        object.__setattr__(self, '_in', {})
        object.__setattr__(self, '_out', {})
        object.__setattr__(self, '_global', {})
        object.__setattr__(self, '_local', {})
        object.__setattr__(self, '_pending', {})
        object.__setattr__(self, '_kind', '')
        InitValue(data)
        if init_type == INIT_MODULE_VAR:
            object.__setattr__(self, '_in', _normalize(data[4]))
            object.__setattr__(self, '_out', _normalize(data[5]))
            object.__setattr__(self, '_kind', 'moduleVar')
        elif init_type == INIT_GLOBAL_VAR:
            object.__setattr__(self, '_global', _normalize(data[6]))
            object.__setattr__(self, '_kind', 'globalVar')
        elif init_type == INIT_LOCAL_VAR:
            object.__setattr__(self, '_local', _normalize(data[7]))
            object.__setattr__(self, '_kind', 'localVar')
        else:
            raise ValueError('IoHelper 初始化类型无效：' + str(init_type))
        _instances.append(self)

    def _release(self):
        """回传输出变量并移出活动实例列表（可重复调用）。"""
        if self not in _instances:
            return
        _instances.remove(self)
        if self.__dict__.get('_kind') == 'moduleVar':
            self.flush()

    # ---- 模块变量：属性访问 ----

    def __getattr__(self, name):
        if name.startswith('_'):
            raise AttributeError(name)
        info = self.__dict__['_in'].get(name)
        if info is None:
            outputs = self.__dict__['_out']
            if name in outputs:
                return self.__dict__['_pending'].get(name)
            raise AttributeError("脚本模块没有输入变量 '" + name + "'")
        var_type = info['type']
        if var_type in _SCALAR_TYPES:
            return _sop.__getattribute__('Get' + _scalar_method(var_type))(name)
        getter = getattr(_sop, 'Get' + _OBJECT_TYPES[var_type])
        return getter(name, _sub_names(info), _make_object(var_type))

    def __setattr__(self, name, value):
        if name.startswith('_'):
            object.__setattr__(self, name, value)
            return
        outputs = self.__dict__['_out']
        if name in outputs:
            self.__dict__['_pending'][name] = value
            return
        object.__setattr__(self, name, value)

    # ---- 输出回传 ----

    def flush(self):
        """把输出变量的值回传到模块端口（宿主在脚本结束时调用）。"""
        pending = self.__dict__['_pending']
        for name in list(pending.keys()):
            info = self.__dict__['_out'].get(name)
            value = pending[name]
            if info is None or value is None:
                continue
            var_type = info['type']
            if var_type in _SCALAR_TYPES:
                _check_output(name, value, var_type)
                setter = getattr(_sop, 'Set' + _scalar_method(var_type))
                setter(name, value)
            elif var_type in ('pointset',):
                getattr(_sop, 'Set' + _OBJECT_TYPES[var_type])(name, value)
            else:
                getattr(_sop, 'Set' + _OBJECT_TYPES[var_type])(name, _sub_names(info), value)

    def __del__(self):
        try:
            self._release()
        except Exception:
            pass

    # ---- 全局变量 / 局部变量 ----

    def _table(self):
        if self.__dict__['_kind'] == 'globalVar':
            return self.__dict__['_global']
        if self.__dict__['_kind'] == 'localVar':
            return self.__dict__['_local']
        return {}

    def getGLVar(self, keyName):
        table = self._table()
        if keyName in table:
            return table[keyName]
        for key in table:
            if str(key).strip('%') == keyName:
                return table[key]
        return None

    def GetValue(self, keyName):
        var_info = self.getGLVar(keyName)
        if var_info is None:
            return None
        var_type = var_info['type']
        module_id = int(var_info['module_id'])
        if var_type in _SCALAR_TYPES:
            return _sop.GetGlobalSimpleVar(module_id, keyName)
        getter = getattr(_sop, 'GetGlobal' + _OBJECT_TYPES[var_type])
        return getter(module_id, keyName, _make_object(var_type))

    def SetValue(self, keyName, varValue):
        var_info = self.getGLVar(keyName)
        if var_info is None:
            return None
        if varValue is None:
            return None
        var_type = var_info['type']
        module_id = int(var_info['module_id'])
        if var_type in _SCALAR_TYPES:
            _check_global_output(keyName, varValue, var_type)
            _sop.SetGlobalSimpleVar(module_id, keyName, varValue)
            return None
        if var_type in ('pointset',):
            getattr(_sop, 'SetGlobal' + _OBJECT_TYPES[var_type])(module_id, keyName, varValue)
            return None
        getattr(_sop, 'SetGlobal' + _OBJECT_TYPES[var_type])(module_id, keyName, varValue)
        return None


def _scalar_method(var_type):
    if var_type.startswith('int'):
        return 'IntArrayValue' if var_type.endswith(']') else 'IntValue'
    if var_type.startswith('float'):
        return 'FloatArrayValue' if var_type.endswith(']') else 'FloatValue'
    if var_type.startswith('string'):
        return 'StringArrayValue' if var_type.endswith(']') else 'StringValue'
    return 'ByteValue'


def _sub_names(info):
    raw = info.get('value')
    if not raw:
        return []
    return [part for part in str(raw).split('\r') if part]


def _check_output(name, value, var_type):
    expected = eval(dict_type[var_type])
    if not checkVarType(value, expected):
        _sop.PrintMsg('output variable "' + name + '" contains invalid type, should be "' + dict_type[var_type] + '"')
    elif not CheckVarValid(value):
        _sop.PrintMsg('output variable "' + name + '" contains invalid value')


def _check_global_output(name, value, var_type):
    expected = eval(dict_type[var_type])
    if not checkVarType(value, expected):
        _sop.PrintMsg('global variable ' + name + ' contains invalid type, should be "' + dict_type[var_type] + '"')
    elif not CheckVarValid(value):
        _sop.PrintMsg('global variable ' + name + ' contains invalid value')
