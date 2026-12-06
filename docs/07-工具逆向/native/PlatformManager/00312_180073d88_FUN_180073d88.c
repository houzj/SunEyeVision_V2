
undefined8 FUN_180073d88(undefined8 *param_1)

{
  int iVar1;
  undefined8 auStackX_10 [3];
  
  auStackX_10[0] = 0;
  FUN_1800743a0();
  iVar1 = func_0x0001800742f0();
  if ((iVar1 == 0) && (iVar1 = func_0x0001800742f0(auStackX_10), iVar1 == 0)) {
    FUN_18007400c();
    iVar1 = func_0x0001800742f0(auStackX_10);
    if (iVar1 == 0) {
      uRam000000018085da40 = *param_1;
      return 0;
    }
  }
  return 0xffffffff;
}

