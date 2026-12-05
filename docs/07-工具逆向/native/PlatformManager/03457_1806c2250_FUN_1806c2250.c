
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c2250(undefined1 *param_1,undefined8 *param_2,undefined8 param_3)

{
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  undefined8 uStack_20;
  ulonglong uStack_18;
  
  uStack_20 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  uStack_28 = 1;
  FUN_1806c2170(*param_2,param_2[1],param_3,param_1);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
  return;
}

