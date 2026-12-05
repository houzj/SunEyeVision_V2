
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180602d20(undefined8 param_1,char *param_2,int param_3)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  char acStack_18 [8];
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  if (param_2 != (char *)0x0) {
    lVar1 = -(longlong)param_2;
    acStack_18[0] = '\0';
    acStack_18[1] = '\0';
    acStack_18[2] = '\0';
    acStack_18[3] = '\0';
    acStack_18[4] = '\0';
    acStack_18[5] = '\0';
    acStack_18[6] = '\0';
    acStack_18[7] = 0;
    lVar4 = -(longlong)param_2;
    do {
      if ((longlong)param_3 <= lVar4 + (longlong)param_2) break;
      if (*param_2 == '-') {
        atoi(acStack_18);
        FUN_180745b60(uStack_10 ^ (ulonglong)auStack_48);
        return;
      }
      param_2[(longlong)(acStack_18 + lVar1)] = *param_2;
      param_2 = param_2 + 1;
    } while (lVar4 + (longlong)param_2 < 7);
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_28 = 0x189;
      FUN_18057a4b0(uVar3,4,&UNK_1807dde68,&UNK_1807dde98);
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_48);
  return;
}

