# -*- coding: utf-8 -*-
"""脚本基本方法操作类（原厂 Logic/PyShellModule/ShellOperate.py 的等价实现）。

接口与原厂一致：ShOperate.InitValue(data) 绑定四个句柄，Get/SetXxxValue 读写模块变量，
GetGlobalXxx/SetGlobalXxx 读写全局变量与局部变量，PrintMsg 输出调试信息。

data 结构（宿主注入）：
    data[0] 输入句柄
    data[1] 输出句柄
    data[2] 模块句柄（调试输出）
    data[3] 模块 ID
"""

import libShTool as stool
from libShTool import *


def name_docorator(func):
    """变量名统一加 % 前缀后缀，与原厂保持一致。"""

    def wrap_function(*args):
        params = list(args)[1:]
        new_args = list()
        for index in range(len(params)):
            if index == 0 and isinstance(params[index], str) and not params[index].startswith('%'):
                new_args.insert(index, "%" + params[index] + "%")
            else:
                new_args.insert(index, params[index])
        new_args.insert(0, args[0])
        return func(*tuple(new_args))

    return wrap_function


class ShOperate(object):

    def __init__(self):
        self.inhandle = None
        self.outhandle = None
        self.modulehandle = None
        self.moduleId = None

    def InitValue(self, data):
        self.inhandle = data[0]
        self.outhandle = data[1]
        self.modulehandle = data[2]
        self.moduleId = data[3]

    def RepairName(self, oldname):
        return "%" + oldname + "%"

    # ---- 全局变量 ----

    @name_docorator
    def GetGlobalSimpleVar(self, varModuleId, paramName):
        return stool.GetGlobalSimpleVar(self.modulehandle, varModuleId, paramName)

    @name_docorator
    def SetGlobalSimpleVar(self, varModuleId, paramName, data):
        return stool.SetGlobalSimpleVar(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def GetGlobalPointSet(self, varModuleId, paramName, data):
        return stool.GetGlobalPointSet(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def SetGlobalPointSet(self, varModuleId, paramName, data):
        return stool.SetGlobalPointSet(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def GetGlobalImageData(self, varModuleId, paramName, data):
        return stool.GetGlobalImageData(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def SetGlobalImageData(self, varModuleId, paramName, data):
        return stool.SetGlobalImageData(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def GetGlobalRoiBox(self, varModuleId, paramName, data):
        return stool.GetGlobalRoiBox(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def SetGlobalRoiBox(self, varModuleId, paramName, data):
        return stool.SetGlobalRoiBox(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def GetGlobalCircle(self, varModuleId, paramName, data):
        return stool.GetGlobalCircle(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def SetGlobalCircle(self, varModuleId, paramName, data):
        return stool.SetGlobalCircle(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def GetGlobalPoint(self, varModuleId, paramName, data):
        return stool.GetGlobalPoint(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def SetGlobalPoint(self, varModuleId, paramName, data):
        return stool.SetGlobalPoint(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def GetGlobalLine(self, varModuleId, paramName, data):
        return stool.GetGlobalLine(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def SetGlobalLine(self, varModuleId, paramName, data):
        return stool.SetGlobalLine(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def GetGlobalRoiAnnulus(self, varModuleId, paramName, data):
        return stool.GetGlobalRoiAnnulus(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def SetGlobalRoiAnnulus(self, varModuleId, paramName, data):
        return stool.SetGlobalRoiAnnulus(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def GetGlobalRect(self, varModuleId, paramName, data):
        return stool.GetGlobalRect(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def SetGlobalRect(self, varModuleId, paramName, data):
        return stool.SetGlobalRect(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def GetGlobalEllipse(self, varModuleId, paramName, data):
        return stool.GetGlobalEllipse(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def SetGlobalEllipse(self, varModuleId, paramName, data):
        return stool.SetGlobalEllipse(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def GetGlobalRoiPolygon(self, varModuleId, paramName, data):
        return stool.GetGlobalRoiPolygon(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def SetGlobalRoiPolygon(self, varModuleId, paramName, data):
        return stool.SetGlobalRoiPolygon(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def GetGlobalFixture(self, varModuleId, paramName, data):
        return stool.GetGlobalFixture(self.modulehandle, varModuleId, paramName, data)

    @name_docorator
    def SetGlobalFixture(self, varModuleId, paramName, data):
        return stool.SetGlobalFixture(self.modulehandle, varModuleId, paramName, data)

    # ---- 模块变量：标量 ----

    @name_docorator
    def GetIntValue(self, paramName):
        return stool.GetIntValue(self.inhandle, paramName)

    @name_docorator
    def SetIntValue(self, paramName, paramValue):
        return stool.SetIntValue(self.outhandle, paramName, paramValue)

    @name_docorator
    def GetIntArrayValue(self, paramName):
        return stool.GetIntArrayValue(self.inhandle, paramName)

    @name_docorator
    def SetIntArrayValue(self, paramName, paramValue):
        return stool.SetIntArrayValue(self.outhandle, paramName, paramValue)

    @name_docorator
    def GetFloatValue(self, paramName):
        return stool.GetFloatValue(self.inhandle, paramName)

    @name_docorator
    def SetFloatValue(self, paramName, paramValue):
        return stool.SetFloatValue(self.outhandle, paramName, paramValue)

    @name_docorator
    def GetFloatArrayValue(self, paramName):
        return stool.GetFloatArrayValue(self.inhandle, paramName)

    @name_docorator
    def SetFloatArrayValue(self, paramName, paramValue):
        return stool.SetFloatArrayValue(self.outhandle, paramName, paramValue)

    @name_docorator
    def GetStringValue(self, paramName):
        return stool.GetStringValue(self.inhandle, paramName)

    @name_docorator
    def SetStringValue(self, paramName, paramValue):
        return stool.SetStringValue(self.outhandle, paramName, paramValue)

    @name_docorator
    def GetStringArrayValue(self, paramName):
        return stool.GetStringArrayValue(self.inhandle, paramName)

    @name_docorator
    def SetStringArrayValue(self, paramName, paramValue):
        return stool.SetStringArrayValue(self.outhandle, paramName, paramValue)

    @name_docorator
    def GetByteValue(self, paramName):
        return stool.GetByteValue(self.inhandle, paramName)

    @name_docorator
    def SetByteValue(self, paramName, paramValue):
        return stool.SetByteValue(self.outhandle, paramName, paramValue)

    # ---- 模块变量：组合类型 ----

    @name_docorator
    def GetImageDataValue(self, paramName, subNames, data):
        return stool.GetImageDataValue(self.inhandle, paramName, subNames, data)

    @name_docorator
    def SetImageDataValue(self, paramName, subNames, data):
        return stool.SetImageDataValue(self.outhandle, paramName, subNames, data)

    @name_docorator
    def GetRoiBoxValue(self, paramName, subNames, data):
        return stool.GetRoiBoxValue(self.inhandle, paramName, subNames, data)

    @name_docorator
    def SetRoiBoxValue(self, paramName, subNames, data):
        return stool.SetRoiBoxValue(self.outhandle, paramName, subNames, data)

    @name_docorator
    def GetRoiAnnulusValue(self, paramName, subNames, data):
        return stool.GetRoiAnnulusValue(self.inhandle, paramName, subNames, data)

    @name_docorator
    def SetRoiAnnulusValue(self, paramName, subNames, data):
        return stool.SetRoiAnnulusValue(self.outhandle, paramName, subNames, data)

    @name_docorator
    def GetRoiPolygonValue(self, paramName, subNames, data):
        return stool.GetRoiPolygonValue(self.inhandle, paramName, subNames, data)

    @name_docorator
    def SetRoiPolygonValue(self, paramName, subNames, data):
        return stool.SetRoiPolygonValue(self.outhandle, paramName, subNames, data)

    @name_docorator
    def GetPointValue(self, paramName, subNames, data):
        return stool.GetPointValue(self.inhandle, paramName, subNames, data)

    @name_docorator
    def SetPointValue(self, paramName, subNames, data):
        return stool.SetPointValue(self.outhandle, paramName, subNames, data)

    @name_docorator
    def GetLineValue(self, paramName, subNames, data):
        return stool.GetLineValue(self.inhandle, paramName, subNames, data)

    @name_docorator
    def SetLineValue(self, paramName, subNames, data):
        return stool.SetLineValue(self.outhandle, paramName, subNames, data)

    @name_docorator
    def GetFixtureValue(self, paramName, subNames, data):
        return stool.GetFixtureValue(self.inhandle, paramName, subNames, data)

    @name_docorator
    def SetFixtureValue(self, paramName, subNames, data):
        return stool.SetFixtureValue(self.outhandle, paramName, subNames, data)

    @name_docorator
    def GetCircleValue(self, paramName, subNames, data):
        return stool.GetCircleValue(self.inhandle, paramName, subNames, data)

    @name_docorator
    def SetCircleValue(self, paramName, subNames, data):
        return stool.SetCircleValue(self.outhandle, paramName, subNames, data)

    @name_docorator
    def GetRectValue(self, paramName, subNames, data):
        return stool.GetRectValue(self.inhandle, paramName, subNames, data)

    @name_docorator
    def SetRectValue(self, paramName, subNames, data):
        return stool.SetRectValue(self.outhandle, paramName, subNames, data)

    @name_docorator
    def GetEllipseValue(self, paramName, subNames, data):
        return stool.GetEllipseValue(self.inhandle, paramName, subNames, data)

    @name_docorator
    def SetEllipseValue(self, paramName, subNames, data):
        return stool.SetEllipseValue(self.outhandle, paramName, subNames, data)

    @name_docorator
    def GetPointSetValue(self, paramName, data):
        return stool.GetPointSetValue(self.inhandle, paramName, data)

    @name_docorator
    def SetPointSetValue(self, paramName, paramValue):
        return stool.SetPointSetValue(self.outhandle, paramName, paramValue)

    # ---- 调试 ----

    def PrintMsg(self, message):
        stool.PrintMsg(self.modulehandle, str(message))
