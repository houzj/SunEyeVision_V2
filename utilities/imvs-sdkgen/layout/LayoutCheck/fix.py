import re
p='Program.cs'
s=open(p,encoding='utf-8').read()
s=s.replace('''    private static void Print<T>() where T : unmanaged
    {
        Console.WriteLine("{0} {1}", typeof(T).Name, Marshal.SizeOf<T>());
    }''','''    private static void Print(Type type)
    {
        Console.WriteLine("{0} {1}", type.Name, Marshal.SizeOf(type));
    }''')
s=re.sub(r'Print<(\w+)>\(\);', r'Print(typeof(\1));', s)
open(p,'w',encoding='utf-8').write(s)
print('ok')
