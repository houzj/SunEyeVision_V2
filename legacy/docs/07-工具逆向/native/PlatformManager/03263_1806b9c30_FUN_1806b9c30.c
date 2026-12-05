
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b9c30(undefined8 *param_1,undefined8 *param_2,char *param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined1 auStack_78 [32];
  undefined8 *puStack_58;
  undefined8 uStack_50;
  ulonglong uStack_28;
  
  if (param_1 != param_2) {
    uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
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
      puStack_58 = puVar1;
      if (0xf < (ulonglong)puVar1[3]) {
        puStack_58 = (undefined8 *)*puVar1;
      }
      uStack_50 = puVar1[2];
      FUN_180701930(param_4,&puStack_58);
      puVar1 = puVar1 + 4;
    } while (puVar1 != param_2);
    FUN_180745b60(uStack_28 ^ (ulonglong)auStack_78);
  }
  return;
}

