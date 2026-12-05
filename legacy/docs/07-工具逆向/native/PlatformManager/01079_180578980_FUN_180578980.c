
ulonglong FUN_180578980(undefined8 param_1,uint param_2,int *param_3,int *param_4)

{
  char *pcVar1;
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
      goto code_r0x0001805789cc;
    }
  }
  uVar3 = FUN_1806f7de0(param_3,bVar4,param_3,param_4,0);
  uVar5 = (uint)uVar3;
  if ((longlong)uVar3 < 0) {
    return uVar3 & 0xffffffffffffff00;
  }
code_r0x0001805789cc:
  if (*param_4 == param_4[1]) {
    FUN_180578ca0(param_4,param_4[1] + 1);
  }
  uVar3 = *(ulonglong *)(param_4 + 2);
  *(uint *)(uVar3 + 8 + (longlong)*param_4 * 4) = uVar5 >> 1 ^ -(uVar5 & 1);
  *param_4 = *param_4 + 1;
  for (iVar6 = param_4[1] - *param_4; 0 < iVar6; iVar6 = iVar6 + -1) {
    if (param_2 < 0x80) {
      pbVar2 = *(byte **)param_3;
      if ((*(byte **)(param_3 + 2) <= pbVar2) || (uVar3 = 0, *pbVar2 != param_2)) break;
      pbVar2 = pbVar2 + 1;
    }
    else {
      if ((0x3fff < param_2) ||
         (uVar3 = (ulonglong)(uint)(param_3[2] - *param_3), param_3[2] - *param_3 < 2)) break;
      pcVar1 = *(char **)param_3;
      uVar3 = (ulonglong)(byte)param_2 | 0x80;
      if ((*pcVar1 != (char)uVar3) ||
         (uVar3 = (ulonglong)(param_2 >> 7), pcVar1[1] != (char)(param_2 >> 7))) break;
      pbVar2 = (byte *)(pcVar1 + 2);
    }
    bVar4 = 0;
    *(byte **)param_3 = pbVar2;
    if (pbVar2 < *(byte **)(param_3 + 2)) {
      bVar4 = *pbVar2;
      uVar5 = (uint)bVar4;
      if (0x7f < bVar4) goto code_r0x000180578a78;
      *(byte **)param_3 = pbVar2 + 1;
    }
    else {
code_r0x000180578a78:
      uVar3 = FUN_1806f7de0(param_3,bVar4);
      uVar5 = (uint)uVar3;
      if ((longlong)uVar3 < 0) {
        return uVar3 & 0xffffffffffffff00;
      }
    }
    uVar3 = *(ulonglong *)(param_4 + 2);
    *(uint *)(uVar3 + 8 + (longlong)*param_4 * 4) = uVar5 >> 1 ^ -(uVar5 & 1);
    *param_4 = *param_4 + 1;
  }
  return CONCAT71((int7)(uVar3 >> 8),1);
}

