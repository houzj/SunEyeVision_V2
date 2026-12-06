
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_180193ce0(longlong param_1)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_b8 [32];
  char local_98 [127];
  undefined1 local_19;
  ulonglong local_18;
  longlong lVar3;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  _snprintf(local_98,0x80,"%d");
  local_19 = 0;
  if (local_98[0] == '\0') {
    lVar2 = 0;
  }
  else {
    lVar3 = -1;
    do {
      lVar2 = lVar3 + 1;
      lVar1 = lVar3 + 1;
      lVar3 = lVar2;
    } while (local_98[lVar1] != '\0');
  }
  FUN_18001f5e0(param_1 + 0x18,local_98,lVar2);
  return param_1;
}

