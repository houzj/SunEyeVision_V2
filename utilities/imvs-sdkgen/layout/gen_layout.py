names = [l.strip() for l in open('names.txt', encoding='utf-8') if l.strip()]
lines = ['#include "iMVS-6000PlatformSDKC.h"', '#include <cstdio>', 'int main()', '{']
for n in names:
    lines.append('    printf("{0} %zu\\n", sizeof({0}));'.format(n))
lines += ['    return 0;', '}']
open('sizeof.cpp', 'w', encoding='utf-8').write('\n'.join(lines) + '\n')
print('生成', len(names), '个结构体')
