
int FUN_1805ea5a0(undefined8 param_1,longlong *param_2)

{
  int *piVar1;
  int iVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  longlong *plVar6;
  char cVar7;
  int iVar8;
  undefined8 uVar9;
  longlong *plVar10;
  longlong *plVar11;
  
  if (param_2[1] == 0) {
    return 0;
  }
  cVar7 = FUN_18057a5b0(1);
  if (cVar7 != '\0') {
    uVar9 = FUN_18057a310();
    FUN_18057a4b0(uVar9,1,&UNK_1807d9e38,&UNK_1807d9e60,0x1b40);
  }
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
        lVar3 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar3 == 0) {
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            plVar6 = plVar11 + 1;
            *(int *)plVar6 = (int)*plVar6 + -1;
            UNLOCK();
            if ((int)*plVar6 == 0) {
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
          iVar8 = *(int *)(lVar3 + 0x40);
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            plVar6 = plVar11 + 1;
            *(int *)plVar6 = (int)*plVar6 + -1;
            UNLOCK();
            if ((int)*plVar6 == 0) {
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
          if (iVar8 < 1) {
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
            FUN_18057a4b0(0x180879360,0,&UNK_1807d9f80,&UNK_1807d9e60,0x1b4c,(int)plVar10[4]);
          }
        }
      }
      else {
        lVar3 = plVar10[4];
        plVar11 = *(longlong **)plVar10[5];
        if (plVar11 != (longlong *)plVar10[5]) {
          do {
            lVar4 = plVar11[2];
            iVar8 = FUN_1805d72a0(param_1,(int)lVar4,(int)lVar3);
            if (iVar8 != 0) {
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
              if (lVar5 != 0) {
                iVar2 = *(int *)(lVar5 + 0x40);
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
                if (4 < iVar2) {
                  return iVar8;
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
                FUN_18057a4b0(0x180879360,4,&UNK_1807d9f40,&UNK_1807d9e60,0x1b59,(int)lVar4,
                              (int)lVar3);
                return iVar8;
              }
              if (plVar10 == (longlong *)0x0) {
                return iVar8;
              }
              LOCK();
              plVar11 = plVar10 + 1;
              *(int *)plVar11 = (int)*plVar11 + -1;
              UNLOCK();
              if ((int)*plVar11 != 0) {
                return iVar8;
              }
              (**(code **)*plVar10)(plVar10);
              LOCK();
              piVar1 = (int *)((longlong)plVar10 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 != 0) {
                return iVar8;
              }
              (**(code **)(*plVar10 + 8))(plVar10);
              return iVar8;
            }
            plVar11 = (longlong *)*plVar11;
          } while (plVar11 != (longlong *)plVar10[5]);
        }
      }
      if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
        plVar11 = (longlong *)plVar10[2];
        if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
          cVar7 = *(char *)(*plVar11 + 0x19);
          plVar10 = plVar11;
          plVar11 = (longlong *)*plVar11;
          while (cVar7 == '\0') {
            cVar7 = *(char *)(*plVar11 + 0x19);
            plVar10 = plVar11;
            plVar11 = (longlong *)*plVar11;
          }
        }
        else {
          cVar7 = *(char *)(plVar10[1] + 0x19);
          plVar6 = (longlong *)plVar10[1];
          plVar11 = plVar10;
          while ((plVar10 = plVar6, cVar7 == '\0' && (plVar11 == (longlong *)plVar10[2]))) {
            cVar7 = *(char *)(plVar10[1] + 0x19);
            plVar6 = (longlong *)plVar10[1];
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
  lVar3 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar3 == 0) {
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
    iVar8 = *(int *)(lVar3 + 0x40);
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
      FUN_18057a4b0(0x180879360,2,&UNK_1807d9f20,&UNK_1807d9e60,0x1b60);
    }
  }
  return 0;
}

