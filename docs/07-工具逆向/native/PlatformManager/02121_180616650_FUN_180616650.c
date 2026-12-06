
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180616650(longlong param_1,int param_2,longlong param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  longlong lVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined8 *puVar10;
  undefined *puVar11;
  undefined1 auStack_1c8 [32];
  ulonglong uStack_1a8;
  int *piStack_1a0;
  longlong lStack_198;
  undefined8 uStack_190;
  undefined1 auStack_188 [8];
  longlong *plStack_180;
  int iStack_178;
  undefined1 auStack_174 [300];
  ulonglong uStack_48;
  
  uStack_190 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1c8;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    piStack_1a0 = (int *)CONCAT44(piStack_1a0._4_4_,param_2);
    uStack_1a8 = CONCAT44(uStack_1a8._4_4_,0x7be);
    FUN_18057a4b0(uVar8,2,&UNK_1807de3c0,&UNK_1807de338);
  }
  lStack_198 = 0;
  if (param_1 + 0x7fc78 != param_3) {
    FUN_180577f30(param_1 + 0x7fc78,param_3,0,0xffffffffffffffff);
  }
  FUN_180624fb0(param_1);
  if ((uRam00000001809767c4 & 1) == 0) {
    uRam00000001809767c4 = uRam00000001809767c4 | 1;
    FUN_1806a07f0();
    FUN_180745c88(&UNK_18075f4b0);
  }
  FUN_1806a1cc0(0x1809767d0);
  if ((uRam00000001808f6ae8 & 1) == 0) {
    uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
    FUN_180602280();
    FUN_180745c88(&UNK_18075ed20);
  }
  piStack_1a0 = (int *)0x0;
  uStack_1a8 = uStack_1a8 & 0xffffffff00000000;
  lVar9 = _beginthreadex(0,0,FUN_180602c40,0x1808f6af0);
  lStack_198 = lVar9;
  if (lVar9 == 0) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      piStack_1a0 = (int *)&UNK_1807de3a0;
      uStack_1a8 = CONCAT44(uStack_1a8._4_4_,0x7cc);
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807de338);
    }
  }
  else {
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    uStack_1a8 = CONCAT71(uStack_1a8._1_7_,*(undefined1 *)(param_1 + 0x1f5));
    iVar7 = FUN_1805a7290(0x180879460,*(undefined4 *)(param_1 + 0x1f8),
                          *(undefined4 *)(param_1 + 0x1e8),*(undefined4 *)(param_1 + 0x1ec));
    if (iVar7 == 0) {
      *(int *)(param_1 + 0x7fc98) = param_2;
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
      lVar5 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
        lVar9 = lStack_198;
      }
      if (lVar5 == 0) {
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar3 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          lVar9 = lStack_198;
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            lVar9 = lStack_198;
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
              lVar9 = lStack_198;
            }
          }
        }
      }
      else {
        iVar7 = *(int *)(lVar5 + 0x40);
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
        lVar9 = lStack_198;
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
          piStack_1a0 = (int *)CONCAT44(piStack_1a0._4_4_,(uint)(param_2 == 1));
          uStack_1a8 = CONCAT44(uStack_1a8._4_4_,0x7de);
          FUN_18057a4b0(0x180879360,2,&UNK_1807de350,&UNK_1807de338);
          lVar9 = lStack_198;
        }
      }
      if ((uRam00000001809767c4 & 1) == 0) {
        uRam00000001809767c4 = uRam00000001809767c4 | 1;
        FUN_1806a07f0();
        FUN_180745c88(&UNK_18075f4b0);
      }
      iVar7 = FUN_1806a0a10(0x1809767d0,param_2 == 1);
      if (iVar7 == 0) {
        WaitForSingleObject(lVar9,0xffffffff);
        CloseHandle(lVar9);
        lStack_198 = 0;
        if (*(int *)(param_1 + 0x7fc9c) == 0) {
          iStack_178 = 0;
          func_0x000180746610(auStack_174,0,0x124);
          if ((uRam00000001809767c4 & 1) == 0) {
            uRam00000001809767c4 = uRam00000001809767c4 | 1;
            FUN_1806a07f0();
            FUN_180745c88(&UNK_18075f4b0);
          }
          piStack_1a0 = &iStack_178;
          uStack_1a8 = 0;
          iVar7 = (**(code **)(lRam00000001809767d0 + 0x18))(0x1809767d0,1,2);
          if (iVar7 == 0) {
            if ((iStack_178 != 0) && (cVar6 = FUN_18057a5b0(4), cVar6 != '\0')) {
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
              piStack_1a0 = (int *)CONCAT44(piStack_1a0._4_4_,iStack_178);
              uStack_1a8 = CONCAT44(uStack_1a8._4_4_,0x1cd);
              FUN_18057a4b0(0x180879360,4,&UNK_1807eb260,&UNK_1807eb218);
            }
          }
          else {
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
            lVar9 = lRam0000000180879368;
            if (plRam0000000180879370 != (longlong *)0x0) {
              LOCK();
              *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
              UNLOCK();
            }
            if (lVar9 == 0) {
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
              iVar4 = *(int *)(lVar9 + 0x40);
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
              if (iVar4 < 5) {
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
                piStack_1a0 = (int *)CONCAT44(piStack_1a0._4_4_,iVar7);
                uStack_1a8 = CONCAT44(uStack_1a8._4_4_,0x1c6);
                FUN_18057a4b0(0x180879360,4,&UNK_1807eb1e8,&UNK_1807eb218);
              }
            }
            iStack_178 = -0x1ffff900;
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
          plVar3 = plRam0000000180879370;
          lVar9 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
          }
          if (lVar9 == 0) {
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
            iVar7 = *(int *)(lVar9 + 0x40);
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
              piStack_1a0 = (int *)CONCAT44(piStack_1a0._4_4_,iStack_178);
              uStack_1a8 = CONCAT44(uStack_1a8._4_4_,0x7f7);
              FUN_18057a4b0(0x180879360,2,&UNK_1807de438,&UNK_1807de338);
            }
          }
          if ((param_2 == 0) && (iStack_178 == 0)) {
            if ((uRam0000000180879578 & 1) == 0) {
              uRam0000000180879578 = uRam0000000180879578 | 1;
              FUN_1805a6e80();
              FUN_180745c88(&UNK_18075e9f0);
            }
            puVar10 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_188);
            FUN_1805b5660(*puVar10);
            if (plStack_180 != (longlong *)0x0) {
              LOCK();
              plVar3 = plStack_180 + 1;
              *(int *)plVar3 = (int)*plVar3 + -1;
              UNLOCK();
              if ((int)*plVar3 == 0) {
                (**(code **)*plStack_180)(plStack_180);
                LOCK();
                piVar2 = (int *)((longlong)plStack_180 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plStack_180 + 8))(plStack_180);
                }
              }
            }
          }
          if ((uRam000000018087957c & 1) == 0) {
            uRam000000018087957c = uRam000000018087957c | 1;
            FUN_1805d2e40();
            FUN_180745c88(&UNK_18075ec30);
          }
          FUN_1805f6c90(0x180879580,&iStack_178);
          *(undefined4 *)(param_1 + 0x7fc38) = 0;
          goto code_r0x000180616f33;
        }
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar8 = FUN_18057a310();
          uStack_1a8 = CONCAT44(uStack_1a8._4_4_,0x7ef);
          FUN_18057a4b0(uVar8,4,&UNK_1807de460,&UNK_1807de338);
        }
        goto code_r0x000180616aa5;
      }
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar8 = FUN_18057a310();
        uStack_1a8 = CONCAT44(uStack_1a8._4_4_,0x7e3);
        puVar11 = &UNK_1807de480;
        goto code_r0x000180616a1a;
      }
    }
    else {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar8 = FUN_18057a310();
        uStack_1a8 = CONCAT44(uStack_1a8._4_4_,0x7d2);
        puVar11 = &UNK_1807de370;
code_r0x000180616a1a:
        FUN_18057a4b0(uVar8,4,puVar11,&UNK_1807de338);
      }
    }
    WaitForSingleObject(lVar9,0xffffffff);
    CloseHandle(lVar9);
    lStack_198 = 0;
  }
code_r0x000180616aa5:
  FUN_180616fa0(param_1);
code_r0x000180616f33:
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_1a8 = CONCAT44(uStack_1a8._4_4_,0x80c);
    FUN_18057a4b0(uVar8,2,&UNK_1807de418,&UNK_1807de338);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1c8);
  return;
}

