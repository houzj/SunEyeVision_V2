
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

char * FUN_180189e90(int param_1)

{
  undefined8 uVar1;
  char *pcVar2;
  undefined1 auStack_78 [32];
  undefined1 local_58 [8];
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if (param_1 == 0) {
    pcVar2 = "unknown";
  }
  else if (param_1 == 2) {
    pcVar2 = "proto2";
  }
  else if (param_1 == 3) {
    pcVar2 = "proto3";
  }
  else {
    local_58[0] = 0;
    uVar1 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",0x99
                         );
    uVar1 = FUN_180193d70(uVar1,"can\'t reach here.");
    FUN_180193ca0(local_58,uVar1);
    FUN_180193c40(local_48);
    pcVar2 = (char *)0x0;
  }
  return pcVar2;
}

