
/* Library Function - Single Match
    __atonexitinit
   
   Library: Visual Studio 2012 Release */

undefined4 __atonexitinit(void)

{
  undefined8 *Ptr;
  
  if (DAT_1802b4670 == (PVOID)0x0) {
    Ptr = _calloc_crt(0x20,8);
    DAT_1802b4668 = EncodePointer(Ptr);
    if (Ptr == (undefined8 *)0x0) {
      DAT_1802b4670 = DAT_1802b4668;
      return 0x18;
    }
    DAT_1802b4670 = DAT_1802b4668;
    *Ptr = 0;
  }
  return 0;
}

