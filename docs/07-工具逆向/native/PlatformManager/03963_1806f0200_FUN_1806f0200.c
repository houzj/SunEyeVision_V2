
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f0200(int param_1,undefined8 param_2,longlong param_3)

{
  byte *pbVar1;
  byte *pbVar2;
  undefined8 *puVar3;
  int iVar4;
  byte bVar5;
  uint uVar6;
  bool bVar8;
  undefined1 auStack_38 [8];
  undefined *puStack_30;
  undefined8 uStack_18;
  ulonglong uStack_10;
  ulonglong uVar7;
  
  uVar6 = param_1 * 8 | 1;
  uVar7 = (ulonglong)uVar6;
  if (*(int *)(param_3 + 0x10) < 5) {
    puStack_30 = &UNK_1806f0261;
    FUN_1806f8c00(param_3);
  }
  else {
    pbVar1 = *(byte **)(param_3 + 8);
    pbVar2 = pbVar1;
    while (bVar5 = (byte)uVar7, 0x7f < uVar6) {
      uVar7 = uVar7 >> 7;
      *pbVar2 = bVar5 | 0x80;
      pbVar2 = pbVar2 + 1;
      uVar6 = (uint)uVar7;
    }
    *pbVar2 = bVar5;
    iVar4 = ((int)pbVar2 - (int)pbVar1) + 1;
    *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar4;
    *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar4;
  }
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_38;
  bVar8 = *(uint *)(param_3 + 0x10) < 8;
  if (bVar8) {
    puVar3 = &uStack_18;
  }
  else {
    puVar3 = *(undefined8 **)(param_3 + 8);
  }
  *puVar3 = param_2;
  if (bVar8) {
    FUN_1806f8ae0(param_3,&uStack_18,8);
    FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
    return;
  }
  *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + 8;
  *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) + -8;
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
  return;
}

