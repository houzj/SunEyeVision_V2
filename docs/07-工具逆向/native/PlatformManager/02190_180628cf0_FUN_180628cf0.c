
int FUN_180628cf0(undefined8 param_1,char *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  longlong lVar8;
  char *pcVar9;
  int iVar10;
  undefined8 in_stack_ffffffffffffffd0;
  undefined4 uVar11;
  undefined8 uVar12;
  
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffffd0 >> 0x20);
  uVar12 = 0xfffffffffffffffe;
  cVar4 = FUN_18057a5b0(0);
  if (cVar4 != '\0') {
    uVar6 = FUN_18057a310();
    pcVar9 = param_2;
    FUN_18057a4b0(uVar6,0,&UNK_1807e1640,&UNK_1807e1668,0x15ef,param_2,uVar12);
    uVar11 = (undefined4)((ulonglong)pcVar9 >> 0x20);
  }
  iVar5 = -0x1fffff01;
  iVar10 = 0;
  uVar7 = 0xffffffffffffffff;
  do {
    uVar7 = uVar7 + 1;
  } while (param_2[uVar7] != '\0');
  pcVar9 = param_2;
  if (uVar7 != 0) {
    do {
      if (*pcVar9 == '-') {
        if (param_2 + (longlong)iVar10 + 1 != (char *)0x0) {
          if ((uRam000000018087957c & 1) == 0) {
            uRam000000018087957c = uRam000000018087957c | 1;
            FUN_1805d2e40();
            FUN_180745c88(&UNK_18075ec30);
          }
          iVar5 = (**(code **)(lRam0000000180879580 + 8))
                            (0x180879580,param_2 + (longlong)iVar10 + 1);
          if (iVar5 == 0) {
            _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
            goto code_r0x000180628f70;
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
          plVar3 = plRam0000000180879370;
          lVar8 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
          }
          if (lVar8 == 0) {
            if (plVar3 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar3 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar3)(plVar3);
                LOCK();
                piVar2 = (int *)((longlong)plVar3 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar3 + 8))(plVar3);
                }
              }
            }
          }
          else {
            iVar10 = *(int *)(lVar8 + 0x40);
            if (plVar3 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar3 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar3)(plVar3);
                LOCK();
                piVar2 = (int *)((longlong)plVar3 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar3 + 8))(plVar3);
                }
              }
            }
            if (iVar10 < 5) {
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
              uVar12 = CONCAT44(uVar11,iVar5);
              FUN_18057a4b0(0x180879360,4,&UNK_1807e1618,&UNK_1807e1668,0x1604,uVar12);
              uVar11 = (undefined4)((ulonglong)uVar12 >> 0x20);
            }
          }
        }
        break;
      }
      iVar10 = iVar10 + 1;
      pcVar9 = pcVar9 + 1;
    } while ((ulonglong)(longlong)iVar10 < uVar7);
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar5);
code_r0x000180628f70:
  lVar8 = -1;
  do {
    lVar8 = lVar8 + 1;
  } while (*(char *)(param_3 + lVar8) != '\0');
  *param_5 = lVar8;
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
  plVar3 = plRam0000000180879370;
  lVar8 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar8 == 0) {
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar3 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
  }
  else {
    iVar10 = *(int *)(lVar8 + 0x40);
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar3 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
    if (iVar10 < 2) {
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
      FUN_18057a4b0(0x180879360,1,&UNK_1807e15f0,&UNK_1807e1668,0x160a,CONCAT44(uVar11,iVar5));
    }
  }
  return iVar5;
}

