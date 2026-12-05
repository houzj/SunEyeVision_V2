
int FUN_1800908e4(longlong param_1,undefined4 *param_2)

{
  int iVar1;
  undefined4 auStackX_8 [2];
  
  if ((param_1 == 0) || (param_2 == (undefined4 *)0x0)) {
    iVar1 = -0x34fbffff;
  }
  else {
    auStackX_8[0] = *param_2;
    iVar1 = GetComputerNameA(param_1,auStackX_8);
    if (iVar1 == 0) {
      iVar1 = GetLastError();
      iVar1 = (iVar1 != 0x6f) + 0xcb040002;
    }
    else {
      *param_2 = auStackX_8[0];
      iVar1 = 0;
    }
  }
  return iVar1;
}

