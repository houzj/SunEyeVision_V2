
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801680f0(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  undefined1 auStack_58 [32];
  undefined8 local_38;
  undefined1 local_30;
  undefined7 uStack_2f;
  undefined8 local_20;
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  local_18 = 0xf;
  local_20 = 0;
  local_30 = 0;
  FUN_180006470(&local_30,param_3,0,0xffffffffffffffff);
  (**(code **)(*param_1 + 0x30))(param_1,param_2,&local_30);
  if (0xf < local_18) {
    operator_delete((void *)CONCAT71(uStack_2f,local_30));
  }
  return;
}

