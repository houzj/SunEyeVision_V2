
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c8860(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined4 param_4,
                  char *param_5)

{
  longlong lVar1;
  undefined1 auStack_88 [32];
  undefined1 *puStack_68;
  undefined8 uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  undefined8 uStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_38 = 0xf;
  uStack_40 = 0;
  uStack_50 = 0;
  if (*param_5 != '\0') {
    lVar1 = -1;
    do {
      lVar1 = lVar1 + 1;
    } while (param_5[lVar1] != '\0');
  }
  FUN_180577de0(&uStack_50);
  puStack_68 = &uStack_50;
  FUN_1806c8710(param_1,param_2,param_3,param_4);
  if (0xf < uStack_38) {
    func_0x000180745cac(CONCAT71(uStack_4f,uStack_50));
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_88);
  return;
}

