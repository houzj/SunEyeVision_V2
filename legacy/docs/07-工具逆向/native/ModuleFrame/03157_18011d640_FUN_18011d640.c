
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_18011d640(undefined8 *param_1,undefined8 param_2,undefined4 param_3,undefined4 param_4,
             undefined8 *param_5,undefined8 *param_6,undefined8 *param_7)

{
  undefined4 uVar1;
  undefined1 auStack_108 [32];
  undefined1 *local_e8;
  undefined1 *local_e0;
  undefined1 local_d8 [16];
  undefined8 local_c8;
  undefined8 local_c0;
  undefined1 local_b8 [16];
  undefined8 local_a8;
  undefined8 local_a0;
  undefined1 local_98 [16];
  undefined8 local_88;
  undefined8 local_80;
  undefined8 local_78;
  undefined8 *local_70;
  undefined8 *local_68;
  undefined8 *local_60;
  ulonglong local_58;
  
  local_78 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  local_68 = param_5;
  local_60 = param_6;
  local_70 = param_7;
  local_80 = 0xf;
  local_88 = 0;
  local_98[0] = 0;
  FUN_18001f540(local_98,param_7);
  local_a0 = 0xf;
  local_a8 = 0;
  local_b8[0] = 0;
  FUN_18001f540(local_b8,param_6);
  local_c0 = 0xf;
  local_c8 = 0;
  local_d8[0] = 0;
  FUN_18001f540(local_d8,param_5);
  local_e0 = local_98;
  local_e8 = local_b8;
  uVar1 = (*(code *)*param_1)(param_2,param_3,param_4,local_d8);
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
  if (0xf < (ulonglong)param_7[3]) {
    operator_delete((void *)*param_7);
  }
  param_7[3] = 0xf;
  param_7[2] = 0;
  *(undefined1 *)param_7 = 0;
  return uVar1;
}

