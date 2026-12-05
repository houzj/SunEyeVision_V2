
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801aeb00(char *param_1,char *param_2,undefined8 *param_3)

{
  char cVar1;
  char *pcVar2;
  longlong lVar3;
  undefined8 uVar4;
  char *pcVar5;
  char *pcVar6;
  longlong lVar7;
  undefined1 auStack_78 [32];
  undefined8 local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  cVar1 = *param_2;
  if (cVar1 != '\0') {
    if (param_2[1] == '\0') {
      pcVar5 = param_1;
      if (0xf < *(ulonglong *)(param_1 + 0x18)) {
        pcVar5 = *(char **)param_1;
      }
      lVar7 = *(longlong *)(param_1 + 0x10);
      pcVar2 = pcVar5;
      do {
        while( true ) {
          if (pcVar2 == pcVar5 + lVar7) {
            return;
          }
          pcVar6 = pcVar2;
          if (*pcVar2 != cVar1) break;
          pcVar2 = pcVar2 + 1;
        }
        do {
          pcVar6 = pcVar6 + 1;
          if (pcVar6 == pcVar5 + lVar7) break;
        } while (*pcVar6 != cVar1);
        local_38 = 0xf;
        local_40 = 0;
        local_50 = 0;
        FUN_180006300(&local_50,pcVar2,(longlong)pcVar6 - (longlong)pcVar2);
        FUN_1801927f0(*param_3,&local_50);
        pcVar2 = pcVar6;
        if (0xf < local_38) {
          operator_delete((void *)CONCAT71(uStack_4f,local_50));
        }
      } while( true );
    }
    lVar7 = -1;
    do {
      lVar7 = lVar7 + 1;
    } while (param_2[lVar7] != '\0');
  }
  lVar7 = FUN_1801b0560(param_1,param_2,0);
  while( true ) {
    if (lVar7 == -1) {
      return;
    }
    if (*param_2 == '\0') {
      lVar3 = 0;
    }
    else {
      lVar3 = -1;
      do {
        lVar3 = lVar3 + 1;
      } while (param_2[lVar3] != '\0');
    }
    lVar3 = FUN_1801b0610(param_1,param_2,lVar7,lVar3);
    if (lVar3 == -1) break;
    uVar4 = FUN_18008d0b0(param_1,&local_50,lVar7);
    FUN_1801927f0(*param_3,uVar4);
    if (0xf < local_38) {
      operator_delete((void *)CONCAT71(uStack_4f,local_50));
    }
    if (*param_2 != '\0') {
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (param_2[lVar7] != '\0');
    }
    lVar7 = FUN_1801b0560(param_1,param_2,lVar3);
  }
  uVar4 = FUN_18008d0b0(param_1,&local_50,lVar7,0xffffffffffffffff);
  FUN_1801927f0(*param_3,uVar4);
  if (local_38 < 0x10) {
    return;
  }
  operator_delete((void *)CONCAT71(uStack_4f,local_50));
  return;
}

