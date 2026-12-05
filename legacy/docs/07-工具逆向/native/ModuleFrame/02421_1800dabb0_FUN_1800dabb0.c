
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800dabb0(undefined8 param_1,undefined8 *param_2,char param_3)

{
  undefined8 *puVar1;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  undefined8 local_20;
  undefined8 *local_18;
  ulonglong local_10;
  
  local_20 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  local_28 = 0;
  local_18 = param_2;
  if (param_3 == '\0') {
    puVar1 = param_2;
    if (7 < (ulonglong)param_2[3]) {
      puVar1 = (undefined8 *)*param_2;
    }
    FUN_1800797a0(param_1,param_1,puVar1);
  }
  else {
    puVar1 = param_2;
    if (7 < (ulonglong)param_2[3]) {
      puVar1 = (undefined8 *)*param_2;
    }
    FUN_1800797d0(param_1,param_1,puVar1);
  }
  if (7 < (ulonglong)param_2[3]) {
    operator_delete((void *)*param_2);
  }
  param_2[3] = 7;
  param_2[2] = 0;
  *(undefined2 *)param_2 = 0;
  return param_1;
}

