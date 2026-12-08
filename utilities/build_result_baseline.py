"""生成工具结果端口基线：声明端口 ↔ 代码实际发布。

用途：B3 结果语义收口的机械基线。输出 plans/tool-result-baseline.json，
逐工具记录每个声明端口的引用证据（文件:行号）与缺口，供后续按原厂语义逐项填写。

用法：python utilities/build_result_baseline.py
"""

import io
import json
import os
import re
import xml.etree.ElementTree as ET

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, 'plans', 'tool-result-baseline.json')


def collect_names(node):
    """递归收集组合端口下所有层级的名字（含嵌套 Combination 的叶子 Filter）。"""
    names = []
    for child in list(node):
        child_name = child.get('Name')
        if child_name:
            names.append(child_name)
        names.extend(collect_names(child))
    return names


def parse_ports(xml_path):
    """返回 [(端口名, 方向, 子字段列表, 全部名字)]，方向来自 Category Name=Input/Output。

    运行时会递归查找子端口（SevIOCollection.GetIO → CheckIosTrans），
    因此工具代码写 Inputs["InImage"] 属于合法引用，判定覆盖必须用"全部名字"。
    """
    ports = []
    if not os.path.exists(xml_path):
        return ports
    tree = ET.parse(xml_path)
    for category in tree.getroot().iter('Category'):
        name = category.get('Name')
        if name not in ('Input', 'Output'):
            continue
        items = category.find('Items')
        if items is None:
            continue
        for item in list(items):
            port = item.get('Name')
            if not port:
                continue
            children = [f.get('Name') for f in item.findall('./Filters/*') if f.get('Name')]
            names = [port] + collect_names(item)
            ports.append((port, name, children, names))
    return ports


def package_of(csproj):
    text = io.open(csproj, encoding='utf-8-sig').read()
    m = re.search(r'<PackageDir>(.*?)</PackageDir>', text)
    if not m:
        return None
    return m.group(1).replace('\\', '/').rstrip('/').split('/')[-1]


def main():
    tools = []
    for csproj in sorted(
            os.path.join(dp, f) for dp, _, fs in os.walk(os.path.join(ROOT, 'tools'))
            for f in fs if f.endswith('.csproj')):
        name = os.path.splitext(os.path.basename(csproj))[0]
        pkg = package_of(csproj)
        if not pkg:
            continue
        xml = None
        for dp, _, fs in os.walk(os.path.join(ROOT, 'modules')):
            if pkg + '.xml' in fs:
                xml = os.path.join(dp, pkg + '.xml')
                break
        ports = parse_ports(xml) if xml else []

        refs = {}
        dyn = {}
        publish_calls = 0
        proj_dir = os.path.dirname(csproj)
        for f in sorted(os.listdir(proj_dir)):
            if not f.endswith('.cs'):
                continue
            path = os.path.join(proj_dir, f)
            for lineno, line in enumerate(io.open(path, encoding='utf-8-sig'), 1):
                for m in re.finditer(r'(?:Outputs|Inputs)\["([^"]+)"\]', line):
                    refs.setdefault(m.group(1), '%s:%d' % (f, lineno))
                # 动态拼接的端口名（"SendData" + i / $"Port{i}"）：记录前缀，供覆盖判定使用。
                for m in re.finditer(r'"([A-Za-z_][A-Za-z0-9_]{3,})"\s*\+', line):
                    dyn.setdefault(m.group(1), '%s:%d' % (f, lineno))
                for m in re.finditer(r'\$"([A-Za-z_][A-Za-z0-9_]{3,})\{', line):
                    dyn.setdefault(m.group(1), '%s:%d' % (f, lineno))
                if 'PublishOutputValue' in line or 'PublishBoxes' in line or 'PublishImage' in line:
                    publish_calls += 1

        entries = []
        missing = []
        for port, direction, children, names in ports:
            referenced = next((refs[n] for n in names if n in refs), None)
            if not referenced:
                for prefix, where in dyn.items():
                    if port.startswith(prefix):
                        referenced = where
                        break
            entry = {
                'port': port,
                'direction': direction,
                'children': children,
                'names': names,
                'referenced': referenced,
                'semantics': None,
            }
            entries.append(entry)
            if not referenced:
                missing.append('%s:%s' % (direction, port))

        declared = {n for p in ports for n in p[3]}
        extra = sorted(set(refs) - declared) if declared else sorted(refs)

        tools.append({
            'tool': name,
            'package': pkg,
            'moduleXml': os.path.relpath(xml, ROOT).replace('\\', '/') if xml else None,
            'portCount': len(ports),
            'publishCalls': publish_calls,
            'missingPorts': missing,
            'undeclaredRefs': extra,
            'ports': entries,
        })

    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    payload = {'generatedBy': 'utilities/build_result_baseline.py', 'tools': tools}
    io.open(OUT, 'w', encoding='utf-8', newline='\n').write(json.dumps(payload, ensure_ascii=False, indent=2) + '\n')

    full = [t for t in tools if t['portCount'] and not t['missingPorts'] and not t['undeclaredRefs']]
    noPorts = [t for t in tools if t['portCount'] == 0]
    partial = [t for t in tools if t['portCount'] and (t['missingPorts'] or t['undeclaredRefs'])]
    print('== 结果端口基线 ==')
    print('  工具总数            %d' % len(tools))
    print('  端口全覆盖          %d' % len(full))
    print('  存在缺口            %d' % len(partial))
    print('  声明包无端口        %d' % len(noPorts))
    worst = sorted(partial, key=lambda t: len(t['missingPorts']) + len(t['undeclaredRefs']), reverse=True)[:10]
    for t in worst:
        print('   %-42s 缺%d 未声明%d' % (t['tool'], len(t['missingPorts']), len(t['undeclaredRefs'])))
    print('  输出: %s' % os.path.relpath(OUT, ROOT))


if __name__ == '__main__':
    main()
