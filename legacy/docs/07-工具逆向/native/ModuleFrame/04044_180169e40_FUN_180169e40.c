
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180169e40(undefined8 param_1,undefined8 param_2)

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
  FUN_180006300(&local_30,&DAT_18021cf35,0);
  FUN_1801a3010(param_1,&local_30,param_2);
  if (0xf < local_18) {
    operator_delete((void *)CONCAT71(uStack_2f,local_30));
  }
  return;
}

