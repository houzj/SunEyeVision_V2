
# hex data parsing demo 
# 数据解析脚本文件示例
import struct

def getOutputParam():
    """
    definition output params,this params will be displayed on interface of VM
    : return:the dict of params,the key value is parameter name,the length of parameter name does not exceed 32.
            the value of dict is parameter type.the parameter type only support string，int，float.
    eg：definition three params
	获取输出参数
    : return:返回输出参数字典，字典的key值为输出参数名称，大小不超过32个字符长度
            value值为类型，只支持string，int，float，三种类型
    示例：定义三个输出参数
    """
    params = {}
    params['outPut1'] = 'int'
    params['outPut2'] = 'float'
    params['outPut3'] = 'string'
    return params 


def handleMessage(info):
    '''
    unpack message
    ：param info: hex string eg: 0000006400000012
    ：return: dict. the key value is parameter name, the value of dict is parameter value
    eg: info = 0000006400000064   two int params build up hex data string
	处理数据函数
    ：param info: 16进制字符串
    ：return: 输出参数字典，key为getOutputParam函数中定义过的参数名称，value为具体值
    示例: 传入的参数为两个int二进制:00 00 00 64 00 00 00 64
    '''
    # hex data string convert to hex data
    info = bytearray.fromhex(info)
    params = {}
    outData = struct.unpack('>ii',info)
    params['outPut1'] = outData[0]
    params['outPut2'] = outData[1]
    return params