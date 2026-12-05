
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18016b110(longlong param_1,longlong param_2,undefined8 param_3)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined1 auStack_98 [32];
  undefined1 local_78 [4];
  undefined4 local_74;
  longlong local_70;
  undefined8 local_68;
  undefined8 local_60;
  undefined1 local_58 [8];
  char local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_60 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_74 = 0;
  FUN_180169de0(param_1 + 0x48);
  local_70 = param_2;
  local_68 = param_3;
  FUN_180168e40(param_1 + 0x50,local_58,&local_70,DAT_1802b149d);
  if (local_50 == '\0') {
    local_78[0] = 0;
    uVar1 = FUN_180193b80(local_48,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message.cc",0x15a);
    uVar2 = *(undefined8 *)(param_2 + 8);
    uVar1 = FUN_180193d70(uVar1,"Type is already registered: ");
    uVar2 = FUN_180193cb0(uVar1,uVar2);
    FUN_180193ca0(local_78,uVar2);
    FUN_180193c40(local_48);
  }
  return;
}

