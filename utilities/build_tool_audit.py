"""生成工具审核台账：把声明包状态、结果端口覆盖、缺口标记、测试覆盖合成一张机器可查的表。

输入：
  artifacts/audit/module-packages.csv   （utilities/verify-module-packages.ps1 产物）
  plans/tool-result-baseline.json       （utilities/build_result_baseline.py 产物）
输出：
  plans/tool-audit.json

分级口径：
  placeholder  无结果发布调用（脚本等占位工具）
  aligned      声明包与原厂一致、端口全覆盖、无未声明引用、无缺口标记
  partial      其余（缺口清单写入 gaps）
  package-drift 声明包与原厂不一致（改名或内容漂移）

用法：先跑两个校验脚本，再执行 python utilities/build_tool_audit.py
"""

import csv
import io
import json
import os

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
PACKAGES = os.path.join(ROOT, 'artifacts', 'audit', 'module-packages.csv')
BASELINE = os.path.join(ROOT, 'plans', 'tool-result-baseline.json')
OUT = os.path.join(ROOT, 'plans', 'tool-audit.json')


def load_package_status():
    status = {}
    if not os.path.exists(PACKAGES):
        return status
    with io.open(PACKAGES, encoding='utf-8-sig') as handle:
        for row in csv.DictReader(handle):
            name = row.get('Package') or ''
            if name:
                status[name] = row.get('Status') or ''
    return status


def has_gap_markers(project_dir):
    markers = ('NotSupportedException', 'NotImplementedException')
    for name in os.listdir(project_dir):
        if not name.endswith('.cs'):
            continue
        text = io.open(os.path.join(project_dir, name), encoding='utf-8-sig', errors='ignore').read()
        for marker in markers:
            if marker in text:
                return True
    return False


def has_tests(tool_name):
    short = tool_name.replace('SunEyeVision.Tool.', '')
    return os.path.isdir(os.path.join(ROOT, 'tests', 'SunEyeVision.Tool.%s.Tests' % short))


def main():
    status = load_package_status()
    baseline = json.load(io.open(BASELINE, encoding='utf-8'))

    ledger = []
    for entry in baseline['tools']:
        tool = entry['tool']
        package = entry['package']
        project_dir = os.path.join(ROOT, 'tools', tool)
        pkg_status = status.get(package, 'unknown')
        gaps = []

        if pkg_status in ('renamed', 'content-diff'):
            gaps.append('声明包%s' % pkg_status)
        for item in entry['missingPorts']:
            gaps.append('端口未引用:%s' % item)
        for item in entry['undeclaredRefs']:
            gaps.append('引用未声明:%s' % item)
        if has_gap_markers(project_dir):
            gaps.append('含未实现标记(NotSupported/NotImplemented)')

        if entry['publishCalls'] == 0:
            grade = 'placeholder'
        elif not gaps:
            grade = 'aligned'
        else:
            grade = 'partial'

        ledger.append({
            'tool': tool,
            'package': package,
            'packageStatus': pkg_status,
            'grade': grade,
            'portCount': entry['portCount'],
            'publishCalls': entry['publishCalls'],
            'missingPortCount': len(entry['missingPorts']),
            'undeclaredRefCount': len(entry['undeclaredRefs']),
            'hasTests': has_tests(tool),
            'gaps': gaps,
        })

    summary = {}
    for row in ledger:
        summary[row['grade']] = summary.get(row['grade'], 0) + 1
    tests = sum(1 for row in ledger if row['hasTests'])

    payload = {
        'generatedBy': 'utilities/build_tool_audit.py',
        'sourceOfTruth': {
            'modulePackages': 'artifacts/audit/module-packages.csv',
            'resultBaseline': 'plans/tool-result-baseline.json',
        },
        'summary': {
            'tools': len(ledger),
            'grades': summary,
            'withTests': tests,
        },
        'tools': sorted(ledger, key=lambda r: r['tool']),
    }

    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    io.open(OUT, 'w', encoding='utf-8', newline='\n').write(
        json.dumps(payload, ensure_ascii=False, indent=2) + '\n')

    print('== 工具审核台账 ==')
    print('  工具总数   %d' % len(ledger))
    for grade in ('aligned', 'partial', 'placeholder', 'package-drift'):
        if summary.get(grade):
            print('  %-13s %d' % (grade, summary[grade]))
    print('  有测试工程 %d' % tests)
    print('  输出: %s' % os.path.relpath(OUT, ROOT))


if __name__ == '__main__':
    main()
