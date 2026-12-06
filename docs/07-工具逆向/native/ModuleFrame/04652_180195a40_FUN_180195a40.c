
void FUN_180195a40(longlong *param_1,longlong *param_2,longlong *param_3)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  
  lVar1 = *param_1;
  lVar2 = (longlong)param_3 - (longlong)param_1 >> 3;
  if (lVar2 < 0x29) {
    lVar2 = *param_2;
    if (*(int *)(lVar2 + 0x38) < *(int *)(lVar1 + 0x38)) {
      *param_2 = lVar1;
      *param_1 = lVar2;
    }
    lVar1 = *param_3;
    if (*(int *)(lVar1 + 0x38) < *(int *)(*param_2 + 0x38)) {
      *param_3 = *param_2;
      *param_2 = lVar1;
      if (*(int *)(lVar1 + 0x38) < *(int *)(*param_1 + 0x38)) {
        *param_2 = *param_1;
        *param_1 = lVar1;
        return;
      }
    }
  }
  else {
    lVar2 = lVar2 + 1;
    lVar3 = (longlong)(lVar2 + (ulonglong)((uint)(lVar2 >> 0x3f) & 7)) >> 3;
    lVar2 = param_1[lVar3];
    if (*(int *)(lVar2 + 0x38) < *(int *)(lVar1 + 0x38)) {
      param_1[lVar3] = lVar1;
      *param_1 = lVar2;
    }
    lVar1 = param_1[lVar3 * 2];
    if (*(int *)(lVar1 + 0x38) < *(int *)(param_1[lVar3] + 0x38)) {
      param_1[lVar3 * 2] = param_1[lVar3];
      param_1[lVar3] = lVar1;
      if (*(int *)(lVar1 + 0x38) < *(int *)(*param_1 + 0x38)) {
        param_1[lVar3] = *param_1;
        *param_1 = lVar1;
      }
    }
    lVar1 = *param_2;
    plVar4 = param_2 + -lVar3;
    if (*(int *)(lVar1 + 0x38) < *(int *)(*plVar4 + 0x38)) {
      *param_2 = *plVar4;
      *plVar4 = lVar1;
    }
    lVar1 = param_2[lVar3];
    if (*(int *)(lVar1 + 0x38) < *(int *)(*param_2 + 0x38)) {
      param_2[lVar3] = *param_2;
      *param_2 = lVar1;
      if (*(int *)(lVar1 + 0x38) < *(int *)(*plVar4 + 0x38)) {
        *param_2 = *plVar4;
        *plVar4 = lVar1;
      }
    }
    plVar5 = param_3 + lVar3 * -2;
    plVar4 = param_3 + -lVar3;
    lVar1 = *plVar4;
    if (*(int *)(lVar1 + 0x38) < *(int *)(*plVar5 + 0x38)) {
      *plVar4 = *plVar5;
      *plVar5 = lVar1;
    }
    lVar1 = *param_3;
    if (*(int *)(lVar1 + 0x38) < *(int *)(*plVar4 + 0x38)) {
      *param_3 = *plVar4;
      *plVar4 = lVar1;
      if (*(int *)(lVar1 + 0x38) < *(int *)(*plVar5 + 0x38)) {
        *plVar4 = *plVar5;
        *plVar5 = lVar1;
      }
    }
    lVar1 = *param_2;
    if (*(int *)(lVar1 + 0x38) < *(int *)(param_1[lVar3] + 0x38)) {
      *param_2 = param_1[lVar3];
      param_1[lVar3] = lVar1;
    }
    lVar1 = *plVar4;
    if (*(int *)(lVar1 + 0x38) < *(int *)(*param_2 + 0x38)) {
      *plVar4 = *param_2;
      *param_2 = lVar1;
      if (*(int *)(lVar1 + 0x38) < *(int *)(param_1[lVar3] + 0x38)) {
        *param_2 = param_1[lVar3];
        param_1[lVar3] = lVar1;
      }
    }
  }
  return;
}

