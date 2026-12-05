
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 *
FUN_180152e00(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined1 auStack_68 [32];
  undefined8 *local_48;
  undefined8 local_40;
  undefined8 *local_38;
  ulonglong local_30;
  
  local_40 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  *param_1 = spdlog::logger::vftable;
  param_1[4] = 0xf;
  param_1[3] = 0;
  *(undefined1 *)(param_1 + 1) = 0;
  local_48 = param_1;
  local_38 = param_2;
  FUN_18001f540();
  param_1[5] = 0;
  param_1[6] = 0;
  param_1[7] = 0;
  FUN_180152db0(param_1 + 5,param_3,param_4);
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

