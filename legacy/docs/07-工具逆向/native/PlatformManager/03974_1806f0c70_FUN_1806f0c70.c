
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f0c70(int param_1,uint param_2,longlong param_3)

{
  byte *pbVar1;
  byte *pbVar2;
  int iVar3;
  byte bVar4;
  uint uVar5;
  ulonglong uVar7;
  undefined1 auStack_38 [8];
  undefined *puStack_30;
  byte abStack_18 [8];
  ulonglong uStack_10;
  ulonglong uVar6;
  
  uVar7 = (ulonglong)param_2;
  uVar5 = param_1 * 8;
  uVar6 = (ulonglong)uVar5;
  if (*(int *)(param_3 + 0x10) < 5) {
    puStack_30 = &UNK_1806f0cd1;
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
  if (*(int *)(param_3 + 0x10) < 5) {
    uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_38;
    pbVar1 = abStack_18;
    while (bVar4 = (byte)uVar7, 0x7f < param_2) {
      uVar7 = uVar7 >> 7;
      *pbVar1 = bVar4 | 0x80;
      pbVar1 = pbVar1 + 1;
      param_2 = (uint)uVar7;
    }
    *pbVar1 = bVar4;
    FUN_1806f8ae0(param_3,abStack_18,((int)pbVar1 - (int)abStack_18) + 1);
    FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
    return;
  }
  pbVar1 = *(byte **)(param_3 + 8);
  pbVar2 = pbVar1;
  while (bVar4 = (byte)uVar7, 0x7f < param_2) {
    uVar7 = uVar7 >> 7;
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

