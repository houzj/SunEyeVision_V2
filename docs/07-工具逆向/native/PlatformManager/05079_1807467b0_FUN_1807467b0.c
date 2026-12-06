
ulonglong FUN_1807467b0(longlong param_1)

{
  ulonglong uVar1;
  longlong lVar2;
  
  uVar1 = func_0x000180746800(0x180000000);
  if ((int)uVar1 != 0) {
    lVar2 = func_0x000180746760(0x180000000,param_1 + -0x180000000);
    uVar1 = 0;
    if (lVar2 != 0) {
      uVar1 = (ulonglong)(~(*(uint *)(lVar2 + 0x24) >> 0x1f) & 1);
    }
  }
  return uVar1;
}

