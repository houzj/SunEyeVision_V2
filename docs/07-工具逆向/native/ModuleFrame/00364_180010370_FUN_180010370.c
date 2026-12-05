
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_180010370(undefined8 *param_1,undefined4 param_2,undefined8 *param_3)

{
  undefined1 auStack_48 [32];
  undefined8 local_28;
  undefined8 *local_20;
  ulonglong local_18;
  
  local_28 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  *param_1 = CAbstractIOObject::vftable;
  *(undefined4 *)(param_1 + 1) = param_2;
  param_1[5] = 0xf;
  param_1[4] = 0;
  *(undefined1 *)(param_1 + 2) = 0;
  local_20 = param_3;
  FUN_180006470(param_1 + 2,param_3,0,0xffffffffffffffff);
  if (0xf < (ulonglong)param_3[3]) {
    operator_delete((void *)*param_3);
  }
  param_3[3] = 0xf;
  param_3[2] = 0;
  *(undefined1 *)param_3 = 0;
  return param_1;
}

