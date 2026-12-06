
undefined8 FUN_180706770(undefined8 *param_1,int *param_2)

{
  byte *pbVar1;
  undefined4 uVar2;
  int iVar3;
  uint uVar4;
  ulonglong uVar5;
  
  pbVar1 = (byte *)*param_1;
  if ((pbVar1 < (byte *)param_1[1]) && (uVar4 = (uint)*pbVar1, *pbVar1 < 0x80)) {
    *param_1 = pbVar1 + 1;
  }
  else {
    uVar4 = FUN_1806f8450();
    if ((int)uVar4 < 0) {
      return 0;
    }
  }
  uVar2 = func_0x0001806f79f0(param_1,uVar4);
  iVar3 = func_0x0001806f7580(param_1);
  do {
    if (iVar3 < 1) {
      func_0x0001806f7910(param_1,uVar2);
      return 1;
    }
    pbVar1 = (byte *)*param_1;
    uVar5 = 0;
    if ((pbVar1 < (byte *)param_1[1]) && (uVar5 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_1 = pbVar1 + 1;
    }
    else {
      uVar5 = FUN_1806f7de0(param_1,uVar5);
      if ((longlong)uVar5 < 0) {
        return 0;
      }
    }
    if (*param_2 == param_2[1]) {
      FUN_180578ca0(param_2,param_2[1] + 1);
    }
    *(int *)(*(longlong *)(param_2 + 2) + 8 + (longlong)*param_2 * 4) = (int)uVar5;
    *param_2 = *param_2 + 1;
    iVar3 = func_0x0001806f7580(param_1);
  } while( true );
}

