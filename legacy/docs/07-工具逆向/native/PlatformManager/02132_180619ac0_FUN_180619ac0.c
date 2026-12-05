
undefined8
FUN_180619ac0(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
             longlong *param_5)

{
  int *piVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  char cVar7;
  int iVar8;
  undefined8 *puVar9;
  longlong lVar10;
  longlong *plVar11;
  undefined8 uVar12;
  longlong *plVar13;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar14;
  longlong *plStack_40;
  undefined8 uStack_38;
  
  uVar12 = 0;
  lVar3 = *param_2;
  lVar10 = -1;
  if ((param_2[1] - lVar3 & 0xffffffffffffffe0U) == 0x40) {
    puVar9 = (undefined8 *)(lVar3 + 0x20);
    if (0xf < *(ulonglong *)(lVar3 + 0x38)) {
      puVar9 = (undefined8 *)*puVar9;
    }
    iVar8 = atoi(puVar9);
    if (-1 < iVar8) {
      cVar7 = FUN_18057a5b0(1);
      uVar14 = extraout_XMM0_Da;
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
        uVar14 = FUN_18057a4b0(0x180879360,1,&UNK_1807df040,&UNK_1807deef0,0xa87);
      }
      uStack_38 = 0;
      plStack_40 = (longlong *)FUN_18058c5d0(uVar14,0,0);
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      FUN_1805dd720(0x180879580,&plStack_40);
      plVar11 = plStack_40;
      for (plVar13 = (longlong *)*plStack_40; plVar13 != plVar11; plVar13 = (longlong *)*plVar13) {
        (**(code **)(*(longlong *)(plVar13[2] + 0x218) + 0x30))
                  ((longlong *)(plVar13[2] + 0x218),iVar8);
      }
      plVar13 = (longlong *)*plVar11;
      *plVar11 = (longlong)plVar11;
      plVar11[1] = (longlong)plVar11;
      lVar10 = -1;
      if (plVar13 != plVar11) {
        do {
          plVar5 = (longlong *)*plVar13;
          plVar6 = (longlong *)plVar13[3];
          if (plVar6 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar6 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            plVar11 = plStack_40;
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar6)(plVar6);
              LOCK();
              piVar1 = (int *)((longlong)plVar6 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar11 = plStack_40;
              if (*piVar1 == 0) {
                (**(code **)(*plVar6 + 8))(plVar6);
                plVar11 = plStack_40;
              }
            }
          }
          __3_YAXPEAX_Z(plVar13);
          plVar13 = plVar5;
        } while (plVar5 != plVar11);
      }
      __3_YAXPEAX_Z(plVar11);
      _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
      goto code_r0x000180619ed0;
    }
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
      FUN_18057a4b0(0x180879360,4,&UNK_1807deeb8,&UNK_1807deef0,0xa83,iVar8);
    }
    uVar12 = 0xe0000001;
  }
  else {
    uVar12 = 0xe0000109;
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
    plVar13 = plRam0000000180879370;
    lVar3 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
      if (plVar13 != (longlong *)0x0) {
        LOCK();
        plVar11 = plVar13 + 1;
        *(int *)plVar11 = (int)*plVar11 + -1;
        UNLOCK();
        if ((int)*plVar11 == 0) {
          (**(code **)*plVar13)(plVar13);
          LOCK();
          piVar1 = (int *)((longlong)plVar13 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar13 + 8))(plVar13);
          }
        }
      }
    }
    else {
      iVar8 = *(int *)(lVar3 + 0x40);
      if (plVar13 != (longlong *)0x0) {
        LOCK();
        plVar11 = plVar13 + 1;
        *(int *)plVar11 = (int)*plVar11 + -1;
        UNLOCK();
        if ((int)*plVar11 == 0) {
          (**(code **)*plVar13)(plVar13);
          LOCK();
          piVar1 = (int *)((longlong)plVar13 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar13 + 8))(plVar13);
          }
        }
      }
      if (iVar8 < 5) {
        lVar3 = param_2[1];
        lVar4 = *param_2;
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
        FUN_18057a4b0(0x180879360,4,&UNK_1807deda0,&UNK_1807deef0,0xa7f,2,lVar3 - lVar4 >> 5);
      }
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,uVar12);
code_r0x000180619ed0:
  do {
    lVar10 = lVar10 + 1;
  } while (*(char *)(param_3 + lVar10) != '\0');
  *param_5 = lVar10;
  return uVar12;
}

