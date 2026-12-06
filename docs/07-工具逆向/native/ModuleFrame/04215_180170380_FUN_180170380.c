
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180170380(undefined4 *param_1,undefined4 *param_2,char *param_3,undefined8 param_4)

{
  undefined4 *puVar1;
  longlong lVar2;
  undefined1 auStack_88 [32];
  undefined1 *local_68;
  longlong local_60;
  undefined1 local_58 [32];
  ulonglong local_38;
  
  if (param_1 != param_2) {
    local_38 = DAT_1802a6230 ^ (ulonglong)auStack_88;
    puVar1 = param_1;
    do {
      if (puVar1 != param_1) {
        if (*param_3 != '\0') {
          lVar2 = -1;
          do {
            lVar2 = lVar2 + 1;
          } while (param_3[lVar2] != '\0');
        }
        FUN_18001f5e0(param_4,param_3);
      }
      local_68 = local_58;
      local_60 = FUN_1801af620(*puVar1,local_58);
      local_60 = local_60 + (-0x10 - (longlong)&local_68);
      FUN_1801aff70(param_4,&local_68);
      puVar1 = puVar1 + 1;
    } while (puVar1 != param_2);
  }
  return;
}

