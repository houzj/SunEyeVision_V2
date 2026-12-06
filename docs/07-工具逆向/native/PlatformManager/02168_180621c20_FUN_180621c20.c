
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180621c20(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                  longlong *param_5)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  code *pcVar5;
  char cVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  int iVar9;
  undefined8 uVar10;
  longlong *plVar11;
  longlong lVar12;
  undefined8 *puVar13;
  longlong lVar14;
  longlong lVar15;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_338 [32];
  undefined4 uStack_318;
  undefined4 uStack_310;
  undefined1 *puStack_308;
  undefined4 uStack_300;
  longlong *plStack_2f8;
  longlong lStack_2f0;
  undefined4 uStack_2e8;
  longlong *plStack_2e0;
  longlong *plStack_2d8;
  undefined4 uStack_2d0;
  undefined4 uStack_2cc;
  longlong lStack_2c8;
  undefined8 uStack_2c0;
  longlong *plStack_2b8;
  undefined8 uStack_2b0;
  longlong *plStack_2a8;
  undefined1 uStack_2a0;
  undefined7 uStack_29f;
  undefined8 uStack_290;
  ulonglong uStack_288;
  undefined1 uStack_280;
  undefined7 uStack_27f;
  undefined8 uStack_270;
  ulonglong uStack_268;
  char acStack_258 [512];
  ulonglong uStack_58;
  longlong lVar16;
  
  uStack_2b0 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_338;
  plStack_2b8 = param_5;
  uStack_268 = 0xf;
  uStack_270 = 0;
  uStack_280 = 0;
  lStack_2c8 = param_4;
  uStack_2c0 = param_1;
  FUN_180577de0(&uStack_280,&UNK_1807c90ad,0);
  acStack_258[0] = '\0';
  func_0x000180746610(acStack_258 + 1,0,0x1ff);
  lVar16 = *param_2;
  lVar14 = -1;
  if ((param_2[1] - lVar16 & 0xffffffffffffffe0U) == 0x60) {
    puVar13 = (undefined8 *)(lVar16 + 0x20);
    if (0xf < *(ulonglong *)(lVar16 + 0x38)) {
      puVar13 = (undefined8 *)*puVar13;
    }
    uVar7 = atoi(puVar13);
    puVar13 = (undefined8 *)(*param_2 + 0x40);
    if (0xf < *(ulonglong *)(*param_2 + 0x58)) {
      puVar13 = (undefined8 *)*puVar13;
    }
    uStack_2d0 = uVar7;
    uVar8 = atoi(puVar13);
    uStack_2e8 = uVar8;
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
    lVar16 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar16 == 0) {
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar11 = plVar3 + 1;
        *(int *)plVar11 = (int)*plVar11 + -1;
        UNLOCK();
        if ((int)*plVar11 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
    }
    else {
      iVar9 = *(int *)(lVar16 + 0x40);
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar11 = plVar3 + 1;
        *(int *)plVar11 = (int)*plVar11 + -1;
        UNLOCK();
        if ((int)*plVar11 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      if (iVar9 < 3) {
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
        uStack_318 = 0x1150;
        uStack_310 = uVar8;
        FUN_18057a4b0(0x180879360,2,&UNK_1807e0520,&UNK_1807e0558);
      }
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805dd580(0x180879580,&plStack_2e0,uVar7);
    if (plStack_2e0 == (longlong *)0x0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar10 = FUN_18057a310();
        uStack_318 = 0x1155;
        uStack_310 = uVar7;
        FUN_18057a4b0(uVar10,4,&UNK_1807ce940,&UNK_1807e0558);
      }
      iVar9 = -0x1ffffcea;
    }
    else {
      uVar7 = (**(code **)(*plStack_2e0 + 0x100))(plStack_2e0,&uStack_2a0);
      lStack_2f0 = 0;
      plVar11 = (longlong *)FUN_1805a18b0(uVar7,0,0);
      plVar3 = plStack_2e0 + 0x47;
      plStack_2f8 = plVar11;
      plStack_2a8 = plVar3;
      if (plVar3 != (longlong *)0x0) {
        EnterCriticalSection(plVar3);
      }
      lVar16 = 0;
      if (&plStack_2f8 != (longlong **)(plStack_2e0 + 0x45)) {
        plVar11 = (longlong *)plStack_2e0[0x45];
        FUN_1805a2030(&plStack_2f8,*plVar11,plVar11);
        plVar11 = plStack_2f8;
        lVar16 = lStack_2f0;
      }
      if (plVar3 != (longlong *)0x0) {
        LeaveCriticalSection(plVar3);
      }
      uStack_2cc = (**(code **)(*plStack_2e0 + 0xf0))(plStack_2e0);
      plVar3 = plVar11 + 1;
      lVar12 = FUN_1805a2b50(extraout_XMM0_Da,plVar11,*plVar3,&uStack_2cc);
      if (lVar16 == 0xaaaaaaaaaaaaaa9) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar5 = (code *)swi(3);
        (*pcVar5)();
        return;
      }
      lStack_2f0 = lVar16 + 1;
      *plVar3 = lVar12;
      **(longlong **)(lVar12 + 8) = lVar12;
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      uVar7 = uStack_2d0;
      iVar9 = FUN_1805dc690(0x180879580,uStack_2d0,1);
      if (iVar9 == 0) {
        if ((uRam000000018087957c & 1) == 0) {
          uRam000000018087957c = uRam000000018087957c | 1;
          FUN_1805d2e40();
          FUN_180745c88(&UNK_18075ec30);
        }
        FUN_1805f49e0(0x180879580,uVar7,&plStack_2f8);
        puStack_308 = &uStack_2a0;
        if (0xf < uStack_288) {
          puStack_308 = (undefined1 *)CONCAT71(uStack_29f,uStack_2a0);
        }
        uStack_300 = uStack_2e8;
        uStack_310 = 0;
        uStack_318 = uVar7;
        _snprintf(acStack_258,0x1ff,&UNK_1807e0638,0x7e1);
        lVar16 = -1;
        do {
          lVar15 = lVar16 + 1;
          lVar12 = lVar16 + 1;
          lVar16 = lVar15;
        } while (acStack_258[lVar12] != '\0');
        FUN_1806203a0(uStack_2c0,acStack_258,lVar15,1);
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
        lVar16 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
          plVar11 = plStack_2f8;
        }
        if (lVar16 == 0) {
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar4 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            plVar11 = plStack_2f8;
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar1 = (int *)((longlong)plVar4 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar11 = plStack_2f8;
              if (*piVar1 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
                plVar11 = plStack_2f8;
              }
            }
          }
        }
        else {
          iVar9 = *(int *)(lVar16 + 0x40);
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
          plVar11 = plStack_2f8;
          if (iVar9 < 3) {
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
            puStack_308 = (undefined1 *)CONCAT44(puStack_308._4_4_,uVar7);
            uStack_310 = uStack_2e8;
            uStack_318 = 0x1169;
            FUN_18057a4b0(0x180879360,2,&UNK_1807e0608,&UNK_1807e0558);
            plVar11 = plStack_2f8;
          }
        }
        plVar4 = (longlong *)*plVar11;
        *plVar11 = (longlong)plVar11;
        *plVar3 = (longlong)plVar11;
        while (plVar4 != plVar11) {
          plVar4 = (longlong *)*plVar4;
          __3_YAXPEAX_Z();
        }
        __3_YAXPEAX_Z(plVar11);
        if (0xf < uStack_288) {
          __3_YAXPEAX_Z(CONCAT71(uStack_29f,uStack_2a0));
        }
        plVar3 = plStack_2d8;
        uStack_288 = 0xf;
        uStack_290 = 0;
        uStack_2a0 = 0;
        if (plStack_2d8 != (longlong *)0x0) {
          LOCK();
          plVar11 = plStack_2d8 + 1;
          *(int *)plVar11 = (int)*plVar11 + -1;
          UNLOCK();
          if ((int)*plVar11 == 0) {
            (**(code **)*plStack_2d8)(plStack_2d8);
            LOCK();
            piVar1 = (int *)((longlong)plVar3 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plStack_2d8 + 8))();
            }
          }
        }
        _snprintf(param_3,lStack_2c8 + -1,&UNK_1807d7774);
        goto code_r0x0001806223a0;
      }
      plVar4 = (longlong *)*plVar11;
      *plVar11 = (longlong)plVar11;
      *plVar3 = (longlong)plVar11;
      while (plVar4 != plVar11) {
        plVar4 = (longlong *)*plVar4;
        __3_YAXPEAX_Z();
      }
      __3_YAXPEAX_Z(plVar11);
      if (0xf < uStack_288) {
        __3_YAXPEAX_Z(CONCAT71(uStack_29f,uStack_2a0));
      }
      uStack_288 = 0xf;
      uStack_290 = 0;
      uStack_2a0 = 0;
    }
    plVar3 = plStack_2d8;
    if (plStack_2d8 != (longlong *)0x0) {
      LOCK();
      plVar11 = plStack_2d8 + 1;
      *(int *)plVar11 = (int)*plVar11 + -1;
      UNLOCK();
      if ((int)*plVar11 == 0) {
        (**(code **)*plStack_2d8)(plStack_2d8);
        LOCK();
        piVar1 = (int *)((longlong)plVar3 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_2d8 + 8))();
        }
      }
    }
  }
  else {
    iVar9 = -0x1ffffef7;
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      lVar16 = param_2[1];
      lVar12 = *param_2;
      uVar10 = FUN_18057a310();
      uStack_310 = 3;
      uStack_318 = 0x114c;
      puStack_308 = (undefined1 *)(lVar16 - lVar12 >> 5);
      FUN_18057a4b0(uVar10,4,&UNK_1807deda0,&UNK_1807e0558);
    }
  }
  _snprintf(param_3,lStack_2c8 + -1,&UNK_1807d7c04,iVar9);
code_r0x0001806223a0:
  do {
    lVar14 = lVar14 + 1;
  } while (*(char *)(param_3 + lVar14) != '\0');
  *plStack_2b8 = lVar14;
  if (0xf < uStack_268) {
    __3_YAXPEAX_Z(CONCAT71(uStack_27f,uStack_280));
  }
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_338);
  return;
}

