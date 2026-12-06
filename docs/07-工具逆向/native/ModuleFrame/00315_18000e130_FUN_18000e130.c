
undefined8 FUN_18000e130(undefined8 param_1,undefined8 param_2,int *param_3,int *param_4)

{
  int iVar1;
  char cVar2;
  int *piVar3;
  int iVar4;
  char *pcVar5;
  int iVar6;
  int local_18;
  int local_14 [3];
  
  iVar4 = 0;
  local_14[0] = 0;
  if (param_3[2] - *param_3 < 4) {
    cVar2 = FUN_1801a6250(param_3,&local_18);
    if (cVar2 == '\0') {
      return 0;
    }
  }
  else {
    local_18 = **(int **)param_3;
    *(int **)param_3 = *(int **)param_3 + 1;
  }
  if (*param_4 == param_4[1]) {
    FUN_18000ee00(param_4,param_4[1] + 1);
  }
  *(int *)(*(longlong *)(param_4 + 2) + ((longlong)*param_4 + 2) * 4) = local_18;
  *param_4 = *param_4 + 1;
  iVar6 = *param_4;
  if (0 < param_3[2] - *param_3) {
    pcVar5 = *(char **)param_3;
    local_18 = (param_3[2] - *param_3) / 5;
    local_14[0] = param_4[1] - iVar6;
    piVar3 = &local_18;
    if (param_4[1] - iVar6 <= local_18) {
      piVar3 = local_14;
    }
    iVar1 = *piVar3;
    if (3 < iVar1) {
      do {
        if ((*pcVar5 != '%') || ((int *)(pcVar5 + 1) == (int *)0x0)) goto LAB_18000e307;
        local_18 = *(int *)(pcVar5 + 1);
        *(int *)(*(longlong *)(param_4 + 2) + ((longlong)iVar6 + 2) * 4) = local_18;
        *param_4 = *param_4 + 1;
        if ((pcVar5[5] != '%') || ((int *)(pcVar5 + 6) == (int *)0x0)) {
          iVar4 = iVar4 + 1;
          goto LAB_18000e307;
        }
        local_18 = *(int *)(pcVar5 + 6);
        *(int *)(*(longlong *)(param_4 + 2) + ((longlong)*param_4 + 2) * 4) = local_18;
        *param_4 = *param_4 + 1;
        if ((pcVar5[10] != '%') || ((int *)(pcVar5 + 0xb) == (int *)0x0)) {
          iVar4 = iVar4 + 2;
          goto LAB_18000e307;
        }
        local_18 = *(int *)(pcVar5 + 0xb);
        *(int *)(*(longlong *)(param_4 + 2) + ((longlong)*param_4 + 2) * 4) = local_18;
        *param_4 = *param_4 + 1;
        if ((pcVar5[0xf] != '%') || ((int *)(pcVar5 + 0x10) == (int *)0x0)) {
          iVar4 = iVar4 + 3;
          goto LAB_18000e307;
        }
        local_18 = *(int *)(pcVar5 + 0x10);
        iVar4 = iVar4 + 4;
        pcVar5 = pcVar5 + 0x14;
        *(int *)(*(longlong *)(param_4 + 2) + 8 + (longlong)*param_4 * 4) = local_18;
        *param_4 = *param_4 + 1;
        iVar6 = *param_4;
      } while (iVar4 < iVar1 + -3);
    }
    for (; ((iVar4 < iVar1 && (*pcVar5 == '%')) && ((int *)(pcVar5 + 1) != (int *)0x0));
        pcVar5 = pcVar5 + 5) {
      local_18 = *(int *)(pcVar5 + 1);
      iVar4 = iVar4 + 1;
      *(int *)(*(longlong *)(param_4 + 2) + ((longlong)*param_4 + 2) * 4) = local_18;
      *param_4 = *param_4 + 1;
    }
LAB_18000e307:
    if (0 < iVar4 * 5) {
      FUN_1801a6ef0(param_3);
    }
  }
  return 1;
}

