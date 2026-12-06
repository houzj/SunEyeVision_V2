
undefined8 FUN_180656230(longlong param_1,undefined8 *param_2,undefined8 *param_3)

{
  int *piVar1;
  longlong lVar2;
  int iVar3;
  longlong *plVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  longlong lVar7;
  uint uVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  longlong *plVar11;
  undefined8 uVar12;
  ulonglong uVar13;
  
  lVar2 = param_1 + 0x1d8;
  if (lVar2 != 0) {
    EnterCriticalSection(lVar2);
  }
  plVar4 = *(longlong **)(param_1 + 0x200);
  plVar11 = (longlong *)*plVar4;
  uVar12 = 0;
  if (plVar11 != plVar4) {
    uVar5 = param_2[2];
    do {
      plVar10 = plVar11 + 2;
      uVar6 = plVar11[4];
      if (0xf < (ulonglong)plVar11[5]) {
        plVar10 = (longlong *)*plVar10;
      }
      puVar9 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        puVar9 = (undefined8 *)*param_2;
      }
      uVar13 = uVar6;
      if (uVar5 < uVar6) {
        uVar13 = uVar5;
      }
      if (uVar13 == 0) {
        uVar8 = 0;
      }
      else {
        uVar8 = func_0x00018074660a(puVar9,plVar10);
      }
      if (uVar8 == 0) {
        if (uVar5 < uVar6) {
          uVar8 = 0xffffffff;
        }
        else {
          uVar8 = (uint)(uVar5 != uVar6);
        }
      }
      if (uVar8 == 0) {
        *param_3 = plVar11;
        goto code_r0x000180656476;
      }
      plVar11 = (longlong *)*plVar11;
    } while (plVar11 != plVar4);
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
  plVar4 = plRam0000000180879370;
  lVar7 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar7 == 0) {
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar11 = plVar4 + 1;
      *(int *)plVar11 = (int)*plVar11 + -1;
      UNLOCK();
      if ((int)*plVar11 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar1 = (int *)((longlong)plVar4 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
  }
  else {
    iVar3 = *(int *)(lVar7 + 0x40);
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar11 = plVar4 + 1;
      *(int *)plVar11 = (int)*plVar11 + -1;
      UNLOCK();
      if ((int)*plVar11 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar1 = (int *)((longlong)plVar4 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    if (iVar3 < 5) {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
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
      FUN_18057a4b0(0x180879360,4,&UNK_1807e4ff0,&UNK_1807e4fc8,0x316,
                    *(undefined4 *)(param_1 + 0x50),param_2);
    }
  }
  uVar12 = 0xe0000001;
code_r0x000180656476:
  if (lVar2 != 0) {
    LeaveCriticalSection(lVar2);
  }
  return uVar12;
}

