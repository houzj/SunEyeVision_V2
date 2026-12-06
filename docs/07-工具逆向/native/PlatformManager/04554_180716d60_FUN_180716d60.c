
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180716d60(longlong param_1,undefined8 param_2)

{
  uint uVar1;
  uint uVar2;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar2 = 0;
  uStack_28 = 0;
  if ((*(byte *)(param_1 + 0x28) & 1) != 0) {
    FUN_1806efc80(1,*(undefined1 *)(param_1 + 0x48),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 1 & 1) != 0) {
    FUN_1806efc80(2,*(undefined1 *)(param_1 + 0x49),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 2 & 1) != 0) {
    FUN_1806efc80(3,*(undefined1 *)(param_1 + 0x4a),param_2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 3 & 1) != 0) {
    FUN_1806efc80(7,*(undefined1 *)(param_1 + 0x4b),param_2);
  }
  uVar1 = *(uint *)(param_1 + 0x38);
  if (uVar1 != 0) {
    do {
      FUN_1806f0620(999,*(undefined8 *)
                         (*(longlong *)(param_1 + 0x40) + 8 + (longlong)(int)uVar2 * 8),param_2);
      uVar2 = uVar2 + 1;
    } while (uVar2 < uVar1);
  }
  FUN_180733d70(param_1 + 8,1000,0x20000000,param_2);
  if ((*(byte *)(param_1 + 0x20) & 1) != 0) {
    FUN_1806f3910(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe,param_2);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

