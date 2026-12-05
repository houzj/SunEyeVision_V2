
undefined4 FUN_180626800(undefined8 param_1,longlong param_2,longlong param_3,longlong *param_4)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  longlong *plVar4;
  longlong *plVar5;
  int iVar6;
  longlong lVar7;
  longlong *plVar8;
  undefined4 uVar9;
  longlong *plVar10;
  undefined4 uVar11;
  longlong *plStack_40;
  longlong lStack_38;
  
  uVar11 = 0;
  lStack_38 = 0;
  plStack_40 = (longlong *)FUN_18058c5d0(param_1,0,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805dd720(0x180879580,&plStack_40);
  plVar10 = plStack_40;
  if (lStack_38 == 0) {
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
    lVar7 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar7 == 0) {
      if (plVar10 != (longlong *)0x0) {
        LOCK();
        plVar8 = plVar10 + 1;
        *(int *)plVar8 = (int)*plVar8 + -1;
        UNLOCK();
        if ((int)*plVar8 == 0) {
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
      iVar6 = *(int *)(lVar7 + 0x40);
      if (plVar10 != (longlong *)0x0) {
        LOCK();
        plVar8 = plVar10 + 1;
        *(int *)plVar8 = (int)*plVar8 + -1;
        UNLOCK();
        if ((int)*plVar8 == 0) {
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
        FUN_18057a4b0(0x180879360,4,&UNK_1807e0fd0,&UNK_1807e1008,0x143f);
      }
    }
    uVar11 = 0xe0000316;
    plVar10 = (longlong *)*plStack_40;
    *plStack_40 = (longlong)plStack_40;
    plStack_40[1] = (longlong)plStack_40;
    plVar8 = plStack_40;
    if (plVar10 != plStack_40) {
      do {
        plVar4 = (longlong *)*plVar10;
        plVar5 = (longlong *)plVar10[3];
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar5 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          plVar8 = plStack_40;
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar1 = (int *)((longlong)plVar5 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar8 = plStack_40;
            if (*piVar1 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
              plVar8 = plStack_40;
            }
          }
        }
        __3_YAXPEAX_Z(plVar10);
        plVar10 = plVar4;
      } while (plVar4 != plVar8);
    }
    __3_YAXPEAX_Z(plVar8);
    _snprintf(param_2,param_3 + -1,&UNK_1807d7c04,0xe0000316);
  }
  else {
    plVar8 = (longlong *)*plStack_40;
    while ((uVar9 = 1, plVar8 != plVar10 &&
           ((plVar8[2] == 0 ||
            (iVar6 = (**(code **)(*(longlong *)(plVar8[2] + 0x218) + 0x28))(), uVar9 = uVar11,
            iVar6 != 0))))) {
      plVar8 = (longlong *)*plVar8;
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
    plVar8 = plRam0000000180879370;
    lVar7 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
      plVar10 = plStack_40;
    }
    if (lVar7 == 0) {
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar8 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        plVar10 = plStack_40;
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar1 = (int *)((longlong)plVar8 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar10 = plStack_40;
          if (*piVar1 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
            plVar10 = plStack_40;
          }
        }
      }
    }
    else {
      iVar6 = *(int *)(lVar7 + 0x40);
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar10 = plVar8 + 1;
        *(int *)plVar10 = (int)*plVar10 + -1;
        UNLOCK();
        if ((int)*plVar10 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar1 = (int *)((longlong)plVar8 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
          }
        }
      }
      plVar10 = plStack_40;
      if (iVar6 < 3) {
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
        FUN_18057a4b0(0x180879360,2,&UNK_1807e0fa0,&UNK_1807e1008,0x1452,uVar9);
        plVar10 = plStack_40;
      }
    }
    _snprintf(param_2,param_3 + -1,&UNK_1807e08a0,uVar9);
    plVar8 = (longlong *)*plVar10;
    *plVar10 = (longlong)plVar10;
    plVar10[1] = (longlong)plVar10;
    if (plVar8 != plVar10) {
      do {
        plVar4 = (longlong *)*plVar8;
        plVar5 = (longlong *)plVar8[3];
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar5 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          plVar10 = plStack_40;
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar1 = (int *)((longlong)plVar5 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar10 = plStack_40;
            if (*piVar1 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
              plVar10 = plStack_40;
            }
          }
        }
        __3_YAXPEAX_Z(plVar8);
        plVar8 = plVar4;
      } while (plVar4 != plVar10);
    }
    __3_YAXPEAX_Z(plVar10);
  }
  lVar7 = -1;
  do {
    lVar7 = lVar7 + 1;
  } while (*(char *)(param_2 + lVar7) != '\0');
  *param_4 = lVar7;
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
  lVar7 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar7 == 0) {
    if (plVar10 != (longlong *)0x0) {
      LOCK();
      plVar8 = plVar10 + 1;
      lVar7 = *plVar8;
      *(int *)plVar8 = (int)*plVar8 + -1;
      UNLOCK();
      if ((int)lVar7 == 1) {
        (**(code **)*plVar10)(plVar10);
        LOCK();
        piVar1 = (int *)((longlong)plVar10 + 0xc);
        iVar6 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar6 == 1) {
          (**(code **)(*plVar10 + 8))(plVar10);
        }
      }
    }
  }
  else {
    iVar6 = *(int *)(lVar7 + 0x40);
    if (plVar10 != (longlong *)0x0) {
      LOCK();
      plVar8 = plVar10 + 1;
      lVar7 = *plVar8;
      *(int *)plVar8 = (int)*plVar8 + -1;
      UNLOCK();
      if ((int)lVar7 == 1) {
        (**(code **)*plVar10)(plVar10);
        LOCK();
        piVar1 = (int *)((longlong)plVar10 + 0xc);
        iVar3 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar3 == 1) {
          (**(code **)(*plVar10 + 8))(plVar10);
        }
      }
    }
    if (iVar6 < 3) {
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
      FUN_18057a4b0(0x180879360,2,&UNK_1807e0e90,&UNK_1807e1008,0x145b);
    }
  }
  return uVar11;
}

