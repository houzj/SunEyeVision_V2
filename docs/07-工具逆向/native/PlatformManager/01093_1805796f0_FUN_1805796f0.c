
/* WARNING: Removing unreachable block (ram,0x000180579729) */
/* WARNING: Removing unreachable block (ram,0x000180579783) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805796f0(undefined8 param_1,undefined8 param_2)

{
  undefined1 auStack_78 [36];
  undefined4 uStack_54;
  undefined8 uStack_50;
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_54 = 0;
  FUN_1806f62a0(param_1,0x18085ac38,param_2);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

