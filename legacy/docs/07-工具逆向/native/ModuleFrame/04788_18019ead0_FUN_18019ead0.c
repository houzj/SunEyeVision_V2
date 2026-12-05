
void FUN_18019ead0(int param_1,longlong *param_2,longlong param_3)

{
  byte *pbVar1;
  byte *pbVar2;
  int iVar3;
  byte bVar4;
  uint uVar5;
  ulonglong uVar6;
  
  uVar5 = param_1 * 8 | 3;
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
  (**(code **)(*param_2 + 0x60))(param_2,param_3);
  uVar5 = param_1 * 8 | 4;
  if (4 < *(int *)(param_3 + 0x10)) {
    pbVar1 = *(byte **)(param_3 + 8);
    pbVar2 = pbVar1;
    for (; 0x7f < uVar5; uVar5 = uVar5 >> 7) {
      *pbVar2 = (byte)uVar5 | 0x80;
      pbVar2 = pbVar2 + 1;
    }
    *pbVar2 = (byte)uVar5;
    iVar3 = ((int)pbVar2 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar3;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar3;
    return;
  }
  FUN_1801a72e0(param_3,uVar5);
  return;
}

