
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801afe60(undefined8 param_1,char *param_2,undefined8 param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined1 auStack_68 [32];
  undefined8 local_48;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  lVar3 = 0;
  while( true ) {
    if (*param_2 == '\0') {
      lVar1 = 0;
    }
    else {
      lVar1 = -1;
      do {
        lVar1 = lVar1 + 1;
      } while (param_2[lVar1] != '\0');
    }
    lVar1 = FUN_1801b0610(param_1,param_2,lVar3,lVar1);
    if (lVar1 == -1) break;
    uVar2 = FUN_18008d0b0(param_1,local_40,lVar3);
    FUN_1801927f0(param_3,uVar2);
    if (0xf < local_28) {
      operator_delete(local_40[0]);
    }
    lVar3 = lVar1 + 1;
  }
  uVar2 = FUN_18008d0b0(param_1,local_40,lVar3,0xffffffffffffffff);
  FUN_1801927f0(param_3,uVar2);
  if (0xf < local_28) {
    operator_delete(local_40[0]);
  }
  return;
}

