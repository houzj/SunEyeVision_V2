
void FUN_180023060(longlong param_1,longlong *param_2)

{
  void *_Src;
  void *_Dst;
  undefined4 *puVar1;
  undefined4 *puVar2;
  undefined4 *puVar3;
  code *pcVar4;
  ulonglong uVar5;
  ulonglong *puVar6;
  int iVar7;
  longlong *plVar8;
  longlong lVar9;
  ulonglong *puVar10;
  int iVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  int iVar15;
  ulonglong uVar16;
  ulonglong uVar17;
  int *piVar18;
  undefined4 local_res8 [2];
  longlong *local_res10;
  
  uVar14 = param_2[1] - *param_2 >> 3;
  uVar16 = 0;
  piVar18 = (int *)(param_1 + 0x1b4);
  do {
    if (*piVar18 == -1) break;
    iVar15 = 0;
    if (uVar14 != 0) {
      puVar6 = (ulonglong *)*param_2;
      uVar12 = uVar14;
      iVar15 = 0;
      do {
        if ((*puVar6 < (ulonglong)(longlong)*piVar18) && (*piVar18 != -1)) {
          iVar15 = iVar15 + 1;
        }
        puVar6 = puVar6 + 1;
        uVar12 = uVar12 - 1;
      } while (uVar12 != 0);
    }
    *piVar18 = *piVar18 - iVar15;
    uVar16 = uVar16 + 1;
    piVar18 = piVar18 + 1;
  } while (uVar16 < 0x6d);
  if (*(int *)(param_1 + 0x1b0) != 0) {
    iVar15 = 0;
    if (uVar14 != 0) {
      puVar6 = (ulonglong *)*param_2;
      uVar16 = uVar14;
      iVar15 = 0;
      do {
        if ((*puVar6 < (ulonglong)(longlong)*(int *)(param_1 + 0x1ac)) &&
           (*(int *)(param_1 + 0x1ac) != -2)) {
          iVar15 = iVar15 + 1;
        }
        puVar6 = puVar6 + 1;
        uVar16 = uVar16 - 1;
      } while (uVar16 != 0);
    }
    *(int *)(param_1 + 0x1ac) = *(int *)(param_1 + 0x1ac) - iVar15;
  }
  if (*(int *)(param_1 + 0x1a8) != 0) {
    iVar15 = 0;
    if (uVar14 != 0) {
      puVar6 = (ulonglong *)*param_2;
      uVar16 = uVar14;
      iVar15 = 0;
      do {
        if ((*puVar6 < (ulonglong)(longlong)*(int *)(param_1 + 0x1a4)) &&
           (*(int *)(param_1 + 0x1a4) != -2)) {
          iVar15 = iVar15 + 1;
        }
        puVar6 = puVar6 + 1;
        uVar16 = uVar16 - 1;
      } while (uVar16 != 0);
    }
    *(int *)(param_1 + 0x1a4) = *(int *)(param_1 + 0x1a4) - iVar15;
  }
  puVar6 = (ulonglong *)(param_1 + 0x378);
  uVar12 = (longlong)(*(longlong *)(param_1 + 0x380) - *puVar6) >> 2;
  uVar16 = 0;
  if (uVar12 != 0) {
    do {
      if (*(int *)(*puVar6 + uVar16 * 4) == -1) break;
      while (uVar5 = 0, uVar14 != 0) {
        uVar13 = *puVar6;
        plVar8 = (longlong *)*param_2;
        while ((longlong)*(int *)(uVar13 + uVar16 * 4) != *plVar8) {
          uVar5 = uVar5 + 1;
          plVar8 = plVar8 + 1;
          if (uVar14 <= uVar5) goto LAB_1800231d5;
        }
        *(undefined4 *)(uVar13 + uVar16 * 4) =
             *(undefined4 *)(uVar13 + ((longlong *)*param_2)[uVar5] * 4);
      }
LAB_1800231d5:
      uVar16 = uVar16 + 1;
    } while (uVar16 < uVar12);
  }
  local_res10 = param_2;
  FUN_180037a20(*param_2,param_2[1],param_2[1] - *param_2 >> 3,(ulonglong)param_2 & 0xff,
                0xfffffffffffffffe);
  uVar16 = 0;
  if (uVar14 != 0) {
    local_res8[0] = 0xffffffff;
    do {
      _Dst = (void *)(*puVar6 + *(longlong *)(*param_2 + uVar16 * 8) * 4);
      _Src = (void *)((longlong)_Dst + 4);
      memmove(_Dst,_Src,(*(longlong *)(param_1 + 0x380) - (longlong)_Src >> 2) * 4);
      *(longlong *)(param_1 + 0x380) = *(longlong *)(param_1 + 0x380) + -4;
      puVar1 = *(undefined4 **)(param_1 + 0x380);
      if ((local_res8 < puVar1) && (puVar2 = (undefined4 *)*puVar6, puVar2 <= local_res8)) {
        puVar3 = *(undefined4 **)(param_1 + 0x388);
        if ((puVar1 == puVar3) && ((longlong)puVar3 - (longlong)puVar1 >> 2 == 0)) {
          lVar9 = (longlong)puVar1 - (longlong)puVar2 >> 2;
          if (lVar9 == 0x3fffffffffffffff) {
            std::_Xlength_error("vector<T> too long");
            pcVar4 = (code *)swi(3);
            (*pcVar4)();
            return;
          }
          uVar5 = lVar9 + 1;
          uVar13 = (longlong)puVar3 - (longlong)puVar2 >> 2;
          if (0x3fffffffffffffff - (uVar13 >> 1) < uVar13) {
            uVar13 = 0;
          }
          else {
            uVar13 = uVar13 + (uVar13 >> 1);
          }
          if (uVar13 < uVar5) {
            uVar13 = uVar5;
          }
          FUN_18001f0a0(puVar6,uVar13);
        }
        if (*(undefined4 **)(param_1 + 0x380) != (undefined4 *)0x0) {
          **(undefined4 **)(param_1 + 0x380) =
               *(undefined4 *)(*puVar6 + ((longlong)local_res8 - (longlong)puVar2 >> 2) * 4);
        }
      }
      else {
        puVar2 = *(undefined4 **)(param_1 + 0x388);
        if ((puVar1 == puVar2) && ((longlong)puVar2 - (longlong)puVar1 >> 2 == 0)) {
          lVar9 = (longlong)((longlong)puVar1 - *puVar6) >> 2;
          if (lVar9 == 0x3fffffffffffffff) {
            std::_Xlength_error("vector<T> too long");
            pcVar4 = (code *)swi(3);
            (*pcVar4)();
            return;
          }
          uVar5 = lVar9 + 1;
          uVar13 = (longlong)((longlong)puVar2 - *puVar6) >> 2;
          if (0x3fffffffffffffff - (uVar13 >> 1) < uVar13) {
            uVar13 = 0;
          }
          else {
            uVar13 = uVar13 + (uVar13 >> 1);
          }
          if (uVar13 < uVar5) {
            uVar13 = uVar5;
          }
          FUN_18001f0a0(puVar6,uVar13);
        }
        if (*(undefined4 **)(param_1 + 0x380) != (undefined4 *)0x0) {
          **(undefined4 **)(param_1 + 0x380) = 0xffffffff;
        }
      }
      *(longlong *)(param_1 + 0x380) = *(longlong *)(param_1 + 0x380) + 4;
      uVar16 = uVar16 + 1;
    } while (uVar16 < uVar14);
  }
  uVar5 = 0;
  iVar15 = 0;
  uVar16 = uVar5;
  if (uVar12 != 0) {
    do {
      piVar18 = (int *)(*puVar6 + uVar16 * 4);
      iVar7 = *piVar18;
      if (iVar7 == -1) break;
      iVar11 = iVar15;
      if (uVar14 != 0) {
        puVar10 = (ulonglong *)*param_2;
        uVar13 = uVar5;
        uVar17 = uVar14;
        do {
          if ((*puVar10 < (ulonglong)(longlong)iVar7) && (1 < iVar7 + 3U)) {
            uVar13 = uVar13 + 1;
          }
          iVar11 = (int)uVar13;
          puVar10 = puVar10 + 1;
          uVar17 = uVar17 - 1;
        } while (uVar17 != 0);
      }
      *piVar18 = iVar7 - iVar11;
      uVar16 = uVar16 + 1;
    } while (uVar16 < uVar12);
  }
  iVar7 = 0;
  if (uVar14 != 0) {
    puVar6 = (ulonglong *)*param_2;
    uVar16 = uVar5;
    uVar12 = uVar14;
    do {
      if ((*puVar6 < (ulonglong)(longlong)*(int *)(param_1 + 0x198)) &&
         (*(int *)(param_1 + 0x198) != -2)) {
        uVar16 = uVar16 + 1;
      }
      iVar7 = (int)uVar16;
      puVar6 = puVar6 + 1;
      uVar12 = uVar12 - 1;
    } while (uVar12 != 0);
  }
  *(int *)(param_1 + 0x198) = *(int *)(param_1 + 0x198) - iVar7;
  uVar16 = *(longlong *)(param_1 + 0x3c0) - *(longlong *)(param_1 + 0x3b8) >> 3;
  if (*(longlong *)(param_1 + 0x3b8) != *(longlong *)(param_1 + 0x3c0)) {
    if (uVar14 != 0) {
      iVar7 = *(int *)(**(longlong **)(param_1 + 0x3b8) + 0x74);
      puVar6 = (ulonglong *)*param_2;
      uVar12 = uVar14;
      uVar13 = uVar5;
      do {
        if ((*puVar6 < (ulonglong)(longlong)iVar7) && (iVar7 != -2)) {
          uVar13 = uVar13 + 1;
        }
        iVar15 = (int)uVar13;
        puVar6 = puVar6 + 1;
        uVar12 = uVar12 - 1;
      } while (uVar12 != 0);
    }
    piVar18 = (int *)(**(longlong **)(param_1 + 0x3b8) + 0x74);
    *piVar18 = *piVar18 - iVar15;
  }
  uVar12 = 1;
  if (1 < uVar16) {
    do {
      lVar9 = *(longlong *)(*(longlong *)(param_1 + 0x3b8) + uVar12 * 8);
      if (0xfff < *(int *)(lVar9 + 0x78)) {
        iVar15 = 0;
        if (uVar14 != 0) {
          puVar6 = (ulonglong *)*param_2;
          uVar13 = uVar5;
          uVar17 = uVar14;
          do {
            if ((*puVar6 < (ulonglong)(longlong)*(int *)(lVar9 + 0x74)) &&
               (*(int *)(lVar9 + 0x74) != -2)) {
              uVar13 = uVar13 + 1;
            }
            iVar15 = (int)uVar13;
            puVar6 = puVar6 + 1;
            uVar17 = uVar17 - 1;
          } while (uVar17 != 0);
        }
        *(int *)(lVar9 + 0x74) = *(int *)(lVar9 + 0x74) - iVar15;
      }
      uVar12 = uVar12 + 1;
    } while (uVar12 < uVar16);
  }
  if ((void *)*param_2 != (void *)0x0) {
    operator_delete((void *)*param_2);
    *param_2 = 0;
    param_2[1] = 0;
    param_2[2] = 0;
  }
  return;
}

