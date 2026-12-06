
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18018c2d0(undefined8 param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  uint uVar4;
  ulonglong uVar6;
  undefined1 auStack_b8 [32];
  char *local_98;
  undefined8 local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  ulonglong uVar5;
  
  local_88 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if (param_2[2] == 0) {
    local_98 = "Missing name.";
    FUN_1801765a0(param_1,param_3,param_4,0);
  }
  else {
    uVar5 = 0;
    uVar6 = uVar5;
    if (param_2[2] != 0) {
      do {
        uVar1 = param_2[3];
        puVar2 = param_2;
        if (0xf < uVar1) {
          puVar2 = (undefined8 *)*param_2;
        }
        if (*(char *)(uVar6 + (longlong)puVar2) < 'a') {
LAB_18018c370:
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          if ('@' < *(char *)((longlong)puVar2 + uVar6)) {
            puVar2 = param_2;
            if (0xf < uVar1) {
              puVar2 = (undefined8 *)*param_2;
            }
            if (*(char *)((longlong)puVar2 + uVar6) < '[') goto LAB_18018c454;
          }
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          if ('/' < *(char *)((longlong)puVar2 + uVar6)) {
            puVar2 = param_2;
            if (0xf < uVar1) {
              puVar2 = (undefined8 *)*param_2;
            }
            if (*(char *)((longlong)puVar2 + uVar6) < ':') goto LAB_18018c454;
          }
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          if (*(char *)((longlong)puVar2 + uVar6) != '_') {
            uVar3 = FUN_18016e4c0(local_60,&DAT_18020ca24,param_2);
            local_98 = (char *)FUN_18001f730(&local_80,uVar3,"\" is not a valid identifier.");
            FUN_180176450(param_1,param_3,param_4,0);
            if (0xf < local_68) {
              operator_delete((void *)CONCAT71(uStack_7f,local_80));
            }
            local_68 = 0xf;
            local_70 = 0;
            local_80 = 0;
            if (0xf < local_48) {
              operator_delete(local_60[0]);
            }
          }
        }
        else {
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          if ('z' < *(char *)((longlong)puVar2 + uVar6)) goto LAB_18018c370;
        }
LAB_18018c454:
        uVar4 = (int)uVar5 + 1;
        uVar5 = (ulonglong)uVar4;
        uVar6 = uVar6 + 1;
      } while ((ulonglong)(longlong)(int)uVar4 < (ulonglong)param_2[2]);
    }
  }
  return;
}

