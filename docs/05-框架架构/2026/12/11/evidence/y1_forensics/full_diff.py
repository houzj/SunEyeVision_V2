#!/usr/bin/env python3
"""Read-only full normalized diff of the 5 Core files with real line numbers."""
import re, difflib, os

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

def filtered(path):
    """Return list of (real_lineno, raw_text) for non-empty, non-comment lines."""
    out = []
    with open(path, encoding='utf-8', errors='replace') as f:
        for i, line in enumerate(f.read().splitlines(), 1):
            st = line.strip()
            if st and not st.startswith('//'):
                out.append((i, line))
    return out

ORIG_DIR = "legacy/docs/07-工具逆向/decompiled/Managed/VM.Core.Project/VM.Core"
MINE_DIR = "framework/SunEyeVision.Core/Sev.Core"
FILES = ["DynamicInput.cs", "DynamicOutput.cs", "IMVSGroup.cs", "ModuleParam.cs", "UserData.cs"]

import sys
for fn in FILES:
    o = filtered(os.path.join(ORIG_DIR, fn))
    m = filtered(os.path.join(MINE_DIR, fn))
    on = [norm_line(t) for _, t in o]
    mn = [norm_line(t) for _, t in m]
    sm = difflib.SequenceMatcher(a=on, b=mn, autojunk=False)
    print("="*100)
    print(f"FILE {fn}  orig_filtered={len(o)} mine_filtered={len(m)}")
    print("="*100)
    idx = 0
    for tag, i1, i2, j1, j2 in sm.get_opcodes():
        if tag == 'equal':
            continue
        idx += 1
        print(f"\n--- DIFF #{idx} [{tag}] orig[{i1+1}:{i2}] mine[{j1+1}:{j2}] ---")
        if tag in ('replace', 'delete'):
            for k in range(i1, i2):
                real, raw = o[k]
                noise = bool(NOISE.search(on[k]))
                print(f"  O L{real} [{'NOISE' if noise else 'REAL '}]: {raw.strip()}")
        if tag in ('replace', 'insert'):
            for k in range(j1, j2):
                real, raw = m[k]
                noise = bool(NOISE.search(mn[k]))
                print(f"  M L{real} [{'NOISE' if noise else 'REAL '}]: {raw.strip()}")
