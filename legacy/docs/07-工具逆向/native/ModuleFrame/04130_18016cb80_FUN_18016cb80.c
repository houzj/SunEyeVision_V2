
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18016cb80(longlong param_1,undefined8 param_2,longlong param_3,undefined8 param_4)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 local_58 [4];
  undefined4 local_54;
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_54 = 0;
  if (param_1 != param_3) {
    local_58[0] = 0;
    uVar1 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google/protobuf/reflection_internal.h"
                          ,0x11f);
    local_54 = 1;
    uVar1 = FUN_180193d70(uVar1,"CHECK failed: this == other_mutator: ");
    FUN_180193ca0(local_58,uVar1);
    FUN_180193c40(local_48);
  }
  FUN_18016c550(param_2,param_4);
  return;
}

