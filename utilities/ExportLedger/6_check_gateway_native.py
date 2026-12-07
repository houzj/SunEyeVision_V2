"""网关原生依赖守卫。

通信功能已按「整块逆向成托管」落地，发布目录不得再出现原厂网关原生库，
源码也不得再出现对它们的 P/Invoke 声明。命中即失败，避免原生依赖被悄悄带回。

用法：python utilities/ExportLedger/6_check_gateway_native.py
退出码 0 = 通过，1 = 违规。
"""

import os
import re
import sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))

RELEASE_DIR = os.path.join(ROOT, "artifacts", "Release", "SunEyeVision")

FORBIDDEN_BINARY_NAMES = (
    "GW-PlatformSDK.dll",
    "GatewayProxy.dll",
    "GateWayProxy.dll",
    "MvSerial.dll",
    "MvTcpClient.dll",
    "MvTcpServer.dll",
    "MvUdp.dll",
)

FORBIDDEN_SOURCE_PATTERNS = (
    re.compile(r'DllImport\s*\(\s*"GW-PlatformSDK\.dll"'),
    re.compile(r'DllImport\s*\(\s*"GateWayProxy\.dll"', re.IGNORECASE),
    re.compile(r'DllImport\s*\(\s*"Mv(Serial|TcpClient|TcpServer|Udp)\.dll"'),
)

SOURCE_ROOTS = ("gateway", "framework", "controls", "host", "tools")
SKIP_DIRS = {"obj", "bin", "artifacts", "docs", "legacy"}


def check_binaries():
    problems = []
    if not os.path.isdir(RELEASE_DIR):
        print(f"[跳过] 未找到发布目录 {RELEASE_DIR}")
        return problems
    lowered = {name.lower() for name in FORBIDDEN_BINARY_NAMES}
    for current, dirs, files in os.walk(RELEASE_DIR):
        dirs[:] = [d for d in dirs if d.lower() not in SKIP_DIRS]
        for name in files:
            if name.lower() in lowered:
                problems.append(os.path.join(current, name))
    return problems


def check_sources():
    problems = []
    for root_name in SOURCE_ROOTS:
        root = os.path.join(ROOT, root_name)
        if not os.path.isdir(root):
            continue
        for current, dirs, files in os.walk(root):
            dirs[:] = [d for d in dirs if d.lower() not in SKIP_DIRS]
            for name in files:
                if not name.endswith(".cs"):
                    continue
                path = os.path.join(current, name)
                try:
                    with open(path, encoding="utf-8-sig", errors="replace") as handle:
                        text = handle.read()
                except OSError:
                    continue
                for pattern in FORBIDDEN_SOURCE_PATTERNS:
                    if pattern.search(text):
                        problems.append(f"{path} :: {pattern.pattern}")
                        break
    return problems


def main():
    binary_problems = check_binaries()
    source_problems = check_sources()
    total = len(binary_problems) + len(source_problems)

    if binary_problems:
        print("[发布目录] 出现原厂网关原生库：")
        for item in binary_problems:
            print("  - " + item)
    if source_problems:
        print("[源码] 出现网关原生 P/Invoke 声明：")
        for item in source_problems:
            print("  - " + item)

    if total == 0:
        print("结论: PASS（无原厂网关原生依赖）")
        return 0
    print(f"结论: FAIL（{total} 处违规）")
    return 1


if __name__ == "__main__":
    sys.exit(main())
