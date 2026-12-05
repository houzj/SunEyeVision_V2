
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1801e3200(int param_1)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 local_58 [8];
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if (param_1 < 0) {
LAB_1801e3233:
    local_58[0] = 0;
    uVar1 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\extension_set.cc",
                          0x4a);
    uVar1 = FUN_180193d70(uVar1,"can\'t reach here.");
    FUN_180193ca0(local_58,uVar1);
    local_10 = FUN_180193c40(local_48);
LAB_1801e3279:
    local_10 = local_10 & 0xffffffffffffff00;
  }
  else {
    if (1 < param_1) {
      if (param_1 < 5) goto LAB_1801e3279;
      if (param_1 != 5) goto LAB_1801e3233;
    }
    local_10 = CONCAT71((int7)(local_10 >> 8),1);
  }
  return local_10;
}

