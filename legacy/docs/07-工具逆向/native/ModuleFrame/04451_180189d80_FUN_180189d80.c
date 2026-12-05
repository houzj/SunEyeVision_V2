
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180189d80(void)

{
  undefined8 uVar1;
  int in_R9D;
  undefined8 in_stack_00000028;
  undefined1 auStack_78 [32];
  undefined1 local_58 [8];
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if (in_R9D == 4) {
    FUN_1801a5010(in_stack_00000028);
  }
  else if (in_R9D == 6) {
    FUN_1801a4d30();
  }
  else {
    local_58[0] = 0;
    uVar1 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                          0x186e);
    uVar1 = FUN_180193d70(uVar1,"Invalid wire type for CPPTYPE_UINT64: ");
    uVar1 = FUN_180193ce0(uVar1,in_R9D);
    FUN_180193ca0(local_58,uVar1);
    FUN_180193c40(local_48);
  }
  return;
}

