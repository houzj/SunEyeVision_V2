
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180006d10(undefined8 *param_1,undefined8 param_2,undefined8 param_3)

{
  undefined1 auStack_78 [32];
  undefined8 uStack_58;
  undefined1 auStack_48 [16];
  ulonglong uStack_38;
  
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_58 = 0;
  FUN_180012f40(param_1,param_1 + 1,param_1 + 2,param_1 + 3);
  (*pcRam0000000180853630)(param_1[1],param_2,0x100);
  FUN_180016420(auStack_48,0x10);
  (*pcRam0000000180853630)(*param_1,auStack_48,0x10);
  (*pcRam0000000180853630)(param_1[2],param_3,0x100);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_78);
  return;
}

