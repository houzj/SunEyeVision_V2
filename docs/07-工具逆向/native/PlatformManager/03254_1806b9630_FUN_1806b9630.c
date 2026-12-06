
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b9630(undefined8 *param_1)

{
  undefined8 ***pppuVar1;
  undefined1 auStack_68 [32];
  undefined4 auStack_48 [2];
  undefined8 uStack_40;
  undefined8 *puStack_38;
  undefined8 **appuStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  puStack_38 = param_1;
  FUN_180652860();
  *param_1 = &UNK_1807ede50;
  *(undefined4 *)(param_1 + 10) = 70000;
  auStack_48[0] = 2;
  FUN_180652c20(param_1,auStack_48,&UNK_1807ede38);
  auStack_48[0] = 1;
  FUN_180652c20(param_1,auStack_48,&UNK_1807ede38);
  FUN_18058c670(appuStack_30);
  auStack_48[0] = 4;
  pppuVar1 = appuStack_30;
  if (0xf < uStack_18) {
    pppuVar1 = (undefined8 ***)appuStack_30[0];
  }
  FUN_180652c20(param_1,auStack_48,pppuVar1);
  if (0xf < uStack_18) {
    __3_YAXPEAX_Z(appuStack_30[0]);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

