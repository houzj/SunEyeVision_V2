
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18016aea0(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  longlong *plVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined1 auStack_b8 [32];
  undefined1 local_98 [4];
  undefined4 local_94;
  undefined8 local_90;
  undefined1 local_88 [16];
  undefined1 local_78 [16];
  undefined1 local_68 [56];
  ulonglong local_30;
  
  local_90 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  local_94 = 0;
  plVar2 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,local_78);
  lVar1 = *plVar2;
  plVar2 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,local_88);
  if (*plVar2 != lVar1) {
    local_98[0] = 0;
    uVar3 = FUN_180193b80(local_68,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message.cc",0x43);
    local_94 = 1;
    plVar2 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,local_88);
    uVar5 = *(undefined8 *)(*plVar2 + 8);
    uVar4 = *(undefined8 *)(lVar1 + 8);
    uVar3 = FUN_180193d70(uVar3,"CHECK failed: (from.GetDescriptor()) == (descriptor): ");
    uVar3 = FUN_180193d70(uVar3,": Tried to merge from a message with a different type.  to: ");
    uVar4 = FUN_180193cb0(uVar3,uVar4);
    uVar4 = FUN_180193d70(uVar4,", from: ");
    uVar5 = FUN_180193cb0(uVar4,uVar5);
    FUN_180193ca0(local_98,uVar5);
    FUN_180193c40(local_68);
  }
  FUN_1801a3460(param_2,param_1);
  return;
}

