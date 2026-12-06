
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f8a60(longlong param_1,undefined8 param_2)

{
  undefined8 *puVar1;
  bool bVar2;
  undefined1 auStack_38 [32];
  undefined8 uStack_18;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_38;
  bVar2 = *(uint *)(param_1 + 0x10) < 8;
  if (bVar2) {
    puVar1 = &uStack_18;
  }
  else {
    puVar1 = *(undefined8 **)(param_1 + 8);
  }
  *puVar1 = param_2;
  if (!bVar2) {
    *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + 8;
    *(int *)(param_1 + 0x10) = *(int *)(param_1 + 0x10) + -8;
    FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
    return;
  }
  FUN_1806f8ae0(param_1,&uStack_18,8);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
  return;
}

