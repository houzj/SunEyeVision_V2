
undefined8 FUN_180698dd0(undefined8 param_1,longlong *param_2)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  int iVar4;
  longlong lVar5;
  char cVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  longlong *plVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong *plStack_50;
  longlong *plStack_48;
  longlong *plStack_40;
  longlong *plStack_38;
  
  if (param_2[1] == 0) {
    uVar9 = 0;
  }
  else {
    cVar6 = FUN_18057a5b0(1);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      FUN_18057a4b0(uVar9,1,&UNK_1807d9e38,&UNK_1807e9e00,0x177);
    }
    uVar9 = 0;
    plVar10 = *(longlong **)*param_2;
    if (plVar10 != (longlong *)*param_2) {
      do {
        if (plVar10[6] == 0) {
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
          lVar5 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
          }
          if (lVar5 == 0) {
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
            iVar4 = *(int *)(lVar5 + 0x40);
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
            if (iVar4 < 1) {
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
              FUN_18057a4b0(0x180879360,0,&UNK_1807d9f80,&UNK_1807e9e00,0x183,(int)plVar10[4]);
            }
          }
        }
        else {
          FUN_1806985d0(param_1,&plStack_50,(int)plVar10[4]);
          plVar11 = plStack_50;
          if (plStack_50 == (longlong *)0x0) {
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
            lVar5 = lRam0000000180879368;
            if (plRam0000000180879370 != (longlong *)0x0) {
              LOCK();
              *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
              UNLOCK();
            }
            if (lVar5 == 0) {
              if (plVar11 != (longlong *)0x0) {
                LOCK();
                plVar10 = plVar11 + 1;
                *(int *)plVar10 = (int)*plVar10 + -1;
                UNLOCK();
                if ((int)*plVar10 == 0) {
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
              iVar4 = *(int *)(lVar5 + 0x40);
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
              if (iVar4 < 5) {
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
                FUN_18057a4b0(0x180879360,4,&UNK_1807e9ce0,&UNK_1807e9e00,0x189,(int)plVar10[4]);
              }
            }
            plVar10 = plStack_48;
            uVar9 = 0xe0000302;
            if (plStack_48 != (longlong *)0x0) {
              LOCK();
              plVar11 = plStack_48 + 1;
              *(int *)plVar11 = (int)*plVar11 + -1;
              UNLOCK();
              if ((int)*plVar11 == 0) {
                (**(code **)*plStack_48)(plStack_48);
                LOCK();
                piVar1 = (int *)((longlong)plVar10 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plStack_48 + 8))();
                }
              }
            }
            break;
          }
          uVar7 = (**(code **)(*plStack_50 + 0x58))(plStack_50);
          plVar12 = *(longlong **)plVar10[5];
          if (plVar12 != (longlong *)plVar10[5]) {
            do {
              FUN_1806985d0(param_1,&plStack_40,(int)plVar12[2]);
              plVar3 = plStack_40;
              if (plStack_40 == (longlong *)0x0) {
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
                lVar5 = lRam0000000180879368;
                if (plRam0000000180879370 != (longlong *)0x0) {
                  LOCK();
                  *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
                  UNLOCK();
                }
                if (lVar5 == 0) {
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
                  iVar4 = *(int *)(lVar5 + 0x40);
                  if (plVar11 != (longlong *)0x0) {
                    LOCK();
                    plVar3 = plVar11 + 1;
                    *(int *)plVar3 = (int)*plVar3 + -1;
                    UNLOCK();
                    if ((int)*plVar3 == 0) {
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
                  if (iVar4 < 5) {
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
                    FUN_18057a4b0(0x180879360,4,&UNK_1807e9c90,&UNK_1807e9e00,0x194,(int)plVar10[4],
                                  (int)plVar12[2]);
                  }
                }
                plVar11 = plStack_38;
                uVar9 = 0xe0000302;
                if (plStack_38 != (longlong *)0x0) {
                  LOCK();
                  plVar12 = plStack_38 + 1;
                  *(int *)plVar12 = (int)*plVar12 + -1;
                  UNLOCK();
                  if ((int)*plVar12 == 0) {
                    (**(code **)*plStack_38)(plStack_38);
                    LOCK();
                    piVar1 = (int *)((longlong)plVar11 + 0xc);
                    *piVar1 = *piVar1 + -1;
                    UNLOCK();
                    if (*piVar1 == 0) {
                      (**(code **)(*plStack_38 + 8))();
                    }
                  }
                }
                break;
              }
              uVar8 = (**(code **)(*plStack_40 + 0x58))(plStack_40);
              (**(code **)(*plVar11 + 0xb8))(plVar11,uVar8);
              (**(code **)(*plVar3 + 0xc0))(plVar3,uVar7);
              plVar3 = plStack_38;
              if (plStack_38 != (longlong *)0x0) {
                LOCK();
                plVar2 = plStack_38 + 1;
                *(int *)plVar2 = (int)*plVar2 + -1;
                UNLOCK();
                plVar11 = plStack_50;
                if ((int)*plVar2 == 0) {
                  (**(code **)*plStack_38)(plStack_38);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar3 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  plVar11 = plStack_50;
                  if (*piVar1 == 0) {
                    (**(code **)(*plStack_38 + 8))();
                    plVar11 = plStack_50;
                  }
                }
              }
              plVar12 = (longlong *)*plVar12;
            } while (plVar12 != (longlong *)plVar10[5]);
          }
          plVar11 = plStack_48;
          if (plStack_48 != (longlong *)0x0) {
            LOCK();
            plVar12 = plStack_48 + 1;
            *(int *)plVar12 = (int)*plVar12 + -1;
            UNLOCK();
            if ((int)*plVar12 == 0) {
              (**(code **)*plStack_48)(plStack_48);
              LOCK();
              piVar1 = (int *)((longlong)plVar11 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_48 + 8))();
              }
            }
          }
        }
        if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
          plVar11 = (longlong *)plVar10[2];
          if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
            cVar6 = *(char *)(*plVar11 + 0x19);
            plVar10 = plVar11;
            plVar11 = (longlong *)*plVar11;
            while (cVar6 == '\0') {
              cVar6 = *(char *)(*plVar11 + 0x19);
              plVar10 = plVar11;
              plVar11 = (longlong *)*plVar11;
            }
          }
          else {
            cVar6 = *(char *)(plVar10[1] + 0x19);
            plVar12 = (longlong *)plVar10[1];
            plVar11 = plVar10;
            while ((plVar10 = plVar12, cVar6 == '\0' && (plVar11 == (longlong *)plVar10[2]))) {
              cVar6 = *(char *)(plVar10[1] + 0x19);
              plVar12 = (longlong *)plVar10[1];
              plVar11 = plVar10;
            }
          }
        }
      } while (plVar10 != (longlong *)*param_2);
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
    plVar10 = plRam0000000180879370;
    lVar5 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar5 == 0) {
      if (plVar10 != (longlong *)0x0) {
        LOCK();
        plVar11 = plVar10 + 1;
        *(int *)plVar11 = (int)*plVar11 + -1;
        UNLOCK();
        if ((int)*plVar11 == 0) {
          (**(code **)*plVar10)(plVar10);
          LOCK();
          piVar1 = (int *)((longlong)plVar10 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar10 + 8))(plVar10);
          }
        }
      }
    }
    else {
      iVar4 = *(int *)(lVar5 + 0x40);
      if (plVar10 != (longlong *)0x0) {
        LOCK();
        plVar11 = plVar10 + 1;
        *(int *)plVar11 = (int)*plVar11 + -1;
        UNLOCK();
        if ((int)*plVar11 == 0) {
          (**(code **)*plVar10)(plVar10);
          LOCK();
          piVar1 = (int *)((longlong)plVar10 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar10 + 8))(plVar10);
          }
        }
      }
      if (iVar4 < 3) {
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
        FUN_18057a4b0(0x180879360,2,&UNK_1807d9f20,&UNK_1807e9e00,0x1a0);
      }
    }
  }
  return uVar9;
}

