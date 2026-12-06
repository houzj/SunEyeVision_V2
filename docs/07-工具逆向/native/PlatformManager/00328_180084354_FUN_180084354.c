
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180084354(undefined4 *param_1)

{
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  undefined8 uStack_24;
  undefined4 uStack_1c;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uStack_28 = 0;
  uStack_24 = 0;
  uStack_1c = 0;
  FUN_180084330(&uStack_28,0);
  param_1[1] = uStack_1c;
  param_1[2] = uStack_24._4_4_;
  *param_1 = (undefined4)uStack_24;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
  return;
}

