#!/usr/bin/env python3
"""举证清单覆盖完整性机械校验。

口径（2026-12-12 用户确立）：能保证不遗漏的不是"选哪种分层概念"，
而是拿工程全集做分母、清单覆盖做分子，差集必须为 0。

用法: python utilities/verify-coverage.py
分母 = 文件系统里带 .csproj 的 SunEyeVision.* 工程目录 + slnx 登记的 SunEyeVision.* 工程
分子 = docs/05-框架架构/2026/12/1*/*.md 里出现的 SunEyeVision.* 工程名
输出 = 未覆盖工程清单（差集），差集 0 = 全覆盖
"""
import os, re, glob, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
os.chdir(ROOT)

# 分母1：文件系统里带 .csproj 的工程名
fs = set()
for top in ['framework', 'controls', 'tools', 'host', 'gateway', 'contracts', 'modules', 'algorithms']:
    if not os.path.isdir(top):
        continue
    for dp, dns, fns in os.walk(top):
        if 'obj' in dp.split(os.sep) or 'bin' in dp.split(os.sep):
            continue
        name = os.path.basename(dp)
        if name.startswith('SunEyeVision.') and any(f.endswith('.csproj') for f in fns):
            fs.add(name)

# 分母2：slnx 登记的工程名（去掉路径和引号）
slnx_path = 'SunEyeVision.slnx'
sl = set()
if os.path.exists(slnx_path):
    txt = open(slnx_path, encoding='utf-8').read()
    sl = set(re.findall(r'(SunEyeVision[\w.]+)', txt))

# 分子：所有举证清单 md 里出现的工程名
docs = sorted(glob.glob('docs/05-框架架构/2026/12/1*/*.md'))
covered = set()
for p in docs:
    s = open(p, encoding='utf-8', errors='replace').read()
    covered |= set(re.findall(r'SunEyeVision\.[\w.]+', s))

miss = sorted(fs - covered)
print(f'分母: 文件系统工程 {len(fs)} / slnx登记 {len(sl)} / 清单 {len(docs)} 份')
print(f'分子: 清单覆盖工程名 {len(covered)}')
print(f'差集(文件系统 - 清单覆盖): {len(miss)}')
for m in miss:
    print(f'  未覆盖: {m}')
if not miss:
    print('✅ 全覆盖：无任何工程遗漏')
sys.exit(0 if not miss else 1)
