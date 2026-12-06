
int FUN_180630140(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  longlong lVar5;
  longlong *plVar6;
  char cVar7;
  undefined4 uVar8;
  int iVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  longlong lVar12;
  undefined8 in_stack_ffffffffffffffb0;
  undefined4 uVar13;
  
  uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffffb0 >> 0x20);
  lVar4 = *param_2;
  lVar12 = -1;
  if ((param_2[1] - lVar4 & 0xffffffffffffffe0U) == 0x40) {
    puVar11 = (undefined8 *)(lVar4 + 0x20);
    if (0xf < *(ulonglong *)(lVar4 + 0x38)) {
      puVar11 = (undefined8 *)*puVar11;
    }
    uVar8 = atoi(puVar11);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar9 = FUN_1805f57a0(0x180879580,uVar8);
    if (iVar9 == 0) {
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
      plVar6 = plRam0000000180879370;
      lVar4 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar4 == 0) {
        if (plVar6 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar6 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar6)(plVar6);
            LOCK();
            piVar2 = (int *)((longlong)plVar6 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar6 + 8))(plVar6);
            }
          }
        }
      }
      else {
        iVar3 = *(int *)(lVar4 + 0x40);
        if (plVar6 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar6 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar6)(plVar6);
            LOCK();
            piVar2 = (int *)((longlong)plVar6 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar6 + 8))(plVar6);
            }
          }
        }
        if (iVar3 < 3) {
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
          FUN_18057a4b0(0x180879360,2,&UNK_1807e2ab0,&UNK_1807e29e0,0x1b1b,CONCAT44(uVar13,uVar8));
        }
      }
      _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
      goto code_r0x000180630400;
    }
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      uVar10 = FUN_18057a310();
      FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807e29e0,0x1b1a,&UNK_1807e2ad8);
    }
  }
  else {
    iVar9 = -0x1ffffef7;
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      lVar4 = param_2[1];
      lVar5 = *param_2;
      uVar10 = FUN_18057a310();
      FUN_18057a4b0(uVar10,4,&UNK_1807deda0,&UNK_1807e29e0,0x1b17,CONCAT44(uVar13,2),
                    lVar4 - lVar5 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar9);
code_r0x000180630400:
  do {
    lVar12 = lVar12 + 1;
  } while (*(char *)(param_3 + lVar12) != '\0');
  *param_5 = lVar12;
  return iVar9;
}

