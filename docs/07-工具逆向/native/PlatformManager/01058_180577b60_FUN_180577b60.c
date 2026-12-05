
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180577b60(longlong param_1)

{
  char cVar1;
  int iVar2;
  longlong lVar3;
  undefined1 auStack_38 [32];
  undefined4 uStack_18;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_38;
  uStack_18 = 0;
  if ((*(byte *)(param_1 + 0x10) & 0x10) == 0) {
    FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
    return;
  }
  iVar2 = *(int *)(param_1 + 0x20) + -1;
  lVar3 = (longlong)iVar2;
  if (-1 < iVar2) {
    do {
      cVar1 = (**(code **)(**(longlong **)(*(longlong *)(param_1 + 0x28) + 8 + lVar3 * 8) + 0x38))()
      ;
      if (cVar1 == '\0') goto code_r0x000180577c2a;
      lVar3 = lVar3 + -1;
    } while (-1 < lVar3);
  }
  iVar2 = *(int *)(param_1 + 0x38) + -1;
  lVar3 = (longlong)iVar2;
  if (-1 < iVar2) {
    do {
      cVar1 = (**(code **)(**(longlong **)(*(longlong *)(param_1 + 0x40) + 8 + lVar3 * 8) + 0x38))()
      ;
      if (cVar1 == '\0') goto code_r0x000180577c2a;
      lVar3 = lVar3 + -1;
    } while (-1 < lVar3);
  }
  iVar2 = *(int *)(param_1 + 0x68) + -1;
  lVar3 = (longlong)iVar2;
  if (-1 < iVar2) {
    do {
      cVar1 = (**(code **)(**(longlong **)(*(longlong *)(param_1 + 0x70) + 8 + lVar3 * 8) + 0x38))()
      ;
      if (cVar1 == '\0') break;
      lVar3 = lVar3 + -1;
    } while (-1 < lVar3);
  }
code_r0x000180577c2a:
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
  return;
}

