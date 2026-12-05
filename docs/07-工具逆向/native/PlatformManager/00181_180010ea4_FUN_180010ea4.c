
undefined8 FUN_180010ea4(int *param_1,ulonglong param_2)

{
  ulonglong uVar1;
  undefined8 uVar2;
  int iVar3;
  
  param_2 = param_2 & 0xffffffff;
  func_0x000180012004();
  iVar3 = 0;
  do {
    uVar2 = FUN_180010288(param_1,4,param_1);
    if ((int)uVar2 != 0) {
      return uVar2;
    }
    iVar3 = iVar3 + 1;
    uVar1 = param_2 >> 0x1c;
    param_2 = (ulonglong)(uint)((int)param_2 << 4);
    **(uint **)(param_1 + 4) = **(uint **)(param_1 + 4) | (uint)uVar1;
    *param_1 = *param_1 + 1;
  } while (iVar3 < 8);
  func_0x00018000db28(param_1);
  return 0;
}

