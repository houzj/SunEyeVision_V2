
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180716bb0(longlong param_1,longlong param_2)

{
  byte *pbVar1;
  byte *pbVar2;
  int iVar3;
  byte bVar4;
  uint uVar5;
  ulonglong uVar6;
  int iVar7;
  longlong lVar8;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  iVar7 = 0;
  uStack_28 = 0;
  if (0 < *(int *)(param_1 + 0x18)) {
    if (*(int *)(param_2 + 0x10) < 5) {
      FUN_1806f8c00(param_2,10);
    }
    else {
      **(undefined1 **)(param_2 + 8) = 10;
      *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + 1;
      *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) + -1;
    }
    uVar5 = *(uint *)(param_1 + 0x28);
    uVar6 = (ulonglong)uVar5;
    if (*(int *)(param_2 + 0x10) < 5) {
      FUN_1806f8c00(param_2);
    }
    else {
      pbVar1 = *(byte **)(param_2 + 8);
      pbVar2 = pbVar1;
      while (bVar4 = (byte)uVar6, 0x7f < uVar5) {
        uVar6 = uVar6 >> 7;
        *pbVar2 = bVar4 | 0x80;
        pbVar2 = pbVar2 + 1;
        uVar5 = (uint)uVar6;
      }
      *pbVar2 = bVar4;
      iVar3 = ((int)pbVar2 - (int)pbVar1) + 1;
      *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar3;
      *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar3;
    }
  }
  if (0 < *(int *)(param_1 + 0x18)) {
    lVar8 = 8;
    do {
      uVar5 = *(uint *)(lVar8 + *(longlong *)(param_1 + 0x20));
      uVar6 = (ulonglong)(int)uVar5;
      if ((int)uVar5 < 0) {
        FUN_1806f8c70(param_2);
      }
      else if (*(int *)(param_2 + 0x10) < 5) {
        FUN_1806f8c00(param_2);
      }
      else {
        pbVar1 = *(byte **)(param_2 + 8);
        pbVar2 = pbVar1;
        while (bVar4 = (byte)uVar6, 0x7f < uVar5) {
          uVar6 = uVar6 >> 7 & 0x1ffffff;
          *pbVar2 = bVar4 | 0x80;
          pbVar2 = pbVar2 + 1;
          uVar5 = (uint)uVar6;
        }
        *pbVar2 = bVar4;
        iVar3 = ((int)pbVar2 - (int)pbVar1) + 1;
        *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar3;
        *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar3;
      }
      iVar7 = iVar7 + 1;
      lVar8 = lVar8 + 4;
    } while (iVar7 < *(int *)(param_1 + 0x18));
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    FUN_1806f0aa0(2,*(undefined8 *)(param_1 + 0x30),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    FUN_1806f03f0(3,*(undefined4 *)(param_1 + 0x38),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    FUN_1806f03f0(4,*(undefined4 *)(param_1 + 0x3c),param_2);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3910(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

