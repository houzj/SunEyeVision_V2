
void FUN_180022da0(longlong param_1,longlong *param_2)

{
  ulonglong *puVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  ulonglong uVar5;
  longlong lVar6;
  longlong lVar7;
  int *piVar8;
  ulonglong uVar9;
  
  uVar5 = 0;
  lVar6 = param_2[1] - *param_2 >> 3;
  piVar8 = (int *)(param_1 + 0x1b4);
  do {
    if (*piVar8 == -1) break;
    iVar2 = 0;
    if (lVar6 != 0) {
      puVar1 = (ulonglong *)*param_2;
      lVar4 = lVar6;
      iVar2 = 0;
      do {
        if ((*puVar1 <= (ulonglong)(longlong)*piVar8) && (*piVar8 != -1)) {
          iVar2 = iVar2 + 1;
        }
        puVar1 = puVar1 + 1;
        lVar4 = lVar4 + -1;
      } while (lVar4 != 0);
    }
    uVar5 = uVar5 + 1;
    *piVar8 = *piVar8 + iVar2;
    piVar8 = piVar8 + 1;
  } while (uVar5 < 0x6d);
  if (*(int *)(param_1 + 0x1b0) != 0) {
    iVar2 = 0;
    if (lVar6 != 0) {
      puVar1 = (ulonglong *)*param_2;
      lVar4 = lVar6;
      iVar2 = 0;
      do {
        if ((*puVar1 <= (ulonglong)(longlong)*(int *)(param_1 + 0x1ac)) &&
           (*(int *)(param_1 + 0x1ac) != -2)) {
          iVar2 = iVar2 + 1;
        }
        puVar1 = puVar1 + 1;
        lVar4 = lVar4 + -1;
      } while (lVar4 != 0);
    }
    *(int *)(param_1 + 0x1ac) = *(int *)(param_1 + 0x1ac) + iVar2;
  }
  if (*(int *)(param_1 + 0x1a8) != 0) {
    iVar2 = 0;
    if (lVar6 != 0) {
      puVar1 = (ulonglong *)*param_2;
      lVar4 = lVar6;
      iVar2 = 0;
      do {
        if ((*puVar1 <= (ulonglong)(longlong)*(int *)(param_1 + 0x1a4)) &&
           (*(int *)(param_1 + 0x1a4) != -2)) {
          iVar2 = iVar2 + 1;
        }
        puVar1 = puVar1 + 1;
        lVar4 = lVar4 + -1;
      } while (lVar4 != 0);
    }
    *(int *)(param_1 + 0x1a4) = *(int *)(param_1 + 0x1a4) + iVar2;
  }
  uVar9 = 0;
  uVar5 = *(longlong *)(param_1 + 0x380) - *(longlong *)(param_1 + 0x378) >> 2;
  if (uVar5 != 0) {
    do {
      iVar2 = *(int *)(*(longlong *)(param_1 + 0x378) + uVar9 * 4);
      lVar4 = uVar9 * 4;
      if (iVar2 == -1) break;
      iVar3 = 0;
      if (lVar6 != 0) {
        puVar1 = (ulonglong *)*param_2;
        lVar7 = lVar6;
        iVar3 = 0;
        do {
          if ((*puVar1 < (ulonglong)(longlong)iVar2) && (1 < iVar2 + 3U)) {
            iVar3 = iVar3 + 1;
          }
          puVar1 = puVar1 + 1;
          lVar7 = lVar7 + -1;
        } while (lVar7 != 0);
      }
      uVar9 = uVar9 + 1;
      *(int *)(*(longlong *)(param_1 + 0x378) + lVar4) = iVar2 + iVar3;
    } while (uVar9 < uVar5);
  }
  iVar2 = 0;
  if (lVar6 != 0) {
    puVar1 = (ulonglong *)*param_2;
    lVar4 = lVar6;
    iVar2 = 0;
    do {
      if ((*puVar1 <= (ulonglong)(longlong)*(int *)(param_1 + 0x198)) &&
         (*(int *)(param_1 + 0x198) != -2)) {
        iVar2 = iVar2 + 1;
      }
      puVar1 = puVar1 + 1;
      lVar4 = lVar4 + -1;
    } while (lVar4 != 0);
  }
  *(int *)(param_1 + 0x198) = *(int *)(param_1 + 0x198) + iVar2;
  uVar5 = *(longlong *)(param_1 + 0x3c0) - *(longlong *)(param_1 + 0x3b8) >> 3;
  if (*(longlong *)(param_1 + 0x3b8) != *(longlong *)(param_1 + 0x3c0)) {
    iVar2 = 0;
    if (lVar6 != 0) {
      puVar1 = (ulonglong *)*param_2;
      iVar3 = *(int *)(**(longlong **)(param_1 + 0x3b8) + 0x74);
      lVar4 = lVar6;
      iVar2 = 0;
      do {
        if ((*puVar1 <= (ulonglong)(longlong)iVar3) && (iVar3 != -2)) {
          iVar2 = iVar2 + 1;
        }
        puVar1 = puVar1 + 1;
        lVar4 = lVar4 + -1;
      } while (lVar4 != 0);
    }
    piVar8 = (int *)(**(longlong **)(param_1 + 0x3b8) + 0x74);
    *piVar8 = *piVar8 + iVar2;
  }
  uVar9 = 1;
  if (1 < uVar5) {
    do {
      lVar4 = *(longlong *)(*(longlong *)(param_1 + 0x3b8) + uVar9 * 8);
      if (0xfff < *(int *)(lVar4 + 0x78)) {
        iVar2 = 0;
        if (lVar6 != 0) {
          puVar1 = (ulonglong *)*param_2;
          lVar7 = lVar6;
          iVar2 = 0;
          do {
            if ((*puVar1 <= (ulonglong)(longlong)*(int *)(lVar4 + 0x74)) &&
               (*(int *)(lVar4 + 0x74) != -2)) {
              iVar2 = iVar2 + 1;
            }
            puVar1 = puVar1 + 1;
            lVar7 = lVar7 + -1;
          } while (lVar7 != 0);
        }
        *(int *)(lVar4 + 0x74) = *(int *)(lVar4 + 0x74) + iVar2;
      }
      uVar9 = uVar9 + 1;
    } while (uVar9 < uVar5);
  }
  if ((void *)*param_2 != (void *)0x0) {
    operator_delete((void *)*param_2);
    *param_2 = 0;
    param_2[1] = 0;
    param_2[2] = 0;
  }
  return;
}

