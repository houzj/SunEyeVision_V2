
undefined8 FUN_180706860(undefined8 param_1,uint param_2,int *param_3,int *param_4)

{
  longlong lVar1;
  byte *pbVar2;
  ulonglong uVar3;
  byte bVar4;
  uint uVar5;
  int iVar6;
  
  pbVar2 = *(byte **)param_3;
  bVar4 = 0;
  if (pbVar2 < *(byte **)(param_3 + 2)) {
    bVar4 = *pbVar2;
    uVar5 = (uint)bVar4;
    if (bVar4 < 0x80) {
      *(byte **)param_3 = pbVar2 + 1;
      goto code_r0x000180706898;
    }
  }
  lVar1 = FUN_1806f7de0(param_3,bVar4,param_3,param_4,0);
  uVar5 = (uint)lVar1;
  if (lVar1 < 0) {
    return 0;
  }
code_r0x000180706898:
  if (*param_4 == param_4[1]) {
    FUN_180578ca0(param_4,param_4[1] + 1);
  }
  *(uint *)(*(longlong *)(param_4 + 2) + (longlong)*param_4 * 4 + 8) = uVar5;
  *param_4 = *param_4 + 1;
  iVar6 = param_4[1] - *param_4;
  do {
    if (iVar6 < 1) {
      return 1;
    }
    if (param_2 < 0x80) {
      pbVar2 = *(byte **)param_3;
      if (*(byte **)(param_3 + 2) <= pbVar2) {
        return 1;
      }
      if (*pbVar2 != param_2) {
        return 1;
      }
      pbVar2 = pbVar2 + 1;
    }
    else {
      if (0x3fff < param_2) {
        return 1;
      }
      if (param_3[2] - *param_3 < 2) {
        return 1;
      }
      pbVar2 = *(byte **)param_3;
      if (*pbVar2 != (byte)((byte)param_2 | 0x80)) {
        return 1;
      }
      if (pbVar2[1] != (byte)(param_2 >> 7)) {
        return 1;
      }
      pbVar2 = pbVar2 + 2;
    }
    uVar3 = 0;
    *(byte **)param_3 = pbVar2;
    if ((pbVar2 < *(byte **)(param_3 + 2)) && (uVar3 = (ulonglong)*pbVar2, *pbVar2 < 0x80)) {
      *(byte **)param_3 = pbVar2 + 1;
    }
    else {
      uVar3 = FUN_1806f7de0(param_3,uVar3);
      if ((longlong)uVar3 < 0) {
        return 0;
      }
    }
    iVar6 = iVar6 + -1;
    *(int *)(*(longlong *)(param_4 + 2) + 8 + (longlong)*param_4 * 4) = (int)uVar3;
    *param_4 = *param_4 + 1;
  } while( true );
}

