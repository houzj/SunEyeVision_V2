
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 * FUN_1801a42a0(undefined1 *param_1,char *param_2,longlong *param_3)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined8 local_50;
  undefined1 *local_48;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_50 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  lVar2 = 0;
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  local_58 = 1;
  local_48 = param_1;
  FUN_18001f5e0(param_1,"Can\'t ",6);
  if (*param_2 != '\0') {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (param_2[lVar2] != '\0');
  }
  FUN_18001f5e0(param_1,param_2,lVar2);
  FUN_18001f5e0(param_1," message of type \"",0x12);
  uVar1 = (**(code **)(*param_3 + 8))(param_3,local_40);
  FUN_18001f7a0(param_1,uVar1,0,0xffffffffffffffff);
  if (0xf < local_28) {
    operator_delete(local_40[0]);
  }
  FUN_18001f5e0(param_1,"\" because it is missing required fields: ",0x29);
  uVar1 = (**(code **)(*param_3 + 0x40))(param_3,local_40);
  FUN_18001f7a0(param_1,uVar1,0,0xffffffffffffffff);
  if (0xf < local_28) {
    operator_delete(local_40[0]);
  }
  return param_1;
}

