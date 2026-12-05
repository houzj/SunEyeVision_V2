
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b2240(undefined8 param_1,char *param_2,longlong param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined4 uVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined1 *puVar12;
  undefined8 *puVar13;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar14;
  undefined1 auStack_148 [32];
  undefined4 uStack_128;
  undefined4 uStack_120;
  undefined1 *puStack_118;
  char cStack_108;
  longlong *plStack_100;
  longlong *plStack_f8;
  undefined4 auStack_f0 [2];
  undefined8 *puStack_e8;
  undefined8 *puStack_e0;
  undefined8 uStack_d8;
  undefined8 *puStack_d0;
  undefined8 *puStack_c8;
  undefined8 uStack_c0;
  longlong lStack_b8;
  undefined8 uStack_b0;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  undefined8 uStack_98;
  ulonglong uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_b0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_148;
  lVar10 = 0;
  puStack_d0 = (undefined8 *)0x0;
  puStack_c8 = (undefined8 *)0x0;
  uStack_c0 = 0;
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  if (*param_2 != '\0') {
    lVar10 = -1;
    do {
      lVar10 = lVar10 + 1;
    } while (param_2[lVar10] != '\0');
  }
  lStack_b8 = param_3;
  FUN_180577de0(&uStack_68,param_2,lVar10);
  FUN_18058cf50(&uStack_68,&UNK_1807cc60c,&puStack_d0);
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  puVar13 = puStack_d0;
  if ((ulonglong)((longlong)puStack_c8 - (longlong)puStack_d0 >> 5) < 3) {
    if ((uRam00000001808793b0 & 1) == 0) {
      uRam00000001808793b0 = uRam00000001808793b0 | 1;
      uRam0000000180879360 = 1;
      lRam0000000180879368 = 0;
      plRam0000000180879370 = (longlong *)0x0;
      uRam0000000180879378 = 0;
      uRam0000000180879380 = 0;
      uRam0000000180879388 = 0;
      uRam0000000180879390 = 0;
      uRam0000000180879398 = 0;
      uRam00000001808793a0 = 0;
      FUN_180745c88(&UNK_18075e4e0);
    }
    plVar4 = plRam0000000180879370;
    lVar10 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
      puVar13 = puStack_d0;
    }
    if (lVar10 == 0) {
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar13 = puStack_d0;
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar13 = puStack_d0;
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
            puVar13 = puStack_d0;
          }
        }
      }
    }
    else {
      iVar6 = *(int *)(lVar10 + 0x40);
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      puVar13 = puStack_d0;
      if (iVar6 < 5) {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        uStack_128 = 0x1b5;
        FUN_18057a4b0(0x180879360,4,&UNK_1807ed058,&UNK_1807ed070);
        puVar13 = puStack_d0;
      }
    }
    if (puVar13 != (undefined8 *)0x0) {
      puVar11 = puVar13;
      if (puVar13 != puStack_c8) {
        do {
          if (0xf < (ulonglong)puVar11[3]) {
            __3_YAXPEAX_Z(*puVar11);
          }
          puVar11[3] = 0xf;
          puVar11[2] = 0;
          *(undefined1 *)puVar11 = 0;
          puVar11 = puVar11 + 4;
        } while (puVar11 != puStack_c8);
      }
      __3_YAXPEAX_Z(puVar13);
    }
  }
  else {
    uStack_90 = 0xf;
    uStack_98 = 0;
    uStack_a8 = 0;
    FUN_180577f30(&uStack_a8,puStack_d0 + 4,0,0xffffffffffffffff);
    puVar11 = puVar13 + 8;
    if (0xf < (ulonglong)puVar13[0xb]) {
      puVar11 = (undefined8 *)*puVar11;
    }
    iVar6 = atoi(puVar11);
    cStack_108 = iVar6 == 1;
    puStack_e8 = (undefined8 *)0x0;
    puStack_e0 = (undefined8 *)0x0;
    uStack_d8 = 0;
    FUN_18058cf50(puVar13,&UNK_1807db468,&puStack_e8);
    puVar13 = puStack_e0;
    auStack_f0[0] = 0;
    puVar11 = puStack_e8;
    if (puStack_e8 != puStack_e0) {
      while( true ) {
        puVar8 = puVar11;
        if (0xf < (ulonglong)puVar11[3]) {
          puVar8 = (undefined8 *)*puVar11;
        }
        uVar7 = atoi(puVar8);
        plStack_100 = (longlong *)0x0;
        plStack_f8 = (longlong *)0x0;
        iVar6 = FUN_1806b1020(0,uVar7,&plStack_100,auStack_f0);
        if (iVar6 != 0) break;
        piVar2 = *(int **)(param_3 + 0x28);
        if (piVar2 == (int *)0x0) {
code_r0x0001806b2593:
          uVar14 = func_0x0001806f5760((undefined8 *)(param_3 + 0x18),*(int *)(param_3 + 0x24) + 1);
code_r0x0001806b25a1:
          **(int **)(param_3 + 0x28) = **(int **)(param_3 + 0x28) + 1;
          lVar10 = func_0x000180579190(uVar14,*(undefined8 *)(param_3 + 0x18));
          *(longlong *)(*(longlong *)(param_3 + 0x28) + 8 + (longlong)*(int *)(param_3 + 0x20) * 8)
               = lVar10;
          *(int *)(param_3 + 0x20) = *(int *)(param_3 + 0x20) + 1;
        }
        else {
          iVar6 = *(int *)(param_3 + 0x20);
          if (*piVar2 <= iVar6) {
            if ((piVar2 == (int *)0x0) ||
               (uVar14 = extraout_XMM0_Da, *piVar2 == *(int *)(param_3 + 0x24)))
            goto code_r0x0001806b2593;
            goto code_r0x0001806b25a1;
          }
          lVar10 = *(longlong *)(piVar2 + (longlong)iVar6 * 2 + 2);
          *(int *)(param_3 + 0x20) = iVar6 + 1;
        }
        if (lVar10 == 0) {
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            lRam0000000180879368 = 0;
            plRam0000000180879370 = (longlong *)0x0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          plVar4 = plRam0000000180879370;
          lVar10 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
          }
          if (lVar10 == 0) {
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar4 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
          }
          else {
            iVar6 = *(int *)(lVar10 + 0x40);
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar4 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
            if (iVar6 < 5) {
              if ((uRam00000001808793b0 & 1) == 0) {
                uRam00000001808793b0 = uRam00000001808793b0 | 1;
                uRam0000000180879360 = 1;
                lRam0000000180879368 = 0;
                plRam0000000180879370 = (longlong *)0x0;
                uRam0000000180879378 = 0;
                uRam0000000180879380 = 0;
                uRam0000000180879388 = 0;
                uRam0000000180879390 = 0;
                uRam0000000180879398 = 0;
                uRam00000001808793a0 = 0;
                FUN_180745c88(&UNK_18075e4e0);
              }
              uStack_128 = 0x1ce;
              uStack_120 = uVar7;
              FUN_18057a4b0(0x180879360,4,&UNK_1807ed228,&UNK_1807ed070);
            }
          }
code_r0x0001806b2acc:
          plVar4 = plStack_f8;
          if (plStack_f8 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_f8 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plStack_f8)(plStack_f8);
              LOCK();
              piVar2 = (int *)((longlong)plVar4 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plStack_f8 + 8))();
              }
            }
          }
          goto code_r0x0001806b2cb9;
        }
        *(undefined4 *)(lVar10 + 0x18) = uVar7;
        *(undefined4 *)(lVar10 + 0x1c) = auStack_f0[0];
        *(uint *)(lVar10 + 0x10) = *(uint *)(lVar10 + 0x10) | 7;
        if (*(longlong *)(lVar10 + 0x20) == 0) {
          puVar8 = (undefined8 *)__2_YAPEAX_K_Z(0x30);
          if (puVar8 != (undefined8 *)0x0) {
            *puVar8 = &UNK_1807c5fa0;
            puVar8[1] = 0;
            puVar8[3] = 0;
            puVar8[4] = 0;
            puVar8[5] = 0;
            puVar8[2] = 0;
          }
          *(undefined8 **)(lVar10 + 0x20) = puVar8;
        }
        lVar10 = *(longlong *)(lVar10 + 0x20);
        if (lVar10 == 0) {
          cVar5 = FUN_18057a5b0(4);
          if (cVar5 != '\0') {
            if ((uRam00000001808793b0 & 1) == 0) {
              uRam00000001808793b0 = uRam00000001808793b0 | 1;
              uRam0000000180879360 = 1;
              lRam0000000180879368 = 0;
              plRam0000000180879370 = (longlong *)0x0;
              uRam0000000180879378 = 0;
              uRam0000000180879380 = 0;
              uRam0000000180879388 = 0;
              uRam0000000180879390 = 0;
              uRam0000000180879398 = 0;
              uRam00000001808793a0 = 0;
              FUN_180745c88(&UNK_18075e4e0);
            }
            uStack_128 = 0x1d9;
            FUN_18057a4b0(0x180879360,4,&UNK_1807ed210,&UNK_1807ed070);
          }
          plVar4 = plStack_f8;
          if (plStack_f8 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_f8 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plStack_f8)(plStack_f8);
              LOCK();
              piVar2 = (int *)((longlong)plVar4 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plStack_f8 + 8))();
              }
            }
          }
          goto code_r0x0001806b2cb9;
        }
        if (cStack_108 == '\0') {
          uStack_70 = 0xf;
          uStack_78 = 0;
          uStack_88 = 0;
          FUN_180577de0(&uStack_88,&UNK_1807c90ad,0);
          iVar6 = (**(code **)(*plStack_100 + 0x10))(plStack_100,&uStack_a8,&uStack_88);
          if (iVar6 == 0) {
            lVar10 = FUN_180571630(lVar10);
            if (lVar10 == 0) {
              cVar5 = FUN_18057a5b0(4);
              if (cVar5 != '\0') {
                uVar9 = FUN_18057a310();
                uStack_128 = 0x1f0;
                FUN_18057a4b0(uVar9,4,&UNK_1807ed1d8,&UNK_1807ed070);
              }
              if (0xf < uStack_70) {
                __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
              }
              uStack_70 = 0xf;
              uStack_78 = 0;
              uStack_88 = 0;
              goto code_r0x0001806b2acc;
            }
            cVar5 = FUN_18057a5b0(1);
            if (cVar5 != '\0') {
              puVar12 = &uStack_a8;
              if (0xf < uStack_90) {
                puVar12 = (undefined1 *)CONCAT71(uStack_a7,uStack_a8);
              }
              uVar9 = FUN_18057a310();
              uStack_128 = 500;
              uStack_120 = uVar7;
              puStack_118 = puVar12;
              FUN_18057a4b0(uVar9,1,&UNK_1807ed1b8,&UNK_1807ed070);
            }
            *(uint *)(lVar10 + 0x10) = *(uint *)(lVar10 + 0x10) | 1;
            puVar12 = *(undefined1 **)(lVar10 + 0x18);
            if (puVar12 == puRam000000018085ce30) {
              FUN_180571410(lVar10 + 0x18,&uStack_a8);
            }
            else if (puVar12 != &uStack_a8) {
              FUN_180577f30(puVar12,&uStack_a8,0,0xffffffffffffffff);
            }
            *(uint *)(lVar10 + 0x10) = *(uint *)(lVar10 + 0x10) | 2;
            puVar12 = *(undefined1 **)(lVar10 + 0x20);
            if (puVar12 == puRam000000018085ce30) {
              FUN_180571410(lVar10 + 0x20,&uStack_88);
            }
            else if (puVar12 != &uStack_88) {
              FUN_180577f30(puVar12,&uStack_88,0,0xffffffffffffffff);
            }
          }
          if (0xf < uStack_70) {
            __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
          }
        }
        else {
          cVar5 = FUN_18057a5b0(1);
          if (cVar5 != '\0') {
            uVar9 = FUN_18057a310();
            uStack_128 = 0x1e0;
            uStack_120 = uVar7;
            FUN_18057a4b0(uVar9,1,&UNK_1807ed1f0,&UNK_1807ed070);
          }
          iVar6 = FUN_1806b5e00(plStack_100,&uStack_a8,lVar10);
          plVar4 = plStack_f8;
          if (iVar6 != 0) {
            if (plStack_f8 != (longlong *)0x0) {
              LOCK();
              plVar1 = plStack_f8 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plStack_f8)(plStack_f8);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plStack_f8 + 8))();
                }
              }
            }
            goto code_r0x0001806b2cad;
          }
        }
        plVar4 = plStack_f8;
        if (plStack_f8 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_f8 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_f8)(plStack_f8);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_f8 + 8))();
            }
          }
        }
        puVar11 = puVar11 + 4;
        param_3 = lStack_b8;
        if (puVar11 == puVar13) goto code_r0x0001806b2cad;
      }
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        lRam0000000180879368 = 0;
        plRam0000000180879370 = (longlong *)0x0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      plVar4 = plRam0000000180879370;
      lVar10 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar10 == 0) {
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar4 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar4)(plVar4);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
            }
          }
        }
      }
      else {
        iVar3 = *(int *)(lVar10 + 0x40);
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar4 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar4)(plVar4);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
            }
          }
        }
        if (iVar3 < 5) {
          puVar12 = &uStack_a8;
          if (0xf < uStack_90) {
            puVar12 = (undefined1 *)CONCAT71(uStack_a7,uStack_a8);
          }
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            lRam0000000180879368 = 0;
            plRam0000000180879370 = (longlong *)0x0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          uStack_128 = 0x1c6;
          uStack_120 = uVar7;
          puStack_118 = puVar12;
          FUN_18057a4b0(0x180879360,4,&UNK_1807ed020,&UNK_1807ed070);
        }
      }
      plVar4 = plStack_f8;
      if (plStack_f8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_f8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_f8)(plStack_f8);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_f8 + 8))();
          }
        }
      }
code_r0x0001806b2cad:
      if (iVar6 != 0) {
code_r0x0001806b2cb9:
        puVar11 = puStack_e0;
        puVar13 = puStack_e8;
        if (puStack_e8 != (undefined8 *)0x0) {
          for (; puVar13 != puVar11; puVar13 = puVar13 + 4) {
            if (0xf < (ulonglong)puVar13[3]) {
              __3_YAXPEAX_Z(*puVar13);
            }
            puVar13[3] = 0xf;
            puVar13[2] = 0;
            *(undefined1 *)puVar13 = 0;
          }
          __3_YAXPEAX_Z(puStack_e8);
          puStack_e8 = (undefined8 *)0x0;
          puStack_e0 = (undefined8 *)0x0;
          uStack_d8 = 0;
        }
        if (0xf < uStack_90) {
          __3_YAXPEAX_Z(CONCAT71(uStack_a7,uStack_a8));
        }
        puVar8 = puStack_c8;
        puVar11 = puStack_d0;
        uStack_90 = 0xf;
        uStack_98 = 0;
        uStack_a8 = 0;
        puVar13 = puStack_d0;
        if (puStack_d0 != (undefined8 *)0x0) {
          for (; puVar13 != puVar8; puVar13 = puVar13 + 4) {
            if (0xf < (ulonglong)puVar13[3]) {
              __3_YAXPEAX_Z(*puVar13);
            }
            puVar13[3] = 0xf;
            puVar13[2] = 0;
            *(undefined1 *)puVar13 = 0;
          }
          __3_YAXPEAX_Z(puVar11);
        }
        goto code_r0x0001806b2e22;
      }
    }
    if (puStack_e8 != (undefined8 *)0x0) {
      __Orphan_all__Container_base0_std__QEAAXXZ(&puStack_e8);
      puVar11 = puStack_e0;
      for (puVar13 = puStack_e8; puVar13 != puVar11; puVar13 = puVar13 + 4) {
        if (0xf < (ulonglong)puVar13[3]) {
          __3_YAXPEAX_Z(*puVar13);
        }
        puVar13[3] = 0xf;
        puVar13[2] = 0;
        *(undefined1 *)puVar13 = 0;
      }
      __3_YAXPEAX_Z(puStack_e8);
      puStack_e8 = (undefined8 *)0x0;
      puStack_e0 = (undefined8 *)0x0;
      uStack_d8 = 0;
    }
    if (0xf < uStack_90) {
      __3_YAXPEAX_Z(CONCAT71(uStack_a7,uStack_a8));
    }
    uStack_90 = 0xf;
    uStack_98 = 0;
    uStack_a8 = 0;
    FUN_18059f930(&puStack_d0);
  }
code_r0x0001806b2e22:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_148);
  return;
}

