
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong * FUN_180175110(longlong *param_1,longlong param_2)

{
  undefined8 uVar1;
  undefined1 auStack_88 [32];
  undefined1 local_68 [4];
  undefined4 local_64;
  undefined8 local_60;
  longlong *local_58;
  undefined1 local_50 [56];
  ulonglong local_18;
  
  local_60 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  local_64 = 0;
  *param_1 = param_2;
  local_58 = param_1;
  FUN_1801c8dc0(param_1 + 3);
  if (*param_1 == 0) {
    local_68[0] = 0;
    uVar1 = FUN_180193b80(local_50,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                          0x15a0);
    local_64 = 1;
    uVar1 = FUN_180193d70(uVar1,"CHECK failed: builder_: ");
    FUN_180193ca0(local_68,uVar1);
    FUN_180193c40(local_50);
  }
  return param_1;
}

