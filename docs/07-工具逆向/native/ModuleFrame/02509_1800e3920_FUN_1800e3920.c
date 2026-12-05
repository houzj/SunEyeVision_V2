
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 * FUN_1800e3920(undefined1 *param_1)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  char local_58 [64];
  ulonglong local_18;
  longlong lVar3;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  lVar2 = 0;
  local_68 = 0;
  sprintf_s(local_58,0x40,"%d");
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  if (local_58[0] != '\0') {
    lVar3 = -1;
    do {
      lVar2 = lVar3 + 1;
      lVar1 = lVar3 + 1;
      lVar3 = lVar2;
    } while (local_58[lVar1] != '\0');
  }
  FUN_180006300(param_1,local_58,lVar2);
  return param_1;
}

