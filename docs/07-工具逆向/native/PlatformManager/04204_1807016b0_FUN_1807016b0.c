
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807016b0(undefined1 *param_1,undefined4 param_2)

{
  undefined8 uVar1;
  undefined1 auStack_58 [32];
  undefined1 uStack_38;
  undefined4 uStack_34;
  undefined1 auStack_30 [32];
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  uStack_34 = 0;
  uVar1 = func_0x000180701100(param_2,auStack_30);
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  FUN_180700690(param_1,auStack_30,uVar1,uStack_38);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
  return;
}

