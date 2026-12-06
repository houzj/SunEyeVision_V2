
undefined8 FUN_1805af880(undefined8 param_1,longlong *param_2,longlong *param_3)

{
  int *piVar1;
  int iVar2;
  int iVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  longlong lVar6;
  uint uVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong *plVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong *plVar13;
  ulonglong uVar14;
  undefined4 extraout_XMM0_Da;
  longlong *plStack_40;
  undefined8 uStack_38;
  
  uVar8 = FUN_180594a00();
  if ((int)uVar8 == 0) {
    uVar8 = 0;
    uStack_38 = 0;
    plStack_40 = (longlong *)FUN_1805a1a20(extraout_XMM0_Da,0,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_18069b240(0x1808f6a10,&plStack_40);
    plVar12 = plStack_40;
    param_2 = (longlong *)*param_2;
    plVar13 = (longlong *)*param_2;
    if (plVar13 != param_2) {
      param_3 = (longlong *)*param_3;
      do {
        plVar11 = (longlong *)*param_3;
        if (plVar11 != param_3) {
          do {
            if (*(int *)((longlong)plVar13 + 0x24) == *(int *)((longlong)plVar11 + 0x24)) {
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
                plVar12 = plStack_40;
              }
              if (lVar6 == 0) {
                if (plVar10 != (longlong *)0x0) {
                  LOCK();
                  plVar13 = plVar10 + 1;
                  lVar6 = *plVar13;
                  *(int *)plVar13 = (int)*plVar13 + -1;
                  UNLOCK();
                  plVar12 = plStack_40;
                  if ((int)lVar6 == 1) {
                    (**(code **)*plVar10)(plVar10);
                    LOCK();
                    piVar1 = (int *)((longlong)plVar10 + 0xc);
                    iVar2 = *piVar1;
                    *piVar1 = *piVar1 + -1;
                    UNLOCK();
                    plVar12 = plStack_40;
                    if (iVar2 == 1) {
                      (**(code **)(*plVar10 + 8))(plVar10);
                      plVar12 = plStack_40;
                    }
                  }
                }
              }
              else {
                iVar2 = *(int *)(lVar6 + 0x40);
                if (plVar10 != (longlong *)0x0) {
                  LOCK();
                  plVar12 = plVar10 + 1;
                  lVar6 = *plVar12;
                  *(int *)plVar12 = (int)*plVar12 + -1;
                  UNLOCK();
                  if ((int)lVar6 == 1) {
                    (**(code **)*plVar10)(plVar10);
                    LOCK();
                    piVar1 = (int *)((longlong)plVar10 + 0xc);
                    iVar3 = *piVar1;
                    *piVar1 = *piVar1 + -1;
                    UNLOCK();
                    if (iVar3 == 1) {
                      (**(code **)(*plVar10 + 8))(plVar10);
                    }
                  }
                }
                plVar12 = plStack_40;
                if (iVar2 < 5) {
                  plVar12 = plVar11 + 5;
                  if (0xf < (ulonglong)plVar11[8]) {
                    plVar12 = (longlong *)*plVar12;
                  }
                  plVar10 = plVar13 + 5;
                  if (0xf < (ulonglong)plVar13[8]) {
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
                  FUN_18057a4b0(0x180879360,4,&UNK_1807cf308,&UNK_1807cf230,0x3fe,
                                *(undefined4 *)((longlong)plVar13 + 0x24),plVar10,
                                *(undefined4 *)((longlong)plVar11 + 0x24),plVar12);
                  plVar12 = plStack_40;
                }
              }
              uVar8 = 0xe0000317;
              goto code_r0x0001805afd30;
            }
            plVar11 = (longlong *)*plVar11;
          } while (plVar11 != param_3);
        }
        for (plVar11 = (longlong *)*plVar12; plVar11 != plVar12; plVar11 = (longlong *)*plVar11) {
          plVar10 = plVar11 + 9;
          uVar4 = plVar11[0xb];
          if (0xf < (ulonglong)plVar11[0xc]) {
            plVar10 = (longlong *)*plVar10;
          }
          uVar5 = plVar13[0xb];
          if ((ulonglong)plVar13[0xc] < 0x10) {
            plVar9 = plVar13 + 9;
          }
          else {
            plVar9 = (longlong *)plVar13[9];
          }
          uVar14 = uVar4;
          if (uVar5 < uVar4) {
            uVar14 = uVar5;
          }
          if (uVar14 == 0) {
            uVar7 = 0;
          }
          else {
            uVar7 = func_0x00018074660a(plVar9,plVar10);
          }
          if (uVar7 == 0) {
            if (uVar5 < uVar4) {
              uVar7 = 0xffffffff;
            }
            else {
              uVar7 = (uint)(uVar5 != uVar4);
            }
          }
          if (uVar7 == 0) {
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
              plVar12 = plStack_40;
            }
            if (lVar6 == 0) {
              if (plVar10 != (longlong *)0x0) {
                LOCK();
                plVar13 = plVar10 + 1;
                lVar6 = *plVar13;
                *(int *)plVar13 = (int)*plVar13 + -1;
                UNLOCK();
                plVar12 = plStack_40;
                if ((int)lVar6 == 1) {
                  (**(code **)*plVar10)(plVar10);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar10 + 0xc);
                  iVar2 = *piVar1;
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  plVar12 = plStack_40;
                  if (iVar2 == 1) {
                    (**(code **)(*plVar10 + 8))(plVar10);
                    plVar12 = plStack_40;
                  }
                }
              }
            }
            else {
              iVar2 = *(int *)(lVar6 + 0x40);
              if (plVar10 != (longlong *)0x0) {
                LOCK();
                plVar12 = plVar10 + 1;
                lVar6 = *plVar12;
                *(int *)plVar12 = (int)*plVar12 + -1;
                UNLOCK();
                if ((int)lVar6 == 1) {
                  (**(code **)*plVar10)(plVar10);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar10 + 0xc);
                  iVar3 = *piVar1;
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  if (iVar3 == 1) {
                    (**(code **)(*plVar10 + 8))(plVar10);
                  }
                }
              }
              plVar12 = plStack_40;
              if (iVar2 < 5) {
                plVar12 = plVar11 + 9;
                if (0xf < (ulonglong)plVar11[0xc]) {
                  plVar12 = (longlong *)*plVar12;
                }
                plVar10 = plVar13 + 9;
                if (0xf < (ulonglong)plVar13[0xc]) {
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
                FUN_18057a4b0(0x180879360,4,&UNK_1807cf340,&UNK_1807cf230,0x409,
                              *(undefined4 *)((longlong)plVar13 + 0x24),plVar10,
                              *(undefined4 *)((longlong)plVar11 + 0x24),plVar12);
                plVar12 = plStack_40;
              }
            }
            uVar8 = 0xe0000327;
            goto code_r0x0001805afd30;
          }
        }
        plVar13 = (longlong *)*plVar13;
      } while (plVar13 != param_2);
      uVar8 = 0;
    }
code_r0x0001805afd30:
    plVar13 = (longlong *)*plVar12;
    *plVar12 = (longlong)plVar12;
    plVar12[1] = (longlong)plVar12;
    while (plVar13 != plVar12) {
      plVar11 = (longlong *)*plVar13;
      FUN_18059dba0(plVar13 + 2);
      __3_YAXPEAX_Z(plVar13);
      plVar13 = plVar11;
    }
    __3_YAXPEAX_Z(plVar12);
  }
  return uVar8;
}

