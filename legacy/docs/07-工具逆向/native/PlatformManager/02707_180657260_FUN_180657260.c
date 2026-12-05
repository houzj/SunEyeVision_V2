
void FUN_180657260(longlong param_1,int param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  int iVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *plVar8;
  
  if (*(longlong *)(param_1 + 0x208) != 0) {
    lVar3 = param_1 + 0x1d8;
    if (lVar3 != 0) {
      EnterCriticalSection(lVar3);
    }
    plVar7 = (longlong *)**(longlong **)(param_1 + 0x200);
    if (plVar7 != *(longlong **)(param_1 + 0x200)) {
      do {
        plVar8 = *(longlong **)plVar7[6];
        if (plVar8 != (longlong *)plVar7[6]) {
          do {
            if (param_2 == (int)plVar8[2]) {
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
              lVar5 = lRam0000000180879368;
              if (plRam0000000180879370 != (longlong *)0x0) {
                LOCK();
                *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
                UNLOCK();
              }
              if (lVar5 == 0) {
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
                iVar4 = *(int *)(lVar5 + 0x40);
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
                if (iVar4 < 3) {
                  plVar6 = plVar8 + 3;
                  if (0xf < (ulonglong)plVar8[6]) {
                    plVar6 = (longlong *)*plVar6;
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
                  FUN_18057a4b0(0x180879360,2,&UNK_1807e53a0,&UNK_1807e5528,0x3d0,
                                *(undefined4 *)(param_1 + 0x50),param_2,plVar6);
                }
              }
              plVar6 = (longlong *)*plVar8;
              *(longlong *)plVar8[1] = *plVar8;
              *(longlong *)(*plVar8 + 8) = plVar8[1];
              plVar7[7] = plVar7[7] + -1;
              if (0xf < (ulonglong)plVar8[6]) {
                __3_YAXPEAX_Z(plVar8[3]);
              }
              plVar8[6] = 0xf;
              plVar8[5] = 0;
              *(undefined1 *)(plVar8 + 3) = 0;
              __3_YAXPEAX_Z(plVar8);
            }
            else {
              plVar6 = (longlong *)*plVar8;
            }
            plVar8 = plVar6;
          } while (plVar6 != (longlong *)plVar7[6]);
        }
        plVar7 = (longlong *)*plVar7;
      } while (plVar7 != (longlong *)*(longlong *)(param_1 + 0x200));
    }
    if (lVar3 != 0) {
      LeaveCriticalSection(lVar3);
    }
  }
  return;
}

