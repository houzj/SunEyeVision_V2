
/* WARNING: Removing unreachable block (ram,0x0001806f8ea9) */
/* WARNING: Removing unreachable block (ram,0x0001806f8f04) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f8e70(longlong param_1,undefined8 param_2)

{
  undefined1 auStack_78 [36];
  undefined4 uStack_54;
  undefined8 uStack_50;
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_54 = 0;
  if (param_1 == 0) {
    func_0x000180745af4(param_2);
  }
  else {
    FUN_1806f8f50(param_1,param_2);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

