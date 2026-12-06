
void FUN_180010f04(int *param_1,longlong param_2)

{
  int iVar1;
  
  iVar1 = *param_1;
  if (iVar1 < iRam0000000180853584) {
    if (iVar1 < iRam000000018085357c) {
      if ((iVar1 * 2 + 1 < 0x200) && (iVar1 < 0x80)) {
        FUN_18000d75c();
      }
      else {
        FUN_1800128ec();
      }
    }
    else {
      FUN_18000f9f8();
    }
  }
  else {
    FUN_180011958();
  }
  *(undefined4 *)(param_2 + 8) = 0;
  return;
}

