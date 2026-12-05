
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806efc80(int param_1,char param_2,longlong param_3)

{
  int iVar1;
  byte *pbVar2;
  byte bVar3;
  uint uVar4;
  byte *pbVar6;
  bool bVar7;
  undefined1 auStack_38 [8];
  undefined *puStack_30;
  byte bStack_18;
  byte abStack_17 [7];
  ulonglong uStack_10;
  ulonglong uVar5;
  
  uVar4 = param_1 * 8;
  uVar5 = (ulonglong)uVar4;
  if (*(int *)(param_3 + 0x10) < 5) {
    puStack_30 = &UNK_1806efce1;
    FUN_1806f8c00(param_3);
  }
  else {
    pbVar6 = *(byte **)(param_3 + 8);
    pbVar2 = pbVar6;
    while (bVar3 = (byte)uVar5, 0x7f < uVar4) {
      uVar5 = uVar5 >> 7;
      *pbVar2 = bVar3 | 0x80;
      pbVar2 = pbVar2 + 1;
      uVar4 = (uint)uVar5;
    }
    *pbVar2 = bVar3;
    iVar1 = ((int)pbVar2 - (int)pbVar6) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar1;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar1;
  }
  bVar7 = param_2 != '\0';
  if (4 < *(int *)(param_3 + 0x10)) {
    pbVar6 = *(byte **)(param_3 + 8);
    pbVar2 = pbVar6;
    if (0x7fU < bVar7) {
      pbVar2 = pbVar6 + 1;
      *pbVar6 = bVar7 | 0x80;
    }
    *pbVar2 = 0x7fU >= bVar7 && bVar7;
    iVar1 = ((int)pbVar2 - (int)pbVar6) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar1;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar1;
    return;
  }
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_38;
  pbVar6 = &bStack_18;
  if (0x7fU < bVar7) {
    pbVar6 = abStack_17;
    bStack_18 = bVar7 | 0x80;
  }
  *pbVar6 = 0x7fU >= bVar7 && bVar7;
  FUN_1806f8ae0(param_3,&bStack_18,((int)pbVar6 - (int)&bStack_18) + 1);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
  return;
}

