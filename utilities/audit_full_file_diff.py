#!/usr/bin/env python3
"""全量逐文件 diff 举证：对每个同名文件产出归一化后的差异行与证据。

口径：
- 归一化只做改名映射（Vm->Sev, Hik->Sev, Apps.->SunEyeVision. 等），不改结构
- 差异 = 归一化后仍不同的非空非注释行（带行号）
- 分类：改名噪声(归一化后仍含Vm/Hik) / 真实差异(其余)
- 输出 JSON：每文件 original_lines, mine_lines, diff_lines, samples(带行号)

用法: python utilities/audit_full_file_diff.py <原厂目录> <本仓目录> <输出json>
"""
import os, re, sys, json, difflib

RENAME = [
    (r'\bIVm([A-Z])', r'ISev\1'),
    (r'(?<![A-Za-z])Vm([A-Z])', r'Sev\1'),
    (r'\bVM([A-Z])', r'Sev\1'),
    (r'\bVM\.', 'SunEyeVision.'),
    (r'VMControls', 'SunEyeVision.Controls'),
    (r'\bHik([A-Z])', r'Sev\1'),
    (r'Hik', 'Sev'),
    (r'\bApps\.', 'SunEyeVision.'),
    (r'\bHikPcUI\b', 'SunEyeVision.PcUi'),
    # 本仓前缀反向归一到原厂口径（消除 SevControls/Sev.Util 等改名噪声）
    (r'\bSunEyeVision\.Controls\.', 'VMControls.'),
    (r'\bSunEyeVision\.Util\b', 'Hik.Util'),
    (r'\bSunEyeVision\.Utility\b', 'Hik.Utility'),
    (r'\bSunEyeVision\.Localization\b', 'Apps.Localization'),
    (r'\bSunEyeVision\.Log\b', 'Apps.Log'),
    (r'\bSunEyeVision\.ExternalCall\b', 'HikExternalCall'),
    (r'\bSunEyeVision\.PcUi\b', 'HikPcUI'),
    (r'\bSevControls\b', 'VMControls'),
    (r'\bSev\.Util\b', 'Hik.Util'),
    (r'\bSunEyeVision\.', 'VM.'),
    (r'\bISev([A-Z])', r'IVm\1'),
    (r'\bSev([A-Z])', r'Vm\1'),
]
NOISE = re.compile(r'\b(Vm|VM|Hik|Apps\.|Sev|SunEyeVision|GetVm|ToVM|IVm|ISev)', re.I)

def norm_line(l):
    s = l.strip()
    for pat, rep in RENAME:
        s = re.sub(pat, rep, s)
    return s

def lines_of(path):
    try:
        with open(path, encoding='utf-8', errors='replace') as f:
            return [l for l in f.read().splitlines() if l.strip() and not l.strip().startswith('//')]
    except Exception:
        return []

def audit(odir, mdir, ext='.cs'):
    result = []
    for root, _, files in os.walk(mdir):
        if 'obj' in root or 'bin' in root:
            continue
        for fn in files:
            if not fn.endswith(ext):
                continue
            mf = os.path.join(root, fn)
            rel = os.path.relpath(mf, mdir)
            of = os.path.join(odir, rel)
            if not os.path.exists(of):
                continue
            a, b = lines_of(of), lines_of(mf)
            na, nb = [norm_line(x) for x in a], [norm_line(x) for x in b]
            diff = [l for l in difflib.unified_diff(na, nb, n=0, lineterm='')
                    if l[:1] in '+-' and not l.startswith(('+++', '---'))]
            real = [l for l in diff if not NOISE.search(l)]
            # 原厂行号：找差异内容在原厂的位置
            samples = []
            for d in diff[:8]:
                txt = d[1:]
                ln = next((i+1 for i, x in enumerate(a) if norm_line(x) == txt), 0)
                samples.append({'side': 'ours' if d[0] == '+' else 'original',
                                'orig_line': ln, 'text': txt[:150]})
            result.append({'file': rel, 'orig_lines': len(a), 'mine_lines': len(b),
                           'diff_lines': len(diff), 'real_diff': len(real),
                           'ratio': round(len(diff)/max(len(a), 1), 3),
                           'samples': samples})
    result.sort(key=lambda x: -x['real_diff'])
    return result

if __name__ == '__main__':
    odir, mdir, out = sys.argv[1], sys.argv[2], sys.argv[3]
    ext = sys.argv[4] if len(sys.argv) > 4 else '.cs'
    data = audit(odir, mdir, ext)
    with open(out, 'w', encoding='utf-8') as f:
        json.dump({'total_files': len(data),
                   'zero_diff': sum(1 for x in data if x['real_diff'] == 0),
                   'files': data}, f, ensure_ascii=False, indent=1)
    print(f'全量比对 {len(data)} 文件，零真实差异 {sum(1 for x in data if x["real_diff"] == 0)}，输出 {out}')
