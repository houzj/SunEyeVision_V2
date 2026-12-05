
void FUN_180657500(longlong param_1,int param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  int iVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  longlong lVar7;
  uint uVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  longlong *plVar11;
  longlong *plVar12;
  ulonglong uVar13;
  
  if (*(longlong *)(param_1 + 0x208) != 0) {
    lVar3 = param_1 + 0x1d8;
    if (lVar3 != 0) {
      EnterCriticalSection(lVar3);
    }
    plVar11 = (longlong *)**(longlong **)(param_1 + 0x200);
    if (plVar11 != *(longlong **)(param_1 + 0x200)) {
      do {
        plVar12 = *(longlong **)plVar11[6];
        if (plVar12 != (longlong *)plVar11[6]) {
          do {
            if (param_2 == (int)plVar12[2]) {
              plVar10 = plVar12 + 3;
              uVar5 = plVar12[5];
              if (0xf < (ulonglong)plVar12[6]) {
                plVar10 = (longlong *)*plVar10;
              }
              uVar6 = param_3[2];
              puVar9 = param_3;
              if (0xf < (ulonglong)param_3[3]) {
                puVar9 = (undefined8 *)*param_3;
              }
              uVar13 = uVar5;
              if (uVar6 < uVar5) {
                uVar13 = uVar6;
              }
              if (uVar13 == 0) {
                uVar8 = 0;
              }
              else {
                uVar8 = func_0x00018074660a(puVar9,plVar10);
              }
              if (uVar8 == 0) {
                if (uVar6 < uVar5) {
                  uVar8 = 0xffffffff;
                }
                else {
                  uVar8 = (uint)(uVar6 != uVar5);
                }
              }
              if (uVar8 != 0) goto code_r0x0001806577bc;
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
              lVar7 = lRam0000000180879368;
              if (plRam0000000180879370 != (longlong *)0x0) {
                LOCK();
                *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
                UNLOCK();
              }
              if (lVar7 == 0) {
                if (plVar10 != (longlong *)0x0) {
                  LOCK();
                  plVar1 = plVar10 + 1;
                  *(int *)plVar1 = (int)*plVar1 + -1;
                  UNLOCK();
                  if ((int)*plVar1 == 0) {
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
              }
              else {
                iVar4 = *(int *)(lVar7 + 0x40);
                if (plVar10 != (longlong *)0x0) {
                  LOCK();
                  plVar1 = plVar10 + 1;
                  *(int *)plVar1 = (int)*plVar1 + -1;
                  UNLOCK();
                  if ((int)*plVar1 == 0) {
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
                if (iVar4 < 3) {
                  plVar10 = plVar12 + 3;
                  if (0xf < (ulonglong)plVar12[6]) {
                    plVar10 = (longlong *)*plVar10;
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
                  FUN_18057a4b0(0x180879360,2,&UNK_1807e53a0,&UNK_1807e53d0,0x3f0,
                                *(undefined4 *)(param_1 + 0x50),(int)plVar12[2],plVar10);
                }
              }
              plVar10 = (longlong *)*plVar12;
              *(longlong *)plVar12[1] = *plVar12;
              *(longlong *)(*plVar12 + 8) = plVar12[1];
              plVar11[7] = plVar11[7] + -1;
              if (0xf < (ulonglong)plVar12[6]) {
                __3_YAXPEAX_Z(plVar12[3]);
              }
              plVar12[6] = 0xf;
              plVar12[5] = 0;
              *(undefined1 *)(plVar12 + 3) = 0;
              __3_YAXPEAX_Z(plVar12);
            }
            else {
code_r0x0001806577bc:
              plVar10 = (longlong *)*plVar12;
            }
            plVar12 = plVar10;
          } while (plVar10 != (longlong *)plVar11[6]);
        }
        plVar11 = (longlong *)*plVar11;
      } while (plVar11 != (longlong *)*(longlong *)(param_1 + 0x200));
    }
    if (lVar3 != 0) {
      LeaveCriticalSection(lVar3);
    }
  }
  return;
}

