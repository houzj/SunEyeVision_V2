
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d93f0(longlong param_1,int param_2)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  uint uVar4;
  bool bVar5;
  undefined1 auStack_78 [32];
  undefined1 local_58 [4];
  uint local_54;
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_54 = 0;
  bVar5 = param_2 < 0;
  if (bVar5) {
    local_58[0] = 0;
    uVar1 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\zero_copy_stream_impl_lite.cc"
                          ,0xbf);
    local_54 = 1;
    uVar1 = FUN_180193d70(uVar1,"CHECK failed: (count) >= (0): ");
    FUN_180193ca0(local_58,uVar1);
  }
  uVar4 = (uint)bVar5;
  if (bVar5) {
    uVar4 = 0;
    FUN_180193c40(local_48);
  }
  if (*(longlong *)(param_1 + 8) == 0) {
    local_58[0] = 0;
    uVar1 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\zero_copy_stream_impl_lite.cc"
                          ,0xc0);
    uVar4 = uVar4 | 2;
    local_54 = uVar4;
    uVar1 = FUN_180193d70(uVar1,"CHECK failed: target_ != NULL: ");
    FUN_180193ca0(local_58,uVar1);
  }
  if ((uVar4 & 2) != 0) {
    uVar4 = uVar4 & 0xfffffffd;
    FUN_180193c40(local_48);
  }
  if (*(ulonglong *)(*(longlong *)(param_1 + 8) + 0x10) < (ulonglong)(longlong)param_2) {
    local_58[0] = 0;
    uVar1 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\zero_copy_stream_impl_lite.cc"
                          ,0xc1);
    uVar4 = uVar4 | 4;
    local_54 = uVar4;
    uVar1 = FUN_180193d70(uVar1,"CHECK failed: (count) <= (target_->size()): ");
    FUN_180193ca0(local_58,uVar1);
  }
  if ((uVar4 & 4) != 0) {
    FUN_180193c40(local_48);
  }
  puVar2 = *(undefined8 **)(param_1 + 8);
  uVar3 = puVar2[2] - (longlong)param_2;
  if ((ulonglong)puVar2[2] < uVar3) {
    FUN_18003b480(puVar2,uVar3 - puVar2[2],0);
  }
  else {
    puVar2[2] = uVar3;
    if (0xf < (ulonglong)puVar2[3]) {
      puVar2 = (undefined8 *)*puVar2;
    }
    *(undefined1 *)((longlong)puVar2 + uVar3) = 0;
  }
  return;
}

