
ulonglong FUN_18000ef10(int *param_1,int *param_2,longlong param_3)

{
  uint uVar1;
  int iVar2;
  int iVar3;
  ulonglong uVar4;
  int *piVar5;
  int iVar6;
  int aiStack_48 [2];
  undefined4 uStack_40;
  undefined1 auStack_30 [8];
  undefined4 uStack_28;
  
  piVar5 = param_2;
  if ((*param_1 == 0) || (piVar5 = param_1, *param_2 == 0)) {
    uVar4 = FUN_18000d964(piVar5,param_3);
    return uVar4;
  }
  uVar4 = FUN_18000f1b8(auStack_30,param_1);
  if ((int)uVar4 != 0) {
    return uVar4;
  }
  uVar1 = FUN_18000f1b8(aiStack_48,param_2);
  uVar4 = (ulonglong)uVar1;
  if (uVar1 != 0) goto code_r0x00018000f07f;
  uStack_40 = 0;
  uStack_28 = 0;
  iVar2 = func_0x00018000dc84(auStack_30);
  iVar3 = func_0x00018000dc84(aiStack_48);
  iVar6 = iVar3;
  if (iVar2 < iVar3) {
    iVar6 = iVar2;
  }
  if (iVar6 < 1) {
code_r0x00018000efd8:
    if (iVar2 != iVar6) {
      uVar1 = FUN_18000e308(auStack_30,iVar2 - iVar6,auStack_30,0);
      uVar4 = (ulonglong)uVar1;
      if (uVar1 != 0) goto code_r0x00018000f076;
    }
    if (iVar3 == iVar6) goto code_r0x00018000f059;
    iVar3 = iVar3 - iVar6;
    while( true ) {
      uVar1 = FUN_18000e308(aiStack_48,iVar3,aiStack_48,0);
      uVar4 = (ulonglong)uVar1;
      if (uVar1 != 0) break;
code_r0x00018000f059:
      if (aiStack_48[0] == 0) {
        uVar1 = FUN_180010288(auStack_30,iVar6,param_3);
        uVar4 = (ulonglong)uVar1;
        if (uVar1 == 0) {
          *(undefined4 *)(param_3 + 8) = 0;
        }
        break;
      }
      iVar3 = func_0x00018000dc30(auStack_30,aiStack_48);
      if (iVar3 == 1) {
        func_0x00018000e82c(auStack_30,aiStack_48);
      }
      uVar1 = FUN_180012a44(aiStack_48,auStack_30,aiStack_48);
      uVar4 = (ulonglong)uVar1;
      if (uVar1 != 0) break;
      iVar3 = func_0x00018000dc84(aiStack_48);
    }
  }
  else {
    uVar1 = FUN_18000e308(auStack_30,iVar6,auStack_30,0);
    uVar4 = (ulonglong)uVar1;
    if (uVar1 == 0) {
      uVar1 = FUN_18000e308(aiStack_48,iVar6,aiStack_48,0);
      uVar4 = (ulonglong)uVar1;
      if (uVar1 == 0) goto code_r0x00018000efd8;
    }
  }
code_r0x00018000f076:
  FUN_18000db54(auStack_30);
code_r0x00018000f07f:
  FUN_18000db54(aiStack_48);
  return uVar4;
}

