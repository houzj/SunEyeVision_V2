
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180591870(undefined4 param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined4 uVar7;
  longlong *******ppppppplVar8;
  undefined8 uVar9;
  undefined8 *******pppppppuVar10;
  undefined1 auStack_128 [32];
  undefined4 uStack_108;
  longlong *******ppppppplStack_100;
  undefined4 uStack_f8;
  undefined8 uStack_e8;
  longlong *******appppppplStack_e0 [2];
  longlong ******pppppplStack_d0;
  longlong ******pppppplStack_c8;
  undefined8 *******apppppppuStack_c0 [3];
  ulonglong uStack_a8;
  undefined2 uStack_a0;
  undefined6 uStack_9e;
  undefined8 uStack_90;
  ulonglong uStack_88;
  undefined8 auStack_80 [3];
  ulonglong uStack_68;
  undefined8 *******apppppppuStack_60 [3];
  ulonglong uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_e8 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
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
  lVar3 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar3 == 0) {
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
    iVar6 = *(int *)(lVar3 + 0x40);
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
    if (iVar6 < 2) {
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
      uStack_108 = 0x65;
      param_1 = FUN_18057a4b0(0x180879360,1,&UNK_1807cb6b8,&UNK_1807cb6d8);
    }
  }
  pppppplStack_c8 = (longlong ******)0x7;
  pppppplStack_d0 = (longlong ******)0x0;
  appppppplStack_e0[0] = (longlong *******)((ulonglong)appppppplStack_e0[0] & 0xffffffffffff0000);
  iVar6 = FUN_180591770(param_1,appppppplStack_e0);
  if (iVar6 == 0) {
    ppppppplVar8 = (longlong *******)appppppplStack_e0;
    if ((longlong ******)0x7 < pppppplStack_c8) {
      ppppppplVar8 = appppppplStack_e0[0];
    }
    FUN_18058d1f0(apppppppuStack_c0,ppppppplVar8);
    pppppppuVar10 = apppppppuStack_c0;
    if (7 < uStack_a8) {
      pppppppuVar10 = apppppppuStack_c0[0];
    }
    iVar6 = _waccess(pppppppuVar10,0);
    if (iVar6 == -1) {
      if (7 < uStack_a8) {
code_r0x000180591b6c:
        __3_YAXPEAX_Z(apppppppuStack_c0[0]);
      }
    }
    else {
      if (7 < uStack_a8) {
        __3_YAXPEAX_Z(apppppppuStack_c0[0]);
      }
      ppppppplVar8 = (longlong *******)appppppplStack_e0;
      if ((longlong ******)0x7 < pppppplStack_c8) {
        ppppppplVar8 = appppppplStack_e0[0];
      }
      cVar5 = FUN_18058ded0(ppppppplVar8);
      if ((cVar5 == '\0') && (cVar5 = FUN_18057a5b0(3), cVar5 != '\0')) {
        ppppppplVar8 = (longlong *******)appppppplStack_e0;
        if ((longlong ******)0x7 < pppppplStack_c8) {
          ppppppplVar8 = appppppplStack_e0[0];
        }
        ppppppplStack_100 = (longlong *******)FUN_1806ab720(apppppppuStack_60,ppppppplVar8);
        if ((longlong ******)0xf < ppppppplStack_100[3]) {
          ppppppplStack_100 = (longlong *******)*ppppppplStack_100;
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
        uStack_108 = 0x73;
        FUN_18057a4b0(0x180879360,3,&UNK_1807cb740,&UNK_1807cb6d8);
        apppppppuStack_c0[0] = apppppppuStack_60[0];
        if (0xf < uStack_48) goto code_r0x000180591b6c;
      }
    }
    ppppppplVar8 = (longlong *******)appppppplStack_e0;
    if ((longlong ******)0x7 < pppppplStack_c8) {
      ppppppplVar8 = appppppplStack_e0[0];
    }
    cVar5 = FUN_18058e0f0(ppppppplVar8);
    if (cVar5 == '\0') {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        ppppppplVar8 = (longlong *******)appppppplStack_e0;
        if ((longlong ******)0x7 < pppppplStack_c8) {
          ppppppplVar8 = appppppplStack_e0[0];
        }
        ppppppplVar8 = (longlong *******)FUN_1806ab720(auStack_80,ppppppplVar8);
        if ((longlong ******)0xf < ppppppplVar8[3]) {
          ppppppplVar8 = (longlong *******)*ppppppplVar8;
        }
        uVar7 = GetLastError();
        uVar9 = FUN_18057a310();
        uStack_108 = 0x7c;
        ppppppplStack_100 = ppppppplVar8;
        uStack_f8 = uVar7;
        FUN_18057a4b0(uVar9,4,&UNK_1807cb708,&UNK_1807cb6d8);
        if (0xf < uStack_68) {
          __3_YAXPEAX_Z(auStack_80[0]);
        }
      }
    }
    else {
      uVar9 = FUN_180583420(auStack_40,appppppplStack_e0,&UNK_1807c92bc);
      ppppppplVar8 = (longlong *******)FUN_180583510(&uStack_a0,uVar9,&UNK_1807cb7a0);
      if (appppppplStack_e0 != (longlong ********)ppppppplVar8) {
        if ((longlong ******)0x7 < pppppplStack_c8) {
          __3_YAXPEAX_Z(appppppplStack_e0[0]);
        }
        pppppplStack_c8 = (longlong ******)0x7;
        pppppplStack_d0 = (longlong ******)0x0;
        appppppplStack_e0[0] =
             (longlong *******)((ulonglong)appppppplStack_e0[0] & 0xffffffffffff0000);
        if (ppppppplVar8[3] < (longlong ******)0x8) {
          if ((longlong)ppppppplVar8[2] + 1 != 0) {
            memmove(appppppplStack_e0,ppppppplVar8,((longlong)ppppppplVar8[2] + 1) * 2);
          }
        }
        else {
          appppppplStack_e0[0] = (longlong *******)*ppppppplVar8;
          *ppppppplVar8 = (longlong ******)0x0;
        }
        pppppplStack_d0 = ppppppplVar8[2];
        pppppplStack_c8 = ppppppplVar8[3];
        ppppppplVar8[3] = (longlong ******)0x7;
        ppppppplVar8[2] = (longlong ******)0x0;
        *(undefined2 *)ppppppplVar8 = 0;
      }
      if (7 < uStack_88) {
        __3_YAXPEAX_Z(CONCAT62(uStack_9e,uStack_a0));
      }
      uStack_88 = 7;
      uStack_90 = 0;
      uStack_a0 = 0;
      if (7 < uStack_28) {
        __3_YAXPEAX_Z(auStack_40[0]);
      }
      ppppppplVar8 = (longlong *******)appppppplStack_e0;
      if ((longlong ******)0x7 < pppppplStack_c8) {
        ppppppplVar8 = appppppplStack_e0[0];
      }
      cVar5 = FUN_18058e0f0(ppppppplVar8);
      if (cVar5 != '\0') {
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
        lVar3 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar3 == 0) {
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar4 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar2 = (int *)((longlong)plVar4 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
              }
            }
          }
        }
        else {
          iVar6 = *(int *)(lVar3 + 0x40);
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar4 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar2 = (int *)((longlong)plVar4 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
              }
            }
          }
          if (iVar6 < 2) {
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
            uStack_108 = 0x8a;
            FUN_18057a4b0(0x180879360,1,&UNK_1807cb7f8,&UNK_1807cb6d8);
          }
        }
        goto joined_r0x000180591ed3;
      }
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        ppppppplVar8 = (longlong *******)appppppplStack_e0;
        if ((longlong ******)0x7 < pppppplStack_c8) {
          ppppppplVar8 = appppppplStack_e0[0];
        }
        uVar9 = FUN_18057a310();
        uStack_108 = 0x86;
        ppppppplStack_100 = ppppppplVar8;
        FUN_18057a4b0(uVar9,4,&UNK_1807cb770,&UNK_1807cb6d8);
      }
    }
    if ((longlong ******)0x7 < pppppplStack_c8) {
      __3_YAXPEAX_Z(appppppplStack_e0[0]);
    }
  }
  else {
joined_r0x000180591ed3:
    if ((longlong ******)0x7 < pppppplStack_c8) {
      __3_YAXPEAX_Z(appppppplStack_e0[0]);
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_128);
  return;
}

