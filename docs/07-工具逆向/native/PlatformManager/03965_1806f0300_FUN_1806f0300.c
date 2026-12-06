
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f0300(int param_1,longlong *param_2,longlong param_3)

{
  byte *pbVar1;
  byte *pbVar2;
  int iVar3;
  byte bVar4;
  uint uVar5;
  undefined1 auStack_38 [8];
  undefined *puStack_30;
  byte abStack_18 [8];
  ulonglong uStack_10;
  ulonglong uVar6;
  
  uVar5 = param_1 * 8 | 3;
  uVar6 = (ulonglong)uVar5;
  if (*(int *)(param_3 + 0x10) < 5) {
    puStack_30 = &UNK_1806f0371;
    FUN_1806f8c00(param_3);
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
  puStack_30 = &UNK_1806f037d;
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
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_38;
  pbVar1 = abStack_18;
  for (; 0x7f < uVar5; uVar5 = uVar5 >> 7) {
    *pbVar1 = (byte)uVar5 | 0x80;
    pbVar1 = pbVar1 + 1;
  }
  *pbVar1 = (byte)uVar5;
  FUN_1806f8ae0(param_3,abStack_18,((int)pbVar1 - (int)abStack_18) + 1);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
  return;
}

