# -*- coding: utf-8 -*-
"""普查 VM/SEV 成员差集（只读）。输出多出成员清单到 stdout 与 JSON。"""
import re, json, io, sys

sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding='utf-8')

REPO = r"d:\MyWork\SunEyeVision_V2"
ORIG = r"E:\逆向证据库\analysis\decompiled\VM.Core\VM.Core"

MEMBER_RE = re.compile(
    r'^\s*(?:\[[^\]]*\]\s*)*'  # attributes
    r'(public|protected)\s+'
    r'(?:(?:static|virtual|override|abstract|sealed|async|extern|new|readonly|const)\s+)*'
    r'([\w<>\[\],\.\?]+(?:\s*<[^>]+>)?)\s+'
    r'([A-Za-z_][\w]*)\s*(\(([^)]*)\))?\s*'
    r'(?:\{|=>|;|$)',
)

def norm_type(t):
    # IVm->ISev, Vm->Sev, IMVS->IMVS unchanged? keep IMVS as is
    t = re.sub(r'\bIVm', 'ISev', t)
    t = re.sub(r'\bVm', 'Sev', t)
    return t

def norm_name(n):
    n = re.sub(r'^I?Vm', lambda m: ('ISev' if m.group(0).startswith('I') else 'Sev'), n)
    # also handle nested Vm inside name like GetVmModule -> GetSevModule
    n = re.sub(r'Vm', 'Sev', n)
    return n

def split_top(s):
    parts, depth, cur = [], 0, ''
    for ch in s:
        if ch == '<': depth += 1
        elif ch == '>': depth -= 1
        if ch == ',' and depth == 0:
            parts.append(cur); cur = ''
        else:
            cur += ch
    if cur.strip(): parts.append(cur)
    return parts

def norm_sig(s):
    if not s: return '()'
    types = []
    for p in split_top(s.strip()):
        p = p.strip()
        if not p: continue
        p = p.split('=', 1)[0].strip()   # drop default value
        toks = p.split()
        if len(toks) >= 2:
            p = ' '.join(toks[:-1])      # drop trailing param name
        p = p.replace('Vm', 'Sev')   # unbounded, consistent on both sides
        types.append(p)
    return '(' + ','.join(types) + ')'

def parse_members(path, class_name):
    members = {}
    with open(path, 'r', encoding='utf-8', errors='replace') as f:
        text = f.read()
    lines = text.split('\n')
    cur = None
    for i, line in enumerate(lines, 1):
        m = MEMBER_RE.match(line)
        if not m: continue
        vis, typ, name, paren, params = m.groups()
        if name in ('get', 'set', 'add', 'remove'): continue
        if paren:
            kind = 'method'
            sig = norm_sig(params)
        else:
            sig = ''
            if typ in ('class', 'struct', 'interface', 'enum', 'event', 'delegate'):
                kind = typ
            elif line.rstrip().endswith(';') and 'event ' in line:
                kind = 'event'
            else:
                kind = 'prop'
        key = (norm_name(name), kind, sig)
        members[key] = (vis, typ, line.strip(), i)
    return members

orig_mod = parse_members(f"{ORIG}\\VmModule.cs", 'VmModule')
sev_mod  = parse_members(f"{REPO}\\framework\\SunEyeVision.Core\\Sev.Core\\SevModule.cs", 'SevModule')
orig_sol = parse_members(f"{ORIG}\\VmSolution.cs", 'VmSolution')
sev_sol  = parse_members(f"{REPO}\\framework\\SunEyeVision.Core\\Sev.Core\\SevSolution.cs", 'SevSolution')

def keynorm(k):
    name, kind, sig = k
    return (norm_name(name), kind, norm_sig(sig))

def diff(orig, sev, label):
    okeys = {keynorm(k) for k in orig}
    sevn = {keynorm(k) for k in sev}
    extra = []
    for k in sev:
        nk = keynorm(k)
        if nk not in okeys:
            vis, typ, raw, ln = sev[k]
            extra.append({'name': k[0], 'kind': k[1], 'sig': k[2], 'vis': vis,
                          'type': typ, 'line': ln, 'raw': raw,
                          'orig_norm_match': [orig[o][2] for o in orig if keynorm(o)[0]==nk[0] and keynorm(o)[1]==nk[1]]})
    print(f"=== {label}: original={len(orig)} sev={len(sev)} extra={len(extra)} missing={len(okeys - sevn)}")
    for mk in sorted(okeys - sevn):
        # find original raw for display
        for k in orig:
            if keynorm(k) == mk:
                print("MISSING:", orig[k][2], "@line", orig[k][3])
                break
    for e in sorted(extra, key=lambda x: (x['kind'], x['name'], x['sig'])):
        print(json.dumps(e, ensure_ascii=False))
    return extra

em = diff(orig_mod, sev_mod, 'MODULE')
es = diff(orig_sol, sev_sol, 'SOLUTION')

with open(f"{REPO}\\utilities\\_sev_member_diff.json", 'w', encoding='utf-8') as f:
    json.dump({'module': em, 'solution': es}, f, ensure_ascii=False, indent=1)
print("saved to utilities/_sev_member_diff.json")
