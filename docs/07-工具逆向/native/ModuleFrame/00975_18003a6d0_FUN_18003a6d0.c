
void FUN_18003a6d0(ulonglong *param_1,ulonglong *param_2,ulonglong *param_3)

{
  ulonglong *puVar1;
  ulonglong uVar2;
  longlong lVar3;
  ulonglong *puVar4;
  ulonglong *puVar5;
  
  lVar3 = (longlong)param_3 - (longlong)param_1 >> 3;
  if (lVar3 < 0x29) {
    uVar2 = *param_2;
    if (*param_1 < uVar2) {
      *param_2 = *param_1;
      *param_1 = uVar2;
    }
    uVar2 = *param_3;
    if (*param_2 < uVar2) {
      *param_3 = *param_2;
      *param_2 = uVar2;
      if (*param_1 < uVar2) {
        *param_2 = *param_1;
        *param_1 = uVar2;
      }
    }
  }
  else {
    lVar3 = lVar3 + 1;
    lVar3 = (longlong)(lVar3 + (ulonglong)((uint)(lVar3 >> 0x3f) & 7)) >> 3;
    uVar2 = param_1[lVar3];
    puVar1 = param_1 + lVar3;
    if (*param_1 < uVar2) {
      *puVar1 = *param_1;
      *param_1 = uVar2;
    }
    uVar2 = param_1[lVar3 * 2];
    if (*puVar1 < uVar2) {
      param_1[lVar3 * 2] = *puVar1;
      *puVar1 = uVar2;
      if (*param_1 < uVar2) {
        *puVar1 = *param_1;
        *param_1 = uVar2;
      }
    }
    uVar2 = *param_2;
    puVar4 = param_2 + -lVar3;
    if (*puVar4 < uVar2) {
      *param_2 = *puVar4;
      *puVar4 = uVar2;
    }
    uVar2 = param_2[lVar3];
    if (*param_2 < uVar2) {
      param_2[lVar3] = *param_2;
      *param_2 = uVar2;
      if (*puVar4 < uVar2) {
        *param_2 = *puVar4;
        *puVar4 = uVar2;
      }
    }
    puVar5 = param_3 + lVar3 * -2;
    puVar4 = param_3 + -lVar3;
    uVar2 = *puVar4;
    if (*puVar5 < uVar2) {
      *puVar4 = *puVar5;
      *puVar5 = uVar2;
    }
    uVar2 = *param_3;
    if (*puVar4 < uVar2) {
      *param_3 = *puVar4;
      *puVar4 = uVar2;
      if (*puVar5 < uVar2) {
        *puVar4 = *puVar5;
        *puVar5 = uVar2;
      }
    }
    uVar2 = *param_2;
    if (*puVar1 < uVar2) {
      *param_2 = *puVar1;
      *puVar1 = uVar2;
    }
    uVar2 = *puVar4;
    if (*param_2 < uVar2) {
      *puVar4 = *param_2;
      *param_2 = uVar2;
      if (*puVar1 < uVar2) {
        *param_2 = *puVar1;
        *puVar1 = uVar2;
        return;
      }
    }
  }
  return;
}

