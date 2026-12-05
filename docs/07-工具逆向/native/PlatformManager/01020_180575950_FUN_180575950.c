
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180575950(longlong param_1,undefined8 param_2)

{
  longlong lVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  undefined1 auStack_58 [32];
  undefined4 uStack_38;
  ulonglong uStack_30;
  
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  iVar2 = 0;
  uStack_38 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    FUN_1806f0760(1,*(undefined4 *)(param_1 + 0x38),param_2);
  }
  iVar3 = 0;
  lVar1 = 8;
  if (0 < *(int *)(param_1 + 0x18)) {
    lVar4 = 8;
    do {
      FUN_1806f0760(2,*(undefined4 *)(*(longlong *)(param_1 + 0x20) + lVar4),param_2);
      iVar3 = iVar3 + 1;
      lVar4 = lVar4 + 4;
    } while (iVar3 < *(int *)(param_1 + 0x18));
  }
  if (0 < *(int *)(param_1 + 0x28)) {
    do {
      FUN_1806f0760(3,*(undefined4 *)(*(longlong *)(param_1 + 0x30) + lVar1),param_2);
      iVar2 = iVar2 + 1;
      lVar1 = lVar1 + 4;
    } while (iVar2 < *(int *)(param_1 + 0x28));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3910(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_58);
  return;
}

