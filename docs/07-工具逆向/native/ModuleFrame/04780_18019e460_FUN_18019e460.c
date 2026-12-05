
void FUN_18019e460(int param_1,char param_2,longlong param_3)

{
  byte *pbVar1;
  int iVar2;
  byte *pbVar3;
  byte bVar4;
  uint uVar5;
  bool bVar7;
  ulonglong uVar6;
  
  uVar5 = param_1 * 8;
  uVar6 = (ulonglong)uVar5;
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1801a72e0(param_3);
  }
  else {
    pbVar1 = *(byte **)(param_3 + 8);
    pbVar3 = pbVar1;
    while (bVar4 = (byte)uVar6, 0x7f < uVar5) {
      uVar6 = uVar6 >> 7;
      *pbVar3 = bVar4 | 0x80;
      pbVar3 = pbVar3 + 1;
      uVar5 = (uint)uVar6;
    }
    *pbVar3 = bVar4;
    iVar2 = ((int)pbVar3 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar2;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar2;
  }
  bVar7 = param_2 != '\0';
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1801a72e0(param_3);
    return;
  }
  pbVar1 = *(byte **)(param_3 + 8);
  pbVar3 = pbVar1;
  if (0x7fU < bVar7) {
    pbVar3 = pbVar1 + 1;
    *pbVar1 = bVar7 | 0x80;
  }
  *pbVar3 = 0x7fU >= bVar7 && bVar7;
  iVar2 = ((int)pbVar3 - (int)pbVar1) + 1;
  *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar2;
  *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar2;
  return;
}

