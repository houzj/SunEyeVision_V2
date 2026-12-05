
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1801e35e0(void)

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
  local_58[0] = 0;
  uVar1 = FUN_180193b80(local_48,3,
                        "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\zero_copy_stream.cc"
                        ,0x32);
  uVar1 = FUN_180193d70(uVar1,
                        "This ZeroCopyOutputStream doesn\'t support aliasing. Reaching here usually means a ZeroCopyOutputStream implementation bug."
                       );
  FUN_180193ca0(local_58,uVar1);
  uVar2 = FUN_180193c40(local_48);
  return uVar2 & 0xffffffffffffff00;
}

