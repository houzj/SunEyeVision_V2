
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 * FUN_1801944d0(undefined1 *param_1,int param_2)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_d8 [32];
  int local_b8;
  int local_b0;
  undefined4 local_a8;
  char local_98 [127];
  undefined1 local_19;
  ulonglong local_18;
  longlong lVar3;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  lVar2 = 0;
  local_a8 = 0;
  local_b0 = param_2 % 1000;
  local_b8 = (param_2 / 1000) % 1000;
  _snprintf(local_98,0x80,"%d.%d.%d");
  local_19 = 0;
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  if (local_98[0] != '\0') {
    lVar3 = -1;
    do {
      lVar2 = lVar3 + 1;
      lVar1 = lVar3 + 1;
      lVar3 = lVar2;
    } while (local_98[lVar1] != '\0');
  }
  FUN_180006300(param_1,local_98,lVar2);
  return param_1;
}

