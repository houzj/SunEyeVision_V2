
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180168360(undefined8 *param_1,undefined8 *param_2,char *param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined1 auStack_78 [32];
  undefined8 *local_58;
  undefined8 local_50;
  ulonglong local_28;
  
  if (param_1 != param_2) {
    local_28 = DAT_1802a6230 ^ (ulonglong)auStack_78;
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
      local_58 = puVar1;
      if (0xf < (ulonglong)puVar1[3]) {
        local_58 = (undefined8 *)*puVar1;
      }
      local_50 = puVar1[2];
      FUN_1801aff70(param_4,&local_58);
      puVar1 = puVar1 + 4;
    } while (puVar1 != param_2);
  }
  return;
}

