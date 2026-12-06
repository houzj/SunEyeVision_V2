
void FUN_180657810(longlong param_1,int param_2,undefined8 *param_3,longlong *param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  bool bVar6;
  longlong lVar7;
  char cVar8;
  uint uVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  longlong *plVar13;
  longlong *plVar14;
  ulonglong uVar15;
  undefined8 in_stack_ffffffffffffffa0;
  undefined4 uVar16;
  
  uVar16 = (undefined4)((ulonglong)in_stack_ffffffffffffffa0 >> 0x20);
  cVar8 = FUN_18057a5b0(2);
  if (cVar8 != '\0') {
    plVar14 = param_4;
    if (0xf < (ulonglong)param_4[3]) {
      plVar14 = (longlong *)*param_4;
    }
    puVar11 = param_3;
    if (0xf < (ulonglong)param_3[3]) {
      puVar11 = (undefined8 *)*param_3;
    }
    uVar10 = FUN_18057a310();
    FUN_18057a4b0(uVar10,2,&UNK_1807e5440,&UNK_1807e5408,0x400,
                  CONCAT44(uVar16,*(undefined4 *)(param_1 + 0x50)),param_2,puVar11,plVar14);
  }
  bVar6 = false;
  if (param_1 + 0x1d8 != 0) {
    EnterCriticalSection(param_1 + 0x1d8);
  }
  plVar14 = (longlong *)**(longlong **)(param_1 + 0x200);
  if (plVar14 != *(longlong **)(param_1 + 0x200)) {
    do {
      plVar13 = *(longlong **)plVar14[6];
      if (plVar13 != (longlong *)plVar14[6]) {
        do {
          if (param_2 == (int)plVar13[2]) {
            plVar12 = plVar13 + 3;
            uVar4 = plVar13[5];
            if (0xf < (ulonglong)plVar13[6]) {
              plVar12 = (longlong *)*plVar12;
            }
            uVar5 = param_3[2];
            puVar11 = param_3;
            if (0xf < (ulonglong)param_3[3]) {
              puVar11 = (undefined8 *)*param_3;
            }
            uVar15 = uVar4;
            if (uVar5 < uVar4) {
              uVar15 = uVar5;
            }
            if (uVar15 == 0) {
              uVar9 = 0;
            }
            else {
              uVar9 = func_0x00018074660a(puVar11,plVar12);
            }
            if (uVar9 == 0) {
              if (uVar5 < uVar4) {
                uVar9 = 0xffffffff;
              }
              else {
                uVar9 = (uint)(uVar5 != uVar4);
              }
            }
            if (uVar9 == 0) {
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
              plVar12 = plRam0000000180879370;
              lVar7 = lRam0000000180879368;
              if (plRam0000000180879370 != (longlong *)0x0) {
                LOCK();
                *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
                UNLOCK();
              }
              if (lVar7 == 0) {
                if (plVar12 != (longlong *)0x0) {
                  LOCK();
                  plVar1 = plVar12 + 1;
                  *(int *)plVar1 = (int)*plVar1 + -1;
                  UNLOCK();
                  if ((int)*plVar1 == 0) {
                    (**(code **)*plVar12)(plVar12);
                    LOCK();
                    piVar2 = (int *)((longlong)plVar12 + 0xc);
                    *piVar2 = *piVar2 + -1;
                    UNLOCK();
                    if (*piVar2 == 0) {
                      (**(code **)(*plVar12 + 8))(plVar12);
                    }
                  }
                }
              }
              else {
                iVar3 = *(int *)(lVar7 + 0x40);
                if (plVar12 != (longlong *)0x0) {
                  LOCK();
                  plVar1 = plVar12 + 1;
                  *(int *)plVar1 = (int)*plVar1 + -1;
                  UNLOCK();
                  if ((int)*plVar1 == 0) {
                    (**(code **)*plVar12)(plVar12);
                    LOCK();
                    piVar2 = (int *)((longlong)plVar12 + 0xc);
                    *piVar2 = *piVar2 + -1;
                    UNLOCK();
                    if (*piVar2 == 0) {
                      (**(code **)(*plVar12 + 8))(plVar12);
                    }
                  }
                }
                if (iVar3 < 3) {
                  plVar12 = plVar14 + 2;
                  if (0xf < (ulonglong)plVar14[5]) {
                    plVar12 = (longlong *)*plVar12;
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
                  FUN_18057a4b0(0x180879360,2,&UNK_1807e55d8,&UNK_1807e5408,0x40d,plVar12);
                }
              }
              if (plVar13 + 3 != param_4) {
                FUN_180577f30(plVar13 + 3,param_4,0,0xffffffffffffffff);
              }
              bVar6 = true;
            }
          }
          plVar13 = (longlong *)*plVar13;
        } while (plVar13 != (longlong *)plVar14[6]);
      }
      plVar14 = (longlong *)*plVar14;
    } while (plVar14 != (longlong *)*(longlong *)(param_1 + 0x200));
    if (bVar6) goto code_r0x000180657bae;
  }
  cVar8 = FUN_18057a5b0(2);
  if (cVar8 != '\0') {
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
    FUN_18057a4b0(0x180879360,2,&UNK_1807e5600,&UNK_1807e5408,0x416);
  }
code_r0x000180657bae:
  if (param_1 != -0x1d8) {
    LeaveCriticalSection();
  }
  return;
}

