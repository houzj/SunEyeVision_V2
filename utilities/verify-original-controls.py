#!/usr/bin/env python3
"""原厂独立界面控件(UserControl)迁移完整性排查（2026-12-12 用户要求建立）。

背景：数据分类工具报错暴露一类系统性遗漏——原厂界面是独立 UserControl，
本仓迁移时把界面"摊平"成自研 DataTemplate。静态判据（声明哈希/代码 diff）
抓不到这种"界面是自研摊平"的问题。本脚本拿原厂所有 UserControl 做分母，
与本仓的类名做差集，找出哪些工具的界面控件还没迁。

口径：
  分母 = legacy/docs/07-工具逆向/decompiled/ModuleControls/ 下所有有 x:Class 的 xaml 的类名
  分子 = framework/controls/tools/host/gateway 下 .cs/.xaml 里出现的类名（含 x:Class）
  差集 = 原厂有、本仓无同名类 → 疑似"界面自研摊平/未迁"
  进一步分类：该类在不在原厂 datatemplate/paramusercontroldatatemplate.xaml 被引用
              → 在 = 直接影响参数页；不在 = 弹窗/子面板

用法: python utilities/verify-original-controls.py
"""
import os
import re

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
os.chdir(ROOT)
R = 'legacy/docs/07-工具逆向/decompiled/ModuleControls'

# 1) 原厂所有 UserControl 类
orig_uc = {}
for d in sorted(os.listdir(R)):
    dp = os.path.join(R, d)
    if not os.path.isdir(dp):
        continue
    for root, _, fns in os.walk(dp):
        for f in fns:
            if not f.endswith('.xaml'):
                continue
            try:
                s = open(os.path.join(root, f), encoding='utf-8-sig', errors='ignore').read()
            except Exception:
                continue
            m = re.search(r'x:Class="([^"]+)"', s)
            if m:
                cls = m.group(1).split('.')[-1]
                orig_uc.setdefault(cls, []).append((d, os.path.relpath(os.path.join(root, f), dp)))

# 2) 本仓类名全集
local = set()
for top in ['framework', 'controls', 'tools', 'host', 'gateway']:
    for root, _, fns in os.walk(top):
        if 'obj' in root.split(os.sep) or 'bin' in root.split(os.sep):
            continue
        for f in fns:
            if f.endswith('.cs') or f.endswith('.xaml'):
                try:
                    s = open(os.path.join(root, f), encoding='utf-8-sig', errors='ignore').read()
                except Exception:
                    continue
                local.add(f[:-3])
                for m in re.finditer(r'x:Class="([^"]+)"', s):
                    local.add(m.group(1).split('.')[-1])

# 3) 差集 + 影响面分类
missing = {c: w for c, w in orig_uc.items() if c not in local}
param_page, other = [], []
for cls, where in sorted(missing.items()):
    d = where[0][0]
    dt = os.path.join(R, d, 'datatemplate', 'paramusercontroldatatemplate.xaml')
    in_param = False
    if os.path.exists(dt):
        dtxt = open(dt, encoding='utf-8-sig', errors='ignore').read()
        in_param = f'<local:{cls}' in dtxt
    (param_page if in_param else other).append((cls, d))

print('== 原厂独立界面控件迁移排查 ==')
print(f'原厂 UserControl 类: {len(orig_uc)}')
print(f'本仓缺同名类: {len(missing)}')
print(f'\n[直接影响参数页] {len(param_page)} 个（高优先：界面可能自研摊平）:')
for cls, d in param_page:
    print(f'  {cls:45s} <- {d}')
print(f'\n[弹窗/子面板] {len(other)} 个（中优先：功能可能缺失）:')
for cls, d in other:
    print(f'  {cls:45s} <- {d}')
print('\n说明：缺同名类 ≠ 一定是 bug（本仓可能用不同类名实现），需逐个核对。')
print('数据分类(DataClassificationParam)已确认是自研摊平，队员照搬原厂中。')
