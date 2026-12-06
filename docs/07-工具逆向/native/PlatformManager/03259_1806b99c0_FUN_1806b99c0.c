
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b99c0(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  undefined1 auStack_58 [32];
  undefined8 uStack_38;
  undefined1 uStack_30;
  undefined7 uStack_2f;
  undefined8 uStack_20;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  uStack_18 = 0xf;
  uStack_20 = 0;
  uStack_30 = 0;
  FUN_180577f30(&uStack_30,param_3,0,0xffffffffffffffff);
  (**(code **)(*param_1 + 0x30))(param_1,param_2,&uStack_30);
  if (0xf < uStack_18) {
    func_0x000180745cac(CONCAT71(uStack_2f,uStack_30));
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
  return;
}

