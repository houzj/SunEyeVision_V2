
uint FUN_180074048(int *param_1)

{
  int iVar1;
  uint uVar2;
  int iVar3;
  uint uVar4;
  uint uVar5;
  undefined8 uStackX_8;
  
  iVar1 = *param_1;
  uVar2 = param_1[1];
  uStackX_8 = 0;
  iVar3 = (*pcRam000000018085db30)(0xffffffffffffffff,7,&uStackX_8,8,0);
  uVar5 = 0;
  if (iVar3 == 0) {
    uVar5 = 0;
    if (uStackX_8 != 0) {
      uVar5 = 1;
    }
  }
  uStackX_8 = 0;
  iVar3 = (*pcRam000000018085db30)(0xffffffffffffffff,0x1e,&uStackX_8,8,0);
  if ((iVar3 == 0) && (uStackX_8 != 0)) {
    uVar5 = uVar5 | 2;
  }
  uStackX_8._0_4_ = -1;
  iVar3 = (*pcRam000000018085db30)(0xffffffffffffffff,0x1f,&uStackX_8,4,0);
  if ((iVar3 == 0) && ((int)uStackX_8 == 0)) {
    uVar5 = uVar5 | 0x10;
  }
  uStackX_8 = (ulonglong)uStackX_8._4_4_ << 0x20;
  iVar3 = CheckRemoteDebuggerPresent(0xffffffffffffffff,&uStackX_8);
  if ((iVar3 != 0) && ((int)uStackX_8 != 0)) {
    uVar5 = uVar5 | 0x20;
  }
  iVar3 = *param_1;
  do {
    uVar4 = func_0x0001800743f8();
    uVar4 = uVar4 % 0x10001;
  } while (uVar4 == 0);
  param_1[1] = uVar4 * (iVar3 % 0x10001) * 0x10001 + (uVar5 - iVar1 ^ uVar2);
  *param_1 = uVar4 * 0x10001;
  return uVar5 - iVar1;
}

