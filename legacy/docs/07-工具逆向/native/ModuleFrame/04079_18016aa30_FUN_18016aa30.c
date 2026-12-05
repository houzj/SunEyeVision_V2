
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8
FUN_18016aa30(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  undefined1 auStack_88 [32];
  undefined1 local_68 [4];
  undefined4 local_64;
  undefined8 local_60;
  undefined1 local_58 [56];
  ulonglong local_20;
  
  local_60 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  local_64 = 0;
  local_68[0] = 0;
  uVar1 = FUN_180193b80(local_58,3,
                        "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message.cc",0x10f);
  uVar1 = FUN_180193d70(uVar1,"Unimplemented Map Reflection API.");
  FUN_180193ca0(local_68,uVar1);
  FUN_180193c40(local_58);
  FUN_180169290(param_2,param_3,param_4);
  return param_2;
}

