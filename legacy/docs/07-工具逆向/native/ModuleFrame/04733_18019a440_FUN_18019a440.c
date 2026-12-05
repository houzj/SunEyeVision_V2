
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_18019a440(longlong param_1,longlong param_2,longlong param_3,int param_4,
                      longlong param_5)

{
  undefined4 uVar1;
  int iVar2;
  undefined1 uVar3;
  undefined8 uVar4;
  uint uVar5;
  bool bVar6;
  undefined1 auStack_a8 [32];
  longlong local_88;
  undefined1 local_78 [4];
  uint local_74;
  undefined8 local_70;
  undefined1 local_68 [56];
  ulonglong local_30;
  
  local_70 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  local_74 = 0;
  bVar6 = *(int *)(param_3 + 0x40) != 3;
  if (bVar6) {
    local_78[0] = 0;
    uVar4 = FUN_180193b80(local_68,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                          ,0x8bf);
    local_74 = 1;
    uVar4 = FUN_180193d70(uVar4,"CHECK failed: field->is_repeated(): ");
    FUN_180193ca0(local_78,uVar4);
  }
  uVar5 = (uint)bVar6;
  if (bVar6) {
    uVar5 = 0;
    FUN_180193c40(local_68);
  }
  if ((*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != param_4) &&
     ((*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 8 || (param_4 != 1)))) {
    local_78[0] = 0;
    uVar4 = FUN_180193b80(local_68,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                          ,0x8c2);
    uVar5 = uVar5 | 2;
    local_74 = uVar5;
    uVar4 = FUN_180193d70(uVar4,
                          "CHECK failed: field->cpp_type() == cpp_type || (field->cpp_type() == FieldDescriptor::CPPTYPE_ENUM && cpp_type == FieldDescriptor::CPPTYPE_INT32): "
                         );
    uVar4 = FUN_180193d70(uVar4,"The type parameter T in RepeatedFieldRef<T> API doesn\'t match ");
    uVar4 = FUN_180193d70(uVar4,"the actual field type (for enums T should be the generated enum ");
    uVar4 = FUN_180193d70(uVar4,"type or int32).");
    FUN_180193ca0(local_78,uVar4);
  }
  if ((uVar5 & 2) != 0) {
    uVar5 = uVar5 & 0xfffffffd;
    FUN_180193c40(local_68);
  }
  if (param_5 != 0) {
    if (param_5 != *(longlong *)(param_3 + 0x68)) {
      local_78[0] = 0;
      uVar4 = FUN_180193b80(local_68,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x8c7);
      uVar5 = uVar5 | 4;
      local_74 = uVar5;
      uVar4 = FUN_180193d70(uVar4,"CHECK failed: (message_type) == (field->message_type()): ");
      FUN_180193ca0(local_78,uVar4);
    }
    if ((uVar5 & 4) != 0) {
      FUN_180193c40(local_68);
    }
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    param_2 = *(int *)(*(longlong *)(param_1 + 0x20) +
                      (longlong)
                      (int)((param_3 - *(longlong *)(*(longlong *)(param_3 + 0x50) + 0x30)) / 0x90)
                      * 4) + param_2;
  }
  else {
    uVar5 = *(uint *)(param_3 + 0x3c);
    uVar1 = *(undefined4 *)(param_3 + 0x38);
    iVar2 = *(int *)(param_1 + 0x34);
    uVar3 = FUN_180191e80(param_3);
    local_88 = param_3;
    param_2 = FUN_1801df910(iVar2 + param_2,uVar1,uVar5 & 0xff,uVar3);
  }
  return param_2;
}

