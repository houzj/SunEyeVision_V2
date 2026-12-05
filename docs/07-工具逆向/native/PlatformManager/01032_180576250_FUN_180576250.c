
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180576250(longlong param_1,undefined8 param_2,undefined1 *param_3)

{
  undefined8 uVar1;
  longlong lVar2;
  int iVar3;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  iVar3 = 0;
  uStack_28 = 0;
  if (0 < *(int *)(param_1 + 0x20)) {
    lVar2 = 0;
    do {
      uVar1 = *(undefined8 *)(*(longlong *)(param_1 + 0x28) + 8 + lVar2);
      *param_3 = 10;
      param_3 = (undefined1 *)FUN_1806f8b90(uVar1,param_3 + 1);
      iVar3 = iVar3 + 1;
      lVar2 = lVar2 + 8;
    } while (iVar3 < *(int *)(param_1 + 0x20));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3c90(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

