
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180103b40(undefined8 param_1,undefined4 param_2)

{
  undefined1 auStack_108 [32];
  undefined1 local_e8 [208];
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  FUN_180101f50(local_e8,200,&DAT_18021dae4,param_2);
  FUN_180103a80(param_1,local_e8);
  return;
}

