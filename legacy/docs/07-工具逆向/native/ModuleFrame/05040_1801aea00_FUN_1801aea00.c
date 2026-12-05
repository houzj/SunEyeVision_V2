
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_1801aea00(longlong *param_1)

{
  undefined4 uVar1;
  undefined8 uVar2;
  undefined1 auStack_78 [32];
  undefined1 local_58 [8];
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if (((int)param_1[1] == 0) || (*param_1 == 0)) {
    local_58[0] = 0;
    uVar2 = FUN_180193b80(local_48,3,"D:\\PB\\protobuf_3.0.0-beta-4\\src\\google/protobuf/map.h",
                          0x1a8);
    uVar2 = FUN_180193d70(uVar2,"Protocol Buffer map usage error:\n");
    uVar2 = FUN_180193d70(uVar2,"MapValueRef::type MapValueRef is not initialized.");
    FUN_180193ca0(local_58,uVar2);
    FUN_180193c40(local_48);
    uVar1 = (undefined4)param_1[1];
  }
  else {
    uVar1 = (undefined4)param_1[1];
  }
  return uVar1;
}

