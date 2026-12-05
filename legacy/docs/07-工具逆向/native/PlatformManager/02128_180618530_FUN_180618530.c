
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180618530(undefined8 param_1,longlong param_2,longlong param_3,longlong *param_4)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  longlong *plVar4;
  longlong *plVar5;
  char cVar6;
  undefined4 uVar7;
  int iVar8;
  undefined8 uVar9;
  longlong lVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong lVar13;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_d8 [32];
  undefined4 uStack_b8;
  char *pcStack_b0;
  longlong *plStack_a8;
  longlong lStack_a0;
  longlong lStack_98;
  longlong lStack_90;
  longlong *plStack_88;
  undefined8 uStack_80;
  char acStack_78 [32];
  ulonglong uStack_58;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  lStack_98 = param_2;
  lStack_90 = param_3;
  plStack_88 = param_4;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    uStack_b8 = 0x98e;
    FUN_18057a4b0(uVar9,2,&UNK_1807de9d8,&UNK_1807dea10);
  }
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  cVar6 = FUN_1805f5520(0x180879580);
  if (cVar6 == '\0') {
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
    plVar11 = plRam0000000180879370;
    lVar10 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar10 == 0) {
      if (plVar11 != (longlong *)0x0) {
        LOCK();
        plVar12 = plVar11 + 1;
        *(int *)plVar12 = (int)*plVar12 + -1;
        UNLOCK();
        if ((int)*plVar12 == 0) {
          (**(code **)*plVar11)(plVar11);
          LOCK();
          piVar1 = (int *)((longlong)plVar11 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar11 + 8))(plVar11);
          }
        }
      }
    }
    else {
      iVar8 = *(int *)(lVar10 + 0x40);
      if (plVar11 != (longlong *)0x0) {
        LOCK();
        plVar12 = plVar11 + 1;
        *(int *)plVar12 = (int)*plVar12 + -1;
        UNLOCK();
        if ((int)*plVar12 == 0) {
          (**(code **)*plVar11)(plVar11);
          LOCK();
          piVar1 = (int *)((longlong)plVar11 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar11 + 8))(plVar11);
          }
        }
      }
      if (iVar8 < 5) {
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
        uStack_b8 = 0x996;
        FUN_18057a4b0(0x180879360,4,&UNK_1807cca48,&UNK_1807dea10);
      }
    }
    iVar8 = -0x1ffff8e8;
  }
  else {
    lStack_a0 = 0;
    plStack_a8 = (longlong *)FUN_18058c5d0(extraout_XMM0_Da,0,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805dd720(0x180879580,&plStack_a8);
    plVar11 = plStack_a8;
    if (lStack_a0 == 0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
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
        uStack_b8 = 0x99f;
        FUN_18057a4b0(0x180879360,4,&UNK_1807de9a0,&UNK_1807dea10);
      }
      iVar8 = -0x1ffffcea;
      plVar12 = (longlong *)*plStack_a8;
      *plStack_a8 = (longlong)plStack_a8;
      plStack_a8[1] = (longlong)plStack_a8;
      plVar11 = plStack_a8;
      if (plVar12 != plStack_a8) {
        do {
          plVar4 = (longlong *)*plVar12;
          plVar5 = (longlong *)plVar12[3];
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar5 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            plVar11 = plStack_a8;
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar11 = plStack_a8;
              if (*piVar1 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
                plVar11 = plStack_a8;
              }
            }
          }
          __3_YAXPEAX_Z(plVar12);
          plVar12 = plVar4;
          param_2 = lStack_98;
        } while (plVar4 != plVar11);
      }
    }
    else {
      for (plVar12 = (longlong *)*plStack_a8; plVar12 != plVar11; plVar12 = (longlong *)*plVar12) {
        uVar7 = (**(code **)(*(longlong *)plVar12[2] + 0xf0))();
        iVar8 = (**(code **)(*(longlong *)(plVar12[2] + 0x218) + 0x28))();
        if ((iVar8 == 0) &&
           (cVar6 = (**(code **)(*(longlong *)(plVar12[2] + 0x218) + 0x18))(), cVar6 != '\0')) {
          cVar6 = FUN_18057a5b0(4);
          if (cVar6 != '\0') {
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
            pcStack_b0 = (char *)CONCAT44(pcStack_b0._4_4_,uVar7);
            uStack_b8 = 0x9b3;
            FUN_18057a4b0(0x180879360,4,&UNK_1807de620,&UNK_1807dea10);
          }
          iVar8 = -0x1ffffd00;
          plVar12 = (longlong *)*plVar11;
          *plVar11 = (longlong)plVar11;
          plVar11[1] = (longlong)plVar11;
          if (plVar12 != plVar11) {
            do {
              plVar4 = (longlong *)*plVar12;
              plVar5 = (longlong *)plVar12[3];
              if (plVar5 != (longlong *)0x0) {
                LOCK();
                plVar2 = plVar5 + 1;
                *(int *)plVar2 = (int)*plVar2 + -1;
                UNLOCK();
                plVar11 = plStack_a8;
                if ((int)*plVar2 == 0) {
                  (**(code **)*plVar5)(plVar5);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar5 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  plVar11 = plStack_a8;
                  if (*piVar1 == 0) {
                    (**(code **)(*plVar5 + 8))(plVar5);
                    plVar11 = plStack_a8;
                  }
                }
              }
              __3_YAXPEAX_Z(plVar12);
              plVar12 = plVar4;
              param_2 = lStack_98;
            } while (plVar4 != plVar11);
          }
          goto code_r0x000180618d45;
        }
      }
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      iVar8 = FUN_1805e3430(0x180879580,10999,0xffffffff);
      if (iVar8 == 0) {
        acStack_78[0] = '\0';
        acStack_78[1] = '\0';
        acStack_78[2] = '\0';
        acStack_78[3] = '\0';
        acStack_78[4] = '\0';
        acStack_78[5] = '\0';
        acStack_78[6] = '\0';
        acStack_78[7] = '\0';
        acStack_78[8] = '\0';
        acStack_78[9] = '\0';
        acStack_78[10] = '\0';
        acStack_78[0xb] = '\0';
        acStack_78[0xc] = '\0';
        acStack_78[0xd] = '\0';
        acStack_78[0xe] = '\0';
        acStack_78[0xf] = '\0';
        acStack_78[0x10] = '\0';
        acStack_78[0x11] = '\0';
        acStack_78[0x12] = '\0';
        acStack_78[0x13] = '\0';
        acStack_78[0x14] = '\0';
        acStack_78[0x15] = '\0';
        acStack_78[0x16] = '\0';
        acStack_78[0x17] = '\0';
        acStack_78[0x18] = '\0';
        acStack_78[0x19] = '\0';
        acStack_78[0x1a] = '\0';
        acStack_78[0x1b] = '\0';
        acStack_78[0x1c] = '\0';
        acStack_78[0x1d] = '\0';
        acStack_78[0x1e] = '\0';
        acStack_78[0x1f] = 0;
        _snprintf(acStack_78,0x1f,&UNK_1807c90b0,0x7d5);
        lVar10 = -1;
        do {
          lVar13 = lVar10;
          lVar10 = lVar13 + 1;
        } while (acStack_78[lVar13 + 1] != '\0');
        iVar8 = FUN_1806203a0(param_1,acStack_78,lVar13 + 2,1);
        if (iVar8 == 0) {
          plVar12 = (longlong *)*plVar11;
          *plVar11 = (longlong)plVar11;
          plVar11[1] = (longlong)plVar11;
          if (plVar12 != plVar11) {
            do {
              plVar4 = (longlong *)*plVar12;
              plVar5 = (longlong *)plVar12[3];
              if (plVar5 != (longlong *)0x0) {
                LOCK();
                plVar2 = plVar5 + 1;
                *(int *)plVar2 = (int)*plVar2 + -1;
                UNLOCK();
                plVar11 = plStack_a8;
                if ((int)*plVar2 == 0) {
                  (**(code **)*plVar5)(plVar5);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar5 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  plVar11 = plStack_a8;
                  if (*piVar1 == 0) {
                    (**(code **)(*plVar5 + 8))(plVar5);
                    plVar11 = plStack_a8;
                  }
                }
              }
              __3_YAXPEAX_Z(plVar12);
              plVar12 = plVar4;
              param_2 = lStack_98;
            } while (plVar4 != plVar11);
          }
          __3_YAXPEAX_Z(plVar11);
          _snprintf(param_2,lStack_90 + -1,&UNK_1807d7774);
          goto code_r0x000180618d65;
        }
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18057a310();
          pcStack_b0 = acStack_78;
          uStack_b8 = 0x9db;
          FUN_18057a4b0(uVar9,4,&UNK_1807deae0,&UNK_1807dea10);
        }
        plVar12 = (longlong *)*plVar11;
        *plVar11 = (longlong)plVar11;
        plVar11[1] = (longlong)plVar11;
        if (plVar12 != plVar11) {
          do {
            plVar4 = (longlong *)*plVar12;
            plVar5 = (longlong *)plVar12[3];
            if (plVar5 != (longlong *)0x0) {
              LOCK();
              plVar2 = plVar5 + 1;
              *(int *)plVar2 = (int)*plVar2 + -1;
              UNLOCK();
              plVar11 = plStack_a8;
              if ((int)*plVar2 == 0) {
                (**(code **)*plVar5)(plVar5);
                LOCK();
                piVar1 = (int *)((longlong)plVar5 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                plVar11 = plStack_a8;
                if (*piVar1 == 0) {
                  (**(code **)(*plVar5 + 8))(plVar5);
                  plVar11 = plStack_a8;
                }
              }
            }
            __3_YAXPEAX_Z(plVar12);
            plVar12 = plVar4;
            param_2 = lStack_98;
          } while (plVar4 != plVar11);
        }
      }
      else {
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
        plVar12 = plRam0000000180879370;
        lVar10 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
          plVar11 = plStack_a8;
        }
        if (lVar10 == 0) {
          if (plVar12 != (longlong *)0x0) {
            LOCK();
            plVar4 = plVar12 + 1;
            *(int *)plVar4 = (int)*plVar4 + -1;
            UNLOCK();
            plVar11 = plStack_a8;
            if ((int)*plVar4 == 0) {
              (**(code **)*plVar12)(plVar12);
              LOCK();
              piVar1 = (int *)((longlong)plVar12 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar11 = plStack_a8;
              if (*piVar1 == 0) {
                (**(code **)(*plVar12 + 8))(plVar12);
                plVar11 = plStack_a8;
              }
            }
          }
        }
        else {
          iVar3 = *(int *)(lVar10 + 0x40);
          if (plVar12 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar12 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            if ((int)*plVar11 == 0) {
              (**(code **)*plVar12)(plVar12);
              LOCK();
              piVar1 = (int *)((longlong)plVar12 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar12 + 8))(plVar12);
              }
            }
          }
          plVar11 = plStack_a8;
          if (iVar3 < 5) {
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
            pcStack_b0 = (char *)CONCAT44(pcStack_b0._4_4_,iVar8);
            uStack_b8 = 0x9e1;
            FUN_18057a4b0(0x180879360,4,&UNK_1807deaa8,&UNK_1807dea10);
            plVar11 = plStack_a8;
          }
        }
        plVar12 = (longlong *)*plVar11;
        *plVar11 = (longlong)plVar11;
        plVar11[1] = (longlong)plVar11;
        if (plVar12 != plVar11) {
          do {
            plVar4 = (longlong *)*plVar12;
            plVar5 = (longlong *)plVar12[3];
            if (plVar5 != (longlong *)0x0) {
              LOCK();
              plVar2 = plVar5 + 1;
              *(int *)plVar2 = (int)*plVar2 + -1;
              UNLOCK();
              plVar11 = plStack_a8;
              if ((int)*plVar2 == 0) {
                (**(code **)*plVar5)(plVar5);
                LOCK();
                piVar1 = (int *)((longlong)plVar5 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                plVar11 = plStack_a8;
                if (*piVar1 == 0) {
                  (**(code **)(*plVar5 + 8))(plVar5);
                  plVar11 = plStack_a8;
                }
              }
            }
            __3_YAXPEAX_Z(plVar12);
            plVar12 = plVar4;
            param_2 = lStack_98;
          } while (plVar4 != plVar11);
        }
      }
    }
code_r0x000180618d45:
    __3_YAXPEAX_Z(plVar11);
  }
  _snprintf(param_2,lStack_90 + -1,&UNK_1807d7c04,iVar8);
code_r0x000180618d65:
  lVar10 = -1;
  do {
    lVar10 = lVar10 + 1;
  } while (*(char *)(param_2 + lVar10) != '\0');
  *plStack_88 = lVar10;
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
  plVar11 = plRam0000000180879370;
  lVar10 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar10 == 0) {
    if (plVar11 != (longlong *)0x0) {
      LOCK();
      plVar12 = plVar11 + 1;
      lVar10 = *plVar12;
      *(int *)plVar12 = (int)*plVar12 + -1;
      UNLOCK();
      if ((int)lVar10 == 1) {
        (**(code **)*plVar11)(plVar11);
        LOCK();
        piVar1 = (int *)((longlong)plVar11 + 0xc);
        iVar8 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar8 == 1) {
          (**(code **)(*plVar11 + 8))(plVar11);
        }
      }
    }
  }
  else {
    iVar8 = *(int *)(lVar10 + 0x40);
    if (plVar11 != (longlong *)0x0) {
      LOCK();
      plVar12 = plVar11 + 1;
      lVar10 = *plVar12;
      *(int *)plVar12 = (int)*plVar12 + -1;
      UNLOCK();
      if ((int)lVar10 == 1) {
        (**(code **)*plVar11)(plVar11);
        LOCK();
        piVar1 = (int *)((longlong)plVar11 + 0xc);
        iVar3 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar3 == 1) {
          (**(code **)(*plVar11 + 8))(plVar11);
        }
      }
    }
    if (iVar8 < 3) {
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
      uStack_b8 = 0x9e7;
      FUN_18057a4b0(0x180879360,2,&UNK_1807dea80,&UNK_1807dea10);
    }
  }
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_d8);
  return;
}

