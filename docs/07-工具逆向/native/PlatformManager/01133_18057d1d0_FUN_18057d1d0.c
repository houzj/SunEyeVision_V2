
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057d1d0(longlong param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined1 auStack_78 [32];
  undefined8 uStack_58;
  undefined8 *puStack_50;
  undefined8 auStack_48 [3];
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  puStack_50 = param_2;
  puVar1 = (undefined8 *)
           FUN_1805818d0(param_2,auStack_48,
                         *(longlong *)(param_1 + 0x18) - *(longlong *)(param_1 + 0x38),
                         0xffffffffffffffff);
  if (param_3 != puVar1) {
    if (7 < (ulonglong)param_3[3]) {
      __3_YAXPEAX_Z(*param_3);
    }
    param_3[3] = 7;
    param_3[2] = 0;
    *(undefined2 *)param_3 = 0;
    FUN_180582320(param_3,puVar1);
  }
  if (7 < uStack_30) {
    __3_YAXPEAX_Z(auStack_48[0]);
  }
  if (7 < (ulonglong)param_2[3]) {
    __3_YAXPEAX_Z(*param_2);
  }
  param_2[3] = 7;
  param_2[2] = 0;
  *(undefined2 *)param_2 = 0;
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_78);
  return;
}

