
void FUN_18019f370(int param_1,uint param_2,longlong param_3)

{
  byte *pbVar1;
  byte *pbVar2;
  int iVar3;
  byte bVar4;
  ulonglong uVar5;
  
  param_2 = param_1 * 8 | param_2;
  uVar5 = (ulonglong)param_2;
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1801a72e0(param_3);
    return;
  }
  pbVar1 = *(byte **)(param_3 + 8);
  pbVar2 = pbVar1;
  while (bVar4 = (byte)uVar5, 0x7f < param_2) {
    uVar5 = uVar5 >> 7;
    *pbVar2 = bVar4 | 0x80;
    pbVar2 = pbVar2 + 1;
    param_2 = (uint)uVar5;
  }
  *pbVar2 = bVar4;
  iVar3 = ((int)pbVar2 - (int)pbVar1) + 1;
  *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar3;
  *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar3;
  return;
}

