
/* Library Function - Single Match
    public: void __cdecl std::basic_string<char,struct std::char_traits<char>,class
   std::allocator<char> >::reserve(unsigned __int64) __ptr64
   
   Library: Visual Studio 2010 Release */

void __thiscall
std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::reserve
          (basic_string<char,std::char_traits<char>,std::allocator<char>_> *this,__uint64 param_1)

{
  ulonglong uVar1;
  char cVar2;
  
  uVar1 = *(ulonglong *)(this + 0x10);
  if ((uVar1 <= param_1) && (*(__uint64 *)(this + 0x18) != param_1)) {
    cVar2 = FUN_1800065c0(this,param_1,1);
    if (cVar2 != '\0') {
      *(ulonglong *)(this + 0x10) = uVar1;
      if (0xf < *(ulonglong *)(this + 0x18)) {
        this = *(basic_string<char,std::char_traits<char>,std::allocator<char>_> **)this;
      }
      this[uVar1] = (basic_string<char,std::char_traits<char>,std::allocator<char>_>)0x0;
    }
  }
  return;
}

