
bool FUN_1801e90e4(void)

{
  undefined8 *Ptr;
  
  Ptr = _malloc_crt(0x100);
  DAT_1802b4668 = EncodePointer(Ptr);
  DAT_1802b4670 = DAT_1802b4668;
  if (Ptr != (undefined8 *)0x0) {
    *Ptr = 0;
    FUN_1801e987c();
    atexit(FUN_1801e98b4);
    atexit((_func_5014 *)&LAB_1801e98f8);
  }
  return Ptr == (undefined8 *)0x0;
}

