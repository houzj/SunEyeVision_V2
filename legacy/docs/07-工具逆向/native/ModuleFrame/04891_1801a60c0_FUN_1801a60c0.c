
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801a60c0(longlong param_1)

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
  uVar1 = FUN_180193b80(local_48,2,
                        "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\coded_stream.cc",
                        0xcf);
  uVar1 = FUN_180193d70(uVar1,"A protocol message was rejected because it was too big (more than ");
  uVar1 = FUN_180193ce0(uVar1,*(undefined4 *)(param_1 + 0x30));
  uVar1 = FUN_180193d70(uVar1,
                        " bytes).  To increase the limit (or to disable these warnings), see CodedInputStream::SetTotalBytesLimit() in google/protobuf/io/coded_stream.h."
                       );
  FUN_180193ca0(local_58,uVar1);
  FUN_180193c40(local_48);
  return;
}

