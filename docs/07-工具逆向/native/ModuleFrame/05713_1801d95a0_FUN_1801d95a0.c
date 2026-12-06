
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d95a0(longlong param_1)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 local_58 [4];
  undefined4 local_54;
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_54 = 0;
  if (*(longlong *)(param_1 + 8) == 0) {
    local_58[0] = 0;
    uVar1 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\zero_copy_stream_impl_lite.cc"
                          ,0xc6);
    local_54 = 1;
    uVar1 = FUN_180193d70(uVar1,"CHECK failed: target_ != NULL: ");
    FUN_180193ca0(local_58,uVar1);
    FUN_180193c40(local_48);
  }
  return *(undefined8 *)(*(longlong *)(param_1 + 8) + 0x10);
}

