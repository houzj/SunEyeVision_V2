
undefined8 FUN_18000e350(undefined8 param_1,undefined8 param_2,longlong *param_3,int *param_4)

{
  int iVar1;
  char cVar2;
  ulonglong *puVar3;
  int iVar4;
  char *pcVar5;
  int iVar6;
  ulonglong local_18;
  int local_10 [2];
  
  iVar4 = 0;
  local_18 = local_18 & 0xffffffff00000000;
  if ((int)param_3[1] - (int)*param_3 < 8) {
    cVar2 = FUN_1801a62b0(param_3,&local_18);
    if (cVar2 == '\0') {
      return 0;
    }
  }
  else {
    local_18 = *(ulonglong *)*param_3;
    *param_3 = (longlong)((ulonglong *)*param_3 + 1);
  }
  if (*param_4 == param_4[1]) {
    FUN_18000efb0(param_4,param_4[1] + 1);
  }
  *(ulonglong *)(*(longlong *)(param_4 + 2) + ((longlong)*param_4 * 2 + 2) * 4) = local_18;
  *param_4 = *param_4 + 1;
  local_10[0] = (int)param_3[1] - (int)*param_3;
  iVar6 = *param_4;
  if (0 < local_10[0]) {
    pcVar5 = (char *)*param_3;
    local_10[0] = local_10[0] / 9;
    local_18 = CONCAT44(local_18._4_4_,param_4[1] - iVar6);
    puVar3 = (ulonglong *)local_10;
    if (param_4[1] - iVar6 <= local_10[0]) {
      puVar3 = &local_18;
    }
    iVar1 = (int)*puVar3;
    if (3 < iVar1) {
      do {
        if ((*pcVar5 != '9') || ((ulonglong *)(pcVar5 + 1) == (ulonglong *)0x0)) goto LAB_18000e537;
        local_18 = *(ulonglong *)(pcVar5 + 1);
        *(ulonglong *)(*(longlong *)(param_4 + 2) + ((longlong)iVar6 * 2 + 2) * 4) = local_18;
        *param_4 = *param_4 + 1;
        if ((pcVar5[9] != '9') || ((ulonglong *)(pcVar5 + 10) == (ulonglong *)0x0)) {
          iVar4 = iVar4 + 1;
          goto LAB_18000e537;
        }
        local_18 = *(ulonglong *)(pcVar5 + 10);
        *(ulonglong *)(*(longlong *)(param_4 + 2) + ((longlong)*param_4 * 2 + 2) * 4) = local_18;
        *param_4 = *param_4 + 1;
        if ((pcVar5[0x12] != '9') || ((ulonglong *)(pcVar5 + 0x13) == (ulonglong *)0x0)) {
          iVar4 = iVar4 + 2;
          goto LAB_18000e537;
        }
        local_18 = *(ulonglong *)(pcVar5 + 0x13);
        *(ulonglong *)(*(longlong *)(param_4 + 2) + ((longlong)*param_4 * 2 + 2) * 4) = local_18;
        *param_4 = *param_4 + 1;
        if ((pcVar5[0x1b] != '9') || ((ulonglong *)(pcVar5 + 0x1c) == (ulonglong *)0x0)) {
          iVar4 = iVar4 + 3;
          goto LAB_18000e537;
        }
        local_18 = *(ulonglong *)(pcVar5 + 0x1c);
        iVar4 = iVar4 + 4;
        pcVar5 = pcVar5 + 0x24;
        *(ulonglong *)(*(longlong *)(param_4 + 2) + 8 + (longlong)*param_4 * 8) = local_18;
        *param_4 = *param_4 + 1;
        iVar6 = *param_4;
      } while (iVar4 < iVar1 + -3);
    }
    for (; ((iVar4 < iVar1 && (*pcVar5 == '9')) && ((ulonglong *)(pcVar5 + 1) != (ulonglong *)0x0));
        pcVar5 = pcVar5 + 9) {
      local_18 = *(ulonglong *)(pcVar5 + 1);
      iVar4 = iVar4 + 1;
      *(ulonglong *)(*(longlong *)(param_4 + 2) + ((longlong)*param_4 * 2 + 2) * 4) = local_18;
      *param_4 = *param_4 + 1;
    }
LAB_18000e537:
    if (0 < iVar4 * 9) {
      FUN_1801a6ef0(param_3);
    }
  }
  return 1;
}

