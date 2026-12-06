
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 *
FUN_18015a770(undefined8 *param_1,undefined8 *param_2,undefined4 param_3,undefined8 *param_4)

{
  undefined1 auStack_78 [32];
  undefined8 *local_58;
  undefined8 local_50;
  undefined8 *local_48;
  undefined8 *local_40;
  ulonglong local_38;
  
  local_50 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  *param_1 = spdlog::pattern_formatter::vftable;
  param_1[4] = 0xf;
  param_1[3] = 0;
  *(undefined1 *)(param_1 + 1) = 0;
  local_58 = param_1;
  local_48 = param_2;
  local_40 = param_4;
  FUN_18001f540(param_1 + 1);
  param_1[8] = 0xf;
  param_1[7] = 0;
  *(undefined1 *)(param_1 + 5) = 0;
  FUN_18001f540(param_1 + 5,param_4);
  *(undefined4 *)(param_1 + 9) = param_3;
  param_1[0xe] = 0;
  param_1[0xf] = 0;
  param_1[0x10] = 0;
  param_1[0x11] = 0;
  *(undefined8 *)((longlong)param_1 + 0x4c) = 0;
  *(undefined8 *)((longlong)param_1 + 0x54) = 0;
  *(undefined8 *)((longlong)param_1 + 0x5c) = 0;
  *(undefined8 *)((longlong)param_1 + 100) = 0;
  *(undefined4 *)((longlong)param_1 + 0x6c) = 0;
  FUN_18015a360(param_1,param_1 + 1);
  if (0xf < (ulonglong)param_2[3]) {
    operator_delete((void *)*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  if (0xf < (ulonglong)param_4[3]) {
    operator_delete((void *)*param_4);
  }
  param_4[3] = 0xf;
  param_4[2] = 0;
  *(undefined1 *)param_4 = 0;
  return param_1;
}

