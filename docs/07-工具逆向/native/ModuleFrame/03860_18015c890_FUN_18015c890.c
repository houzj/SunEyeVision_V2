
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18015c890(longlong param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined1 auStack_78 [32];
  undefined8 local_58;
  undefined8 *local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
  local_58 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_50 = param_2;
  puVar1 = (undefined8 *)
           FUN_18003ee80(param_2,local_48,*(undefined8 *)(param_1 + 0x10),0xffffffffffffffff);
  if (param_3 != puVar1) {
    if (7 < (ulonglong)param_3[3]) {
      operator_delete((void *)*param_3);
    }
    param_3[3] = 7;
    param_3[2] = 0;
    *(undefined2 *)param_3 = 0;
    FUN_18003ee10(param_3,puVar1);
  }
  if (7 < local_30) {
    operator_delete(local_48[0]);
  }
  if (7 < (ulonglong)param_2[3]) {
    operator_delete((void *)*param_2);
  }
  param_2[3] = 7;
  param_2[2] = 0;
  *(undefined2 *)param_2 = 0;
  return;
}

