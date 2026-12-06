
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058d9b0(undefined8 param_1)

{
  undefined8 ***pppuVar1;
  undefined1 auStack_58 [32];
  undefined8 **appuStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  FUN_18058d1f0(appuStack_38,param_1);
  pppuVar1 = appuStack_38;
  if (7 < uStack_20) {
    pppuVar1 = (undefined8 ***)appuStack_38[0];
  }
  _waccess(pppuVar1,0);
  if (7 < uStack_20) {
    __3_YAXPEAX_Z(appuStack_38[0]);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

