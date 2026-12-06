
undefined8 FUN_180578e50(undefined8 *param_1,int *param_2)

{
  byte *pbVar1;
  byte bVar2;
  undefined4 uVar3;
  int iVar4;
  uint uVar5;
  ulonglong uVar6;
  
  pbVar1 = (byte *)*param_1;
  if ((pbVar1 < (byte *)param_1[1]) && (uVar5 = (uint)*pbVar1, *pbVar1 < 0x80)) {
    *param_1 = pbVar1 + 1;
  }
  else {
    uVar5 = FUN_1806f8450();
    if ((int)uVar5 < 0) {
      return 0;
    }
  }
  uVar3 = func_0x0001806f79f0(param_1,uVar5);
  iVar4 = func_0x0001806f7580(param_1);
  do {
    if (iVar4 < 1) {
      func_0x0001806f7910(param_1,uVar3);
      return 1;
    }
    pbVar1 = (byte *)*param_1;
    bVar2 = 0;
    if (pbVar1 < (byte *)param_1[1]) {
      bVar2 = *pbVar1;
      uVar6 = (ulonglong)bVar2;
      if (0x7f < bVar2) goto DAT_180578ed5;
      *param_1 = pbVar1 + 1;
    }
    else {
DAT_180578ed5:
      uVar6 = FUN_1806f7de0(param_1,bVar2);
      if ((longlong)uVar6 < 0) {
        return 0;
      }
    }
    if (*param_2 == param_2[1]) {
      FUN_180578ca0(param_2,param_2[1] + 1);
    }
    *(uint *)(*(longlong *)(param_2 + 2) + 8 + (longlong)*param_2 * 4) =
         (uint)(uVar6 >> 1) & 0x7fffffff ^ -((uint)uVar6 & 1);
    *param_2 = *param_2 + 1;
    iVar4 = func_0x0001806f7580(param_1);
  } while( true );
}

