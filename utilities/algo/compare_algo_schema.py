#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Compare the kernel algorithm parameter schemas (extracted by
extract_algo_schema.py) with the module-level Algorithm.xml files in modules/.

Read-only. Emits artifacts/algo-schema/INDEX.md and DIFF.md.

Mapping: the kernel DLL does not store algorithm names, only numeric resource
ids. We map a module package to a kernel schema by normalized parameter-name
overlap (F1). Every mapping prints its score; only high-confidence mappings are
diffed. Module-layer overrides declared in <pkg>AlgorithmTab.xml are annotated
so a kernel/module default difference is not mistaken for an implementation bug.
"""
import glob
import json
import os
import re
import xml.etree.ElementTree as ET

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
KERNEL_DIR = os.path.join(ROOT, 'artifacts', 'algo-schema', 'kernel')
OUT_DIR = os.path.join(ROOT, 'artifacts', 'algo-schema')

NAME_TAGS = ('Integer', 'Double', 'String', 'Bool', 'Enumeration', 'Long', 'Float', 'Short',
             'Binary', 'Text', 'Combination', 'Point', 'Line', 'Rectangle', 'Circle',
             'Polygon', 'Ellipse', 'Image', 'Region', 'Struct', 'Array')

# Explicit aliases: module Algorithm.xml name -> kernel schema name.
# Every entry is a factory spelling difference (typo or renamed field), not a
# semantic rewrite. Keep this table small and evidence-driven.
ALIASES = {
    'hightthreshold': 'highthreshold',
    'hightsoftthreshold': 'highsoftthreshold',
    'centrabiasweight': 'centerbiasweight',
    'normlizetype': 'normalizetype',
    'halfkernenlsize': 'halfkernelsize',
    'circularuty': 'circularity',
    'selectbycircularuty': 'selectbycircularity',
    'bolbimageenable': 'blobimageenable',
    'graytrackdistol': 'graytrackdisttol',
    'flawgraytrackdistol': 'flawgraytrackdisttol',
    'distol': 'disttol',
}

# Manual mappings where the F1 winner is ambiguous but the algorithm family is
# certain from the resource range / AlgorithmIndex / module semantics.
# value: (kernel resource id, evidence)
MANUAL = {
    'IMVSHPFeatureMatchModu': (806, 'match family 801-812; 415 is a location-family variant that shares only generic match keys'),
    'IMVSGrayMatchModuVA': (802, 'match family 801-812; gray-match keys'),
    'IMVSGrayMatchModu': (802, 'match family 801-812; gray-match keys'),
    'IMVSBlobFindModu': (401, 'content identical to probe artifact (declaration/BOM aside); tab indexes 0x06xx'),
    'IMVSEdgeFlawInspModu': (656, '17-param single-edge flaw set; MaxFlawNum/CaliperWidth/CaliperHeight'),
    'IMVSEdgePairFlawInspModu': (654, 'EdgePairIdealWidth + Edge0/1Polarity set'),
    'IMVSEdgeWidthFindModu': (407, 'EdgeWidthFindMode key; tab indexes 0x08xx'),
    'IMVSCaliperModu': (403, '78-param edge-pair caliper set; tab indexes 0x05xx'),
    'IMVSFastFeatureMatchModu': (808, 'fast match family'),
    'IMVSContourMatchModu': (811, 'tab AlgorithmIndex 0x10F16 present in kernel 811'),
}


def norm_name(n):
    s = n.lower()
    s = re.sub(r'[^a-z0-9]', '', s)
    s = ALIASES.get(s, s)
    for pre in ('mod', 'flaw', 'edgepair', 'edge', 'blob', 'min', 'max'):
        if s.startswith(pre) and len(s) > len(pre) + 2:
            s = s[len(pre):]
            break
    return s


def line_of(text, needle, start=0):
    pos = text.find(needle, start)
    return text.count('\n', 0, pos) + 1 if pos >= 0 else 0


def parse_kernel(path):
    text = open(path, encoding='utf-8-sig').read()
    # Factory XML is not always well-formed: some files keep commented-out
    # parameter blocks and unescaped '&' in descriptions.
    clean = re.sub(r'<!--.*?-->', '', text, flags=re.S)
    clean = re.sub(r'&(?!(?:[a-zA-Z]+|#\d+|#x[0-9a-fA-F]+);)', '&amp;', clean)
    root = ET.fromstring(clean)
    params = []
    for elem in root.iter():
        if elem.tag not in NAME_TAGS:
            continue
        name = elem.get('Name')
        if not name:
            continue
        block = {child.tag: (child.text or '').strip() for child in elem}
        enum = [((c.get('Name') or ''), (c.findtext('Value') or '').strip(),
                 (c.findtext('Description') or '').strip())
                for c in elem if c.tag == 'EnumEntry']
        params.append({
            'name': name, 'tag': elem.tag,
            'default': block.get('DefaultValue', block.get('CurValue', '')),
            'min': block.get('MinValue', ''), 'max': block.get('MaxValue', ''),
            'inc': block.get('IncValue', ''), 'enum': enum,
            'algindex': block.get('AlgorithmIndex', ''),
            'line': line_of(text, '<%s Name="%s"' % (elem.tag, name)),
        })
    return params


def parse_module(path):
    text = open(path, encoding='utf-8-sig', errors='replace').read()
    params = []
    for m in re.finditer(r'<ParamItem>\s*<Name>([^<]+)</Name>\s*<DefaultValue>([^<]*)</DefaultValue>', text, re.S):
        params.append({'name': m.group(1).strip(), 'default': m.group(2).strip(),
                       'line': text.count('\n', 0, m.start()) + 1})
    return params


def parse_tab(path):
    """name -> (DefaultValue, line). Only typed UI elements carry DefaultValue."""
    if not os.path.exists(path):
        return {}
    text = open(path, encoding='utf-8-sig', errors='replace').read()
    # Blank out comments while preserving offsets, so commented-out blocks are
    # not treated as active UI declarations.
    text = re.sub(r'<!--.*?-->', lambda m: '\n' * m.group(0).count('\n') + ' ' * (len(m.group(0)) - m.group(0).count('\n')), text, flags=re.S)
    out = {}
    tag_re = r'(?!(?:Category|Categorys|Items|Tabs|Tab|Triggers|Trigger|Setters|Setter|EnumEntrys|EnumEntry|GroupLinkItem)\b)[A-Za-z_]\w*'
    starts = [(m.start(), m.group(2)) for m in re.finditer(r'<(%s)\s+Name="([^"]+)"' % tag_re, text)]
    for m in re.finditer(r'<DefaultValue>([^<]*)</DefaultValue>', text):
        prev = [s for s in starts if s[0] < m.start()]
        if not prev:
            continue
        pos, name = prev[-1]
        if name not in out:
            out[name] = (m.group(1).strip(), text.count('\n', 0, pos) + 1)
    return out


def to_num(v):
    v = (v or '').strip()
    if not v:
        return None
    try:
        n = int(v, 0)
        # Kernel writes signed 32-bit defaults as unsigned hex (0xFFFFFFFF = -1).
        if v.lower().startswith('0x') and n >= 0x80000000:
            n -= 0x100000000
        return n
    except ValueError:
        pass
    try:
        return float(v)
    except ValueError:
        return None


def equal_value(a, b, enum=None):
    a = (a or '').strip()
    b = (b or '').strip()
    if a == '' or b == '':
        return a == b
    if a.lower() in ('true', 'false') or b.lower() in ('true', 'false'):
        mp = {'true': 1, 'false': 0}
        na, nb = mp.get(a.lower(), to_num(a)), mp.get(b.lower(), to_num(b))
        return na is not None and na == nb
    na, nb = to_num(a), to_num(b)
    if na is not None and nb is not None:
        return abs(float(na) - float(nb)) < 1e-9
    for ename, evalue, _ in (enum or []):
        if a.lower() == (ename or '').lower():
            return equal_value(evalue, b)
    return a.lower() == b.lower()


def same_default(mod_v, kern):
    mv = (mod_v or '').strip()
    if mv == '':
        return True, 'module-empty'
    if (kern.get('default') or '').strip() == '':
        return True, 'kernel-empty'
    return equal_value(mv, kern['default'], kern['enum']), ''


def default_note(mod_v, kern):
    notes = []
    if kern['enum']:
        n = to_num(kern['default'])
        vals = [to_num(e[1]) for e in kern['enum']]
        if n is not None and n not in vals:
            notes.append('内核默认 %s 不在枚举 %s 内' % (kern['default'], vals))
        mn = to_num(mod_v)
        if mn is not None and mn not in vals:
            notes.append('本仓默认 %s 不在内核枚举 %s 内' % (mod_v, vals))
    mn = to_num(mod_v)
    if mn is not None:
        lo, hi = to_num(kern['min']), to_num(kern['max'])
        if lo is not None and mn < lo:
            notes.append('本仓默认 < 内核 MinValue(%s)' % kern['min'])
        if hi is not None and mn > hi:
            notes.append('本仓默认 > 内核 MaxValue(%s)' % kern['max'])
    return notes


def load_modules():
    mods = []
    for p in sorted(glob.glob(os.path.join(ROOT, 'modules', '*', '*', '*Algorithm.xml'))):
        params = parse_module(p)
        rel = os.path.relpath(p, ROOT).replace('\\', '/')
        pkg = os.path.basename(os.path.dirname(p))
        cat = rel.split('/')[1]
        tab = parse_tab(os.path.join(os.path.dirname(p), pkg + 'AlgorithmTab.xml'))
        mods.append({'path': rel, 'pkg': pkg, 'cat': cat, 'params': params, 'tab': tab,
                     'names': {x['name'] for x in params}, 'manual': None,
                     'norm': {norm_name(x['name']) for x in params}})
    return mods


def main():
    index = json.load(open(os.path.join(KERNEL_DIR, 'index.json'), encoding='utf-8'))
    kernels = {}
    for item in index['items']:
        rid = item['resourceId']
        params = parse_kernel(os.path.join(KERNEL_DIR, item['file']))
        kernels[rid] = {'id': rid, 'params': params,
                        'names': {x['name'] for x in params},
                        'norm': {norm_name(x['name']) for x in params},
                        'bytes': item['bytes'], 'file': item['file'],
                        'first': item['firstParams']}
        pref = {}
        for x in params:
            try:
                p = int(x['algindex'], 0) >> 8
            except (TypeError, ValueError):
                continue
            pref[p] = pref.get(p, 0) + 1
        kernels[rid]['prefix'] = ('%#x' % max(pref, key=pref.get)) if pref else '-'
    mods = load_modules()

    # ---- map modules -> kernel schemas (F1 on normalized names) -------------
    for m in mods:
        scored = []
        for rid, k in kernels.items():
            hits = len(m['norm'] & k['norm'])
            f1 = 2.0 * hits / max(1, len(m['norm']) + len(k['norm']))
            cov_k = hits / float(max(1, len(k['norm'])))
            scored.append((f1, hits, cov_k, rid))
        scored.sort(reverse=True)
        f1, hits, cov_k, rid = scored[0]
        m['kernel'] = rid if (hits >= 3 and f1 >= 0.40) else None
        m['f1'] = f1
        m['hits'] = hits
        m['cov_k'] = cov_k
        m['alt'] = scored[1][3] if len(scored) > 1 else None
        if m['pkg'] in MANUAL:
            rid, evidence = MANUAL[m['pkg']]
            rid = str(rid)
            row = next((x for x in scored if x[3] == rid), None)
            if row:
                m['kernel'], m['f1'], m['hits'], m['cov_k'] = rid, row[0], row[1], row[2]
                m['manual'] = evidence

    # ---- INDEX -------------------------------------------------------------
    best_by_kernel = {}
    for m in mods:
        if m['kernel'] and (m['kernel'] not in best_by_kernel or m['f1'] > best_by_kernel[m['kernel']]['f1']):
            best_by_kernel[m['kernel']] = m

    lines = []
    lines.append('# 算法参数总账（内核 AlgorithmRoot XML）')
    lines.append('')
    lines.append('- 内核 DLL：`%s`' % index['dll'])
    lines.append('- SHA256：`%s`' % index['sha256'])
    lines.append('- 抽取方式：PE 资源目录 `XML` 类型（139 个资源项，语言 2052），每个资源即一份 `<AlgorithmRoot>`；脚本 `utilities/algo/extract_algo_schema.py`。`kernel/<ID>.xml` 保留根元素原文（去掉 BOM/XML 声明），行号与 DLL 内嵌文本一致。')
    lines.append('- 算法名：内核 XML 不含算法名，资源 ID 仅是可寻址键；下表“对应模块包”是按归一化参数名 F1 推断，非原厂显式映射。')
    lines.append('')
    lines.append('| 资源ID | 索引前缀 | 参数数 | 字节 | 首个参数 | 对应模块包（F1） | 置信度 | 内核参数覆盖 |')
    lines.append('|---:|---|---:|---:|---|---|---|---|')
    for rid in sorted(kernels, key=lambda x: int(x)):
        k = kernels[rid]
        m = best_by_kernel.get(rid)
        if m:
            if m['f1'] >= 0.60:
                conf = '高'
            elif m['f1'] >= 0.40:
                conf = '中'
            else:
                conf = '低'
            miss = len([x for x in k['params'] if norm_name(x['name']) not in {norm_name(y) for y in m['names']}])
            coll = '全覆盖' if miss == 0 else '本仓缺 %d' % miss
            lines.append('| %s | `%s` | %d | %d | `%s` | %s（%.2f） | %s | %s |' % (
                rid, k['prefix'], len(k['params']), k['bytes'], '`, `'.join(k['first'][:3]), m['pkg'], m['f1'], conf, coll))
        else:
            lines.append('| %s | `%s` | %d | %d | `%s` | 未映射 | - | - |' % (
                rid, k['prefix'], len(k['params']), k['bytes'], '`, `'.join(k['first'][:3])))
    lines.append('')
    mapped = len([m for m in mods if m['kernel']])
    empty_k = len([k for k in kernels.values() if not k['params']])
    empty_m = len([m for m in mods if not m['params']])
    lines.append('统计：内核 XML %d 份（其中 %d 份为空表，只有 `<Category/>`，用于不暴露参数的算法）；本仓模块 %d 个（其中 %d 个 Algorithm.xml 无 ParamItem），%d 个 F1≥0.40 且命中≥3（高置信映射），%d 个无法稳定映射（多为纯逻辑/通信/UI 模块，或参数命名体系差异过大）。' % (
        len(kernels), empty_k, len(mods), empty_m, mapped, len(mods) - mapped))
    manual = [m for m in mods if m.get('manual')]
    if manual:
        lines.append('')
        lines.append('人工裁定映射（F1 歧义时按算法族/AlgorithmIndex 定）：')
        lines.append('')
        for m in manual:
            lines.append('- %s → 资源 %s：%s' % (m['pkg'], m['kernel'], m['manual']))
    open(os.path.join(OUT_DIR, 'INDEX.md'), 'w', encoding='utf-8', newline='\n').write('\n'.join(lines) + '\n')

    # ---- DIFF --------------------------------------------------------------
    out = []
    out.append('# 内核算法参数 vs 本仓模块 Algorithm.xml 差异')
    out.append('')
    out.append('- 内核：`MVD_Algorithm.dll`（SHA256 `%s`），资源类型 `XML`。' % index['sha256'])
    out.append('- 本仓：`modules/<分类>/<包>/<包>Algorithm.xml`（只读）。')
    out.append('- 映射：参数名归一化（大小写/下划线/已知原厂拼写差异）后按 F1 取最高；F1<0.40 或命中<3 不判差异。')
    out.append('- “本仓缺参数”指内核表有、模块 Algorithm.xml 未声明；“内核无此参数”指模块有、对应内核表无（可能是模块层/模型层参数）。')
    out.append('- 默认值差异会回查同包 `<包>AlgorithmTab.xml`：若 Tab 的 DefaultValue 与本仓默认一致，标注“模块层覆盖”，说明这是模块层有意覆盖而非实现抄错。')
    out.append('')
    stats = {'一致': 0, '默认值不同': 0, '范围/枚举异常': 0, '拼写差异': 0, '本仓缺参数': 0, '内核无此参数': 0}
    default_rows = []
    unexplained = []
    strong_mismatch = []
    detail_mods = [m for m in mods if m['kernel']]

    for m in sorted(detail_mods, key=lambda x: (x['cat'], x['pkg'])):
        k = kernels[m['kernel']]
        kmap = {}
        for p in k['params']:
            kmap.setdefault(norm_name(p['name']), []).append(p)
        used = set()
        rows = []
        for mp in m['params']:
            cand = [x for x in kmap.get(norm_name(mp['name']), []) if id(x) not in used]
            if not cand:
                rows.append(('内核无此参数', mp, None, [], None, False))
                continue
            kp = cand[0]
            used.add(id(kp))
            nb = norm_name(mp['name'])
            tab = m['tab'].get(mp['name'])
            if tab is None:
                tab = next((v for n, v in m['tab'].items() if norm_name(n) == nb), None)
            overridden = bool(tab and equal_value(tab[0], mp['default'], kp['enum']))
            same = same_default(mp['default'], kp)[0]
            name_diff = mp['name'] != kp['name']
            if not same:
                notes = default_note(mp['default'], kp)
                if name_diff:
                    notes.insert(0, '参数名差异：%s ↔ %s' % (mp['name'], kp['name']))
                rows.append(('默认值不同', mp, kp, notes, tab, overridden))
                default_rows.append((m['pkg'], mp['name'], mp['default'], mp['line'],
                                     kp['name'], kp['default'], kp['line'], tab, overridden))
                if not overridden:
                    unexplained.append((m['pkg'], mp['name'], mp['default'], mp['line'], kp['default'], kp['line']))
                    if tab and equal_value(tab[0], kp['default'], kp['enum']) and not equal_value(tab[0], mp['default'], kp['enum']):
                        strong_mismatch.append((m['pkg'], mp['name'], mp['default'], mp['line'], kp['default'], kp['line'], tab[1]))
            elif name_diff:
                rows.append(('拼写差异', mp, kp, [], tab, overridden))
            else:
                notes = default_note(mp['default'], kp)
                rows.append(('一致' if not notes else '范围/枚举异常', mp, kp, notes, tab, overridden))
        missing = [p for p in k['params'] if id(p) not in used]
        out.append('## %s (%s) → 内核资源 %s，F1 %.2f，命中 %d' % (m['pkg'], m['cat'], k['id'], m['f1'], m['hits']))
        out.append('')
        out.append('- 文件：`%s`' % m['path'])
        out.append('- 内核：`artifacts/algo-schema/kernel/%s`' % k['file'])
        out.append('')
        out.append('| 分类 | 参数 | 本仓默认（行） | 内核默认（行） | 说明 |')
        out.append('|---|---|---|---|---|')
        for cat, mp, kp, notes, tab, overridden in rows:
            stats[cat] += 1
            if kp is None:
                tin = m['tab'].get(mp['name'])
                extra = '；AlgorithmTab 声明 %s（行 %d）' % (tin[0], tin[1]) if tin else ''
                out.append('| %s | `%s` | `%s` (%d) | - | 模块层参数，内核表未声明%s |' % (
                    cat, mp['name'], mp['default'], mp['line'], extra))
                continue
            desc = '; '.join(notes)
            if cat == '默认值不同':
                if overridden:
                    desc = ('模块层覆盖：AlgorithmTab 默认 %s（行 %d）；' % (tab[0], tab[1])) + desc
                else:
                    desc = '无 AlgorithmTab 覆盖；' + desc
                desc = desc.rstrip('；')
            out.append('| %s | `%s` | `%s` (%d) | `%s` (%d) | %s |' % (
                cat, mp['name'], mp['default'], mp['line'], kp['default'], kp['line'], desc))
        if missing:
            stats['本仓缺参数'] += len(missing)
            out.append('')
            out.append('未在 Algorithm.xml 声明的内核参数（%d）：' % len(missing))
            out.append('')
            for p in missing:
                tin = m['tab'].get(p['name'])
                extra = '；AlgorithmTab 有该参数（行 %d）' % tin[1] if tin else ''
                out.append('- `%s` 默认 `%s`（内核 %s:%d）%s' % (p['name'], p['default'], k['file'], p['line'], extra))
        out.append('')

    out.append('## 默认值不同汇总（全部条目）')
    out.append('')
    out.append('| 模块 | 参数 | 本仓默认（行） | 内核默认（行） | 模块层覆盖 |')
    out.append('|---|---|---|---|---|')
    for pkg, name, dv, dl, kn, kd, kl, tab, overridden in default_rows:
        out.append('| %s | `%s` | %s (%d) | %s (%d) | %s |' % (
            pkg, name, dv, dl, kd, kl,
            ('是（AlgorithmTab 行 %d = %s）' % (tab[1], tab[0])) if overridden else '否'))
    out.append('')
    out.append('## 无模块层覆盖的默认值差异（优先核查）')
    out.append('')
    out.append('| 模块 | 参数 | 本仓默认（行） | 内核默认（行） |')
    out.append('|---|---|---|---|')
    for pkg, name, dv, dl, kd, kl in unexplained:
        out.append('| %s | `%s` | %s (%d) | %s (%d) |' % (pkg, name, dv, dl, kd, kl))
    out.append('')
    out.append('## 高危：AlgorithmTab 与内核一致、Algorithm.xml 却不同（疑似抄错）')
    out.append('')
    out.append('| 模块 | 参数 | 本仓默认（行） | 内核默认（行） | AlgorithmTab 默认（行） |')
    out.append('|---|---|---|---|---|')
    for pkg, name, dv, dl, kd, kl, tl in strong_mismatch:
        out.append('| %s | `%s` | %s (%d) | %s (%d) | 同内核（行 %d） |' % (pkg, name, dv, dl, kd, kl, tl))
    out.append('')
    out.append('## 抽样复核（读代码核对，未改产品代码）')
    out.append('')
    out.append('### 1. BlobFind（内核 401）— 模块层覆盖，非实现错')
    out.append('')
    out.append('- 内核直调（`probe.exe keys`，输出见 `artifacts/algo-schema/probe-blobfind-keys.txt:3-15`）：`Polarity=1`、`LowThreshold=80`、`HightThreshold=128`、`SoftLowRatio=10`，与内核 401 的 `DefaultValue` 一致。')
    out.append('- 本仓模块 `IMVSBlobFindModuAlgorithm.xml:7-47` 为 `Polarity=0 / LowThreshold=100 / HightThreshold=150 / SoftLowRatio=40`；同包 `IMVSBlobFindModuAlgorithmTab.xml:272/295/307/390` 的 UI 默认同为 `0 / 0x64 / 0x96 / 40`。')
    out.append('- 代码 `tools/SunEyeVision.Tool.BlobFind/BlobFindContracts.cs:58,60,62,74` 逐字采用模块层默认，与 AlgorithmTab 一致。结论：差异来自模块层显式覆盖（工厂 UI 默认），不是本仓抄错；直接按内核默认实现才会偏离原厂模块 UI。')
    out.append('')
    out.append('### 2. EdgeFlawInsp（内核 656）— 疑似默认值实现偏差')
    out.append('')
    out.append('- 内核 `656.xml:3-10`：`MaxFlawNum` 默认 `0x1F4=500`；本仓 `IMVSEdgeFlawInspModuAlgorithm.xml:3-4` 为 `128`，代码 `tools/SunEyeVision.Tool.EdgeFlawInsp/EdgeFlawInspModule.cs:71` 也为 `ReadInt("MaxFlawNum", 128)`。')
    out.append('- 同包 `IMVSEdgeFlawInspModuAlgorithmTab.xml:522-534` 保留了一段被注释掉的声明：`DefaultValue=500`、`Min=1/Max=1000`，与内核一致；本仓 Algorithm.xml 的 128 没有对应的活动 UI 覆盖证据。')
    out.append('- 结论：`MaxFlawNum=128` 很可能是本仓实现偏差（上限被收紧到 128），建议对齐 500；其余 CaliperWidth=5 / CaliperHeight=50 与内核 656 一致。`Mod*` 参数（ModCaliperWidth 等）为模型/训练层参数，内核运行表未声明，属正常分层，不是缺参。')
    out.append('')
    out.append('### 3. EdgeWidthFind（内核 407，测量类）— 模块层覆盖，非实现错')
    out.append('')
    out.append('- 内核 `407.xml:3-22,27-34,55-62`：`HalfKernelSize=2`、`Edge0Polarity=1`、`Edge1Polarity=1`；本仓 `IMVSEdgeWidthFindModuAlgorithm.xml:44,52,92` 为 `1/3/3`。')
    out.append('- 同包 `IMVSEdgeWidthFindModuAlgorithmTab.xml:37-65,87-93` 的 UI 默认同为 `1/3/3`，代码 `tools/SunEyeVision.Tool.EdgeWidthFind/EdgeWidthFindModule.cs:214-215,232` 由参数表读取，行为与模块层一致。')
    out.append('- 内核另有关键字 `EdgeWidthFindMode`（默认 3），模块层使用 `FindMode`（默认 1，Tab `:163`）；本仓按模块层 `FindMode` 实现，属模块层改名/覆盖，不是漏参。')
    out.append('')
    out.append('## 统计')
    out.append('')
    for key in ('一致', '默认值不同', '范围/枚举异常', '拼写差异', '本仓缺参数', '内核无此参数'):
        out.append('- %s：%d' % (key, stats[key]))
    out.append('- 默认值不同中：模块层覆盖 %d 条，无覆盖 %d 条。' % (len(default_rows) - len(unexplained), len(unexplained)))
    open(os.path.join(OUT_DIR, 'DIFF.md'), 'w', encoding='utf-8', newline='\n').write('\n'.join(out) + '\n')
    print('mapped modules: %d/%d' % (mapped, len(mods)))
    print('stats: %s' % stats)
    print('default diffs: %d (unexplained %d)' % (len(default_rows), len(unexplained)))


if __name__ == '__main__':
    main()
