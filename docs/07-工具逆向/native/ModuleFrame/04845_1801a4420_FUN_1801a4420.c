
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801a4420(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 auStack_98 [32];
  undefined1 local_78 [8];
  undefined8 local_70;
  void *local_68 [3];
  ulonglong local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_70 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  cVar1 = (**(code **)(*param_2 + 0x50))(param_2,param_1);
  if (cVar1 != '\0') {
    cVar1 = (**(code **)(*param_2 + 0x38))(param_2);
    if (cVar1 != '\0') {
      return 1;
    }
    local_78[0] = 0;
    uVar2 = FUN_1801a42a0(local_68,"parse",param_2);
    uVar3 = FUN_180193b80(local_48,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\message_lite.cc");
    uVar2 = FUN_180193cb0(uVar3,uVar2);
    FUN_180193ca0(local_78,uVar2);
    FUN_180193c40(local_48);
    if (0xf < local_50) {
      operator_delete(local_68[0]);
    }
  }
  return 0;
}

