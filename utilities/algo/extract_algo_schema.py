#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Extract the per-algorithm <AlgorithmRoot> parameter schemas embedded as PE
resources (type "XML") in MVD_Algorithm.dll.

Read-only. Outputs one XML per resource id plus an index JSON.
"""
import hashlib
import json
import os
import re
import struct
import sys


def get_sections(data):
    pe = struct.unpack_from('<I', data, 0x3C)[0]
    nsec = struct.unpack_from('<H', data, pe + 6)[0]
    opt = struct.unpack_from('<H', data, pe + 20)[0]
    secs = []
    off = pe + 24 + opt
    for _ in range(nsec):
        name = data[off:off + 8].rstrip(b'\0').decode('ascii', 'replace')
        vsize, vaddr, rawsize, rawptr = struct.unpack_from('<IIII', data, off + 8)
        secs.append((name, vaddr, vsize, rawptr, rawsize))
        off += 40
    return secs


class PE(object):
    def __init__(self, path):
        self.path = path
        with open(path, 'rb') as f:
            self.data = f.read()
        self.sha256 = hashlib.sha256(self.data).hexdigest()
        self.sections = get_sections(self.data)
        pe = struct.unpack_from('<I', self.data, 0x3C)[0]
        magic = struct.unpack_from('<H', self.data, pe + 24)[0]
        dd = pe + 24 + (112 if magic == 0x20B else 96)
        self.res_rva, self.res_size = struct.unpack_from('<II', self.data, dd + 16)
        self.res_file = self.rva_to_off(self.res_rva)

    def rva_to_off(self, rva):
        for name, va, vs, rp, rs in self.sections:
            if va <= rva < va + max(vs, rs):
                return rp + (rva - va)
        raise ValueError('rva %#x not in any section' % rva)

    def read_at_rva(self, rva, size):
        o = self.rva_to_off(rva)
        return self.data[o:o + size]

    def _dir(self, rva):
        f = self.rva_to_off(rva)
        chars, ts, maj, mn, named, ids = struct.unpack_from('<IIHHHH', self.data, f)
        out = []
        for i in range(named + ids):
            name_val, data_off = struct.unpack_from('<II', self.data, f + 16 + 8 * i)
            if name_val & 0x80000000:
                sf = self.rva_to_off(self.res_rva + (name_val & 0x7FFFFFFF))
                ln = struct.unpack_from('<H', self.data, sf)[0]
                name = self.data[sf + 2:sf + 2 + ln * 2].decode('utf-16-le')
            else:
                name = str(name_val)
            out.append((name, data_off))
        return out

    def resources(self, wanted_type):
        res = []
        for type_name, type_off in self._dir(self.res_rva):
            if type_name != wanted_type:
                continue
            for res_id, id_off in self._dir(self.res_rva + (type_off & 0x7FFFFFFF)):
                for lang, lang_off in self._dir(self.res_rva + (id_off & 0x7FFFFFFF)):
                    f = self.rva_to_off(self.res_rva + (lang_off & 0x7FFFFFFF))
                    data_rva, size, codepage, _ = struct.unpack_from('<IIII', self.data, f)
                    yield res_id, lang, codepage, data_rva, size, self.read_at_rva(data_rva, size)


PARAM_RE = re.compile(r'<(Integer|Double|String|Bool|Enumeration|Combination|Point|Line|Rectangle|Circle|Polygon|Ellipse|Image|Region|Long|Float|Short|Binary|Text|Struct|Array)\s+Name="([^"]+)"')


def main():
    dll = sys.argv[1] if len(sys.argv) > 1 else r'C:\Program Files\VisionMaster4.4.0\MVDAlgorithmSDK\Runtime\x64\MVD_Algorithm.dll'
    outdir = sys.argv[2] if len(sys.argv) > 2 else os.path.join('artifacts', 'algo-schema', 'kernel')
    os.makedirs(outdir, exist_ok=True)
    pe = PE(dll)
    index = []
    for rid, lang, cp, rva, size, raw in pe.resources('XML'):
        text = raw.decode('utf-8-sig', 'replace')
        # One resource may (in theory) hold several docs; keep them all.
        docs = re.findall(r'<AlgorithmRoot>.*?</AlgorithmRoot>', text, re.S)
        if not docs:
            continue
        for i, doc in enumerate(docs):
            suffix = '' if len(docs) == 1 else '_%d' % i
            fn = os.path.join(outdir, '%s%s.xml' % (rid, suffix))
            with open(fn, 'w', encoding='utf-8', newline='') as out:
                out.write(doc)
            params = PARAM_RE.findall(re.sub(r'<!--.*?-->', '', doc, flags=re.S))
            index.append({
                'resourceId': rid,
                'lang': lang,
                'codepage': cp,
                'bytes': len(doc.encode('utf-8')),
                'params': len(params),
                'firstParams': [p[1] for p in params[:6]],
                'file': os.path.basename(fn),
            })
    meta = {
        'dll': os.path.abspath(dll),
        'sha256': pe.sha256,
        'resourceType': 'XML',
        'count': len(index),
        'items': index,
    }
    with open(os.path.join(outdir, 'index.json'), 'w', encoding='utf-8') as f:
        json.dump(meta, f, ensure_ascii=False, indent=1)
    print('dll   : %s' % meta['dll'])
    print('sha256: %s' % pe.sha256)
    print('count : %d' % len(index))
    print('out   : %s' % os.path.abspath(outdir))


if __name__ == '__main__':
    main()
