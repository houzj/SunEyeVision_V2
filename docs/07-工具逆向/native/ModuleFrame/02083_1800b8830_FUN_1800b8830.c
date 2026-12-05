
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800b8830(longlong param_1,undefined4 param_2,undefined4 param_3,undefined8 *param_4,
                  undefined8 *param_5,undefined8 *param_6)

{
  undefined1 auStack_68 [32];
  undefined8 local_48;
  undefined8 *local_40;
  undefined8 *local_38;
  undefined8 *local_30;
  ulonglong local_28;
  
  local_48 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  local_38 = param_5;
  local_30 = param_6;
  *(undefined4 *)(param_1 + 0x28) = param_2;
  *(undefined4 *)(param_1 + 0x2c) = param_3;
  local_40 = param_4;
  if ((undefined8 *)(param_1 + 0xa8) != param_5) {
    FUN_180006470((undefined8 *)(param_1 + 0xa8),param_5,0,0xffffffffffffffff);
  }
  if ((undefined8 *)(param_1 + 0x88) != param_4) {
    FUN_180006470((undefined8 *)(param_1 + 0x88),param_4,0,0xffffffffffffffff);
  }
  if ((undefined8 *)(param_1 + 200) != param_6) {
    FUN_180006470((undefined8 *)(param_1 + 200),param_6,0,0xffffffffffffffff);
  }
  if (0xf < (ulonglong)param_4[3]) {
    operator_delete((void *)*param_4);
  }
  param_4[3] = 0xf;
  param_4[2] = 0;
  *(undefined1 *)param_4 = 0;
  if (0xf < (ulonglong)param_5[3]) {
    operator_delete((void *)*param_5);
  }
  param_5[3] = 0xf;
  param_5[2] = 0;
  *(undefined1 *)param_5 = 0;
  if (0xf < (ulonglong)param_6[3]) {
    operator_delete((void *)*param_6);
  }
  param_6[3] = 0xf;
  param_6[2] = 0;
  *(undefined1 *)param_6 = 0;
  return;
}

