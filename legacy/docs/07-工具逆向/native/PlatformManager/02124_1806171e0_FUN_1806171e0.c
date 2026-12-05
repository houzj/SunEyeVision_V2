
int FUN_1806171e0(undefined8 param_1,undefined8 param_2,undefined4 param_3)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  bool bVar5;
  longlong lVar6;
  char cVar7;
  undefined4 uVar8;
  int iVar9;
  undefined8 uVar10;
  longlong *plVar11;
  longlong *plVar12;
  undefined4 extraout_XMM0_Da;
  longlong *plStack_30;
  longlong lStack_28;
  
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  cVar7 = FUN_1805f5520(0x180879580);
  if (cVar7 == '\0') {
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
    lVar6 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar6 == 0) {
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
    }
    else {
      iVar9 = *(int *)(lVar6 + 0x40);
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
      if (iVar9 < 5) {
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
        FUN_18057a4b0(0x180879360,4,&UNK_1807de688,&UNK_1807de528,0x85c);
      }
    }
    iVar9 = -0x1ffff8e8;
  }
  else {
    lStack_28 = 0;
    plStack_30 = (longlong *)FUN_18058c5d0(extraout_XMM0_Da,0,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805dd720(0x180879580,&plStack_30);
    plVar12 = plStack_30;
    if (lStack_28 == 0) {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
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
        FUN_18057a4b0(0x180879360,4,&UNK_1807de648,&UNK_1807de528,0x86b);
      }
      plVar12 = (longlong *)*plStack_30;
      *plStack_30 = (longlong)plStack_30;
      plStack_30[1] = (longlong)plStack_30;
      plVar11 = plStack_30;
      if (plVar12 != plStack_30) {
        do {
          plVar3 = (longlong *)*plVar12;
          plVar4 = (longlong *)plVar12[3];
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar4 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            plVar11 = plStack_30;
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar1 = (int *)((longlong)plVar4 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar11 = plStack_30;
              if (*piVar1 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
                plVar11 = plStack_30;
              }
            }
          }
          __3_YAXPEAX_Z(plVar12);
          plVar12 = plVar3;
        } while (plVar3 != plVar11);
      }
      __3_YAXPEAX_Z(plVar11);
      iVar9 = -0x1ffffcea;
    }
    else {
      plVar11 = (longlong *)*plStack_30;
      bVar5 = true;
      if (plVar11 != plStack_30) {
        do {
          uVar8 = (**(code **)(*(longlong *)plVar11[2] + 0xf0))();
          iVar9 = (**(code **)(*(longlong *)(plVar11[2] + 0x218) + 0x28))();
          if (iVar9 == 0) {
            bVar5 = false;
            cVar7 = (**(code **)(*(longlong *)(plVar11[2] + 0x218) + 0x18))();
            if (cVar7 != '\0') {
              cVar7 = FUN_18057a5b0(4);
              if (cVar7 != '\0') {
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
                FUN_18057a4b0(0x180879360,4,&UNK_1807de620,&UNK_1807de528,0x880,uVar8);
              }
              plVar11 = (longlong *)*plVar12;
              *plVar12 = (longlong)plVar12;
              plVar12[1] = (longlong)plVar12;
              if (plVar11 != plVar12) {
                do {
                  plVar3 = (longlong *)*plVar11;
                  plVar4 = (longlong *)plVar11[3];
                  if (plVar4 != (longlong *)0x0) {
                    LOCK();
                    plVar2 = plVar4 + 1;
                    *(int *)plVar2 = (int)*plVar2 + -1;
                    UNLOCK();
                    plVar12 = plStack_30;
                    if ((int)*plVar2 == 0) {
                      (**(code **)*plVar4)(plVar4);
                      LOCK();
                      piVar1 = (int *)((longlong)plVar4 + 0xc);
                      *piVar1 = *piVar1 + -1;
                      UNLOCK();
                      plVar12 = plStack_30;
                      if (*piVar1 == 0) {
                        (**(code **)(*plVar4 + 8))(plVar4);
                        plVar12 = plStack_30;
                      }
                    }
                  }
                  __3_YAXPEAX_Z(plVar11);
                  plVar11 = plVar3;
                } while (plVar3 != plVar12);
              }
              __3_YAXPEAX_Z(plVar12);
              return -0x1ffffd00;
            }
          }
          plVar11 = (longlong *)*plVar11;
        } while (plVar11 != plVar12);
        if (!bVar5) {
          if ((uRam000000018087957c & 1) == 0) {
            uRam000000018087957c = uRam000000018087957c | 1;
            FUN_1805d2e40();
            FUN_180745c88(&UNK_18075ec30);
          }
          iVar9 = FUN_1805e2f90(0x180879580,10999,param_2,param_3);
          if (iVar9 != 0) {
            cVar7 = FUN_18057a5b0(4);
            if (cVar7 != '\0') {
              uVar10 = FUN_18057a310();
              FUN_18057a4b0(uVar10,4,&UNK_1807de6c8,&UNK_1807de528,0x8a7,10999,iVar9);
            }
            plVar11 = (longlong *)*plVar12;
            *plVar12 = (longlong)plVar12;
            plVar12[1] = (longlong)plVar12;
            if (plVar11 != plVar12) {
              do {
                plVar3 = (longlong *)*plVar11;
                plVar4 = (longlong *)plVar11[3];
                if (plVar4 != (longlong *)0x0) {
                  LOCK();
                  plVar2 = plVar4 + 1;
                  *(int *)plVar2 = (int)*plVar2 + -1;
                  UNLOCK();
                  plVar12 = plStack_30;
                  if ((int)*plVar2 == 0) {
                    (**(code **)*plVar4)(plVar4);
                    LOCK();
                    piVar1 = (int *)((longlong)plVar4 + 0xc);
                    *piVar1 = *piVar1 + -1;
                    UNLOCK();
                    plVar12 = plStack_30;
                    if (*piVar1 == 0) {
                      (**(code **)(*plVar4 + 8))(plVar4);
                      plVar12 = plStack_30;
                    }
                  }
                }
                __3_YAXPEAX_Z(plVar11);
                plVar11 = plVar3;
              } while (plVar3 != plVar12);
            }
            __3_YAXPEAX_Z(plVar12);
            return iVar9;
          }
          plVar11 = (longlong *)*plVar12;
          *plVar12 = (longlong)plVar12;
          plVar12[1] = (longlong)plVar12;
          if (plVar11 != plVar12) {
            do {
              plVar3 = (longlong *)*plVar11;
              plVar4 = (longlong *)plVar11[3];
              if (plVar4 != (longlong *)0x0) {
                LOCK();
                plVar2 = plVar4 + 1;
                *(int *)plVar2 = (int)*plVar2 + -1;
                UNLOCK();
                plVar12 = plStack_30;
                if ((int)*plVar2 == 0) {
                  (**(code **)*plVar4)(plVar4);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar4 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  plVar12 = plStack_30;
                  if (*piVar1 == 0) {
                    (**(code **)(*plVar4 + 8))(plVar4);
                    plVar12 = plStack_30;
                  }
                }
              }
              __3_YAXPEAX_Z(plVar11);
              plVar11 = plVar3;
            } while (plVar3 != plVar12);
          }
          __3_YAXPEAX_Z(plVar12);
          return 0;
        }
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
      plVar11 = plRam0000000180879370;
      lVar6 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
        plVar12 = plStack_30;
      }
      if (lVar6 == 0) {
        if (plVar11 != (longlong *)0x0) {
          LOCK();
          plVar3 = plVar11 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          plVar12 = plStack_30;
          if ((int)*plVar3 == 0) {
            (**(code **)*plVar11)(plVar11);
            LOCK();
            piVar1 = (int *)((longlong)plVar11 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar12 = plStack_30;
            if (*piVar1 == 0) {
              (**(code **)(*plVar11 + 8))(plVar11);
              plVar12 = plStack_30;
            }
          }
        }
      }
      else {
        iVar9 = *(int *)(lVar6 + 0x40);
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
        plVar12 = plStack_30;
        if (iVar9 < 5) {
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
          FUN_18057a4b0(0x180879360,4,&UNK_1807de5f0,&UNK_1807de528,0x88f);
          plVar12 = plStack_30;
        }
      }
      plVar11 = (longlong *)*plVar12;
      *plVar12 = (longlong)plVar12;
      plVar12[1] = (longlong)plVar12;
      if (plVar11 != plVar12) {
        do {
          plVar3 = (longlong *)*plVar11;
          plVar4 = (longlong *)plVar11[3];
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar4 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            plVar12 = plStack_30;
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar1 = (int *)((longlong)plVar4 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar12 = plStack_30;
              if (*piVar1 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
                plVar12 = plStack_30;
              }
            }
          }
          __3_YAXPEAX_Z(plVar11);
          plVar11 = plVar3;
        } while (plVar3 != plVar12);
      }
      __3_YAXPEAX_Z(plVar12);
      iVar9 = -0x1ffffce3;
    }
  }
  return iVar9;
}

