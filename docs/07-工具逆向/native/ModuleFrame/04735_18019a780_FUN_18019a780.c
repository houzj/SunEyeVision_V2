
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18019a780(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 auStack_98 [32];
  undefined1 local_78 [8];
  undefined8 local_70;
  undefined1 local_68 [56];
  ulonglong local_30;
  
  local_70 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_78[0] = 0;
  uVar1 = FUN_180193b80(local_68,3,
                        "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                        ,0x5a);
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
  uVar3 = FUN_180193d70(uVar3,"\n  Problem     : ");
  uVar3 = FUN_180193d70(uVar3,param_4);
  FUN_180193ca0(local_78,uVar3);
  FUN_180193c40(local_68);
  return;
}

