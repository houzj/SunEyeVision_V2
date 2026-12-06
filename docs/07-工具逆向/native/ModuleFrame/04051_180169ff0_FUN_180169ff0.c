
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180169ff0(void)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 local_58 [8];
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_58[0] = 0;
  uVar1 = FUN_180193b80(local_48,3,
                        "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message.cc",0xeb);
  uVar1 = FUN_180193d70(uVar1,"Unimplemented EnumValue API.");
  FUN_180193ca0(local_58,uVar1);
  FUN_180193c40(local_48);
  return 0;
}

