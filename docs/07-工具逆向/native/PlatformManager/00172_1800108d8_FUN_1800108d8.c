
undefined8 FUN_1800108d8(int *param_1,byte *param_2,int param_3)

{
  byte bVar1;
  undefined8 uVar2;
  
  if ((param_1[1] < 2) && (uVar2 = FUN_18000f0e4(), (int)uVar2 != 0)) {
    return uVar2;
  }
  func_0x000180012004(param_1);
  while( true ) {
    if (param_3 < 1) {
      func_0x00018000db28();
      return 0;
    }
    param_3 = param_3 + -1;
    uVar2 = FUN_180010288(param_1,8,param_1);
    if ((int)uVar2 != 0) break;
    bVar1 = *param_2;
    param_2 = param_2 + 1;
    **(uint **)(param_1 + 4) = **(uint **)(param_1 + 4) | (uint)bVar1;
    *param_1 = *param_1 + 1;
  }
  return uVar2;
}

