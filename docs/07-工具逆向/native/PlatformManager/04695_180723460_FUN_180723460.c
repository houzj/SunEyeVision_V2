
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180723460(longlong param_1,undefined8 *param_2)

{
  int iVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  undefined1 auStack_58 [32];
  undefined8 uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  if (*(int *)(param_1 + 0x28) == 5) {
    param_2[2] = 0;
    puVar3 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      puVar3 = (undefined8 *)*param_2;
    }
    *(undefined1 *)puVar3 = 0;
    iVar1 = *(int *)(param_1 + 0x28);
    while (iVar1 == 5) {
      FUN_18072a490(param_1 + 0x30,param_2);
      FUN_180729cb0(param_1 + 0x28);
      iVar1 = *(int *)(param_1 + 0x28);
    }
  }
  else {
    uVar2 = FUN_1805fb7b0(auStack_30,&UNK_180770778,param_1 + 0x30);
    FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar2);
    if (0xf < uStack_18) {
      func_0x000180745cac(auStack_30[0]);
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
  return;
}

