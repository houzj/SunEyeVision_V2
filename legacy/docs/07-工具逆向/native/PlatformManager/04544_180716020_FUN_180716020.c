
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180716020(longlong param_1,undefined8 param_2)

{
  uint uVar1;
  ulonglong uVar3;
  uint uVar4;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  ulonglong uVar2;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar3 = 0;
  uStack_28 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_1806f0aa0(1,*(undefined8 *)(param_1 + 0x18),param_2);
  }
  uVar4 = *(uint *)(param_1 + 0x28);
  uVar2 = uVar3;
  if (uVar4 != 0) {
    do {
      FUN_1806f0620(2,*(undefined8 *)(*(longlong *)(param_1 + 0x30) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar1 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 < uVar4);
  }
  uVar4 = *(uint *)(param_1 + 0x58);
  uVar2 = uVar3;
  if (uVar4 != 0) {
    do {
      FUN_1806f0620(3,*(undefined8 *)(*(longlong *)(param_1 + 0x60) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar1 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 < uVar4);
  }
  uVar4 = *(uint *)(param_1 + 0x70);
  uVar2 = uVar3;
  if (uVar4 != 0) {
    do {
      FUN_1806f0620(4,*(undefined8 *)(*(longlong *)(param_1 + 0x78) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar1 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 < uVar4);
  }
  uVar4 = *(uint *)(param_1 + 0x88);
  uVar2 = uVar3;
  if (uVar4 != 0) {
    do {
      FUN_1806f0620(5,*(undefined8 *)(*(longlong *)(param_1 + 0x90) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar1 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 < uVar4);
  }
  uVar4 = *(uint *)(param_1 + 0x40);
  uVar2 = uVar3;
  if (uVar4 != 0) {
    do {
      FUN_1806f0620(6,*(undefined8 *)(*(longlong *)(param_1 + 0x48) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar1 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 < uVar4);
  }
  if ((*(uint *)(param_1 + 0x10) >> 7 & 1) != 0) {
    FUN_1806f0620(7,*(undefined8 *)(param_1 + 0xb0),param_2);
  }
  uVar4 = *(uint *)(param_1 + 0xa0);
  uVar2 = uVar3;
  if (uVar4 != 0) {
    do {
      FUN_1806f0620(8,*(undefined8 *)(*(longlong *)(param_1 + 0xa8) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar1 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 < uVar4);
  }
  uVar4 = *(uint *)(param_1 + 0xc0);
  uVar2 = uVar3;
  if (uVar4 != 0) {
    do {
      FUN_1806f0620(9,*(undefined8 *)(*(longlong *)(param_1 + 200) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar1 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar1;
    } while (uVar1 < uVar4);
  }
  uVar2 = uVar3;
  if (0 < *(int *)(param_1 + 0xd8)) {
    do {
      FUN_1806f0930(10,*(undefined8 *)(*(longlong *)(param_1 + 0xe0) + 8 + uVar3),param_2);
      uVar4 = (int)uVar2 + 1;
      uVar3 = uVar3 + 8;
      uVar2 = (ulonglong)uVar4;
    } while ((int)uVar4 < *(int *)(param_1 + 0xd8));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3910(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

