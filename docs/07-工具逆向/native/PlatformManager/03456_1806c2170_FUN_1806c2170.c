
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c2170(undefined4 *param_1,undefined4 *param_2,char *param_3,undefined8 param_4)

{
  undefined4 *puVar1;
  longlong lVar2;
  undefined1 auStack_88 [32];
  undefined1 *puStack_68;
  longlong lStack_60;
  undefined1 auStack_58 [32];
  ulonglong uStack_38;
  
  if (param_1 != param_2) {
    uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
    puVar1 = param_1;
    do {
      if (puVar1 != param_1) {
        if (*param_3 != '\0') {
          lVar2 = -1;
          do {
            lVar2 = lVar2 + 1;
          } while (param_3[lVar2] != '\0');
        }
        FUN_180581e20(param_4,param_3);
      }
      puStack_68 = auStack_58;
      lStack_60 = func_0x000180700fe0(*puVar1,auStack_58);
      lStack_60 = lStack_60 + (-0x10 - (longlong)&puStack_68);
      FUN_180701930(param_4,&puStack_68);
      puVar1 = puVar1 + 1;
    } while (puVar1 != param_2);
    FUN_180745b60(uStack_38 ^ (ulonglong)auStack_88);
  }
  return;
}

