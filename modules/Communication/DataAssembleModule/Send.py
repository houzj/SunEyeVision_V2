
# hex data assembly demo
# 二进制数据组装脚本文件示例

import struct
import binascii

def packMessage(info):
    """
    hex data pack fcuntion
    :param info: List,input params values build up list, the param index is the sanme as the
	             interface index. eg:['12','34','3.45']
				 the params of list is of type string, Users convert to the required format on demand
    :return: assembly string
	数据组装函数
    :param info: 输入参数由界面控制,输入参数组成的List,例如:['12','34','3.45']
                 List数组都为string类型，用户按需转成所需要的格式
    :return: 返回组装字符串
    """
    #eg: hex format: 10 00 3A nInput1 nInput2 
    nHead= 0x1000
    nNo = 0x3A 
    info = eval(info)
    nInput1 = int(info[0])
    nInput2 = int(info[1])
    packStruct = struct.Struct('>HBii')
    # pack to hex data
    hex_data = packStruct.pack(nHead,nNo,nInput1,nInput2)
    # hex data convert to hex string 
    # result = binascii.b2a_hex(hex_data).decode('utf-8')
    return hex_data