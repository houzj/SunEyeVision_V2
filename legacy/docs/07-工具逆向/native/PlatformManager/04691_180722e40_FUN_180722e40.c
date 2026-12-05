
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180722e40(longlong param_1,longlong param_2)

{
  undefined8 uVar1;
  undefined1 auStack_58 [32];
  undefined8 uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  if ((*(int *)(param_1 + 0x28) == 2) ||
     (((*(char *)(param_1 + 0xf7) != '\0' || (*(char *)(param_1 + 0xf5) != '\0')) &&
      (*(int *)(param_1 + 0x28) == 3)))) {
    if (param_2 != param_1 + 0x30) {
      FUN_180577f30(param_2,param_1 + 0x30,0,0xffffffffffffffff);
    }
    FUN_180729cb0(param_1 + 0x28);
  }
  else {
    uVar1 = FUN_1805fb7b0(auStack_30,&UNK_180770758,param_1 + 0x30);
    FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar1);
    if (0xf < uStack_18) {
      func_0x000180745cac(auStack_30[0]);
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
  return;
}

