#!/usr/bin/env python3
"""【参考工具·不可作为判定依据】XAML StaticResource 定义顺序扫描。

⚠️ 警告：本脚本口径过粗——扫全仓报 107 处"违规"，其中大量在正常工作的
工具里（DataSort/IfBranch/Communication 等）。说明 WPF 同一 ResourceDictionary
内的 StaticResource 前向引用在很多情况下是合法的，"引用行<定义行"不等于错误。
真正的出错条件是更具体的（跨 MergedDictionary 边界/加载时机），本脚本未掌握该规律。
**禁止**据此批量修改 XAML，也**不接入**构建门禁。仅作人工排查时的参考线索。

（原始设计说明，保留供追溯：）

背景：同一个错误今天出现 4 次——StaticResource 要求「先定义后引用」，
照搬原厂模板/内联时把定义块放到了引用之后，构建 0 错但运行时报
「无法找到名为 XXX 的资源」。每次都靠打开工具才暴露。本脚本扫出
所有「同一 XAML 文件内 StaticResource 引用行 < 定义行」的项。

口径：
  对每个 controls/**/*.xaml：
    - 定义 = x:Key="K" 首次出现的行
    - 引用 = {StaticResource K} 出现的行
    - 若 引用行 < 定义行（同文件）→ 违规（WPF 运行时会找不到）
  跨文件引用（本文件无定义，靠 MergedDictionaries/父字典提供）不报——
  那是另一类问题（作用域），由运行情况暴露，本脚本只管顺序这一类。

用法: python utilities/verify-xaml-resource-order.py
退出码 0 = 无同文件顺序违规；1 = 有违规（构建门禁可拦）。
"""
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
os.chdir(ROOT)

violations = []
files_checked = 0
for top in ['controls', 'framework']:
    for root, _, fns in os.walk(top):
        if 'obj' in root.split(os.sep) or 'bin' in root.split(os.sep):
            continue
        for fn in fns:
            if not fn.endswith('.xaml'):
                continue
            fp = os.path.join(root, fn)
            try:
                lines = open(fp, encoding='utf-8-sig', errors='ignore').read().splitlines()
            except Exception:
                continue
            files_checked += 1
            defs = {}
            for i, line in enumerate(lines):
                for m in re.finditer(r'x:Key="([^"]+)"', line):
                    defs.setdefault(m.group(1), i)
            for i, line in enumerate(lines):
                for m in re.finditer(r'\{StaticResource ([^}]+)\}', line):
                    key = m.group(1)
                    if key in defs and defs[key] > i:
                        violations.append((fp, key, i + 1, defs[key] + 1))

print('== XAML StaticResource 定义顺序校验 ==')
print(f'扫描文件: {files_checked}')
print(f'同文件顺序违规: {len(violations)}')
for fp, key, ref, dfn in violations:
    print(f'  [违规] {fp}:{ref} 引用 {{StaticResource {key}}}，但定义在 :{dfn}（在后）')
if violations:
    print('\n结论: 这些项运行时可能报「无法找到资源」，需把定义移到引用之前。')
    sys.exit(1)
print('\n结论: 同文件内无先引用后定义的 StaticResource。')
sys.exit(0)
