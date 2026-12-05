
/* Library Function - Single Match
    public: __cdecl std::basic_string<char,struct std::char_traits<char>,class std::allocator<char>
   >::~basic_string<char,struct std::char_traits<char>,class std::allocator<char> >(void) __ptr64
   
   Library: Visual Studio 2005 Release */

void __thiscall
std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::
~basic_string<char,std::char_traits<char>,std::allocator<char>_>
          (basic_string<char,std::char_traits<char>,std::allocator<char>_> *this)

{
  if (0xf < *(ulonglong *)(this + 0x20)) {
    operator_delete(*(void **)(this + 8));
  }
  *(undefined8 *)(this + 0x20) = 0xf;
  *(undefined8 *)(this + 0x18) = 0;
  this[8] = (basic_string<char,std::char_traits<char>,std::allocator<char>_>)0x0;
  return;
}

