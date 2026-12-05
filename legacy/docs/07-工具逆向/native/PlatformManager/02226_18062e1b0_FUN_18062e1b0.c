
int FUN_18062e1b0(longlong param_1,longlong param_2,longlong param_3,longlong *param_4)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong lVar10;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar11;
  undefined4 extraout_XMM0_Da_00;
  undefined8 *puStack_30;
  undefined8 uStack_28;
  
  cVar6 = FUN_18057a5b0(2);
  uVar11 = extraout_XMM0_Da;
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    uVar11 = FUN_18057a4b0(uVar8,2,&UNK_1807e2780,&UNK_1807e2678,0x19cd);
  }
  uStack_28 = 0;
  puVar9 = (undefined8 *)FUN_1805a18b0(uVar11,0,0);
  lVar10 = -1;
  puStack_30 = puVar9;
  if (*(int *)(param_1 + 0x7fc38) == 2) {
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
    plVar5 = plRam0000000180879370;
    lVar4 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
    }
    else {
      iVar7 = *(int *)(lVar4 + 0x40);
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
      if (iVar7 < 3) {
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
        FUN_18057a4b0(0x180879360,2,&UNK_1807e24b0,&UNK_1807e2678,0x19d7);
      }
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    uVar8 = 1;
  }
  else {
    if (*(int *)(param_1 + 0x7fc38) != 3) {
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      iVar7 = FUN_1805f1c20(0x180879580);
      goto code_r0x00018062e4cb;
    }
    cVar6 = FUN_18057a5b0(2);
    uVar11 = extraout_XMM0_Da_00;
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
      uVar11 = FUN_18057a4b0(0x180879360,2,&UNK_1807e2488,&UNK_1807e2678,0x19dc);
    }
    FUN_18062d830(uVar11,&puStack_30);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    uVar8 = 0;
  }
  iVar7 = FUN_1805f19f0(0x180879580,uVar8,&puStack_30);
  puVar9 = puStack_30;
code_r0x00018062e4cb:
  if (iVar7 == 0) {
    puVar3 = (undefined8 *)*puVar9;
    *puVar9 = puVar9;
    puVar9[1] = puVar9;
    while (puVar3 != puVar9) {
      puVar3 = (undefined8 *)*puVar3;
      __3_YAXPEAX_Z();
    }
    __3_YAXPEAX_Z(puVar9);
    _snprintf(param_2,param_3 + -1,&UNK_1807d7774);
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e2678,0x19e6,&UNK_1807e2760);
    }
    puVar3 = (undefined8 *)*puVar9;
    *puVar9 = puVar9;
    puVar9[1] = puVar9;
    while (puVar3 != puVar9) {
      puVar3 = (undefined8 *)*puVar3;
      __3_YAXPEAX_Z();
    }
    __3_YAXPEAX_Z(puVar9);
    _snprintf(param_2,param_3 + -1,&UNK_1807d7c04,iVar7);
  }
  do {
    lVar10 = lVar10 + 1;
  } while (*(char *)(param_2 + lVar10) != '\0');
  *param_4 = lVar10;
  return iVar7;
}

