
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180716740(longlong param_1,undefined8 param_2)

{
  uint uVar1;
  uint uVar2;
  longlong lVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  longlong lVar7;
  undefined1 auStack_58 [32];
  undefined4 uStack_38;
  ulonglong uStack_30;
  ulonglong uVar3;
  
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  uVar5 = 0;
  uStack_38 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_1806f0aa0(1,*(undefined8 *)(param_1 + 0x18),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    FUN_1806f0aa0(2,*(undefined8 *)(param_1 + 0x20),param_2);
  }
  uVar3 = uVar5;
  uVar6 = uVar5;
  if (0 < *(int *)(param_1 + 0x30)) {
    do {
      FUN_1806f0930(3,*(undefined8 *)(*(longlong *)(param_1 + 0x38) + 8 + uVar6),param_2);
      uVar1 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar1;
      uVar6 = uVar6 + 8;
    } while ((int)uVar1 < *(int *)(param_1 + 0x30));
  }
  uVar1 = *(uint *)(param_1 + 0x68);
  uVar3 = uVar5;
  if (uVar1 != 0) {
    do {
      FUN_1806f0620(4,*(undefined8 *)(*(longlong *)(param_1 + 0x70) + 8 + (longlong)(int)uVar3 * 8),
                    param_2);
      uVar2 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar2;
    } while (uVar2 < uVar1);
  }
  uVar1 = *(uint *)(param_1 + 0x80);
  uVar3 = uVar5;
  if (uVar1 != 0) {
    do {
      FUN_1806f0620(5,*(undefined8 *)(*(longlong *)(param_1 + 0x88) + 8 + (longlong)(int)uVar3 * 8),
                    param_2);
      uVar2 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar2;
    } while (uVar2 < uVar1);
  }
  uVar1 = *(uint *)(param_1 + 0x98);
  uVar3 = uVar5;
  if (uVar1 != 0) {
    do {
      FUN_1806f0620(6,*(undefined8 *)(*(longlong *)(param_1 + 0xa0) + 8 + (longlong)(int)uVar3 * 8),
                    param_2);
      uVar2 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar2;
    } while (uVar2 < uVar1);
  }
  uVar1 = *(uint *)(param_1 + 0xb0);
  uVar3 = uVar5;
  if (uVar1 != 0) {
    do {
      FUN_1806f0620(7,*(undefined8 *)(*(longlong *)(param_1 + 0xb8) + 8 + (longlong)(int)uVar3 * 8),
                    param_2);
      uVar2 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar2;
    } while (uVar2 < uVar1);
  }
  lVar4 = 8;
  if ((*(uint *)(param_1 + 0x10) >> 9 & 1) != 0) {
    FUN_1806f0620(8,*(undefined8 *)(param_1 + 0xc0),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 10 & 1) != 0) {
    FUN_1806f0620(9,*(undefined8 *)(param_1 + 200),param_2);
  }
  if (0 < *(int *)(param_1 + 0x40)) {
    lVar7 = 8;
    uVar3 = uVar5;
    do {
      FUN_1806f03f0(10,*(undefined4 *)(*(longlong *)(param_1 + 0x48) + lVar7),param_2);
      uVar1 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar1;
      lVar7 = lVar7 + 4;
    } while ((int)uVar1 < *(int *)(param_1 + 0x40));
  }
  if (0 < *(int *)(param_1 + 0x50)) {
    do {
      FUN_1806f03f0(0xb,*(undefined4 *)(*(longlong *)(param_1 + 0x58) + lVar4),param_2);
      uVar1 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar1;
      lVar4 = lVar4 + 4;
    } while ((int)uVar1 < *(int *)(param_1 + 0x50));
  }
  if ((*(uint *)(param_1 + 0x10) >> 0xb & 1) != 0) {
    FUN_1806f0aa0(0xc,*(undefined8 *)(param_1 + 0xd0),param_2);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3910(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_58);
  return;
}

