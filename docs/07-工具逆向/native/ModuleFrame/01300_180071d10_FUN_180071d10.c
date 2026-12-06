
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong * FUN_180071d10(uint *param_1,ulonglong *param_2,undefined8 param_3)

{
  char cVar1;
  undefined1 auStack_58 [32];
  undefined8 local_38;
  undefined8 local_30;
  undefined8 local_28;
  ulonglong local_20;
  
  local_38 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  *param_2 = *(ulonglong *)(param_1 + 2) & 0xffffffffffff;
  if (*param_2 != (ulonglong)*param_1 * 0x20 + (*(ulonglong *)(param_1 + 2) & 0xffffffffffff)) {
    do {
      local_30 = 0;
      local_28 = 0x1f6000000000000;
      cVar1 = FUN_180075450(*param_2,&local_30);
      if ((cVar1 == '\0') && (cVar1 = FUN_180073200(param_3,*param_2), cVar1 != '\0')) {
        return param_2;
      }
      *param_2 = *param_2 + 0x20;
    } while (*param_2 != (ulonglong)*param_1 * 0x20 + (*(ulonglong *)(param_1 + 2) & 0xffffffffffff)
            );
  }
  return param_2;
}

