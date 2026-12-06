
int FUN_18061b1f0(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  undefined4 uVar7;
  int iVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  longlong lVar11;
  undefined8 in_stack_ffffffffffffffd0;
  undefined4 uVar12;
  undefined8 uVar13;
  
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffffd0 >> 0x20);
  uVar13 = 0xfffffffffffffffe;
  lVar3 = *param_2;
  lVar11 = -1;
  if ((ulonglong)(param_2[1] - lVar3 >> 5) < 4) {
    puVar10 = (undefined8 *)(lVar3 + 0x40);
    if (0xf < *(ulonglong *)(lVar3 + 0x58)) {
      puVar10 = (undefined8 *)*puVar10;
    }
    uVar7 = atoi(puVar10);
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
    lVar3 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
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
      iVar8 = *(int *)(lVar3 + 0x40);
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
        FUN_18057a4b0(0x180879360,2,&UNK_1807df308,&UNK_1807df370,0xb4e,CONCAT44(uVar12,uVar7));
      }
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar8 = FUN_1805e53f0(0x180879580,uVar7);
    if (iVar8 == 0) {
      _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
      goto code_r0x00018061b4a0;
    }
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar13 = FUN_18057a310();
      FUN_18057a4b0(uVar13,4,&UNK_1807df2e0,&UNK_1807df370,0xb52);
    }
  }
  else {
    iVar8 = -0x1ffffef7;
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      lVar3 = param_2[1];
      lVar4 = *param_2;
      uVar9 = FUN_18057a310();
      FUN_18057a4b0(uVar9,4,&UNK_1807df338,&UNK_1807df370,0xb48,lVar3 - lVar4 >> 5,uVar13);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar8);
code_r0x00018061b4a0:
  do {
    lVar11 = lVar11 + 1;
  } while (*(char *)(lVar11 + param_3) != '\0');
  *param_5 = lVar11;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar13 = FUN_18057a310();
    FUN_18057a4b0(uVar13,2,&UNK_1807df418,&UNK_1807df370,0xb57);
  }
  return iVar8;
}

