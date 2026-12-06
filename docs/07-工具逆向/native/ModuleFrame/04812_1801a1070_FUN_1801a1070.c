
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1801a1070(undefined4 param_1,longlong param_2,longlong *param_3,longlong param_4)

{
  longlong *plVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  undefined1 auStack_98 [32];
  undefined1 local_78 [8];
  undefined8 local_70;
  undefined1 local_68 [56];
  ulonglong local_30;
  
  local_70 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  plVar1 = (longlong *)(**(code **)(*param_3 + 0xa8))(param_3);
  if (param_2 == 0) {
    uVar2 = (**(code **)(*plVar1 + 0x10))(plVar1,param_3);
    uVar3 = FUN_1801a2c40(param_4,param_1,uVar2);
  }
  else if ((*(int *)(param_2 + 0x40) == 3) || (*(int *)(param_2 + 0x3c) != 0xb)) {
    local_78[0] = 0;
    uVar2 = FUN_180193b80(local_68,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\wire_format.cc",
                          0x1c7);
    uVar2 = FUN_180193d70(uVar2,"Extensions of MessageSets must be optional messages.");
    FUN_180193ca0(local_78,uVar2);
    uVar3 = FUN_180193c40(local_68);
    uVar3 = uVar3 & 0xffffffffffffff00;
  }
  else {
    uVar2 = (**(code **)(*plVar1 + 0x130))(plVar1,param_3,param_2,*(undefined8 *)(param_4 + 0x48));
    uVar3 = FUN_1801a1690(param_4,uVar2);
  }
  return uVar3;
}

