
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d90f0(longlong param_1,int param_2)

{
  int iVar1;
  undefined8 uVar2;
  uint uVar3;
  undefined1 auStack_78 [32];
  undefined1 local_58 [4];
  uint local_54;
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_54 = 0;
  iVar1 = *(int *)(param_1 + 0x1c);
  if (iVar1 < 1) {
    local_58[0] = 0;
    uVar2 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\zero_copy_stream_impl_lite.cc"
                          ,0x55);
    local_54 = 1;
    uVar2 = FUN_180193d70(uVar2,"CHECK failed: (last_returned_size_) > (0): ");
    uVar2 = FUN_180193d70(uVar2,"BackUp() can only be called after a successful Next().");
    FUN_180193ca0(local_58,uVar2);
  }
  uVar3 = (uint)(iVar1 < 1);
  if (iVar1 < 1) {
    uVar3 = 0;
    FUN_180193c40(local_48);
  }
  if (*(int *)(param_1 + 0x1c) < param_2) {
    local_58[0] = 0;
    uVar2 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\zero_copy_stream_impl_lite.cc"
                          ,0x57);
    uVar3 = uVar3 | 2;
    local_54 = uVar3;
    uVar2 = FUN_180193d70(uVar2,"CHECK failed: (count) <= (last_returned_size_): ");
    FUN_180193ca0(local_58,uVar2);
  }
  if ((uVar3 & 2) != 0) {
    uVar3 = uVar3 & 0xfffffffd;
    FUN_180193c40(local_48);
  }
  if (param_2 < 0) {
    local_58[0] = 0;
    uVar2 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\zero_copy_stream_impl_lite.cc"
                          ,0x58);
    uVar3 = uVar3 | 4;
    local_54 = uVar3;
    uVar2 = FUN_180193d70(uVar2,"CHECK failed: (count) >= (0): ");
    FUN_180193ca0(local_58,uVar2);
  }
  if ((uVar3 & 4) != 0) {
    FUN_180193c40(local_48);
  }
  *(int *)(param_1 + 0x18) = *(int *)(param_1 + 0x18) - param_2;
  *(undefined4 *)(param_1 + 0x1c) = 0;
  return;
}

