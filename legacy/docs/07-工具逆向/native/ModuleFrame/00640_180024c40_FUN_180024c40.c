
void FUN_180024c40(longlong param_1,longlong *param_2,char param_3)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined4 *puVar3;
  undefined4 *puVar4;
  undefined4 *puVar5;
  code *pcVar6;
  undefined4 uVar7;
  undefined8 uVar8;
  int *piVar9;
  void *pvVar10;
  void *pvVar11;
  int iVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  ulonglong *puVar15;
  void *_Src;
  ulonglong *puVar16;
  ulonglong uVar17;
  ulonglong *puVar18;
  longlong lVar19;
  longlong lVar20;
  longlong *plVar21;
  undefined4 local_res18 [2];
  ulonglong local_res20;
  longlong local_50;
  ulonglong local_40;
  ulonglong *local_30;
  ulonglong *puStack_28;
  ulonglong *local_20;
  
  if (param_3 == '\0') {
    uVar17 = param_2[1] - *param_2 >> 3;
    uVar14 = (ulonglong)*(int *)(**(longlong **)(param_1 + 0x3b8) + 0x78);
    uVar13 = *(ulonglong *)(param_1 + 0x368);
    local_res20 = uVar17;
    pvVar10 = operator_new(uVar13 * ((ulonglong)(uVar14 % uVar13 != 0) + uVar14 / uVar13));
    FUN_180023830(param_1,(longlong)*(int *)(**(longlong **)(param_1 + 0x3b8) + 0x74),pvVar10);
    uVar13 = (ulonglong)(longlong)*(int *)(**(longlong **)(param_1 + 0x3b8) + 0x78) /
             *(ulonglong *)(param_1 + 0x370);
    pvVar11 = operator_new((longlong)*(int *)(**(longlong **)(param_1 + 0x3b8) + 0x78) -
                           *(ulonglong *)(param_1 + 0x370) * uVar17);
    lVar20 = 0;
    local_50 = 0;
    uVar14 = 0;
    if (uVar13 != 0) {
      do {
        puVar18 = (ulonglong *)param_2[1];
        puVar15 = (ulonglong *)*param_2;
        if (puVar15 == puVar18) {
LAB_1800251c3:
          lVar19 = *(longlong *)(param_1 + 0x370);
          _Src = (void *)(lVar19 * uVar14 + (longlong)pvVar10);
          memmove((void *)(lVar19 * lVar20 + (longlong)pvVar11),_Src,
                  (longlong)pvVar10 + ((uVar14 + 1) * lVar19 - (longlong)_Src));
          lVar20 = local_50 + 1;
          local_50 = lVar20;
        }
        else {
          do {
            if (*puVar15 == uVar14) break;
            puVar15 = puVar15 + 1;
          } while (puVar15 != puVar18);
          if (puVar15 == puVar18) goto LAB_1800251c3;
        }
        uVar14 = uVar14 + 1;
      } while (uVar14 < uVar13);
    }
    plVar21 = *(longlong **)(param_1 + 0x3b8);
    lVar20 = *plVar21;
    uVar7 = FUN_180023a60(param_1,pvVar11,
                          (longlong)*(int *)(lVar20 + 0x78) -
                          *(longlong *)(param_1 + 0x370) * local_res20,
                          *(undefined4 *)(lVar20 + 0x74),1);
    *(undefined4 *)(*plVar21 + 0x74) = uVar7;
    piVar9 = (int *)(**(longlong **)(param_1 + 0x3b8) + 0x78);
    *piVar9 = *piVar9 - *(int *)(param_1 + 0x370) * (int)local_res20;
    operator_delete__(pvVar10);
    operator_delete__(pvVar11);
    puVar18 = (ulonglong *)(param_1 + 0x390);
    uVar14 = (longlong)(*(longlong *)(param_1 + 0x398) - *puVar18) >> 2;
    uVar13 = 0;
    if (local_res20 != 0) {
      do {
        uVar17 = 0;
        if (uVar14 != 0) {
          do {
            uVar1 = *(ulonglong *)(*param_2 + uVar13 * 8);
            if (uVar17 != uVar1) {
              uVar2 = *puVar18;
              if ((longlong)*(int *)(uVar2 + uVar17 * 4) == uVar1) {
                *(undefined4 *)(uVar2 + uVar17 * 4) = *(undefined4 *)(uVar2 + uVar1 * 4);
              }
              piVar9 = (int *)(*puVar18 + uVar17 * 4);
              iVar12 = *piVar9;
              if ((*(ulonglong *)(*param_2 + uVar13 * 8) < (ulonglong)(longlong)iVar12) &&
                 (1 < iVar12 + 2U)) {
                *piVar9 = iVar12 + -1;
              }
            }
            uVar17 = uVar17 + 1;
          } while (uVar17 < uVar14);
        }
        uVar13 = uVar13 + 1;
      } while (uVar13 < local_res20);
    }
    FUN_180037a20(*param_2,param_2[1],param_2[1] - *param_2 >> 3,(undefined1)local_res18[0]);
    local_40 = 0;
    if (local_res20 != 0) {
      local_res18[0] = 0xffffffff;
      do {
        pvVar11 = (void *)(*puVar18 + *(longlong *)(*param_2 + local_40 * 8) * 4);
        pvVar10 = (void *)((longlong)pvVar11 + 4);
        memmove(pvVar11,pvVar10,(*(longlong *)(param_1 + 0x398) - (longlong)pvVar10 >> 2) * 4);
        *(longlong *)(param_1 + 0x398) = *(longlong *)(param_1 + 0x398) + -4;
        puVar3 = *(undefined4 **)(param_1 + 0x398);
        if ((local_res18 < puVar3) && (puVar4 = (undefined4 *)*puVar18, puVar4 <= local_res18)) {
          puVar5 = *(undefined4 **)(param_1 + 0x3a0);
          if ((puVar3 == puVar5) && ((longlong)puVar5 - (longlong)puVar3 >> 2 == 0)) {
            lVar20 = (longlong)puVar3 - (longlong)puVar4 >> 2;
            if (lVar20 == 0x3fffffffffffffff) {
              std::_Xlength_error("vector<T> too long");
              pcVar6 = (code *)swi(3);
              (*pcVar6)();
              return;
            }
            uVar13 = lVar20 + 1;
            uVar14 = (longlong)puVar5 - (longlong)puVar4 >> 2;
            if (0x3fffffffffffffff - (uVar14 >> 1) < uVar14) {
              uVar14 = 0;
            }
            else {
              uVar14 = uVar14 + (uVar14 >> 1);
            }
            if (uVar14 < uVar13) {
              uVar14 = uVar13;
            }
            FUN_18001f0a0(puVar18,uVar14);
          }
          if (*(undefined4 **)(param_1 + 0x398) != (undefined4 *)0x0) {
            **(undefined4 **)(param_1 + 0x398) =
                 *(undefined4 *)(*puVar18 + ((longlong)local_res18 - (longlong)puVar4 >> 2) * 4);
          }
        }
        else {
          puVar4 = *(undefined4 **)(param_1 + 0x3a0);
          if ((puVar3 == puVar4) && ((longlong)puVar4 - (longlong)puVar3 >> 2 == 0)) {
            lVar20 = (longlong)((longlong)puVar3 - *puVar18) >> 2;
            if (lVar20 == 0x3fffffffffffffff) {
              std::_Xlength_error("vector<T> too long");
              pcVar6 = (code *)swi(3);
              (*pcVar6)();
              return;
            }
            uVar13 = lVar20 + 1;
            uVar14 = (longlong)((longlong)puVar4 - *puVar18) >> 2;
            if (0x3fffffffffffffff - (uVar14 >> 1) < uVar14) {
              uVar14 = 0;
            }
            else {
              uVar14 = uVar14 + (uVar14 >> 1);
            }
            if (uVar14 < uVar13) {
              uVar14 = uVar13;
            }
            FUN_18001f0a0(puVar18,uVar14);
          }
          if (*(undefined4 **)(param_1 + 0x398) != (undefined4 *)0x0) {
            **(undefined4 **)(param_1 + 0x398) = 0xffffffff;
          }
        }
        *(longlong *)(param_1 + 0x398) = *(longlong *)(param_1 + 0x398) + 4;
        local_40 = local_40 + 1;
      } while (local_40 < local_res20);
    }
    local_30 = (ulonglong *)0x0;
    puStack_28 = (ulonglong *)0x0;
    local_20 = (ulonglong *)0x0;
    while( true ) {
      for (piVar9 = (int *)*puVar18; (piVar9 != *(int **)(param_1 + 0x398) && (*piVar9 != -1));
          piVar9 = piVar9 + 1) {
      }
      if ((longlong)*(int **)(param_1 + 0x398) - (longlong)piVar9 >> 2 < 0x80) break;
      FUN_180031f10(puVar18,((longlong)(*(longlong *)(param_1 + 0x398) - *puVar18) >> 2) + -0x80);
      *(int *)(param_1 + 0x1a8) = *(int *)(param_1 + 0x1a8) + -1;
      local_res20 = (ulonglong)(*(int *)(param_1 + 0x1a4) + *(int *)(param_1 + 0x1a8));
      if ((&local_res20 < puStack_28) && (local_30 <= &local_res20)) {
        lVar20 = (longlong)&local_res20 - (longlong)local_30;
        if ((puStack_28 == local_20) && ((longlong)local_20 - (longlong)puStack_28 >> 3 == 0)) {
          lVar19 = (longlong)puStack_28 - (longlong)local_30 >> 3;
          if (lVar19 == 0x1fffffffffffffff) {
            std::_Xlength_error("vector<T> too long");
            pcVar6 = (code *)swi(3);
            (*pcVar6)();
            return;
          }
          uVar13 = lVar19 + 1;
          uVar14 = (longlong)local_20 - (longlong)local_30 >> 3;
          if (0x1fffffffffffffff - (uVar14 >> 1) < uVar14) {
            uVar14 = 0;
          }
          else {
            uVar14 = uVar14 + (uVar14 >> 1);
          }
          if (uVar14 < uVar13) {
            uVar14 = uVar13;
          }
          FUN_1800365c0(&local_30,uVar14);
        }
        if (puStack_28 != (ulonglong *)0x0) {
          uVar13 = local_30[lVar20 >> 3];
LAB_180025668:
          *puStack_28 = uVar13;
        }
      }
      else {
        if ((puStack_28 == local_20) && ((longlong)local_20 - (longlong)puStack_28 >> 3 == 0)) {
          lVar20 = (longlong)puStack_28 - (longlong)local_30 >> 3;
          if (lVar20 == 0x1fffffffffffffff) {
            std::_Xlength_error("vector<T> too long");
            pcVar6 = (code *)swi(3);
            (*pcVar6)();
            return;
          }
          uVar13 = lVar20 + 1;
          uVar14 = (longlong)local_20 - (longlong)local_30 >> 3;
          if (0x1fffffffffffffff - (uVar14 >> 1) < uVar14) {
            uVar14 = 0;
          }
          else {
            uVar14 = uVar14 + (uVar14 >> 1);
          }
          if (uVar14 < uVar13) {
            uVar14 = uVar13;
          }
          FUN_1800365c0(&local_30,uVar14);
        }
        uVar13 = local_res20;
        if (puStack_28 != (ulonglong *)0x0) goto LAB_180025668;
      }
      puStack_28 = puStack_28 + 1;
      if (*(int *)(param_1 + 0x1a8) == 0) {
        *(undefined4 *)(param_1 + 0x1a4) = 0xfffffffe;
      }
    }
    FUN_180024c40(param_1,&local_30,1);
    puVar18 = local_30;
  }
  else {
    uVar8 = FUN_1800321e0(&local_30);
    FUN_180023060(param_1,uVar8);
    uVar14 = param_2[1] - *param_2 >> 3;
    uVar13 = 0;
    if (uVar14 != 0) {
      do {
        plVar21 = (longlong *)(*param_2 + uVar13 * 8);
        *plVar21 = *plVar21 + 1;
        uVar13 = uVar13 + 1;
      } while (uVar13 < uVar14);
    }
    if ((*(byte *)(param_1 + 0x30) & 2) != 0) {
      FUN_180021900(param_1 + 0x18,param_2);
    }
    local_30 = (ulonglong *)0x0;
    puStack_28 = (ulonglong *)0x0;
    puVar16 = (ulonglong *)0x0;
    local_20 = (ulonglong *)0x0;
    puVar15 = (ulonglong *)0x0;
    puVar18 = (ulonglong *)0x0;
    while( true ) {
      plVar21 = (longlong *)(param_1 + 0x378);
      for (piVar9 = (int *)*plVar21; (piVar9 != *(int **)(param_1 + 0x380) && (*piVar9 != -1));
          piVar9 = piVar9 + 1) {
      }
      if ((longlong)*(int **)(param_1 + 0x380) - (longlong)piVar9 >> 2 < 0x80) break;
      FUN_180031f10(plVar21,(*(longlong *)(param_1 + 0x380) - *plVar21 >> 2) + -0x80);
      if (*(int *)(param_1 + 0x1b0) == 0) {
        for (piVar9 = (int *)(param_1 + 0x1b4);
            (piVar9 != (int *)(param_1 + 0x368) && (*piVar9 != -1)); piVar9 = piVar9 + 1) {
        }
        lVar20 = (longlong)piVar9 + (-0x1b4 - param_1) >> 2;
        if (lVar20 != 0x6d) {
          *(int *)(param_1 + 0x194) = *(int *)(param_1 + 0x194) + -1;
          piVar9 = (int *)(param_1 + 0x1b0 + lVar20 * 4);
          local_res20 = (ulonglong)(*piVar9 + 1);
          if ((&local_res20 < puVar15) && (puVar18 <= &local_res20)) {
            lVar20 = (longlong)&local_res20 - (longlong)puVar18;
            if ((puVar15 == puVar16) && ((longlong)puVar16 - (longlong)puVar15 >> 3 == 0)) {
              lVar19 = (longlong)puVar15 - (longlong)puVar18 >> 3;
              if (lVar19 == 0x1fffffffffffffff) {
                std::_Xlength_error("vector<T> too long");
                pcVar6 = (code *)swi(3);
                (*pcVar6)();
                return;
              }
              uVar14 = lVar19 + 1;
              uVar13 = (longlong)puVar16 - (longlong)puVar18 >> 3;
              if (0x1fffffffffffffff - (uVar13 >> 1) < uVar13) {
                uVar13 = 0;
              }
              else {
                uVar13 = uVar13 + (uVar13 >> 1);
              }
              if (uVar13 < uVar14) {
                uVar13 = uVar14;
              }
              FUN_1800365c0(&local_30,uVar13);
              puVar16 = local_20;
              puVar18 = local_30;
              puVar15 = puStack_28;
            }
            if (puVar15 != (ulonglong *)0x0) {
              uVar13 = puVar18[lVar20 >> 3];
LAB_180025081:
              *puVar15 = uVar13;
            }
          }
          else {
            if ((puVar15 == puVar16) && ((longlong)puVar16 - (longlong)puVar15 >> 3 == 0)) {
              lVar20 = (longlong)puVar15 - (longlong)puVar18 >> 3;
              if (lVar20 == 0x1fffffffffffffff) {
                std::_Xlength_error("vector<T> too long");
                pcVar6 = (code *)swi(3);
                (*pcVar6)();
                return;
              }
              uVar14 = lVar20 + 1;
              uVar13 = (longlong)puVar16 - (longlong)puVar18 >> 3;
              if (0x1fffffffffffffff - (uVar13 >> 1) < uVar13) {
                uVar13 = 0;
              }
              else {
                uVar13 = uVar13 + (uVar13 >> 1);
              }
              if (uVar13 < uVar14) {
                uVar13 = uVar14;
              }
              FUN_1800365c0(&local_30,uVar13);
              puVar16 = local_20;
              puVar18 = local_30;
              puVar15 = puStack_28;
            }
            uVar13 = local_res20;
            if (puVar15 != (ulonglong *)0x0) goto LAB_180025081;
          }
          puVar15 = puVar15 + 1;
          *piVar9 = -1;
          puStack_28 = puVar15;
        }
      }
      else {
        iVar12 = *(int *)(param_1 + 0x1b0) + -1;
        *(int *)(param_1 + 0x1b0) = iVar12;
        local_res20 = (ulonglong)(*(int *)(param_1 + 0x1ac) + 1 + iVar12);
        if ((&local_res20 < puVar15) && (puVar18 <= &local_res20)) {
          lVar20 = (longlong)&local_res20 - (longlong)puVar18;
          if ((puVar15 == puVar16) && ((longlong)puVar16 - (longlong)puVar15 >> 3 == 0)) {
            lVar19 = (longlong)puVar15 - (longlong)puVar18 >> 3;
            if (lVar19 == 0x1fffffffffffffff) {
              std::_Xlength_error("vector<T> too long");
              pcVar6 = (code *)swi(3);
              (*pcVar6)();
              return;
            }
            uVar14 = lVar19 + 1;
            uVar13 = (longlong)puVar16 - (longlong)puVar18 >> 3;
            if (0x1fffffffffffffff - (uVar13 >> 1) < uVar13) {
              uVar13 = 0;
            }
            else {
              uVar13 = uVar13 + (uVar13 >> 1);
            }
            if (uVar13 < uVar14) {
              uVar13 = uVar14;
            }
            FUN_1800365c0(&local_30,uVar13);
            puVar16 = local_20;
            puVar18 = local_30;
            puVar15 = puStack_28;
          }
          if (puVar15 != (ulonglong *)0x0) {
            uVar13 = puVar18[lVar20 >> 3];
LAB_180024ea1:
            *puVar15 = uVar13;
          }
        }
        else {
          if ((puVar15 == puVar16) && ((longlong)puVar16 - (longlong)puVar15 >> 3 == 0)) {
            lVar20 = (longlong)puVar15 - (longlong)puVar18 >> 3;
            if (lVar20 == 0x1fffffffffffffff) {
              std::_Xlength_error("vector<T> too long");
              pcVar6 = (code *)swi(3);
              (*pcVar6)();
              return;
            }
            uVar14 = lVar20 + 1;
            uVar13 = (longlong)puVar16 - (longlong)puVar18 >> 3;
            if (0x1fffffffffffffff - (uVar13 >> 1) < uVar13) {
              uVar13 = 0;
            }
            else {
              uVar13 = uVar13 + (uVar13 >> 1);
            }
            if (uVar13 < uVar14) {
              uVar13 = uVar14;
            }
            FUN_1800365c0(&local_30,uVar13);
            puVar16 = local_20;
            puVar18 = local_30;
            puVar15 = puStack_28;
          }
          uVar13 = local_res20;
          if (puVar15 != (ulonglong *)0x0) goto LAB_180024ea1;
        }
        puVar15 = puVar15 + 1;
        puStack_28 = puVar15;
        if (*(int *)(param_1 + 0x1b0) == 0) {
          *(undefined4 *)(param_1 + 0x1ac) = 0xfffffffe;
        }
      }
    }
    if ((puVar18 != puVar15) && ((*(byte *)(param_1 + 0x30) & 2) != 0)) {
      FUN_180021900(param_1 + 0x18,&local_30);
    }
  }
  if (puVar18 != (ulonglong *)0x0) {
    operator_delete(puVar18);
  }
  return;
}

