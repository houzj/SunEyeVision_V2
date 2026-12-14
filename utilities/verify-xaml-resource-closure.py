#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""XAML {StaticResource K} 资源闭包硬门禁（08-pitfalls B3x，2026-12-13）。

== 为什么老脚本 41 个误报 ==
老脚本只走 XAML 里的静态合并链，并且用 `{StaticResource\\s+([\\w]+)` 抓 key，导致：
  1) 遗漏运行时动态合并链——UserTempConverter.cs:16-27 固定加载
     /SunEyeVision.XmlUi;component/Styles/ParamUserControlDataTemplate.xaml，
     ParamUserControl.xaml.cs:64-70 再按 Content 程序集合并
     /<assembly>;component/DataTemplate/ParamUserControlDataTemplate.xaml。
     这些 key 静态分析看不到，但运行时一定在作用域内。
  2) 正则截断带点 key（如 {StaticResource DataGrid.BorderThickness} 被截成 DataGrid），
     以及把 {StaticResource ResourceKey=Xxx} 抓成 ResourceKey。

== 本脚本判定口径（精确）==
对“被合并的子字典 D 用了 K”：
  可见集 = D 自身 x:Key ∪ D 静态合并链(递归) ∪ 运行时动态合并链(主字典 + 各程序集
           DataTemplate 字典，递归) ∪ 系统内置/主题隐式样式(x:Type)。
  真缺口只报两类：
    HARD   —— 全仓库没有任何字典定义 K（等价“根本没有任何字典定义 K”）；
    ORDER  —— K 有定义、但唯一定义点在某个“父字典的后面”——即 D 是那个父字典经
              <ResourceDictionary Source> 合并的子字典，而 K 定义在父字典中该合并点
              之后的位置（子字典解析时 K 不在作用域——B3x 真因）。
  不报：同一字典内“引用行 < 定义行”（多数合法）；系统 key；x:Type 隐式样式；
        K 能在可见集任意一处取到。

另含 129 工具 AlgorithmTab.xml 的 ParamObject→DataTemplate key 覆盖校验（照原厂全量对齐证据）。
只读扫描，不改任何产品文件。退出码 0=两类真缺口均为 0；1=有缺口。
用法: python utilities/verify-xaml-resource-closure.py [--verbose]
"""
import os, re, sys, glob
from collections import defaultdict

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
os.chdir(ROOT)
VERBOSE = '--verbose' in sys.argv

# 只扫产品链（与老脚本一致，排除生成目录/隔离区）
TOPS = ['controls', 'framework', 'host', 'tools']
def xamls(tops):
    out=[]
    for top in tops:
        if not os.path.isdir(top): continue
        for dp, dns, fns in os.walk(top):
            parts=dp.split(os.sep)
            if 'obj' in parts or 'bin' in parts: continue
            for fn in fns:
                if fn.endswith('.xaml'):
                    out.append(os.path.join(dp, fn).replace('\\','/'))
    return out

def rd(fp):
    try: return open(fp, encoding='utf-8-sig', errors='ignore').read()
    except Exception: return ''

XAML = xamls(TOPS)

# ---------- 定义：x:Key + x:Type 隐式样式 ----------
defs_by = defaultdict(set)
loc = defaultdict(list)                 # key -> [file,...] （全仓，供 HARD/ORDER 判定）
for fp in XAML:
    s = rd(fp)
    for m in re.finditer(r'x:Key="([^"]+)"', s):
        defs_by[fp].add(m.group(1)); loc[m.group(1)].append(fp)
    # 隐式样式：无 x:Key 的 <Style TargetType="{x:Type T}">，其 key 即 T
    for m in re.finditer(r'<(?:[\w]+:)?Style\b[^>]*TargetType="\{x:Type\s+([\w:]+)\}"', s):
        defs_by[fp].add('@TYPE:'+m.group(1).split(':')[-1])

# ---------- Source 解析 ----------
# 程序集名 -> 项目根目录（由 *.csproj 文件名推定），用于把 ;component/ 引用约束到正确工程，
# 避免 generic.xaml / thes?/... 这类同名文件跨程序集误命中（basename 碰撞误报）。
ASM_DIR = {}
for top in TOPS:
    if not os.path.isdir(top): continue
    for dp, dns, fns in os.walk(top):
        parts=dp.split(os.sep)
        if 'obj' in parts or 'bin' in parts: continue
        for fn in fns:
            if fn.endswith('.csproj'): ASM_DIR[fn[:-7].lower()] = dp.replace('\\','/')

def project_of(fp):
    """文件所属项目目录（最近的含 .csproj 的祖先目录）。"""
    best=''; d=os.path.dirname(fp)
    while d and d!='.':
        if any(os.path.basename(x).lower() in ASM_DIR for x in glob.glob(d+'/*.csproj')):
            return d.replace('\\','/')
        nd=os.path.dirname(d)
        if nd==d: break
        d=nd
    return ''

idx = defaultdict(list)
for fp in XAML:
    idx[os.path.basename(fp).lower()].append(fp)
    p = fp.split('/')
    for i in range(len(p)):
        idx['/'.join(p[i:]).lower()].append(fp)

def resolve(fp):
    out=[]
    for m in re.finditer(r'<ResourceDictionary\b[^>]*\bSource="([^"]+\.xaml)"', rd(fp), re.I):
        raw=m.group(1).replace('\\','/')
        asm=None; cand=raw
        if ';component/' in raw.lower():
            head, cand = raw.split(';component/',1)
            asm = head.lstrip('/').split('/')[-1].lower()
        cand=cand.lower().lstrip('/')
        # 先按 ;component/ 之后的项目内路径精确匹配，再用程序集名约束
        hits = idx.get(cand,[])
        if asm and asm in ASM_DIR:
            adir=ASM_DIR[asm]
            scoped=[h for h in hits if h.startswith(adir+'/')]
            if scoped: hits=scoped
        if not hits:
            base=os.path.basename(cand)
            hits=idx.get(base,[])
            if asm and asm in ASM_DIR:
                adir=ASM_DIR[asm]
                scoped=[h for h in hits if h.startswith(adir+'/')]
                if scoped: hits=scoped
        out.extend(hits)
    return out

def static_chain(fp, seen=None):
    if seen is None: seen=set()
    if fp in seen: return set()
    seen.add(fp); got=set(defs_by.get(fp,()))
    for c in resolve(fp): got |= static_chain(c, seen)
    return got

# ---------- 运行时动态合并链 ----------
# UserTempConverter.cs:22 固定主字典；ParamUserControl.xaml.cs:68 按 Content 程序集合并
RUNTIME_SEEDS = []
main = 'controls/SunEyeVision.XmlUi/styles/paramusercontroldatatemplate.xaml'
if main in defs_by: RUNTIME_SEEDS.append(main)
for fp in XAML:
    low=fp.lower()
    if low.endswith('paramusercontroldatatemplate.xaml'):
        # 主字典(styles/)与各程序集 DataTemplate/ 专属字典都进入运行时作用域
        RUNTIME_SEEDS.append(fp)
    if low.endswith('globalresources.xaml'):
        RUNTIME_SEEDS.append(fp)
# 关键：运行时链只收“这些字典自身定义的 key”，不收它们静态合并的兄弟样式字典的 key。
# 因为兄弟字典（如 main 合并的 BottomButtonStyle.xaml）在子字典解析时不在作用域——
# 那正是 B3x 真凶；若把兄弟 key 也算进来会把真凶误判为“可见”。
RUNTIME = set()
for s in RUNTIME_SEEDS: RUNTIME |= set(defs_by.get(s, ()))
RUNTIME |= {k[6:] for k in RUNTIME if k.startswith('@TYPE:')}

# 父->{被它 Source 合并的子字典} 映射，用于兄弟可见性判定
PARENT_CHILDREN = defaultdict(set)
for _fp in XAML:
    for _c in resolve(_fp): PARENT_CHILDREN[_c].add(_fp)

# ---------- 引用提取（精确） ----------
BUILTIN = {'True','False','x:Null','null'}
def refs(s):
    out=set()
    for m in re.finditer(r'\{(?:[\w]+:)?StaticResource\s+([^},]+)\}', s):
        k=m.group(1).strip()
        if k.startswith('ResourceKey='): k=k.split('=',1)[1].strip()
        if k.startswith('{') or k.startswith('x:Type') or k.startswith('ComponentResourceKey'): continue
        if '*' in k: continue
        out.add(k)
    return out

def parent_merges(child):
    """返回把 child 作为 <ResourceDictionary Source> 合并的父字典列表 (parent, 合并处字符偏移)。
    父合并点偏移用于 ORDER：K 定义偏移 > child 合并偏移 => 子字典解析时 K 不可见。
    用与 resolve() 同一套（程序集感知）解析，避免 generic.xaml 同名误命中。"""
    out=[]
    for fp in XAML:
        s=rd(fp)
        if child not in resolve(fp): continue
        for m in re.finditer(r'<ResourceDictionary\b[^>]*\bSource="([^"]+\.xaml)"', s, re.I):
            out.append((fp, m.start()))
    return out

def def_offset(fp, key):
    m=re.search(r'x:Key="'+re.escape(key)+r'"', rd(fp))
    return m.start() if m else -1

# ---------- 门禁主扫描 ----------
hard=[]; order=[]; info=[]
for fp in XAML:
    s=rd(fp); R=refs(s)
    if not R: continue
    own=set(defs_by.get(fp,()))
    # 自身 + 自身静态合并链 + 运行时动态链（含 x:Type 隐式样式）
    visible = own | static_chain(fp) | RUNTIME
    visible |= {k[6:] for k in visible if k.startswith('@TYPE:')}
    for k in sorted(R):
        if k in BUILTIN or k in visible: continue
        if k not in loc:                       # 全仓无定义 -> HARD
            hard.append((fp,k)); continue
        # 有定义但本链拿不到：ORDER = 与某个兄弟字典同父，K 只定义在兄弟里
        # （B3x 真因：兄弟字典解析时不在作用域；等价“父字典后面才可见”）；
        # 另含“父字典自身在 child 合并点之后才定义 K”。
        order_hit=False
        for par, merge_off in parent_merges(fp):
            if k in defs_by.get(par,()) and def_offset(par,k) > merge_off:
                order_hit=True; break
            if any(k in defs_by.get(sib,()) for sib in PARENT_CHILDREN.get(par,())):
                order_hit=True; break
        if order_hit: order.append((fp,k,loc[k][0]))
        else: info.append((fp,k,loc[k][0]))

print('== XAML {StaticResource} 资源闭包门禁（B3x 口径）==')
print(f'扫描 XAML {len(XAML)}；运行时动态合并种子字典 {len(RUNTIME_SEEDS)}；可见 key {len(RUNTIME)}')
print(f'\n[HARD 真缺口] 全仓无任何字典定义 K: {len(set(hard))}')
for fp,k in sorted(set(hard)): print(f'  {fp}\n     缺: {k}')
print(f'\n[ORDER 真缺口] 子字典用了父字典合并点之后才定义的 K: {len(set((f,k) for f,k,_ in order))}')
seen=set()
for fp,k,src in order:
    if (fp,k) in seen: continue
    seen.add((fp,k)); print(f'  {fp}\n     缺: {k}（定义在父字典 {src} 的合并点之后）')
if VERBOSE:
    print(f'\n[INFO 定义在他处但不在本链] : {len(set((f,k) for f,k,_ in info))}')
    seen=set()
    for fp,k,src in info:
        if (fp,k) in seen: continue
        seen.add((fp,k)); print(f'  {fp} 缺 {k} <- {src}')

# ---------- 129 工具 ParamObject -> DataTemplate key 覆盖 ----------
print('\n== 129 工具 AlgorithmTab.xml ParamObject → DataTemplate key 覆盖 ==')
csfiles=[]
for top in ['framework','controls','tools','host','gateway']:
    if not os.path.isdir(top): continue
    for dp,dns,fns in os.walk(top):
        pp=dp.split(os.sep)
        if 'obj' in pp or 'bin' in pp or '.tmp' in pp: continue
        for fn in fns:
            if fn.endswith('.cs'): csfiles.append(os.path.join(dp,fn))
parent_cls={}; override=defaultdict(set)
def block_after(s,pos):
    st=s.find('{',pos)
    if st<0: return ''
    d=0
    for i in range(st,len(s)):
        if s[i]=='{': d+=1
        elif s[i]=='}':
            d-=1
            if d==0: return s[st:i+1]
    return s[st:]
for fp in csfiles:
    s=rd(fp)
    decls=list(re.finditer(r'\bclass\s+(\w+)(?:\s*:\s*([A-Za-z0-9_]+))?',s))
    for i,d in enumerate(decls):
        cls=d.group(1)
        if d.group(2): parent_cls[cls]=d.group(2)
        end=decls[i+1].start() if i+1<len(decls) else len(s)
        body=s[d.end():end]
        dm=re.search(r'(?:override|virtual)\s+string\s+DisplayType\b',body)
        if not dm: continue
        tail=body[dm.end():dm.end()+200]
        ex=re.match(r'\s*=>\s*([^;]+);',tail)
        if ex: expr=ex.group(1)
        else:
            blk=block_after(body,dm.end())
            expr=' '.join(re.findall(r'return\s+([^;]+);',blk)) if blk else ''
        for q in re.finditer(r'"([^"]+)"',expr): override[cls].add(q.group(1))
        for q in re.finditer(r'GetType\(\)((?:BaseType|\.BaseType)*)\.Name',expr):
            n=q.group(1).count('BaseType'); cur=cls
            for _ in range(n): cur=parent_cls.get(cur)
            if cur: override[cls].add(cur)
def display(cls, seen=None, depth=0):
    if seen is None: seen=set()
    if cls in seen or depth>8: return set()
    seen.add(cls)
    if cls in override and override[cls]: return set(override[cls])
    p=parent_cls.get(cls)
    return display(p,seen,depth+1) if p else set()

dt_keys=set()
for top in TOPS:
    for fp in xamls([top]):
        dt_keys |= set(re.findall(r'x:Key="([^"]+)"', rd(fp)))

STRUCT=set('''AlgorithmTabRoot AlgorithmTabRoot_Edgepat SubAlgorithmTabRoot Tabs Tab Categorys
Category CategoryNoHead Items LinkName GroupLinkItem Description DisplayName AccessMode
CustomVisible FullScreenEnable SelectType ROISelection SubscribeVisible AlgorithmIndex
DefaultValue MinValue MaxValue IncValue CurValue Name EnumEntrys EnumEntry EnumEntryStr
EnumEntryLx EnumEntry_LogicType Setters Setter DropOpenSetter BrigdgeSetter CommandSetter
Value Property OperationName TargetName OperationParams IsImplemented Triggers Trigger
Conditions Condition MultiTrigger Visibility ReadOnly CanDelete SupportChangeEnable Initers
IsInitGetValue Integers Integer Floats Float Enumerations Strings Int32 Double Boolean
Duration ActiveLevel Filter Enable IOOutput Port LightChannel ChannelPort ChannelBrightness
PropertyName IsFullScreen HeadItem Width ItemWidth TabType IPString'''.split())

tool_map={}
for d in [x for x in glob.glob('tools/SunEyeVision.Tool.*') if os.path.isdir(x)]:
    csl=glob.glob(d+'/*.csproj')
    if not csl: continue
    s=rd(csl[0])
    mm=re.search(r'<PackageDir>[^<]*Module\(sp\)\\x64\\([^\\]+)\\([^\\]+)\\',s)
    if mm: tool_map[os.path.basename(d).replace('SunEyeVision.Tool.','')]=(mm.group(1),mm.group(2))

cover_gaps={}; n_tags=0
for tool,(cat,mod) in sorted(tool_map.items()):
    p=f'modules/{cat}/{mod}/{mod}AlgorithmTab.xml'
    s=re.sub(r'<!--[\s\S]*?-->','',rd(p))
    tags={m.group(1) for m in re.finditer(r'<([A-Za-z_][\w]*)\b[^>]*?Name="([^"]+)"',s)
          if m.group(1) not in STRUCT}
    n_tags+=len(tags)
    miss={t for t in tags if not (({t}|display(t)) & dt_keys)}
    if miss: cover_gaps[tool]=miss
print(f'工具 {len(tool_map)}；ParamObject 标签实例 {n_tags}；存在 key 缺口的工具 {len(cover_gaps)}')
for t,miss in sorted(cover_gaps.items()):
    print(f'  {t:24s}: {", ".join(sorted(miss))}')

bad = bool(set(hard) or set((f,k) for f,k,_ in order))
print('\n结论: '+('发现真缺口——按 08-pitfalls B3x 修（HARD：给字典自身/合并链补 K 的来源；ORDER：把 K 定义移到合并点之前或让子字典自带合并）'
                 if bad else '资源闭包完整（HARD=0 且 ORDER=0）'))
sys.exit(1 if bad else 0)
