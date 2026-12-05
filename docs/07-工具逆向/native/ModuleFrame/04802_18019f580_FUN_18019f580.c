
void FUN_18019f580(longlong param_1,ulonglong param_2)

{
  byte *pbVar1;
  byte *pbVar2;
  byte bVar3;
  uint uVar4;
  int iVar5;
  
  if (4 < *(int *)(param_1 + 0x10)) {
    pbVar1 = *(byte **)(param_1 + 8);
    uVar4 = (uint)param_2;
    pbVar2 = pbVar1;
    while (bVar3 = (byte)param_2, 0x7f < uVar4) {
      param_2 = param_2 >> 7 & 0x1ffffff;
      *pbVar2 = bVar3 | 0x80;
      pbVar2 = pbVar2 + 1;
      uVar4 = (uint)param_2;
    }
    *pbVar2 = bVar3;
    iVar5 = ((int)pbVar2 - (int)pbVar1) + 1;
    *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + (longlong)iVar5;
    *(int *)(param_1 + 0x10) = *(int *)(param_1 + 0x10) - iVar5;
    return;
  }
  FUN_1801a72e0();
  return;
}

