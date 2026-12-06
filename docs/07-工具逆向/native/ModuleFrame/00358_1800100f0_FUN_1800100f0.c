
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800100f0(longlong param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  undefined1 auStack_58 [48];
  undefined8 local_28;
  undefined8 *local_20;
  ulonglong local_18;
  
  local_28 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  local_20 = param_2;
  FUN_18000fb90();
  uVar1 = FUN_18000de60(*(longlong *)(param_1 + 0x10) + 0x28);
  FUN_180006470(uVar1,param_2,0,0xffffffffffffffff);
  if (0xf < (ulonglong)param_2[3]) {
    operator_delete((void *)*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  return 0;
}

