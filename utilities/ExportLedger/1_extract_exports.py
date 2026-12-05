# -*- coding: utf-8 -*-
"""第 1 步：从原厂函数表提取 242 个服务端导出（233 VM_M_* + 9 PF_M_*）及其日志签名。

输入：docs/07-工具逆向/native/ModuleFrame/functions_0.tsv
      docs/07-工具逆向/native/PlatformManager/functions.tsv
      docs/07-工具逆向/native/<模块>/<序号>_<地址>_<名称>.c（逐项伪代码）
输出：.testdata/exports-all.tsv  列 = 模块 地址 导出名 伪代码文件 签名
运行顺序：1 → 2 → 3
"""
import io, os, re, collections

MF = 'docs/07-工具逆向/native/ModuleFrame'
PM = 'docs/07-工具逆向/native/PlatformManager'


def load(path):
    rows = [l.rstrip('\n').split('\t') for l in io.open(path, encoding='utf-8') if l.strip()]
    head, body = rows[0], rows[1:]
    return head, body


def index_dir(d):
    idx = {}
    for f in os.listdir(d):
        m = re.match(r'\d+_([0-9a-f]+)_.*\.c$', f)
        if m:
            idx[m.group(1)] = f
    return idx


def signature(path, name):
    s = io.open(path, encoding='utf-8', errors='ignore').read()
    # 优先取包含 name( 的日志格式串
    for m in re.finditer(r'"([^"]*' + re.escape(name) + r'\([^"]*)"', s):
        cand = m.group(1)
        if 'return code' in cand or '%s@%d' in cand:
            return cand.replace('[%s@%d] ', '').replace(' return code: %s', '')
    for m in re.finditer(r'"([^"]*' + re.escape(name) + r'\([^"]*)"', s):
        return m.group(1)
    return ''


mf_head, mf_body = load(os.path.join(MF, 'functions_0.tsv'))
pm_head, pm_body = load(os.path.join(PM, 'functions.tsv'))
mf_idx = index_dir(MF)
pm_idx = index_dir(PM)

rows = []
for a, n in [(r[1], r[2]) for r in mf_body if len(r) > 2 and r[2].startswith('VM_M_')]:
    f = mf_idx.get(a, '')
    sig = signature(os.path.join(MF, f), n) if f else ''
    rows.append(('ModuleFrame', a, n, f, sig))
for a, n in [(r[1], r[2]) for r in pm_body if len(r) > 2 and r[2].startswith('PF_M_')]:
    f = pm_idx.get(a, '')
    sig = signature(os.path.join(PM, f), n) if f else ''
    rows.append(('PlatformManager', a, n, f, sig))

io.open('.testdata/exports-all.tsv', 'w', encoding='utf-8').write(
    '\n'.join('\t'.join([d, a, n, f, sig]) for d, a, n, f, sig in rows))

print('总数', len(rows), '有签名', sum(1 for r in rows if r[4]))
nosig = [r[2] for r in rows if not r[4]]
print('无签名数', len(nosig))
print('\n'.join(nosig[:20]))
print('--- 样例签名')
for r in rows[:6]:
    print(r[2], '=>', r[4][:90])
