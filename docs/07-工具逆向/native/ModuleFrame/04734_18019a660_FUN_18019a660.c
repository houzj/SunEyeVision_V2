
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18019a660(longlong param_1,longlong param_2,undefined8 param_3,longlong param_4)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined1 auStack_a8 [32];
  undefined1 local_88 [8];
  undefined8 local_80;
  undefined1 local_78 [56];
  ulonglong local_40;
  
  local_80 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  local_88[0] = 0;
  uVar1 = FUN_180193b80(local_78,3,
                        "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                        ,0x81);
  uVar5 = *(undefined8 *)(param_4 + 8);
  uVar4 = *(undefined8 *)(*(longlong *)(param_2 + 0x70) + 8);
  uVar3 = *(undefined8 *)(param_2 + 8);
  uVar2 = *(undefined8 *)(param_1 + 8);
  uVar1 = FUN_180193d70(uVar1,
                        "Protocol Buffer reflection usage error:\n  Method      : google::protobuf::Reflection::"
                       );
  uVar1 = FUN_180193d70(uVar1,param_3);
  uVar1 = FUN_180193d70(uVar1,"\n  Message type: ");
  uVar2 = FUN_180193cb0(uVar1,uVar2);
  uVar2 = FUN_180193d70(uVar2,"\n  Field       : ");
  uVar3 = FUN_180193cb0(uVar2,uVar3);
  uVar3 = FUN_180193d70(uVar3,
                        "\n  Problem     : Enum value did not match field type:\n    Expected  : ");
  uVar4 = FUN_180193cb0(uVar3,uVar4);
  uVar4 = FUN_180193d70(uVar4,"\n    Actual    : ");
  uVar5 = FUN_180193cb0(uVar4,uVar5);
  FUN_180193ca0(local_88,uVar5);
  FUN_180193c40(local_78);
  return;
}

