
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180177f00(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined8 *local_58;
  undefined8 local_48;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  uVar1 = FUN_180108270(local_40,param_3[1],".dummy");
  local_58 = param_3;
  FUN_18016f680(param_1,uVar1,*param_3,param_2);
  if (0xf < local_28) {
    operator_delete(local_40[0]);
  }
  return;
}

