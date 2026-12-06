
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18016b050(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 uVar1;
  undefined1 auStack_98 [32];
  undefined1 local_78 [8];
  undefined8 local_70;
  undefined8 local_68;
  undefined1 local_60 [8];
  char local_58;
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_70 = param_2;
  local_68 = param_3;
  FUN_180168c50(param_1 + 8,local_60,&local_70,DAT_1802b149d);
  if (local_58 == '\0') {
    local_78[0] = 0;
    uVar1 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message.cc",0x14b);
    uVar1 = FUN_180193d70(uVar1,"File is already registered: ");
    uVar1 = FUN_180193d70(uVar1,param_2);
    FUN_180193ca0(local_78,uVar1);
    FUN_180193c40(local_48);
  }
  return;
}

