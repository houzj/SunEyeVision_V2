
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

bool FUN_180199130(longlong param_1,longlong param_2,longlong param_3)

{
  longlong *plVar1;
  char *pcVar2;
  int *piVar3;
  float *pfVar4;
  double *pdVar5;
  longlong lVar6;
  int iVar7;
  bool bVar8;
  undefined1 auStack_88 [40];
  undefined8 local_60;
  ulonglong local_20;
  
  local_60 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  if (*(int *)(param_1 + 0x28) != -1) {
switchD_1801991c2_default:
    if (*(int *)(param_1 + 0x28) == -1) {
      param_2 = 0;
    }
    else {
      param_2 = param_2 + *(int *)(param_1 + 0x28);
    }
    if (*(char *)(param_3 + 0x44) == '\0') {
      lVar6 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x50) + 0x30);
      lVar6 = lVar6 / 0x12 + (lVar6 >> 0x3f);
      iVar7 = (int)(lVar6 >> 3) - (int)(lVar6 >> 0x3f);
    }
    else {
      if (*(longlong *)(param_3 + 0x60) == 0) {
        lVar6 = *(longlong *)(*(longlong *)(param_3 + 0x30) + 0x88);
      }
      else {
        lVar6 = *(longlong *)(*(longlong *)(param_3 + 0x60) + 0x80);
      }
      iVar7 = (int)((param_3 - lVar6) / 0x90);
    }
    if (*(char *)(param_3 + 0x44) == '\0') {
      param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x50) + 0x30);
    }
    else if (*(longlong *)(param_3 + 0x60) == 0) {
      param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x30) + 0x88);
    }
    else {
      param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x60) + 0x80);
    }
    return (*(uint *)(param_2 + (longlong)((int)(iVar7 + (iVar7 >> 0x1f & 0x1fU)) >> 5) * 4) >>
            ((uint)(param_3 / 0x90) & 0x1f) & 1) != 0;
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) == 10) {
    if (((*(int *)(param_1 + 0x3c) == -1) || (*(char *)(*(int *)(param_1 + 0x3c) + param_2) == '\0')
        ) && (plVar1 = (longlong *)FUN_180194b60(param_1,param_2), *plVar1 != 0)) {
      return true;
    }
    return false;
  }
  switch(*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4)) {
  case 1:
  case 8:
    piVar3 = (int *)FUN_180194b60(param_1,param_2);
    bVar8 = *piVar3 != 0;
    break;
  case 2:
    plVar1 = (longlong *)FUN_180194b60(param_1,param_2);
    bVar8 = *plVar1 != 0;
    break;
  case 3:
    piVar3 = (int *)FUN_180194b60(param_1,param_2);
    bVar8 = *piVar3 != 0;
    break;
  case 4:
    plVar1 = (longlong *)FUN_180194b60(param_1,param_2);
    bVar8 = *plVar1 != 0;
    break;
  case 5:
    pdVar5 = (double *)FUN_180194b60(param_1,param_2);
    if (*pdVar5 == 0.0) {
      return false;
    }
    goto LAB_18019927c;
  case 6:
    pfVar4 = (float *)FUN_180194b60(param_1,param_2);
    if (*pfVar4 == 0.0) {
      return false;
    }
LAB_18019927c:
    bVar8 = true;
    break;
  case 7:
    pcVar2 = (char *)FUN_180194b60(param_1,param_2);
    bVar8 = *pcVar2 != '\0';
    break;
  case 9:
    plVar1 = (longlong *)FUN_180194b60(param_1,param_2);
    bVar8 = *(longlong *)(*plVar1 + 0x10) != 0;
    break;
  default:
    goto switchD_1801991c2_default;
  }
  return bVar8;
}

