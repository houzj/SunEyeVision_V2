
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801a4090(int param_1,int param_2,int param_3,longlong *param_4)

{
  undefined8 uVar1;
  undefined8 uVar2;
  uint uVar3;
  undefined1 auStack_a8 [32];
  undefined1 local_88 [4];
  uint local_84;
  undefined8 local_80;
  void *local_78 [3];
  ulonglong local_60;
  undefined1 local_58 [56];
  ulonglong local_20;
  
  local_80 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  uVar3 = 0;
  local_84 = 0;
  if (param_1 != param_2) {
    local_88[0] = 0;
    uVar1 = (**(code **)(*param_4 + 8))(param_4,local_78);
    local_84 = 1;
    uVar2 = FUN_180193b80(local_58,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message_lite.cc",
                          0x41);
    uVar3 = 3;
    local_84 = 3;
    uVar2 = FUN_180193d70(uVar2,
                          "CHECK failed: (byte_size_before_serialization) == (byte_size_after_serialization): "
                         );
    uVar1 = FUN_180193cb0(uVar2,uVar1);
    uVar1 = FUN_180193d70(uVar1," was modified concurrently during serialization.");
    FUN_180193ca0(local_88,uVar1);
  }
  if ((uVar3 & 2) != 0) {
    uVar3 = uVar3 & 0xfffffffd;
    local_84 = uVar3;
    FUN_180193c40(local_58);
  }
  if (((uVar3 & 1) != 0) && (uVar3 = uVar3 & 0xfffffffe, 0xf < local_60)) {
    operator_delete(local_78[0]);
  }
  if (param_3 != param_1) {
    local_88[0] = 0;
    uVar1 = (**(code **)(*param_4 + 8))(param_4,local_78);
    local_84 = uVar3 | 4;
    uVar2 = FUN_180193b80(local_58,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message_lite.cc");
    uVar3 = uVar3 | 0xc;
    local_84 = uVar3;
    uVar2 = FUN_180193d70(uVar2,
                          "CHECK failed: (bytes_produced_by_serialization) == (byte_size_before_serialization): "
                         );
    uVar2 = FUN_180193d70(uVar2,
                          "Byte size calculation and serialization were inconsistent.  This may indicate a bug in protocol buffers or it may be caused by concurrent modification of "
                         );
    uVar1 = FUN_180193cb0(uVar2,uVar1);
    uVar1 = FUN_180193d70(uVar1,&DAT_18021dc78);
    FUN_180193ca0(local_88,uVar1);
  }
  if ((uVar3 & 8) != 0) {
    uVar3 = uVar3 & 0xfffffff7;
    local_84 = uVar3;
    FUN_180193c40(local_58);
  }
  if (((uVar3 & 4) != 0) && (0xf < local_60)) {
    operator_delete(local_78[0]);
  }
  local_88[0] = 0;
  uVar1 = FUN_180193b80(local_58,3,
                        "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message_lite.cc",0x48
                       );
  uVar1 = FUN_180193d70(uVar1,"This shouldn\'t be called if all the sizes are equal.");
  FUN_180193ca0(local_88,uVar1);
  FUN_180193c40(local_58);
  return;
}

