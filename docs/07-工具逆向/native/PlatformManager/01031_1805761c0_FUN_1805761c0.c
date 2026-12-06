
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805761c0(longlong param_1,undefined8 param_2)

{
  longlong lVar1;
  int iVar2;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  iVar2 = 0;
  uStack_28 = 0;
  if (0 < *(int *)(param_1 + 0x20)) {
    lVar1 = 0;
    do {
      FUN_1806f0930(1,*(undefined8 *)(*(longlong *)(param_1 + 0x28) + 8 + lVar1),param_2);
      iVar2 = iVar2 + 1;
      lVar1 = lVar1 + 8;
    } while (iVar2 < *(int *)(param_1 + 0x20));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3910(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

