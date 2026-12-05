
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058cd10(undefined8 *param_1)

{
  undefined8 *puVar1;
  undefined1 auStack_58 [32];
  undefined8 auStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  puVar1 = (undefined8 *)FUN_18058cb30(auStack_38);
  if (param_1 != puVar1) {
    if (7 < (ulonglong)param_1[3]) {
      __3_YAXPEAX_Z(*param_1);
    }
    param_1[3] = 7;
    param_1[2] = 0;
    *(undefined2 *)param_1 = 0;
    FUN_180582320(param_1,puVar1);
  }
  if (7 < uStack_20) {
    __3_YAXPEAX_Z(auStack_38[0]);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

