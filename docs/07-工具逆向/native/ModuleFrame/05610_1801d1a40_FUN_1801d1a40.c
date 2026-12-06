
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d1a40(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  char cVar2;
  undefined8 uVar3;
  longlong lVar4;
  char *pcVar5;
  undefined1 auStack_88 [32];
  undefined8 local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_68 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  if (*(int *)(param_1 + 0x28) == 3) {
    if (1 < *(ulonglong *)(param_1 + 0x40)) {
      uVar1 = *(ulonglong *)(param_1 + 0x48);
      if (uVar1 < 0x10) {
        pcVar5 = (char *)(param_1 + 0x30);
      }
      else {
        pcVar5 = *(char **)(param_1 + 0x30);
      }
      if (*pcVar5 == '0') {
        if (uVar1 < 0x10) {
          lVar4 = param_1 + 0x30;
        }
        else {
          lVar4 = *(longlong *)(param_1 + 0x30);
        }
        if (*(char *)(lVar4 + 1) != 'x') {
          if (uVar1 < 0x10) {
            lVar4 = param_1 + 0x30;
          }
          else {
            lVar4 = *(longlong *)(param_1 + 0x30);
          }
          if (*(char *)(lVar4 + 1) != 'X') goto LAB_1801d1b04;
        }
LAB_1801d1b4f:
        uVar3 = FUN_18016e4c0(&local_60,"Expect a decimal number, got: ",param_1 + 0x30);
        FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar3)
        ;
        goto LAB_1801d1a98;
      }
LAB_1801d1b04:
      if (1 < *(ulonglong *)(param_1 + 0x40)) {
        uVar1 = *(ulonglong *)(param_1 + 0x48);
        if (uVar1 < 0x10) {
          pcVar5 = (char *)(param_1 + 0x30);
        }
        else {
          pcVar5 = *(char **)(param_1 + 0x30);
        }
        if (*pcVar5 == '0') {
          if (uVar1 < 0x10) {
            lVar4 = param_1 + 0x30;
          }
          else {
            lVar4 = *(longlong *)(param_1 + 0x30);
          }
          if ('/' < *(char *)(lVar4 + 1)) {
            if (uVar1 < 0x10) {
              lVar4 = param_1 + 0x30;
            }
            else {
              lVar4 = *(longlong *)(param_1 + 0x30);
            }
            if (*(char *)(lVar4 + 1) < '8') goto LAB_1801d1b4f;
          }
        }
      }
    }
    cVar2 = FUN_1801d8790(param_1 + 0x30,param_3,param_2);
    if (cVar2 != '\0') {
      FUN_1801d8080(param_1 + 0x28);
      return 1;
    }
    uVar3 = FUN_18016e4c0(local_40,"Integer out of range (",param_1 + 0x30);
    uVar3 = FUN_18001f730(&local_60,uVar3,&DAT_18020ca90);
    FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar3);
    if (0xf < local_48) {
      operator_delete((void *)CONCAT71(uStack_5f,local_60));
    }
    local_48 = 0xf;
    local_50 = 0;
    local_60 = 0;
    if (0xf < local_28) {
      operator_delete(local_40[0]);
      return 0;
    }
  }
  else {
    uVar3 = FUN_18016e4c0(&local_60,"Expected integer, got: ",param_1 + 0x30);
    FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar3);
LAB_1801d1a98:
    if (0xf < local_48) {
      operator_delete((void *)CONCAT71(uStack_5f,local_60));
    }
  }
  return 0;
}

