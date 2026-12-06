
undefined8 VM_M_RequestChangeSol(longlong param_1,longlong param_2)

{
  undefined8 uVar1;
  
                    /* 0x136eb0  169  VM_M_RequestChangeSol */
  if ((param_1 != 0) && (param_2 != 0)) {
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    uVar1 = FUN_18012d840();
    return uVar1;
  }
  return 0xe0000001;
}

