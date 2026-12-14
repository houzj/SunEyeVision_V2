#!/usr/bin/env python3
"""Strong canonicalization: collapse ALL vendor renames to canonical tokens,
then report only genuine semantic differences (能力面真实差异)."""
import re, difflib, os

# Aggressive canonicalization: any Vm/Sev/Hik/Apps/SunEyeVision token family -> VENDOR
CANON = [
    (r'\bIVm([A-Z])', r'IVENDOR\1'),
    (r'\bISev([A-Z])', r'IVENDOR\1'),
    (r'(?<![A-Za-z])Vm([A-Z])', r'VENDOR\1'),
    (r'(?<![A-Za-z])Sev([A-Z])', r'VENDOR\1'),
    (r'(?<![A-Za-z])Hik([A-Z])', r'VENDOR\1'),
    (r'\bVm\b', 'VENDOR'), (r'\bSev\b', 'VENDOR'), (r'\bHik\b', 'VENDOR'),
    (r'\bVM\b', 'VENDOR'), (r'\bApps\b', 'VENDOR'),
    (r'\bSunEyeVision\b', 'VENDOR'),
    (r'Vm', 'VENDOR'), (r'Sev', 'VENDOR'), (r'Hik', 'VENDOR'),
    (r'SunEyeVision', 'VENDOR'), (r'Apps', 'VENDOR'),
    (r'VM', 'VENDOR'),
]
# Rename-only method names (GetVmException/GetSevException etc.) also collapse via above,
# but GetVmException -> GetVENDORException vs GetSevException -> GetVENDORException, good.
def canon(l):
    s = l.strip()
    for pat, rep in CANON:
        s = re.sub(pat, rep, s)
    # collapse whitespace
    s = re.sub(r'\s+', ' ', s)
    return s

def filtered(path):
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

for fn in FILES:
    o = filtered(os.path.join(ORIG_DIR, fn))
    m = filtered(os.path.join(MINE_DIR, fn))
    oc = [canon(t) for _, t in o]
    mc = [canon(t) for _, t in m]
    sm = difflib.SequenceMatcher(a=oc, b=mc, autojunk=False)
    real = []
    for tag, i1, i2, j1, j2 in sm.get_opcodes():
        if tag == 'equal':
            continue
        for k in range(i1, i2):
            real.append(('O', o[k][0], o[k][1].strip()))
        for k in range(j1, j2):
            real.append(('M', m[k][0], m[k][1].strip()))
    print(f"\n########## {fn}: after full canonicalization, {len(real)} genuine-diff lines ##########")
    for side, ln, txt in real:
        print(f"  {side} L{ln}: {txt}")
