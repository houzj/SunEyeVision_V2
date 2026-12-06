# -*- coding: utf-8 -*-
"""第 6 步：静态状态容器读写点清单（清理台账 #7 #8 的判定依据）。

目的：判断 SevPlatformStateStore / SevDynamicParamStore / SevEngineWorld 三个容器是否在存同一类状态。

做法（只认限定名，避免 Common 单词误命中）：
  - 两个静态存储：统计 `SevPlatformStateStore.X(` / `SevDynamicParamStore.X(` 的调用点；
  - 引擎世界：按实例单例 `SevEngineWorld.Instance.X(` 统计，另列它的状态字段（模块/端口/参数/界面/二进制/连线）。
成员来源是各类自身的 public/internal 静态方法声明；构造与字段不计。

输出：docs/07-工具逆向/native/state-readwrite-map.tsv
"""
import io
import os
import re
import sys

OUT = 'docs/07-工具逆向/native/state-readwrite-map.tsv'
ROOTS = ['framework', 'controls', 'host', 'tools']
STATIC_STORES = {
    'SevPlatformStateStore': 'framework/SunEyeVision.Core/Sev.Core/SevPlatformStateStore.cs',
    'SevDynamicParamStore': 'framework/SunEyeVision.Core/Sev.Core/SevDynamicParamStore.cs',
}
WORLD = 'SevEngineWorld'
WORLD_FILE = 'framework/SunEyeVision.Core/Sev.Core/SevEngineWorld.cs'
DECL_RE = re.compile(r'(?:public|internal)\s+static\s+(?:readonly\s+)?(?!class\b)[\w<>\[\],\s\.]+?\s+(\w+)\s*\(')
WRITE_PREFIX = ('Set', 'Add', 'Delete', 'Clear', 'Remove', 'Reset', 'Register', 'Unregister')
READ_PREFIX = ('Get', 'TryGet', 'Has', 'Is', 'Contains', 'Query', 'Find')


def classify(name):
    if name.startswith(WRITE_PREFIX):
        return '写'
    if name.startswith(READ_PREFIX):
        return '读'
    return '其它'


def read(path):
    with io.open(path, encoding='utf-8', errors='replace') as f:
        return f.read()


def iter_files():
    for root in ROOTS:
        for dirpath, dirnames, filenames in os.walk(root):
            rel = dirpath.replace(os.sep, '/')
            if '/obj' in rel or '/bin' in rel:
                dirnames[:] = []
                continue
            for name in filenames:
                if name.endswith(('.cs', '.xaml')):
                    yield os.path.join(dirpath, name).replace(os.sep, '/')


def usage(pattern, files, skip):
    hits = []
    for f in files:
        if f == skip:
            continue
        text = read(f)
        for match in pattern.finditer(text):
            hits.append('%s:%d' % (f, text.count('\n', 0, match.start()) + 1))
    return hits


def main():
    files = list(iter_files())
    rows = []
    for store, path in STATIC_STORES.items():
        text = read(path)
        members = []
        for match in DECL_RE.finditer(text):
            if match.group(1) != store and match.group(1) not in members:
                members.append(match.group(1))
        for member in members:
            pattern = re.compile(r'\b' + store + r'\.' + re.escape(member) + r'\s*\(')
            hits = usage(pattern, files, path)
            rows.append((store, member, classify(member), len(hits), hits[0] if hits else '', '待判定'))

    world_text = read(WORLD_FILE)
    world_members = []
    for match in DECL_RE.finditer(world_text):
        name = match.group(1)
        if name not in world_members:
            world_members.append(name)
    for member in world_members:
        # 引擎世界的成员多为静态工具方法，调用方写 SevEngineWorld.X(...)；单例属性走 .Instance.X(...)
        pattern = re.compile(r'\b' + WORLD + r'\.(?:Instance\.)?' + re.escape(member) + r'\s*\(')
        hits = usage(pattern, files, WORLD_FILE)
        rows.append((WORLD, member, classify(member), len(hits), hits[0] if hits else '', '待判定'))

    with io.open(OUT, 'w', encoding='utf-8', newline='\n') as f:
        f.write('容器\t成员\t读写\t调用点数\t首个调用点\t人工判定\n')
        for row in rows:
            f.write('\t'.join(str(x) for x in row) + '\n')

    print('读写点清单：%s（%d 个成员）' % (OUT, len(rows)))
    for store in list(STATIC_STORES) + [WORLD]:
        sub = [r for r in rows if r[0] == store]
        w = sum(1 for r in sub if r[2] == '写')
        rd = sum(1 for r in sub if r[2] == '读')
        zero = [r[1] for r in sub if r[3] == 0]
        print('  %-22s 成员 %2d（写 %2d / 读 %2d）无调用点 %d%s'
              % (store, len(sub), w, rd, len(zero), '：' + ','.join(zero) if zero else ''))
    return 0


if __name__ == '__main__':
    sys.exit(main())
