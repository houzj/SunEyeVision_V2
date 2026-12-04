#!/usr/bin/env python3
"""方法体级原厂对照：把原厂每个方法体规范化后与同名方法逐行比对。

用法：
    python utilities/compare_method_bodies.py [--layer core|sdk|host] [--threshold 0.9] [--out 报告路径]

规范化规则：去注释、折叠空白、Vm*/VM.*/Hik.* -> Sev*/SunEyeVision.*。
配对规则：方法名 + 参数个数（重载按出现顺序）。
判定分档：一致 / >=0.95 / 0.85-0.95 / 0.6-0.85 / <0.6 / 我方缺少。
同名但方法体被改写是签名级对照发现不了的差异，本脚本专门筛这类。
"""
import argparse
import difflib
import io
import os
import re

LAYERS = {
    'core': ('docs/07-工具逆向/decompiled/Managed/VM.Core.Project/VM.Core',
             'framework/SunEyeVision.Core/Sev.Core'),
    'sdk': ('docs/07-工具逆向/decompiled/Managed/VM.PlatformSDKCS.Project/VM.PlatformSDKCS',
            'framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS'),
    'host': ('docs/07-工具逆向/decompiled/HostShell/ExeEntry',
             'host/SunEyeVision'),
}

METHOD_RE = re.compile(
    r'\n\t(?:public|private|internal|protected)[^\n{;]*?\b([A-Za-z_]\w*)\s*\(([^)]*)\)\s*\{')


def strip_comments(text):
    text = re.sub(r'/\*.*?\*/', '', text, flags=re.S)
    return re.sub(r'//[^\n]*', '', text)


def rename_tokens(text):
    text = re.sub(r'\bCVm(\w+)', r'CSev\1', text)   # CVmObjectBase -> CSevObjectBase 等宿主基类
    text = re.sub(r'\bIVm(\w+)', r'ISev\1', text)   # IVmModule -> ISevModule 等接口名
    text = re.sub(r'\bVm(\w+)', r'Sev\1', text)
    text = re.sub(r'\bvm(\w+)', r'sev\1', text)   # local var/param rename vmXxx -> sevXxx
    text = re.sub(r'\bVM\.', 'SunEyeVision.', text)
    text = re.sub(r'\bHik\.', 'SunEyeVision.', text)
    return text


def normalize(text):
    return re.sub(r'\s+', ' ', rename_tokens(strip_comments(text))).strip()


def extract_methods(path):
    try:
        source = io.open(path, encoding='utf-8-sig', errors='ignore').read()
    except OSError:
        return {}
    methods = {}
    for match in METHOD_RE.finditer(source):
        start = match.end() - 1
        depth = 0
        index = start
        while index < len(source):
            if source[index] == '{':
                depth += 1
            elif source[index] == '}':
                depth -= 1
                if depth == 0:
                    break
            index += 1
        argc = match.group(2).count(',') + 1 if match.group(2).strip() else 0
        methods.setdefault((match.group(1), argc), []).append(source[start:index + 1])
    return methods


def aligned_name(name):
    """构造函数/类型名改名：VmIO -> SevIO。"""
    return re.sub(r'Vm|VM', 'Sev', name)


def compare(original_dir, ours_dir, threshold):
    rows = []
    for filename in sorted(os.listdir(original_dir)):
        if not filename.endswith('.cs'):
            continue
        ours_name = filename.replace('Vm', 'Sev', 1)
        ours_path = os.path.join(ours_dir, ours_name)
        if not os.path.isfile(ours_path):
            continue
        original_methods = extract_methods(os.path.join(original_dir, filename))
        ours_methods = extract_methods(ours_path)
        for key, bodies in original_methods.items():
            target = key
            if target not in ours_methods:
                alt = (aligned_name(key[0]), key[1])
                if alt in ours_methods:
                    target = alt
                else:
                    rows.append((0.0, filename, key[0], '缺少', '', ''))
                    continue
            left = normalize(bodies[0])
            right = normalize(ours_methods[target][0])
            if left == right:
                rows.append((1.0, filename, key[0], '一致', bodies[0], ours_methods[target][0]))
            else:
                ratio = difflib.SequenceMatcher(None, left, right).ratio()
                rows.append((ratio, filename, key[0], '不同', bodies[0], ours_methods[target][0]))
    return rows


def bucket(rows):
    counts = {'一致': 0, '>=0.95': 0, '0.85-0.95': 0, '0.6-0.85': 0, '<0.6': 0, '缺少': 0}
    for ratio, _, _, status, _, _ in rows:
        if status == '缺少':
            counts['缺少'] += 1
        elif ratio == 1.0:
            counts['一致'] += 1
        elif ratio >= 0.95:
            counts['>=0.95'] += 1
        elif ratio >= 0.85:
            counts['0.85-0.95'] += 1
        elif ratio >= 0.6:
            counts['0.6-0.85'] += 1
        else:
            counts['<0.6'] += 1
    return counts


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--layer', default='core', choices=sorted(LAYERS))
    parser.add_argument('--threshold', type=float, default=0.9)
    parser.add_argument('--out', default='')
    parser.add_argument('--diff', action='store_true', help='附带逐行 diff（报告会很大）')
    args = parser.parse_args()

    original_dir, ours_dir = LAYERS[args.layer]
    rows = compare(original_dir, ours_dir, args.threshold)
    counts = bucket(rows)

    lines = [f'# 方法体对照：{args.layer}', '',
             f'原厂目录：`{original_dir}`', f'我方目录：`{ours_dir}`', '',
             f'方法总数：{len(rows)}', '']
    lines += [f'- {name}：{value}' for name, value in counts.items()]
    lines += ['', f'## 相似度低于 {args.threshold} 的方法', '']

    for ratio, filename, name, status, left, right in sorted(
            [row for row in rows if row[3] == '缺少' or row[0] < args.threshold],
            key=lambda row: row[0]):
        lines.append(f'### {filename} · {name} — {status} {ratio:.2f}')
        if args.diff and left and right:
            diff = difflib.unified_diff(left.split('\n'), right.split('\n'),
                                        'original', 'ours', lineterm='', n=2)
            lines.append('```diff')
            lines += [line[:200] for line in diff]
            lines.append('```')
        lines.append('')

    report = '\n'.join(lines)
    if args.out:
        os.makedirs(os.path.dirname(args.out) or '.', exist_ok=True)
        io.open(args.out, 'w', encoding='utf-8').write(report)
        print(f'报告已写入 {args.out}')
    print(f"方法总数 {len(rows)}：" + '，'.join(f'{k}={v}' for k, v in counts.items()))


if __name__ == '__main__':
    main()
