
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_1801d9870(longlong param_1,int param_2)

{
  int iVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined1 auStack_78 [32];
  undefined1 local_58 [4];
  undefined4 local_54;
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_54 = 0;
  if (param_2 < 0) {
    local_58[0] = 0;
    uVar2 = FUN_180193b80(local_48,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\io\\zero_copy_stream_impl_lite.cc"
                          ,0x5e);
    local_54 = 1;
    uVar2 = FUN_180193d70(uVar2,"CHECK failed: (count) >= (0): ");
    FUN_180193ca0(local_58,uVar2);
    FUN_180193c40(local_48);
  }
  *(undefined4 *)(param_1 + 0x1c) = 0;
  iVar1 = *(int *)(param_1 + 0x10) - *(int *)(param_1 + 0x18);
  if (iVar1 < param_2) {
    *(int *)(param_1 + 0x18) = *(int *)(param_1 + 0x10);
    lVar3 = (ulonglong)(uint3)((uint)iVar1 >> 8) << 8;
  }
  else {
    param_2 = *(int *)(param_1 + 0x18) + param_2;
    *(int *)(param_1 + 0x18) = param_2;
    lVar3 = CONCAT71((uint7)(uint3)((uint)param_2 >> 8),1);
  }
  return lVar3;
}

