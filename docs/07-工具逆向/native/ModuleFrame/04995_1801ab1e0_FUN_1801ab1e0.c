
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_1801ab1e0(longlong param_1,undefined8 *param_2,ulonglong param_3,longlong param_4)

{
  undefined8 uVar1;
  undefined1 auStack_68 [32];
  undefined1 local_48;
  longlong local_38;
  longlong local_30 [2];
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  local_48 = DAT_1802b164c;
  *(undefined8 *)(param_4 + 0x18) = 0;
  local_38 = param_4;
  FUN_1801a7e30(*(undefined8 *)(*(longlong *)(param_1 + 0x20) + param_3 * 8),local_30,0,&local_38);
  uVar1 = *(undefined8 *)(local_30[0] + 0x20);
  param_2[1] = param_1;
  param_2[2] = param_3 & 0xfffffffffffffffe;
  param_2[3] = local_30[0];
  *param_2 = uVar1;
  return param_2;
}

