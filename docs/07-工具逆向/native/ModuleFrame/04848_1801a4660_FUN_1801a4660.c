
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_1801a4660(longlong *param_1,undefined8 param_2,longlong param_3)

{
  int iVar1;
  undefined8 uVar2;
  undefined1 auStack_c8 [32];
  undefined1 local_a8 [4];
  undefined4 local_a4;
  undefined8 local_a0;
  undefined1 local_98 [24];
  char local_80;
  undefined1 local_78 [32];
  undefined1 local_58 [56];
  ulonglong local_20;
  
  local_a0 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  local_a4 = 0;
  iVar1 = (**(code **)(*param_1 + 0x70))();
  FUN_1801d8fb0(local_78,param_3,iVar1,0xffffffff);
  FUN_1801a5b50(local_98,local_78);
  (**(code **)(*param_1 + 0x60))(param_1,local_98);
  if (local_80 != '\0') {
    local_a8[0] = 0;
    uVar2 = FUN_180193b80(local_58,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message_lite.cc",
                          0xe6);
    local_a4 = 1;
    uVar2 = FUN_180193d70(uVar2,"CHECK failed: !coded_out.HadError(): ");
    FUN_180193ca0(local_a8,uVar2);
    FUN_180193c40(local_58);
  }
  FUN_1801a5ca0(local_98);
  FUN_1801d9010(local_78);
  return param_3 + iVar1;
}

