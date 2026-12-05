
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f08a0(int param_1,longlong param_2,longlong param_3)

{
  byte *pbVar1;
  undefined8 uVar2;
  byte *pbVar3;
  int iVar4;
  byte bVar5;
  uint uVar6;
  ulonglong uVar7;
  undefined1 auStack_48 [24];
  undefined *puStack_30;
  byte abStack_28 [16];
  ulonglong uStack_18;
  
  uVar6 = param_1 * 8;
  uVar7 = (ulonglong)uVar6;
  if (*(int *)(param_3 + 0x10) < 5) {
    puStack_30 = &UNK_1806f0901;
    FUN_1806f8c00(param_3);
  }
  else {
    pbVar1 = *(byte **)(param_3 + 8);
    pbVar3 = pbVar1;
    while (bVar5 = (byte)uVar7, 0x7f < uVar6) {
      uVar7 = uVar7 >> 7;
      *pbVar3 = bVar5 | 0x80;
      pbVar3 = pbVar3 + 1;
      uVar6 = (uint)uVar7;
    }
    *pbVar3 = bVar5;
    iVar4 = ((int)pbVar3 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar4;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar4;
  }
  uVar7 = param_2 >> 0x3f ^ param_2 * 2;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  if (*(int *)(param_3 + 0x10) < 10) {
    iVar4 = 0;
    pbVar1 = abStack_28;
    for (; 0x7f < uVar7; uVar7 = uVar7 >> 7) {
      iVar4 = iVar4 + 1;
      *pbVar1 = (byte)uVar7 | 0x80;
      pbVar1 = pbVar1 + 1;
    }
    abStack_28[iVar4] = (byte)uVar7 & 0x7f;
    FUN_1806f8ae0(param_3,abStack_28,iVar4 + 1);
    FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
    return;
  }
  uVar2 = *(undefined8 *)(param_3 + 8);
  iVar4 = func_0x0001806f8d40(uVar7,uVar2);
  iVar4 = iVar4 - (int)uVar2;
  *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar4;
  *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar4;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
  return;
}

