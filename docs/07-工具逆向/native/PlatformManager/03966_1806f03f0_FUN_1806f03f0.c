
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f03f0(int param_1,uint param_2,longlong param_3)

{
  byte *pbVar1;
  undefined8 uVar2;
  byte *pbVar3;
  ulonglong *puVar4;
  int iVar5;
  byte bVar6;
  uint uVar7;
  ulonglong uVar9;
  undefined1 auStack_48 [8];
  undefined *puStack_40;
  undefined1 auStack_38 [8];
  undefined *puStack_30;
  byte abStack_28 [16];
  ulonglong uStack_18;
  ulonglong uStack_10;
  ulonglong uVar8;
  
  uVar9 = (ulonglong)(int)param_2;
  uVar7 = param_1 * 8;
  uVar8 = (ulonglong)uVar7;
  if (*(int *)(param_3 + 0x10) < 5) {
    puStack_30 = &UNK_1806f0451;
    FUN_1806f8c00(param_3);
  }
  else {
    pbVar1 = *(byte **)(param_3 + 8);
    pbVar3 = pbVar1;
    while (bVar6 = (byte)uVar8, 0x7f < uVar7) {
      uVar8 = uVar8 >> 7;
      *pbVar3 = bVar6 | 0x80;
      pbVar3 = pbVar3 + 1;
      uVar7 = (uint)uVar8;
    }
    *pbVar3 = bVar6;
    iVar5 = ((int)pbVar3 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar5;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar5;
  }
  if (-1 < (int)param_2) {
    if (*(int *)(param_3 + 0x10) < 5) {
      uVar8 = (ulonglong)param_2;
      uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_38;
      puVar4 = &uStack_18;
      while (bVar6 = (byte)uVar8, 0x7f < param_2) {
        uVar8 = uVar8 >> 7;
        *(byte *)puVar4 = bVar6 | 0x80;
        puVar4 = (ulonglong *)((longlong)puVar4 + 1);
        param_2 = (uint)uVar8;
      }
      *(byte *)puVar4 = bVar6;
      puStack_40 = &UNK_1806f8c5a;
      FUN_1806f8ae0(param_3,&uStack_18,((int)puVar4 - (int)&uStack_18) + 1);
      puStack_40 = &UNK_1806f8c67;
      FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
      return;
    }
    pbVar1 = *(byte **)(param_3 + 8);
    pbVar3 = pbVar1;
    while (bVar6 = (byte)uVar9, 0x7f < param_2) {
      uVar9 = uVar9 >> 7 & 0x1ffffff;
      *pbVar3 = bVar6 | 0x80;
      pbVar3 = pbVar3 + 1;
      param_2 = (uint)uVar9;
    }
    *pbVar3 = bVar6;
    iVar5 = ((int)pbVar3 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar5;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar5;
    return;
  }
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  if (*(int *)(param_3 + 0x10) < 10) {
    iVar5 = 0;
    pbVar1 = abStack_28;
    for (; 0x7f < uVar9; uVar9 = uVar9 >> 7) {
      iVar5 = iVar5 + 1;
      *pbVar1 = (byte)uVar9 | 0x80;
      pbVar1 = pbVar1 + 1;
    }
    abStack_28[iVar5] = (byte)uVar9 & 0x7f;
    FUN_1806f8ae0(param_3,abStack_28,iVar5 + 1);
    FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
    return;
  }
  uVar2 = *(undefined8 *)(param_3 + 8);
  iVar5 = func_0x0001806f8d40(uVar9,uVar2);
  iVar5 = iVar5 - (int)uVar2;
  *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar5;
  *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar5;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
  return;
}

