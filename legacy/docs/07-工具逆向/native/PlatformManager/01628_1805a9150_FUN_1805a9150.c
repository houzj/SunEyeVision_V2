
void FUN_1805a9150(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong lVar6;
  char cVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  longlong *plVar11;
  undefined *puVar12;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar13;
  longlong *plStack_40;
  undefined8 uStack_38;
  undefined1 auStack_30 [8];
  longlong *plStack_28;
  
  if (*(char *)(param_1 + 0xf9) == '\0') {
    cVar7 = FUN_18057a5b0(2);
    uVar13 = extraout_XMM0_Da;
    if (cVar7 != '\0') {
      uVar8 = FUN_18057a310();
      uVar13 = FUN_18057a4b0(uVar8,2,&UNK_1807ce580,&UNK_1807ce5d8,0x26c);
    }
    uStack_38 = 0;
    plStack_40 = (longlong *)FUN_18058c5d0(uVar13,0,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_180699da0(0x1808f6a10,&plStack_40);
    plVar11 = plStack_40;
    for (plVar10 = (longlong *)*plStack_40; plVar10 != plVar11; plVar10 = (longlong *)*plVar10) {
      cVar7 = FUN_1805a8fe0(param_1);
      if (cVar7 != '\0') {
        cVar7 = FUN_18057a5b0(2);
        if (cVar7 != '\0') {
          uVar8 = FUN_18057a310();
          FUN_18057a4b0(uVar8,2,&UNK_1807ce5a8,&UNK_1807ce5d8,0x273);
        }
        goto code_r0x0001805a95d7;
      }
      plVar4 = (longlong *)plVar10[2];
      uVar13 = (**(code **)(*plVar4 + 0x58))(plVar4);
      FUN_1806b7450(plVar4,uVar13);
    }
    plVar10 = (longlong *)*plVar11;
    *plVar11 = (longlong)plVar11;
    plVar11[1] = (longlong)plVar11;
    uStack_38 = 0;
    if (plVar10 != plVar11) {
      do {
        plVar4 = (longlong *)*plVar10;
        plVar5 = (longlong *)plVar10[3];
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar5 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          plVar11 = plStack_40;
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            plVar11 = plStack_40;
            if (*piVar2 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
              plVar11 = plStack_40;
            }
          }
        }
        __3_YAXPEAX_Z(plVar10);
        plVar10 = plVar4;
      } while (plVar4 != plVar11);
    }
    puVar9 = (undefined8 *)FUN_1805a8080(param_1,auStack_30);
    uVar8 = (**(code **)(*(longlong *)*puVar9 + 0x60))();
    FUN_180699da0(uVar8,&plStack_40);
    if (plStack_28 != (longlong *)0x0) {
      LOCK();
      plVar10 = plStack_28 + 1;
      *(int *)plVar10 = (int)*plVar10 + -1;
      UNLOCK();
      if ((int)*plVar10 == 0) {
        (**(code **)*plStack_28)(plStack_28);
        LOCK();
        piVar2 = (int *)((longlong)plStack_28 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_28 + 8))(plStack_28);
        }
      }
    }
    plVar11 = plStack_40;
    for (plVar10 = (longlong *)*plStack_40; plVar10 != plVar11; plVar10 = (longlong *)*plVar10) {
      cVar7 = FUN_1805a8fe0(param_1);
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
        plVar10 = plRam0000000180879370;
        lVar6 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
          plVar11 = plStack_40;
        }
        if (lVar6 == 0) goto code_r0x0001805a93d5;
        iVar3 = *(int *)(lVar6 + 0x40);
        if (plVar10 != (longlong *)0x0) {
          LOCK();
          plVar11 = plVar10 + 1;
          *(int *)plVar11 = (int)*plVar11 + -1;
          UNLOCK();
          if ((int)*plVar11 == 0) {
            (**(code **)*plVar10)(plVar10);
            LOCK();
            piVar2 = (int *)((longlong)plVar10 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar10 + 8))(plVar10);
            }
          }
        }
        plVar11 = plStack_40;
        if (2 < iVar3) goto code_r0x0001805a95d7;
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
        uVar13 = 0x281;
        puVar12 = &UNK_1807ce5a8;
        goto code_r0x0001805a95ba;
      }
      plVar4 = (longlong *)plVar10[2];
      uVar13 = (**(code **)(*plVar4 + 0x58))(plVar4);
      FUN_1806b7450(plVar4,uVar13);
    }
    *(undefined1 *)(param_1 + 0xf9) = 1;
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
    lVar6 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
      plVar11 = plStack_40;
    }
    if (lVar6 == 0) {
code_r0x0001805a93d5:
      if (plVar10 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar10 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        plVar11 = plStack_40;
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar10)(plVar10);
          LOCK();
          piVar2 = (int *)((longlong)plVar10 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          plVar11 = plStack_40;
          if (*piVar2 == 0) {
            (**(code **)(*plVar10 + 8))(plVar10);
            plVar11 = plStack_40;
          }
        }
      }
    }
    else {
      iVar3 = *(int *)(lVar6 + 0x40);
      if (plVar10 != (longlong *)0x0) {
        LOCK();
        plVar11 = plVar10 + 1;
        *(int *)plVar11 = (int)*plVar11 + -1;
        UNLOCK();
        if ((int)*plVar11 == 0) {
          (**(code **)*plVar10)(plVar10);
          LOCK();
          piVar2 = (int *)((longlong)plVar10 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar10 + 8))(plVar10);
          }
        }
      }
      plVar11 = plStack_40;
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
        uVar13 = 0x289;
        puVar12 = &UNK_1807ce688;
code_r0x0001805a95ba:
        FUN_18057a4b0(0x180879360,2,puVar12,&UNK_1807ce5d8,uVar13);
        plVar11 = plStack_40;
      }
    }
code_r0x0001805a95d7:
    plVar10 = (longlong *)*plVar11;
    *plVar11 = (longlong)plVar11;
    plVar11[1] = (longlong)plVar11;
    if (plVar10 != plVar11) {
      do {
        plVar4 = (longlong *)*plVar10;
        plVar5 = (longlong *)plVar10[3];
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar5 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          plVar11 = plStack_40;
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            plVar11 = plStack_40;
            if (*piVar2 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
              plVar11 = plStack_40;
            }
          }
        }
        __3_YAXPEAX_Z(plVar10);
        plVar10 = plVar4;
      } while (plVar4 != plVar11);
    }
    __3_YAXPEAX_Z(plVar11);
  }
  return;
}

