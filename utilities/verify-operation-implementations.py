#!/usr/bin/env python3
"""Operation 声明 vs 实现差集校验（2026-12-12 用户要求建立）。

背景：图形收集"添加后重开打不开"根因——本仓 modules/Group.xml 照搬了
<OperationName>GetSelectedObjectNameOperation</OperationName> 声明，但实现类
GetSelectedObjectNameOperation.cs 从未迁移。重开克隆参数树时
OperationManager 按全名在 ActivatorWrap.TypeTable 找不到类 → "is unKnown"
→ 参数页打不开。这类"声明迁了、实现漏迁"静态 diff 看不出（XML 哈希是一致的）。

口径：
  分母 = modules/**/*.xml 里所有 <OperationName>XXX</OperationName> 的 XXX 去重
  分子 = framework/controls 下所有 class XXX 定义（Operation 实现类）
  差集 = 声明了但代码里没有类 → 运行时 "is unKnown" 的高危项
  排除 = ActivatorWrap.IgnoreUnknown 场景/白名单（如有确凿理由）

用法: python utilities/verify-operation-implementations.py
退出码 0 = 无差集；1 = 有差集（需逐个裁决）
"""
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
os.chdir(ROOT)

declared = {}
for top in ['modules']:
    for root, _, fns in os.walk(top):
        if 'obj' in root.split(os.sep):
            continue
        for fn in fns:
            if not fn.endswith('.xml'):
                continue
            fp = os.path.join(root, fn)
            try:
                s = open(fp, encoding='utf-8-sig', errors='ignore').read()
            except Exception:
                continue
            for m in re.finditer(r'<OperationName>([^<]+)</OperationName>', s):
                declared.setdefault(m.group(1).strip(), []).append(fp)

implemented = set()
for top in ['framework', 'controls', 'tools', 'gateway', 'host']:
    for root, _, fns in os.walk(top):
        if 'obj' in root.split(os.sep) or 'bin' in root.split(os.sep):
            continue
        for fn in fns:
            if not fn.endswith('.cs'):
                continue
            try:
                s = open(os.path.join(root, fn), encoding='utf-8-sig', errors='ignore').read()
            except Exception:
                continue
            for m in re.finditer(r'\bclass\s+(\w+)\s*:', s):
                implemented.add(m.group(1))

missing = sorted(k for k in declared if k not in implemented)

print('== Operation 声明 vs 实现差集校验 ==')
print(f'XML 声明的 OperationName 去重: {len(declared)}')
print(f'代码中 Operation 类: {len(implemented)}')
print(f'声明了但无实现类: {len(missing)}')
for k in missing:
    print(f'  [缺失] {k}')
    for fp in sorted(set(declared[k]))[:3]:
        print(f'          声明于 {fp}')
if missing:
    print('\n结论: 这些 Operation 运行时会报 "is unKnown"（克隆参数树/加载参数页失败）。')
    sys.exit(1)
print('\n结论: 所有声明的 Operation 都有实现类。')
sys.exit(0)
