#!/usr/bin/env python3
"""Definitive semantic diff: canonicalize ALL vendor renames, report residual."""
import re, difflib, os

ORIG = "legacy/docs/07-\u5de5\u5177\u9006\u5411/decompiled/Managed/VM.Core.Project/VM.Core"
MINE = "framework/SunEyeVision.Core/Sev.Core"

PAIRS = [
    ('CVmObjectBase','COBJBASE'),('CSevObjectBase','COBJBASE'),
    ('DynamicVmIO','DYNIO'),('DynamicSevIO','DYNIO'),
    ('VmCoreException','EXC'),('SevCoreException','EXC'),('VmException','EXC'),('SevException','EXC'),
    ('GetVmException','GETEXC'),('GetSevException','GETEXC'),
    ('HikExternalCall','EXTCALL'),('SunEyeVision.ExternalCall','EXTCALL'),
    ('IVmGroup','IGROUP'),('IVMGroup','IGROUP'),
    ('vmModuleDataInfo','MDI'),('sevModuleDataInfo','MDI'),
    ('VmSolution','SOL'),('SevSolution','SOL'),
]

def canon(l):
    s = l.strip()
    for a, b in PAIRS:
        s = s.replace(a, b)
    s = re.sub(r'\b(IVm|ISev)', 'IXXX', s)
    s = re.sub(r'(Vm|Sev|Hik|SunEyeVision|Apps)', 'XXX', s)
    return re.sub(r'\s+', ' ', s)

def lines(path):
    with open(path, encoding='utf-8', errors='replace') as f:
        return [l for l in f.read().splitlines() if l.strip() and not l.strip().startswith('//')]

for fn in ['DynamicInput.cs','DynamicOutput.cs','IMVSGroup.cs','ModuleParam.cs','UserData.cs']:
    a = lines(os.path.join(ORIG, fn))
    b = lines(os.path.join(MINE, fn))
    ca, cb = [canon(x) for x in a], [canon(x) for x in b]
    sm = difflib.SequenceMatcher(a=ca, b=cb, autojunk=False)
    diffs = []
    for tag, i1, i2, j1, j2 in sm.get_opcodes():
        if tag == 'equal':
            continue
        for k in range(i1, i2):
            diffs.append(('O', k+1, a[k].strip()))
        for k in range(j1, j2):
            diffs.append(('M', k+1, b[k].strip()))
    print(f"\n### {fn}: {len(diffs)} residual lines after full vendor canonicalization")
    for side, ln, txt in diffs[:50]:
        print(f"  {side} L{ln}: {txt}")
    if len(diffs) > 50:
        print(f"  ... and {len(diffs)-50} more")
