
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 * FUN_1801afbf0(undefined1 *param_1,undefined4 param_2)

{
  char *pcVar1;
  longlong lVar2;
  undefined1 auStack_58 [32];
  undefined4 local_38;
  undefined1 local_30 [24];
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  lVar2 = 0;
  local_38 = 0;
  pcVar1 = (char *)FUN_1801afa10(param_2,local_30);
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  if (*pcVar1 != '\0') {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (pcVar1[lVar2] != '\0');
  }
  FUN_180006300(param_1,pcVar1,lVar2);
  return param_1;
}

