
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 *
FUN_180153560(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined1 auStack_58 [32];
  undefined8 *local_38;
  undefined8 local_30;
  undefined8 *local_28;
  ulonglong local_20;
  
  local_30 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  *param_1 = spdlog::logger::vftable;
  param_1[4] = 0xf;
  param_1[3] = 0;
  *(undefined1 *)(param_1 + 1) = 0;
  local_38 = param_1;
  local_28 = param_2;
  FUN_18001f540();
  param_1[5] = 0;
  param_1[6] = 0;
  param_1[7] = 0;
  FUN_180153510(param_1 + 5,param_3,param_4);
  LOCK();
  *(undefined4 *)(param_1 + 8) = 2;
  UNLOCK();
  LOCK();
  *(undefined4 *)((longlong)param_1 + 0x44) = 6;
  UNLOCK();
  param_1[0xc] = 0;
  if (0xf < (ulonglong)param_2[3]) {
    operator_delete((void *)*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  return param_1;
}

