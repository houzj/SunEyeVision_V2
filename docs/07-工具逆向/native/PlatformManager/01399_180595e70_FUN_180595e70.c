
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180595e70(longlong param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  undefined8 uStack_40;
  undefined8 *puStack_38;
  undefined8 uStack_30;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  uStack_48 = 0;
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  puStack_38 = param_2;
  FUN_180577f30(param_2,param_1 + 0x10,0,0xffffffffffffffff);
  uStack_48 = 1;
  if ((*(longlong *)(param_1 + 0x100) != 0) && (param_2 != (undefined8 *)(param_1 + 0xf0))) {
    FUN_180577f30(param_2,(undefined8 *)(param_1 + 0xf0),0,0xffffffffffffffff);
  }
  puVar1 = (undefined8 *)FUN_1805955e0();
  if (param_2 != puVar1) {
    if (0xf < (ulonglong)param_2[3]) {
      __3_YAXPEAX_Z(*param_2);
    }
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    FUN_180581c90(param_2,puVar1);
  }
  if (0xf < uStack_18) {
    __3_YAXPEAX_Z(uStack_30);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

