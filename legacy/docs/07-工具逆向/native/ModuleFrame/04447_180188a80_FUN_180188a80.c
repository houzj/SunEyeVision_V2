
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180188a80(undefined8 param_1,undefined8 param_2,int param_3,int param_4,undefined8 param_5)

{
  undefined8 uVar1;
  ulonglong uVar2;
  undefined1 auStack_78 [32];
  undefined1 local_58 [8];
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if (param_4 == 5) {
    uVar2 = (ulonglong)param_3;
  }
  else {
    if (param_4 == 0xf) {
      FUN_1801a4c50(param_5);
      return;
    }
    if (param_4 != 0x11) {
      local_58[0] = 0;
      uVar1 = FUN_180193b80(local_48,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                            0x1836);
      uVar1 = FUN_180193d70(uVar1,"Invalid wire type for CPPTYPE_INT32: ");
      uVar1 = FUN_180193ce0(uVar1,param_4);
      FUN_180193ca0(local_58,uVar1);
      FUN_180193c40(local_48);
      return;
    }
    uVar2 = (ulonglong)(uint)(param_3 * 2 ^ param_3 >> 0x1f);
  }
  FUN_1801a5010(param_5,param_2,uVar2);
  return;
}

