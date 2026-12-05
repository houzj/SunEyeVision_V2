
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18061b780(undefined8 param_1,longlong param_2,longlong *param_3,longlong param_4,
                  longlong param_5,longlong *param_6)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong lVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong lVar13;
  undefined1 auStack_498 [32];
  longlong lStack_478;
  longlong lStack_470;
  undefined8 uStack_468;
  char acStack_458 [1024];
  ulonglong uStack_58;
  
  uStack_468 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_498;
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar7 = FUN_18057a310();
    lStack_478 = CONCAT44(lStack_478._4_4_,0xb7e);
    lStack_470 = param_2;
    FUN_18057a4b0(uVar7,2,&UNK_1807df480,&UNK_1807df4b8);
  }
  puVar11 = (undefined8 *)*param_3;
  puVar12 = puVar11;
  if (0xf < (ulonglong)puVar11[3]) {
    puVar12 = (undefined8 *)*puVar11;
  }
  lVar13 = -1;
  lVar8 = -1;
  do {
    lVar8 = lVar8 + 1;
  } while (*(char *)((longlong)puVar12 + lVar8) != '\0');
  lVar8 = param_2 + 1 + lVar8;
  if (0xf < (ulonglong)puVar11[3]) {
    puVar11 = (undefined8 *)*puVar11;
  }
  lVar9 = -1;
  do {
    lVar9 = lVar9 + 1;
  } while (*(char *)((longlong)puVar11 + lVar9) != '\0');
  lVar10 = -1;
  do {
    lVar10 = lVar10 + 1;
  } while (*(char *)(param_2 + lVar10) != '\0');
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar5 = FUN_1805d6bd0(0x180879580,lVar8,(-1 - lVar9) + lVar10);
  if (iVar5 == 0) {
    func_0x000180746610(acStack_458,0,0x400);
    lStack_478 = lVar8;
    iVar6 = _snprintf(acStack_458,0x3ff,&UNK_1807df5b0,2000);
    if (iVar6 < 0) {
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
        iVar6 = *(int *)(lVar8 + 0x40);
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
        if (iVar6 < 4) {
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
          lStack_478 = CONCAT44(lStack_478._4_4_,0xb94);
          FUN_18057a4b0(0x180879360,3,&UNK_1807df570,&UNK_1807df4b8);
        }
      }
    }
    lVar8 = -1;
    do {
      lVar10 = lVar8 + 1;
      lVar9 = lVar8 + 1;
      lVar8 = lVar10;
    } while (acStack_458[lVar9] != '\0');
    FUN_1806203a0(param_1,acStack_458,lVar10,1);
    _snprintf(param_4,param_5 + -1,&UNK_1807d7774);
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      lStack_478 = CONCAT44(lStack_478._4_4_,0xb89);
      FUN_18057a4b0(uVar7,4,&UNK_1807df440,&UNK_1807df4b8);
    }
    _snprintf(param_4,param_5 + -1,&UNK_1807d7c04,iVar5);
  }
  do {
    lVar13 = lVar13 + 1;
  } while (*(char *)(param_4 + lVar13) != '\0');
  *param_6 = lVar13;
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar7 = FUN_18057a310();
    lStack_470 = CONCAT44(lStack_470._4_4_,iVar5);
    lStack_478 = CONCAT44(lStack_478._4_4_,0xb9b);
    FUN_18057a4b0(uVar7,2,&UNK_1807df540,&UNK_1807df4b8);
  }
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_498);
  return;
}

