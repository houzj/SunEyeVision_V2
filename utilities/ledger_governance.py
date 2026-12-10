"""账本治理工具：状态绑 commit、编号复用检测、设备驱动覆盖表。

三个子命令（均只读；status 可选 --write-review 仅回写复核字段）：

  status    读取 JSON 状态台账，用 git merge-base 判定判定点是否被越过。
            若 HEAD 已越过判定 commit，把该项标为「待复核」，绝不自动改成「已完成」。
  ids       扫描 CURRENT_TASK.md 与 handoff 派工单，找出「已删除但被重新使用」的编号。
  coverage  从 SevGatewayDeviceDriver.cs 工厂 case 分支提取设备名，生成覆盖表，
            并把显式拒绝（0xE0000007 / ErrorUnsupportedWriteMode）与真 TODO（未迁移 / 未取证）分类统计。

状态文件结构（utilities/ledger_status.json 为种子）：
  { "schemaVersion": 1, "items": [ {
      "id": "#112", "task": "...", "status": "未完成",
      "evidence": ["docs/collaboration/handoff/....md:57"],
      "judgedAtCommit": "c8a1d61ba", "implementationCommit": null, "note": "..."
  } ] }

用法：
  python utilities/ledger_governance.py --help
  python utilities/ledger_governance.py status
  python utilities/ledger_governance.py status --json
  python utilities/ledger_governance.py status --write-review
  python utilities/ledger_governance.py ids
  python utilities/ledger_governance.py coverage
"""

import argparse
import io
import json
import os
import re
import subprocess
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
STATE = os.path.join(ROOT, 'utilities', 'ledger_status.json')
CURRENT = os.path.join(ROOT, 'docs', 'collaboration', 'CURRENT_TASK.md')
HANDOFF_DIR = os.path.join(ROOT, 'docs', 'collaboration', 'handoff')
DRIVER = os.path.join(ROOT, 'gateway', 'SunEyeVision.GateWay.Server', 'GateWayServer',
                      'Managed', 'SevGatewayDeviceDriver.cs')

RE_RETIRE = re.compile(r'删除|结清|已交付|重编|并入|不单独建卡|覆盖(?!缺口|范围|表|率)|母卡')
RE_ID = re.compile(r'#(\d+)')
RE_ID_RANGE = re.compile(r'#(\d+)\s*(?:[–—~～]|至|-)\s*#?(\d+)')
RE_TASK_ROW = re.compile(r'^\|\s*`?#(\d+)`?\s*\|')

REJECT_PATTERNS = (
    (re.compile(r'0xE0000007', re.I), '原厂不支持的写模式错误码 0xE0000007'),
    (re.compile(r'ErrorUnsupportedWriteMode'), '显式拒绝常量 ErrorUnsupportedWriteMode'),
    (re.compile(r'本族显式拒绝|显式拒绝|不支持批量写|不支持写入'), '代码注释声明显式拒绝'),
    (re.compile(r'拒绝(?:写入|按猜测发送|组帧)'), '代码日志拒绝写入'),
)
TODO_PATTERNS = (
    (re.compile(r'未迁移'), '实现未迁移'),
    (re.compile(r'未取证|尚未取证|未反编译'), '缺原厂取证'),
    (re.compile(r'待补|补齐路径'), '待补齐'),
    (re.compile(r'缺.{0,12}证据|无.{0,8}证据|尚无.{0,8}证据'), '缺证据'),
)


def read_text(path):
    """按 UTF-8（含 BOM）读全文，缺文件直接报错，不静默返回空。"""
    if not os.path.isfile(path):
        raise ValueError('文件不存在: %s' % path)
    return io.open(path, encoding='utf-8-sig', errors='strict').read()


def rel(path):
    return os.path.relpath(path, ROOT).replace('\\', '/')


def git(args):
    """执行只读 git 命令；失败即抛错（rule-008 报错优先）。"""
    try:
        out = subprocess.check_output(['git'] + args, cwd=ROOT, stderr=subprocess.PIPE)
    except subprocess.CalledProcessError as exc:
        detail = exc.stderr.decode('utf-8', 'replace').strip()
        raise ValueError('git %s 失败: %s' % (' '.join(args), detail))
    return out.decode('utf-8', 'strict').strip()


def resolve_commit(rev):
    """校验提交存在，返回完整 sha；不存在直接报错。"""
    if not rev:
        raise ValueError('缺少 commit sha')
    return git(['rev-parse', '--verify', '%s^{commit}' % rev])


# ---------------------------------------------------------------- status ---

def parse_evidence(item):
    """把 ``文件:行号`` 拆为 (文件绝对路径, 行号)。"""
    result = []
    for raw in item.get('evidence', []):
        match = re.match(r'^(.+):(\d+)$', raw)
        if not match:
            raise ValueError('证据格式必须是 文件:行号，实际: %s' % raw)
        path = os.path.normpath(os.path.join(ROOT, match.group(1)))
        if not os.path.isfile(path):
            raise ValueError('证据文件不存在: %s' % raw)
        result.append((path, int(match.group(2)), raw))
    return result


def judge_item(item, head, merge_base_of):
    """返回 (reviewStatus, reasons, aheadCount, changedEvidence)。

    只判定是否「待复核」；status 字段由人工判定，本函数绝不改写。
    """
    judged = resolve_commit(item.get('judgedAtCommit'))
    reasons = []
    changed = []
    for path, _line, raw in parse_evidence(item):
        if path in changed:
            continue
        diff = git(['diff', '--name-only', '%s..%s' % (judged, head), '--', rel(path)])
        if diff:
            changed.append(path)
    if changed:
        reasons.append('判定证据文件在判定点后有改动: %s' % ', '.join(rel(p) for p in changed))

    impl = item.get('implementationCommit')
    if impl:
        impl_sha = resolve_commit(impl)
        ancestor = subprocess.call(['git', 'merge-base', '--is-ancestor', judged, impl_sha],
                                   cwd=ROOT, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
        if ancestor == 0:
            reasons.append('实现 commit %s 已越过判定点' % impl[:10])

    if judged == head:
        return None, reasons, 0, [rel(p) for p in changed]
    base = merge_base_of(judged, head)
    if base != judged:
        reasons.append('判定点与 HEAD 已分叉（merge-base=%s）' % base[:10])
        return '待复核', reasons, -1, [rel(p) for p in changed]
    ahead = int(git(['rev-list', '--count', '%s..%s' % (judged, head)]))
    if ahead > 0:
        reasons.insert(0, 'HEAD 已越过判定点 %d 个提交（merge-base=%s）' % (ahead, base[:10]))
        return '待复核', reasons, ahead, [rel(p) for p in changed]
    return None, reasons, 0, [rel(p) for p in changed]


def cmd_status(args):
    payload = json.loads(read_text(args.state))
    if payload.get('schemaVersion') != 1 or not isinstance(payload.get('items'), list):
        raise ValueError('状态文件结构不合法: %s' % rel(args.state))
    head = resolve_commit('HEAD')
    base = git(['merge-base', 'HEAD', args.base]) if args.base else head

    def merge_base_of(left, right):
        return git(['merge-base', left, right])

    rows = []
    pending = 0
    invalid = 0
    for item in payload['items']:
        row = dict(item)
        try:
            review, reasons, ahead, changed = judge_item(item, head, merge_base_of)
        except ValueError as exc:
            review, reasons, ahead, changed = '错误', [str(exc)], -1, []
            invalid += 1
        row['reviewStatus'] = review
        row['reviewReasons'] = reasons
        row['commitsAhead'] = ahead
        row['changedEvidence'] = changed
        if review == '待复核':
            pending += 1
        rows.append(row)

    out = {
        'generatedBy': 'utilities/ledger_governance.py status',
        'stateFile': rel(args.state),
        'head': head,
        'base': args.base,
        'mergeBaseWithBase': base,
        'summary': {
            'items': len(rows),
            'pendingReview': pending,
            'stillValid': len(rows) - pending - invalid,
            'invalid': invalid,
            'autoCompleted': 0,
        },
        'items': rows,
    }
    if args.write_review:
        for source, row in zip(payload['items'], rows):
            source['reviewStatus'] = row['reviewStatus']
            source['reviewReasons'] = row['reviewReasons']
        io.open(args.state, 'w', encoding='utf-8', newline='\n').write(
            json.dumps(payload, ensure_ascii=False, indent=2) + '\n')

    if args.json:
        print(json.dumps(out, ensure_ascii=False, indent=2))
    else:
        print('== 状态账本（commit 绑定复核） ==')
        print('  HEAD            %s' % head[:10])
        print('  基线 %-10s %s' % (args.base or '(无)', base[:10]))
        print('  条目 %d / 待复核 %d / 仍有效 %d / 错误 %d / 自动改完成 0'
              % (len(rows), pending, len(rows) - pending - invalid, invalid))
        for row in rows:
            mark = row['reviewStatus'] or '有效'
            print('  %-8s %-10s 判定状态=%-6s 越过=%-3s 证据改动=%d'
                  % (row['id'], mark, row.get('status', '?'), row['commitsAhead'],
                     len(row['changedEvidence'])))
            for reason in row['reviewReasons']:
                print('      - %s' % reason)
        if args.write_review:
            print('  已回写复核字段到: %s（status 字段未改）' % rel(args.state))
    return 0


# ------------------------------------------------------------------- ids ---

def expand_ids(line):
    """抽取一行里的所有编号，并把 #a–#b 展开为闭区间。"""
    found = set(int(n) for n in RE_ID.findall(line))
    for start, end in RE_ID_RANGE.findall(line):
        lo, hi = int(start), int(end)
        if hi < lo:
            raise ValueError('编号区间倒置: %s' % line.strip())
        found.update(range(lo, hi + 1))
    return found


def collect_retired(path):
    """从 CURRENT_TASK.md 的结清/删除语句中收集「已删除」编号。

    「旧卡结清记录」整节都是删除声明（含跨行的原子卡区间），按节边界识别；
    「新旧卡号映射」按行内的删除/结清/已交付等关键词识别。
    """
    retired = {}
    in_settled_section = False
    for lineno, line in enumerate(read_text(path).splitlines(), 1):
        if line.startswith('## '):
            in_settled_section = False
        if line.startswith('### 旧卡结清记录'):
            in_settled_section = True
            continue
        if not (in_settled_section or RE_RETIRE.search(line)):
            continue
        for num in expand_ids(line):
            retired.setdefault(num, []).append('%s:%d' % (rel(path), lineno))
    return retired


def collect_active(current_path, handoff_folder):
    """收集仍在派工/叙述中使用的编号：派工单表格行 + CURRENT_TASK 标题行。"""
    paths = []
    for root, _dirs, files in os.walk(handoff_folder):
        paths.extend(os.path.join(root, f) for f in files if f.endswith('.md'))
    paths.append(current_path)
    active = {}
    for path in sorted(paths):
        for lineno, line in enumerate(read_text(path).splitlines(), 1):
            is_card = bool(RE_TASK_ROW.match(line))
            is_heading = line.startswith('#') and not line.startswith('## 工具任务总表')
            if not (is_card or is_heading):
                continue
            if RE_RETIRE.search(line):
                continue
            for num in expand_ids(line):
                active.setdefault(num, []).append({
                    'where': '%s:%d' % (rel(path), lineno),
                    'kind': '派工卡' if is_card else '标题/叙述',
                    'text': line.strip()[:160],
                })
    return active


def cmd_ids(args):
    retired = collect_retired(args.current)
    active = collect_active(args.current, args.handoff_dir)
    conflicts = []
    for num in sorted(set(retired) & set(active)):
        conflicts.append({
            'id': '#%d' % num,
            'retiredEvidence': retired[num],
            'activeUsages': active[num],
        })
    out = {
        'generatedBy': 'utilities/ledger_governance.py ids',
        'sources': [rel(args.current), rel(args.handoff_dir)],
        'summary': {
            'retiredIds': len(retired),
            'activeIds': len(active),
            'conflicts': len(conflicts),
        },
        'conflicts': conflicts,
    }
    if args.json:
        print(json.dumps(out, ensure_ascii=False, indent=2))
    else:
        print('== 编号复用检测 ==')
        print('  已删除编号 %d / 在用编号 %d / 冲突 %d'
              % (len(retired), len(active), len(conflicts)))
        for item in conflicts:
            print('  %s  删除依据: %s' % (item['id'], ', '.join(item['retiredEvidence'])))
            for usage in item['activeUsages']:
                print('      复用[%s] %s  %s' % (usage['kind'], usage['where'], usage['text'][:80]))
    return 0


# -------------------------------------------------------------- coverage ---

def brace_depths(lines):
    """返回每行开始处的花括号深度。"""
    depths = []
    depth = 0
    for line in lines:
        depths.append(depth)
        depth += line.count('{') - line.count('}')
    return depths


def driver_files(managed_dir, base_lines):
    """从基类静态字段建立 变量 -> 驱动类 -> 源文件 的映射。"""
    var_to_class = {}
    pattern = re.compile(r'SevGatewayDeviceDriver\s+(\w+)\s*=\s*new\s+(\w+)\s*\(')
    for line in base_lines:
        found = pattern.search(line)
        if found:
            var_to_class[found.group(1)] = found.group(2)
    class_to_file = {}
    for name in os.listdir(managed_dir):
        if not name.endswith('.cs'):
            continue
        path = os.path.join(managed_dir, name)
        for line in read_text(path).splitlines():
            found = re.search(r'\bclass\s+(\w+)', line)
            if found:
                # 一个文件可含多个驱动类（基类文件里还有 Pipe/Modbus 驱动），全部登记。
                class_to_file.setdefault(found.group(1), path)
    mapping = {}
    for var, cls in var_to_class.items():
        mapping[var] = class_to_file.get(cls)
    return mapping, var_to_class


def extract_cases(lines):
    """解析工厂 Create 中的 switch(name)，返回 [(设备名, 返回变量, 行号)]。"""
    start = next((i for i, l in enumerate(lines) if 'static SevGatewayDeviceDriver Create(' in l), None)
    if start is None:
        raise ValueError('未找到工厂 Create 方法: %s' % rel(DRIVER))
    switch = next((i for i in range(start, len(lines)) if 'switch (name)' in lines[i]), None)
    if switch is None:
        raise ValueError('未找到 switch(name): %s' % rel(DRIVER))

    pre = []
    for i in range(start, switch):
        found = re.search(r'name\s*==\s*"([^"]+)"', lines[i])
        if found:
            for j in range(i, min(i + 5, switch)):
                ret = re.search(r'return\s+(\w+Driver)\s*;', lines[j])
                if ret:
                    pre.append((found.group(1), ret.group(1), i + 1, j + 1))
                    break
    rows = []
    pending = []
    for i in range(switch + 1, len(lines)):
        line = lines[i]
        if 'default:' in line:
            break
        found = re.search(r'case\s+"([^"]+)"\s*:', line)
        if found:
            pending.append((found.group(1), i + 1))
            continue
        ret = re.search(r'return\s+(\w+Driver)\s*;', line)
        if ret and pending:
            for name, case_line in pending:
                rows.append({'name': name, 'driverVar': ret.group(1),
                             'caseLine': case_line, 'returnLine': i + 1})
            pending = []
    for name, var, case_line, ret_line in pre:
        rows.append({'name': name, 'driverVar': var, 'caseLine': case_line, 'returnLine': ret_line})
    return rows


def extract_light_io_names(lines):
    start = next((i for i, l in enumerate(lines) if 'LightIoDeviceNames' in l and 'HashSet' in l), None)
    if start is None:
        raise ValueError('未找到 LightIoDeviceNames 声明')
    names = []
    for i in range(start, len(lines)):
        if i > start and re.match(r'\s*\};', lines[i]):
            break
        found = re.search(r'"([^"]+)"', lines[i])
        if found:
            names.append((found.group(1), i + 1))
    return names


def evidence_lines(lines, patterns, path, rel_path):
    """按模式优先级（错误码 > 常量 > 注释 > 日志）排序证据，弱证据不抢首行。"""
    found = []
    for lineno, line in enumerate(lines, 1):
        for rank, (pattern, label) in enumerate(patterns):
            if pattern.search(line):
                found.append((rank, {
                    'where': '%s:%d' % (rel_path, lineno),
                    'label': label, 'text': line.strip()[:160],
                }))
                break
    found.sort(key=lambda pair: (pair[0], pair[1]['where']))
    return [entry for _rank, entry in found]


def classify_driver(var, mapping, constants):
    """返回 (分类, 证据列表, 是否覆写 SendValues, 被拒绝设备名集合)。

    集合为空表示无按设备拒绝；None 表示整族拒绝。
    """
    path = mapping.get(var)
    if path is None:
        return '未知驱动', [], False, set()
    rel_path = rel(path)
    lines = read_text(path).splitlines()
    depths = brace_depths(lines)
    override = next((i for i, l in enumerate(lines) if 'override int SendValues(' in l), None)
    rejects = evidence_lines(lines, REJECT_PATTERNS, path, rel_path)
    todos = evidence_lines(lines, TODO_PATTERNS, path, rel_path)

    if override is None:
        return '真 TODO', [{
            'where': '%s:%d' % (rel(DRIVER), 126),
            'label': '基类默认 SendValues：未迁移即拒绝',
            'text': '未覆写 SendValues，走基类默认拒绝（未迁移）',
        }] + todos[:4], False, set()

    body_depth = depths[override] + 1
    family_wide = False
    per_device = set()
    for i, line in enumerate(lines):
        if 'return ErrorUnsupportedWriteMode' not in line and '0xE0000007' not in line:
            continue
        if depths[i] != body_depth:
            for j in range(i - 1, max(-1, i - 12), -1):
                if depths[j] == body_depth and 'if (' in lines[j]:
                    for token, value in constants.items():
                        if token in lines[j]:
                            per_device.add(value)
                    for value in constants.values():
                        if value in lines[j]:
                            per_device.add(value)
                    break
        else:
            family_wide = True
    if family_wide:
        return '显式拒绝', rejects[:6], True, None
    if per_device:
        return '按设备拒绝', rejects[:6], True, per_device
    return '已覆盖', [{
        'where': '%s:%d' % (rel_path, override + 1),
        'label': '已覆写 SendValues（批量写族实现）',
        'text': lines[override].strip()[:160],
    }], True, set()


def cmd_coverage(args):
    lines = read_text(args.driver).splitlines()
    rows = extract_cases(lines)
    managed_dir = os.path.dirname(args.driver)
    mapping, var_to_class = driver_files(managed_dir, lines)
    for name, lineno in extract_light_io_names(lines):
        rows.append({'name': name, 'driverVar': 'LightIoDriver',
                     'caseLine': lineno, 'returnLine': lineno, 'source': 'LightIoDeviceNames'})

    constants = {}
    omron_path = os.path.join(managed_dir, 'SevOmronDeviceDriver.cs')
    for line in read_text(omron_path).splitlines():
        found = re.search(r'const\s+string\s+(\w+)\s*=\s*"([^"]+)"', line)
        if found:
            constants[found.group(1)] = found.group(2)

    cache = {}
    devices = []
    for row in sorted(rows, key=lambda r: (r['driverVar'], r['name'])):
        var = row['driverVar']
        if var not in cache:
            cache[var] = classify_driver(var, mapping, constants)
        category, evidence, overridden, rejected = cache[var]
        if category == '按设备拒绝':
            category = '显式拒绝' if row['name'] in rejected else '已覆盖'
        devices.append({
            'name': row['name'],
            'driverClass': var_to_class.get(var, var),
            'caseLine': row['caseLine'],
            'category': category,
            'batchWriteOverride': overridden,
            'evidence': evidence,
        })

    summary = {}
    for device in devices:
        summary[device['category']] = summary.get(device['category'], 0) + 1

    rejects = []
    todos = []
    for var in sorted(set(mapping)):
        path = mapping[var]
        if not path or path == args.driver:
            # 基类文件的注释描述的是全 seam 口径，不归属于某个具体族。
            continue
        rel_path = rel(path)
        text = read_text(path)
        family = var_to_class.get(var, var)
        r = evidence_lines(text.splitlines(), REJECT_PATTERNS, path, rel_path)
        t = evidence_lines(text.splitlines(), TODO_PATTERNS, path, rel_path)
        if 'override int SendValues(' not in text:
            t = [{
                'where': '%s:%d' % (rel(DRIVER), 126),
                'label': '未覆写 SendValues，走基类默认拒绝（未迁移）',
                'text': '批量写无族实现，属真 TODO',
            }] + t
        if r:
            rejects.append({'family': family, 'evidence': r[:6]})
        if t:
            todos.append({'family': family, 'evidence': t[:6]})

    out = {
        'generatedBy': 'utilities/ledger_governance.py coverage',
        'source': rel(args.driver),
        'summary': {
            'devices': len(devices),
            'categories': summary,
            'familiesWithExplicitReject': len(rejects),
            'familiesWithTodo': len(todos),
        },
        'devices': devices,
        'explicitRejects': rejects,
        'todos': todos,
    }
    if args.json:
        print(json.dumps(out, ensure_ascii=False, indent=2))
    else:
        print('== 设备驱动覆盖表 ==')
        print('  设备总数 %d / 分类: %s' % (len(devices), ', '.join('%s %d' % kv for kv in sorted(summary.items()))))
        for var in sorted(set(d['driverClass'] for d in devices)):
            names = [d['name'] for d in devices if d['driverClass'] == var]
            cats = sorted(set(d['category'] for d in devices if d['driverClass'] == var))
            print('  %-28s %2d 族  %s' % (var, len(names), '/'.join(cats)))
            print('      %s' % ', '.join(names[:6]) + (' …' if len(names) > 6 else ''))
        print('  显式拒绝族 %d / 含 TODO 族 %d' % (len(rejects), len(todos)))
        for item in rejects:
            first = item['evidence'][0]
            print('  拒绝 %-28s %s  %s' % (item['family'], first['where'], first['label']))
        for item in todos:
            first = item['evidence'][0]
            print('  TODO %-28s %s  %s' % (item['family'], first['where'], first['label']))
    return 0


def main():
    parser = argparse.ArgumentParser(
        description='账本治理：状态绑 commit / 编号复用检测 / 设备驱动覆盖表')
    sub = parser.add_subparsers(dest='command')
    p_status = sub.add_parser('status', help='按 commit 判定项是否需复核（不自动改成完成）')
    p_status.add_argument('--state', default=STATE, help='JSON 状态台账路径')
    p_status.add_argument('--base', default='origin/main', help='merge-base 对比基线（默认 origin/main）')
    p_status.add_argument('--write-review', action='store_true', help='仅回写 reviewStatus/reviewReasons')
    p_status.add_argument('--json', action='store_true', help='输出完整 JSON')
    p_ids = sub.add_parser('ids', help='检测已删除但被重新使用的编号')
    p_ids.add_argument('--current', default=CURRENT, help='CURRENT_TASK.md 路径')
    p_ids.add_argument('--handoff-dir', default=HANDOFF_DIR, help='派工单目录')
    p_ids.add_argument('--json', action='store_true', help='输出完整 JSON')
    p_cov = sub.add_parser('coverage', help='从工厂 case 生成设备覆盖表并分类统计')
    p_cov.add_argument('--driver', default=DRIVER, help='SevGatewayDeviceDriver.cs 路径')
    p_cov.add_argument('--json', action='store_true', help='输出完整 JSON')
    args = parser.parse_args()
    if not args.command:
        parser.print_help()
        return 0
    return {'status': cmd_status, 'ids': cmd_ids, 'coverage': cmd_coverage}[args.command](args)


if __name__ == '__main__':
    try:
        sys.exit(main())
    except ValueError as exc:
        sys.stderr.write('错误: %s\n' % exc)
        sys.exit(2)
