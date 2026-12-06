
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18008440c(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined1 auStack_48 [32];
  uint auStack_28 [4];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  auStack_28[0] = 0;
  auStack_28[1] = 0;
  auStack_28[2] = 0;
  auStack_28[3] = 0;
  FUN_180084330(auStack_28,0x80000000,param_3,param_1);
  if (auStack_28[0] < 0x80000004) {
    func_0x000180746610(param_1,0,0x30);
  }
  else {
    FUN_180084330(param_1,0x80000002);
    FUN_180084330(param_1 + 0x10,0x80000003);
    FUN_180084330(param_1 + 0x20,0x80000004);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
  return;
}

