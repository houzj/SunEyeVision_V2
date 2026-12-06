
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180717120(longlong param_1,undefined8 param_2)

{
  uint uVar1;
  uint uVar2;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar2 = 0;
  uStack_28 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_1806f0aa0(1,*(undefined8 *)(param_1 + 0x18),param_2);
  }
  uVar1 = *(uint *)(param_1 + 0x28);
  if (uVar1 != 0) {
    do {
      FUN_1806f0620(2,*(undefined8 *)(*(longlong *)(param_1 + 0x30) + 8 + (longlong)(int)uVar2 * 8),
                    param_2);
      uVar2 = uVar2 + 1;
    } while (uVar2 < uVar1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    FUN_1806f0620(3,*(undefined8 *)(param_1 + 0x38),param_2);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3910(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

