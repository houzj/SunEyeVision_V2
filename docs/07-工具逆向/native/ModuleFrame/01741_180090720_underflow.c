
/* Library Function - Single Match
    protected: virtual int __cdecl std::basic_stringbuf<char,struct std::char_traits<char>,class
   std::allocator<char> >::underflow(void) __ptr64
   
   Libraries: Visual Studio 2012 Release, Visual Studio 2015 Release */

int __thiscall
std::basic_stringbuf<char,std::char_traits<char>,std::allocator<char>_>::underflow
          (basic_stringbuf<char,std::char_traits<char>,std::allocator<char>_> *this)

{
  byte *pbVar1;
  byte *pbVar2;
  
  pbVar1 = *(byte **)*(int **)(this + 0x38);
  if (pbVar1 != (byte *)0x0) {
    if (pbVar1 < pbVar1 + **(int **)(this + 0x50)) {
      return (int)*pbVar1;
    }
    if (((((byte)this[0x70] & 4) == 0) &&
        (pbVar2 = (byte *)**(undefined8 **)(this + 0x40), pbVar2 != (byte *)0x0)) &&
       ((pbVar1 < pbVar2 || (pbVar1 < *(byte **)(this + 0x68))))) {
      if (*(byte **)(this + 0x68) < pbVar2) {
        *(byte **)(this + 0x68) = pbVar2;
      }
      **(int **)(this + 0x50) = (int)*(undefined8 *)(this + 0x68) - **(int **)(this + 0x38);
      return (int)*(byte *)**(undefined8 **)(this + 0x38);
    }
  }
  return -1;
}

