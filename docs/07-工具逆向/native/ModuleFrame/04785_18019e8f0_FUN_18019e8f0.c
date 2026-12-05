
void FUN_18019e8f0(int param_1,uint param_2,longlong param_3)

{
  byte *pbVar1;
  byte *pbVar2;
  int iVar3;
  byte bVar4;
  uint uVar5;
  ulonglong uVar7;
  ulonglong uVar6;
  
  uVar7 = (ulonglong)(int)param_2;
  uVar5 = param_1 * 8;
  uVar6 = (ulonglong)uVar5;
  if (*(int *)(param_3 + 0x10) < 5) {
    FUN_1801a72e0(param_3);
  }
  else {
    pbVar1 = *(byte **)(param_3 + 8);
    pbVar2 = pbVar1;
    while (bVar4 = (byte)uVar6, 0x7f < uVar5) {
      uVar6 = uVar6 >> 7;
      *pbVar2 = bVar4 | 0x80;
      pbVar2 = pbVar2 + 1;
      uVar5 = (uint)uVar6;
    }
    *pbVar2 = bVar4;
    iVar3 = ((int)pbVar2 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar3;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar3;
  }
  if (-1 < (int)param_2) {
    if (*(int *)(param_3 + 0x10) < 5) {
      FUN_1801a72e0(param_3,param_2);
      return;
    }
    pbVar1 = *(byte **)(param_3 + 8);
    pbVar2 = pbVar1;
    while (bVar4 = (byte)uVar7, 0x7f < param_2) {
      uVar7 = uVar7 >> 7 & 0x1ffffff;
      *pbVar2 = bVar4 | 0x80;
      pbVar2 = pbVar2 + 1;
      param_2 = (uint)uVar7;
    }
    *pbVar2 = bVar4;
    iVar3 = ((int)pbVar2 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar3;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar3;
    return;
  }
  FUN_1801a7350(param_3,uVar7);
  return;
}

