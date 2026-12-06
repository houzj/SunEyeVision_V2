
ulonglong FUN_18000e85c(undefined8 param_1,longlong param_2,int *param_3,undefined8 param_4)

{
  uint uVar1;
  int iVar2;
  ulonglong uVar3;
  undefined4 uVar4;
  undefined1 auStack_38 [24];
  undefined1 auStack_20 [24];
  
  if (param_3[2] == 1) {
    return 0xfffffffd;
  }
  if (*(int *)(param_2 + 8) == 1) {
    uVar3 = FUN_18000f16c(auStack_38);
    if ((int)uVar3 != 0) {
      return uVar3;
    }
    uVar1 = func_0x00018000f2e4(param_1,param_3,auStack_38);
    if ((uVar1 == 0) && (uVar1 = FUN_18000f16c(auStack_20), uVar1 == 0)) {
      uVar1 = FUN_18000d964(param_2,auStack_20);
      if (uVar1 == 0) {
        uVar1 = FUN_18000e85c(auStack_38,auStack_20,param_3,param_4);
        FUN_18000dba0(auStack_38,auStack_20,0);
        return (ulonglong)uVar1;
      }
      FUN_18000dba0(auStack_38,auStack_20,0);
    }
    else {
      FUN_18000db54(auStack_38);
    }
    return (ulonglong)uVar1;
  }
  iVar2 = func_0x000180010d8c(param_3);
  if (iVar2 == 1) {
    uVar4 = 1;
  }
  else {
    iVar2 = func_0x00018000e700(param_3);
    if (iVar2 == 0) {
      iVar2 = FUN_180010d28(param_3);
      iVar2 = iVar2 * 2;
    }
    if (((0 < *param_3) && ((**(byte **)(param_3 + 4) & 1) != 0)) || (iVar2 != 0)) {
      uVar3 = FUN_18000e9b0(param_1,param_2,param_3,param_4,iVar2);
      return uVar3;
    }
    uVar4 = 0;
  }
  uVar3 = FUN_180012174(param_1,param_2,param_3,param_4,uVar4);
  return uVar3;
}

