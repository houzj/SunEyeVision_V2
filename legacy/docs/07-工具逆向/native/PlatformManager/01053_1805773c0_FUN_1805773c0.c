
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805773c0(longlong param_1,undefined8 param_2)

{
  uint uVar1;
  uint uVar2;
  uint uVar3;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar3 = 0;
  uStack_28 = 0;
  uVar1 = *(uint *)(param_1 + 0x20);
  uVar2 = 0;
  if (uVar1 != 0) {
    do {
      FUN_1806f0620(1,*(undefined8 *)(*(longlong *)(param_1 + 0x28) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar2 = uVar2 + 1;
    } while (uVar2 < uVar1);
  }
  uVar1 = *(uint *)(param_1 + 0x38);
  uVar2 = 0;
  if (uVar1 != 0) {
    do {
      FUN_1806f0620(2,*(undefined8 *)(*(longlong *)(param_1 + 0x40) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar2 = uVar2 + 1;
    } while (uVar2 < uVar1);
  }
  uVar1 = *(uint *)(param_1 + 0x50);
  uVar2 = 0;
  if (uVar1 != 0) {
    do {
      FUN_1806f0620(3,*(undefined8 *)(*(longlong *)(param_1 + 0x58) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar2 = uVar2 + 1;
    } while (uVar2 < uVar1);
  }
  uVar1 = *(uint *)(param_1 + 0x68);
  if (uVar1 != 0) {
    do {
      FUN_1806f0620(4,*(undefined8 *)(*(longlong *)(param_1 + 0x70) + 8 + (longlong)(int)uVar3 * 8),
                    param_2);
      uVar3 = uVar3 + 1;
    } while (uVar3 < uVar1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    FUN_1806f0aa0(0xf,*(undefined8 *)(param_1 + 0x78),param_2);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3910(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

