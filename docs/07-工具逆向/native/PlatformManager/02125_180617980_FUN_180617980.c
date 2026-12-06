
int FUN_180617980(undefined4 param_1,longlong param_2,int param_3,longlong *param_4,longlong param_5
                 ,longlong param_6,longlong *param_7)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  int iVar10;
  longlong lVar11;
  undefined *puVar12;
  
  puVar8 = (undefined8 *)*param_4;
  lVar11 = -1;
  puVar12 = &UNK_1807c90ad;
  iVar10 = 0;
  if (1 < (ulonglong)(param_4[1] - (longlong)puVar8 >> 5)) {
    puVar9 = puVar8;
    if (0xf < (ulonglong)puVar8[3]) {
      puVar9 = (undefined8 *)*puVar8;
    }
    lVar6 = -1;
    do {
      lVar6 = lVar6 + 1;
    } while (*(char *)((longlong)puVar9 + lVar6) != '\0');
    puVar12 = (undefined *)(param_2 + 1 + lVar6);
    if (0xf < (ulonglong)puVar8[3]) {
      puVar8 = (undefined8 *)*puVar8;
    }
    lVar6 = -1;
    do {
      lVar6 = lVar6 + 1;
    } while (*(char *)((longlong)puVar8 + lVar6) != '\0');
    iVar10 = (param_3 - (int)lVar6) + -1;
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
    param_1 = FUN_180745c88(&UNK_18075e4e0);
  }
  plVar4 = plRam0000000180879370;
  lVar6 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar6 == 0) {
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar4 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        param_1 = (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          param_1 = (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
  }
  else {
    iVar3 = *(int *)(lVar6 + 0x40);
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar4 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        param_1 = (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          param_1 = (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    if (iVar3 < 2) {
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
      param_1 = FUN_18057a4b0(0x180879360,1,&UNK_1807de740,&UNK_1807de788,0x90d,puVar12);
    }
  }
  iVar10 = FUN_1806171e0(param_1,puVar12,iVar10);
  if (iVar10 == 0) {
    _snprintf(param_5,param_6 + -1,&UNK_1807d7774);
  }
  else {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,4,&UNK_1807de708,&UNK_1807de788,0x911);
    }
    _snprintf(param_5,param_6 + -1,&UNK_1807d7c04,iVar10);
  }
  do {
    lVar11 = lVar11 + 1;
  } while (*(char *)(param_5 + lVar11) != '\0');
  *param_7 = lVar11;
  return iVar10;
}

