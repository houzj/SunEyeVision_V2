
int FUN_180630500(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  longlong lVar5;
  longlong *plVar6;
  char cVar7;
  int iVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  longlong lVar11;
  bool bVar12;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar13;
  undefined8 in_stack_ffffffffffffffc0;
  undefined4 uVar14;
  undefined8 in_stack_ffffffffffffffc8;
  undefined4 uVar15;
  
  uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffffc0 >> 0x20);
  uVar15 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
  lVar4 = *param_2;
  lVar11 = -1;
  if ((param_2[1] - lVar4 & 0xffffffffffffffe0U) == 0x40) {
    puVar10 = (undefined8 *)(lVar4 + 0x20);
    if (0xf < *(ulonglong *)(lVar4 + 0x38)) {
      puVar10 = (undefined8 *)*puVar10;
    }
    iVar8 = atoi(puVar10);
    uVar13 = extraout_XMM0_Da;
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      uVar13 = FUN_180745c88(&UNK_18075e9f0);
    }
    bVar12 = iVar8 != 0;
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
      uVar13 = FUN_180745c88(&UNK_18075e4e0);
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
          uVar13 = (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            uVar13 = (**(code **)(*plVar6 + 8))(plVar6);
          }
        }
      }
    }
    else {
      iVar8 = *(int *)(lVar4 + 0x40);
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar6 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          uVar13 = (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            uVar13 = (**(code **)(*plVar6 + 8))(plVar6);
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
        uVar13 = FUN_18057a4b0(0x180879360,2,&UNK_1807ce758,&UNK_1807ce730,0x2a9,
                               CONCAT44(uVar14,(uint)bVar12),CONCAT44(uVar15,uRam000000018087955c));
      }
    }
    uRam000000018087955a = bVar12;
    iVar8 = FUN_1805cf3e0(uVar13,bVar12,uRam000000018087955c);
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
          FUN_18057a4b0(0x180879360,4,&UNK_1807ce6d8,&UNK_1807ce730,0x2af);
        }
      }
    }
    if (iVar8 == 0) {
      _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
      goto code_r0x000180630930;
    }
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      uVar9 = FUN_18057a310();
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e2b58,0x1b36,&UNK_1807e2b40);
    }
  }
  else {
    iVar8 = -0x1ffffef7;
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      lVar4 = param_2[1];
      lVar5 = *param_2;
      uVar9 = FUN_18057a310();
      FUN_18057a4b0(uVar9,4,&UNK_1807deda0,&UNK_1807e2b58,0x1b33,CONCAT44(uVar14,2),
                    lVar4 - lVar5 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar8);
code_r0x000180630930:
  do {
    lVar11 = lVar11 + 1;
  } while (*(char *)(param_3 + lVar11) != '\0');
  *param_5 = lVar11;
  return iVar8;
}

