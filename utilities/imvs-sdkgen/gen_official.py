# -*- coding: utf-8 -*-
"""以原厂头文件为唯一真源，生成 C# 绑定。

输入：C:\\Program Files\\VisionMaster4.4.0\\Development\\V4.x\\Includes\\
  iMVS-6000PlatformSDKC.h        基础 C API
  iMVS-6000PlatformSDKC_IN.h     扩展 C API
  iMVS-6000PlatformSDKDefine.h   结构体 / 常量
  ErrorCodeDefine.h              错误码
输出：imvs-sdk/
  NativeMethods.cs   每个导出一个 [DllImport]
  Structs.cs         结构体
  NativeConstants.cs 数组长度等常量
  ErrorCodes.cs      错误码
"""
import os
import re
from collections import OrderedDict

INC = r'C:\Program Files\VisionMaster4.4.0\Development\V4.x\Includes'
BASE = os.path.dirname(os.path.abspath(__file__))
# 产物留在本目录：这是 P/Invoke 原厂 DLL 的离线对照工具，不进产品框架层、不进解决方案。
OUT = os.path.join(BASE, 'imvs-sdk')

DLL = 'iMVS-6000PlatformSDK.dll'

HEADER_FILES = [
    'iMVS-6000PlatformSDKC.h',
    'iMVS-6000PlatformSDKC_IN.h',
    'iMVS-6000PlatformSDKDefine.h',
    'ErrorCodeDefine.h',
]

# 声明源：主 C API 头 + 全部工具接口头（工厂函数也一并生成，保证 260 个声明无遗漏）。
DECL_HEADERS = HEADER_FILES[:2] + sorted(
    n for n in os.listdir(INC)
    if n.lower().endswith('.h') and n not in HEADER_FILES)


# 回调 pData 里出现的结构体：声明里看不到（通过 void* 传递），必须显式纳入。
EXTRA_STRUCTS = [
    'IMVS_PF_MODU_RES_INFO',
    'IMVS_PF_CIRCLEFIND_MODU_INFO',
    'IMVS_PF_MODULE_RESULT_INFO_LIST',
    'IMVS_PF_MODULE_RESULT_INFO',
    'IMVS_PF_OUTPUT_RESULT_INFO',
    'IMVS_PF_MODULE_STRING_VALUE',
    'IMVS_PF_MODULE_IMAGE_VALUE',
    'IMVS_PF_MODULE_CHUNK_VALUE',
    'IMVS_PF_MODULE_BYTEDATA_VALUE',
    'IMVS_PF_GROUP_RESULT_INFO',
    'IMVS_PF_CALCULATOR_RESULT_INFO',
    'IMVS_PF_OCRDL_RESULT_INFO',
]


def read(path):
    raw = open(path, 'rb').read()
    for enc in ('gbk', 'utf-8'):
        try:
            return raw.decode(enc)
        except UnicodeDecodeError:
            continue
    return raw.decode('latin-1', 'replace')


def strip_comments(text):
    text = re.sub(r'/\*.*?\*/', ' ', text, flags=re.S)
    text = re.sub(r'//[^\n]*', ' ', text)
    return text


# ---------------------------------------------------------------- 类型映射
SCALAR = {
    'void': 'void',
    'int': 'int',
    'unsigned int': 'uint',
    'unsigned': 'uint',
    'long': 'int',
    'unsigned long': 'uint',
    'short': 'short',
    'unsigned short': 'ushort',
    'char': 'byte',
    'signed char': 'sbyte',
    'unsigned char': 'byte',
    'long long': 'long',
    '__int64': 'long',
    'unsigned __int64': 'ulong',
    'float': 'float',
    'double': 'double',
    'bool': 'byte',
    'size_t': 'nuint',
}


def norm_type(text):
    """归一化类型文本：去 const、压缩空格、去 struct 前缀。"""
    text = text.replace('&', ' ')
    text = re.sub(r'\bconst\b', ' ', text)
    text = re.sub(r'\bstruct\b', ' ', text)
    text = re.sub(r'\bclass\b', ' ', text)
    return ' '.join(text.split())


def split_ptr(type_text):
    """'IMVS_PF_X * *' -> ('IMVS_PF_X', 2)；C++ 引用 & 等价于一级指针。"""
    stars = type_text.count('*') + type_text.count('&')
    base = type_text.replace('*', ' ').replace('&', ' ')
    return ' '.join(base.split()), stars


# ---------------------------------------------------------------- 解析声明
def parse_decls(text):
    pat = re.compile(
        r'IMVS_6000_PLATFORMSDK_API\s+(.*?)\s*__stdcall\s+(\w+)\s*\((.*?)\)\s*;', re.S)
    out = []
    for m in pat.finditer(text):
        ret_raw = ' '.join(m.group(1).split())
        name = m.group(2)
        params_raw = ' '.join(m.group(3).split())
        out.append({'name': name, 'ret': ret_raw, 'params_raw': params_raw})
    return out


FUNC_PTR = re.compile(r'^(.*?)\(\s*__stdcall\s*\*\s*(\w+)\s*\)\s*\((.*)\)$')


def parse_params(params_raw):
    """返回参数列表；每项 {kind, base, stars, name, cs, direction}"""
    if params_raw.strip() in ('', 'void'):
        return []
    # 按顶层逗号切分（函数指针参数内部也有逗号）
    parts, depth, cur = [], 0, ''
    for ch in params_raw:
        if ch == '(':
            depth += 1
        elif ch == ')':
            depth -= 1
        if ch == ',' and depth == 0:
            parts.append(cur)
            cur = ''
        else:
            cur += ch
    if cur.strip():
        parts.append(cur)

    result = []
    for raw in parts:
        item = ' '.join(raw.split())
        direction = 'IN'
        if item.startswith('INOUT '):
            direction = 'INOUT'
            item = item[6:]
        elif item.startswith('OUT '):
            direction = 'OUT'
            item = item[4:]
        elif item.startswith('IN '):
            direction = 'IN'
            item = item[3:]
        item = re.sub(r'^const\s+', '', item).strip()
        # C++ 默认实参（= 0 / = true / = NULL）不属于签名
        item = re.sub(r'\s*=\s*[^=]*$', '', item).strip()

        m = FUNC_PTR.match(item)
        if m:
            result.append({'kind': 'fnptr', 'base': 'void', 'stars': 1,
                           'name': m.group(2), 'direction': direction,
                           'signature': ' '.join(m.group(3).split())})
            continue

        # 末尾可能是 'name[8]'
        arr = None
        am = re.search(r'\[\s*([^\]]*)\]$', item)
        if am:
            arr = am.group(1).strip()
            item = item[:am.start()].strip()

        # 变量名是最后一个标识符
        nm = re.search(r'([A-Za-z_]\w*)\s*$', item)
        name = nm.group(1) if nm else 'arg'
        type_part = item[:nm.start()].strip() if nm else item
        base, stars = split_ptr(type_part)
        result.append({'kind': 'value', 'base': base, 'stars': stars,
                       'name': name, 'direction': direction, 'array': arr})
    return result


# ---------------------------------------------------------------- 解析结构体
def parse_structs(text):
    structs = OrderedDict()
    for m in re.finditer(
            r'typedef\s+struct\s+(\w+)?\s*\{(.*?)\}\s*(\w+)\s*;', text, re.S):
        body = m.group(2)
        name = m.group(3)
        fields = []
        for line in body.split(';'):
            line = ' '.join(line.split())
            if not line:
                continue
            fm = re.match(r'^(.*?)([A-Za-z_]\w*)\s*(\[\s*[^\]]*\s*\])?$', line)
            if not fm:
                continue
            type_part = fm.group(1).strip()
            fname = fm.group(2)
            arr = fm.group(3)[1:-1].strip() if fm.group(3) else None
            base, stars = split_ptr(type_part)
            fields.append({'base': base, 'stars': stars, 'name': fname, 'array': arr})
        structs[name] = fields
    return structs


def parse_defines(text):
    out = {}
    for m in re.finditer(r'(?m)^\s*#define\s+(\w+)\s+(\d+)\s*$', text):
        out[m.group(1)] = int(m.group(2))
    # 原厂把数组长度写成 const static unsigned int NAME = N;
    # 原厂把数组长度写成 const static unsigned int NAME = N;（类型可能两个词）
    for m in re.finditer(
            r'(?:const\s+static|static\s+const)\s+'
            r'(?:unsigned\s+|signed\s+)?(?:int|short|long|char|float|double)\s+'
            r'(\w+)\s*=\s*(\d+)\s*;', text):
        out[m.group(1)] = int(m.group(2))
    # enum { NAME = N };
    for m in re.finditer(r'(?m)^\s*(IMVS_\w+)\s*=\s*(\d+)\s*,?\s*$', text):
        out.setdefault(m.group(1), int(m.group(2)))
    return out


def parse_errors(text):
    out = []
    for m in re.finditer(
            r'const\s+int\s+(IMVS_EC_\w+)\s*=\s*(0[xX][0-9a-fA-F]+)\s*;\s*(?://\s*(.*))?', text):
        desc = (m.group(3) or '').strip()
        desc = re.sub(r'^CH:\s*', '', desc)
        desc = re.split(r'\|\s*EN:', desc)[0].strip()
        out.append((m.group(1), int(m.group(2), 16), desc))
    return out


# ---------------------------------------------------------------- C# 类型
def cs_scalar(base):
    return SCALAR.get(norm_type(base))


def cs_param(p, structs):
    """参数 -> (C# 声明类型, 说明)"""
    if p['kind'] == 'fnptr':
        return 'IntPtr'
    base = norm_type(p['base'])
    stars = p['stars']
    direction = p['direction']

    if p.get('array'):
        return 'IntPtr'

    if stars == 0:
        scalar = cs_scalar(base)
        if scalar:
            return scalar
        if base in structs:
            return base
        return 'IntPtr'

    if stars == 1:
        # OUT char* 是调用方提供的缓冲区，不能映射成 out byte（只会写 1 字节）。
        if base == 'char':
            return 'string' if direction == 'IN' else 'IntPtr'
        scalar = cs_scalar(base)
        if scalar and scalar != 'void':
            if direction == 'OUT':
                return 'out ' + scalar
            if direction == 'INOUT':
                return 'ref ' + scalar
        return 'IntPtr'

    if stars == 2:
        if direction == 'OUT':
            return 'out IntPtr'
        if direction == 'INOUT':
            return 'ref IntPtr'
        return 'IntPtr'

    return 'IntPtr'


def cs_return(ret):
    norm = norm_type(ret)
    base, stars = split_ptr(norm)
    if stars:
        return 'IntPtr'
    return cs_scalar(base) or 'IntPtr'


def closure(decls, structs, extra=()):
    """被声明直接/间接按值引用到的结构体集合；回调结果结构体另行显式指定。"""
    need = set()
    queue = []
    for extra_name in extra:
        if extra_name in structs and extra_name not in need:
            need.add(extra_name)
            queue.append(extra_name)
    for d in decls:
        for p in d['params']:
            base = norm_type(p['base'])
            if base in structs:
                if base not in need:
                    need.add(base)
                    queue.append(base)
        rb = norm_type(d['ret'])
        if rb in structs and rb not in need:
            need.add(rb)
            queue.append(rb)

    while queue:
        name = queue.pop()
        for f in structs[name]:
            fb = norm_type(f['base'])
            if fb in structs and f['stars'] == 0 and fb not in need:
                need.add(fb)
                queue.append(fb)
    return need


def emit_struct(name, fields, defines, structs):
    lines = ['[StructLayout(LayoutKind.Sequential)]',
             'public unsafe struct %s' % name,
             '{']
    for f in fields:
        base = norm_type(f['base'])
        arr = f['array']
        fname = f['name']
        if arr is not None:
            size = defines.get(arr)
            if size is None:
                try:
                    size = int(arr)
                except ValueError:
                    raise SystemExit('未知数组长度 %s（结构体 %s 字段 %s）' % (arr, name, fname))
            if f['stars'] == 0 and cs_scalar(base) in ('byte', 'sbyte', 'short', 'ushort',
                                                       'int', 'uint', 'long', 'ulong',
                                                       'float', 'double'):
                lines.append('    public fixed %s %s[%d];' % (cs_scalar(base), fname, size))
            elif f['stars'] == 0 and base == 'char':
                lines.append('    public fixed byte %s[%d];' % (fname, size))
            elif f['stars'] == 0 and base in structs:
                lines.append('    [MarshalAs(UnmanagedType.ByValArray, SizeConst = %d)]' % size)
                lines.append('    public %s[] %s;' % (base, fname))
            else:
                lines.append('    public fixed long %s[%d];' % (fname, size))
            continue

        if f['stars'] > 0:
            lines.append('    public IntPtr %s;' % fname)
            continue
        scalar = cs_scalar(base)
        if scalar:
            lines.append('    public %s %s;' % (scalar, fname))
        elif base in structs:
            lines.append('    public %s %s;' % (base, fname))
        else:
            lines.append('    public IntPtr %s;' % fname)
    lines.append('}')
    return '\n'.join(lines)


def emit_method(d):
    params = []
    for i, p in enumerate(d['params']):
        t = cs_param(p, STRUCTS)
        nm = p['name']
        if not re.match(r'^[A-Za-z_]\w*$', nm):
            nm = 'arg%d' % i
        params.append('%s %s' % (t, nm))
    ret = cs_return(d['ret'])
    sig = '%s %s(%s)' % (ret, d['name'], ', '.join(params))
    return sig


def emit_delegates(decls):
    """函数指针参数 -> delegate 声明。"""
    seen = OrderedDict()
    for d in decls:
        for p in d['params']:
            if p['kind'] != 'fnptr':
                continue
            inner = parse_params(p['signature'])
            key = p['signature']
            if key in seen:
                continue
            seen[key] = inner
    blocks = []
    for i, (sig, inner) in enumerate(seen.items()):
        params = []
        for j, q in enumerate(inner):
            t = cs_param(q, STRUCTS)
            t = t.replace('out ', '').replace('ref ', '')
            params.append('%s %s' % (t, q['name'] or ('arg%d' % j)))
        blocks.append('[UnmanagedFunctionPointer(CallingConvention.StdCall)]')
        blocks.append('internal delegate int NativeCallback%d(%s);' % (i, ', '.join(params)))
        blocks.append('')
    return '\n'.join(blocks), seen


def main():
    global STRUCTS
    texts = {}
    for name in sorted(set(DECL_HEADERS) | set(HEADER_FILES)):
        texts[name] = strip_comments(read(os.path.join(INC, name)))

    defines = {}
    for name in HEADER_FILES:
        for k, v in parse_defines(texts[name]).items():
            defines.setdefault(k, v)

    structs = {}
    for name in HEADER_FILES:
        structs.update(parse_structs(texts[name]))

    decls = []
    for name in DECL_HEADERS:
        decls.extend(parse_decls(texts[name]))

    for d in decls:
        d['params'] = parse_params(d['params_raw'])

    errors = parse_errors(texts['ErrorCodeDefine.h'])
    STRUCTS = structs

    need = closure(decls, structs, EXTRA_STRUCTS)
    os.makedirs(OUT, exist_ok=True)

    print('声明 %d / 结构体 %d（用到 %d）/ 常量 %d / 错误码 %d'
          % (len(decls), len(structs), len(need), len(defines), len(errors)))

    generic = r'''// <auto-generated>
// 由 sdkgen/gen_official.py 从原厂头文件生成，勿手改。
// 真源：C:\Program Files\VisionMaster4.4.0\Development\V4.x\Includes\
'''
    # 结构体
    blocks = [generic.rstrip('\n'), 'using System;',
              'using System.Runtime.InteropServices;', '',
              'namespace SunEyeVision.ImvsSdk.Native;', '']
    for name in structs:
        if name in need:
            blocks.append(emit_struct(name, structs[name], defines, structs))
            blocks.append('')
    open(os.path.join(OUT, 'Structs.cs'), 'w', encoding='utf-8').write('\n'.join(blocks))

    # 常量
    lines = [generic.rstrip('\n'), 'namespace SunEyeVision.ImvsSdk.Native;', '',
             '/// <summary>原厂头文件里的编译期常量。</summary>',
             'internal static class NativeConstants', '{']
    for k in sorted(defines):
        lines.append('    internal const int %s = %d;' % (k, defines[k]))
    lines.append('}')
    open(os.path.join(OUT, 'NativeConstants.cs'), 'w', encoding='utf-8').write('\n'.join(lines))

    # 错误码
    lines = [generic.rstrip('\n'), 'namespace SunEyeVision.ImvsSdk.Native;', '',
             '/// <summary>原厂错误码。</summary>',
             'public static class ImvsErrorCode', '{']
    for name, value, desc in errors:
        if desc:
            lines.append('    /// <summary>%s</summary>' % desc)
        lines.append('    public const int %s = unchecked((int)0x%08X);' % (name, value))
    lines.append('')
    lines.append('    /// <summary>错误码 -> 中文描述。</summary>')
    lines.append('    public static string Describe(int code)')
    lines.append('    {')
    lines.append('        switch (code)')
    lines.append('        {')
    for name, value, desc in errors:
        lines.append('            case %s: return "%s";' % (name, desc.replace('"', "'")))
    lines.append('            default: return "未知错误码 0x" + code.ToString("X8");')
    lines.append('        }')
    lines.append('    }')
    lines.append('}')
    open(os.path.join(OUT, 'ErrorCodes.cs'), 'w', encoding='utf-8').write('\n'.join(lines))

    # 原生方法
    delegates, _ = emit_delegates(decls)
    lines = [generic.rstrip('\n'),
             'using System;',
             'using System.Runtime.InteropServices;',
             '',
             'namespace SunEyeVision.ImvsSdk.Native;',
             '',
             '/// <summary>原厂导出声明，签名逐字来自头文件。</summary>',
             'internal static unsafe class NativeMethods',
             '{',
             '    private const string Dll = "%s";' % DLL,
             '']
    if delegates:
        lines.append(delegates)
    for d in decls:
        lines.append('    [DllImport(Dll, EntryPoint = "%s", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]'
                     % d['name'])
        lines.append('    internal static extern %s;' % emit_method(d))
        lines.append('')
    lines.append('}')
    open(os.path.join(OUT, 'NativeMethods.cs'), 'w', encoding='utf-8').write('\n'.join(lines))

    print('已写入', OUT)


STRUCTS = {}

if __name__ == '__main__':
    main()
