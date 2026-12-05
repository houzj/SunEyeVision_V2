
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f3830(undefined4 param_1,undefined8 param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  bool bVar4;
  longlong lVar5;
  char cVar6;
  int iVar7;
  int iVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  longlong in_RCX;
  undefined1 *puVar11;
  undefined *puVar12;
  undefined1 *puVar13;
  longlong lVar14;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar15;
  undefined4 extraout_XMM0_Da_00;
  undefined1 auStack_588 [32];
  undefined1 *puStack_568;
  undefined *puStack_560;
  undefined1 *puStack_558;
  undefined4 uStack_550;
  uint uStack_548;
  int iStack_544;
  int aiStack_540 [2];
  undefined1 auStack_538 [8];
  longlong *plStack_530;
  undefined1 auStack_528 [8];
  longlong *plStack_520;
  undefined1 auStack_518 [8];
  longlong *plStack_510;
  undefined1 auStack_508 [8];
  longlong *plStack_500;
  undefined1 auStack_4f8 [8];
  longlong *plStack_4f0;
  undefined1 auStack_4e8 [8];
  longlong *plStack_4e0;
  undefined1 auStack_4d8 [8];
  longlong *plStack_4d0;
  undefined1 auStack_4c8 [8];
  longlong *plStack_4c0;
  undefined8 uStack_4b8;
  undefined1 auStack_4b0 [8];
  longlong *plStack_4a8;
  longlong lStack_4a0;
  undefined1 uStack_498;
  undefined7 uStack_497;
  undefined8 uStack_488;
  ulonglong uStack_480;
  undefined1 uStack_478;
  undefined7 uStack_477;
  undefined8 uStack_468;
  ulonglong uStack_460;
  undefined1 uStack_458;
  undefined7 uStack_457;
  undefined8 uStack_448;
  ulonglong uStack_440;
  char acStack_438 [1024];
  ulonglong uStack_38;
  
  uStack_4b8 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_588;
  uStack_548 = 0;
  in_RCX = in_RCX + 0x7d540;
  lStack_4a0 = in_RCX;
  if (in_RCX != 0) {
    param_1 = EnterCriticalSection(in_RCX);
  }
  uStack_460 = 0xf;
  uStack_468 = 0;
  uStack_478 = 0;
  uStack_480 = 0xf;
  uStack_488 = 0;
  uStack_498 = 0;
  iVar7 = FUN_180692cd0(param_1,param_2,&uStack_478,&uStack_498);
  if (iVar7 != 0) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_560 = &UNK_1807db7a0;
      puStack_568 = (undefined1 *)CONCAT44(puStack_568._4_4_,0x23bb);
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807db770);
    }
    goto code_r0x0001805f4966;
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
  lVar14 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar14 == 0) {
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
    iVar7 = *(int *)(lVar14 + 0x40);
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
      puVar12 = &uStack_478;
      if (0xf < uStack_460) {
        puVar12 = (undefined *)CONCAT71(uStack_477,uStack_478);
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
      puStack_568 = (undefined1 *)CONCAT44(puStack_568._4_4_,0x23bd);
      puStack_560 = puVar12;
      FUN_18057a4b0(0x180879360,2,&UNK_1807db740,&UNK_1807db770);
    }
  }
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  puVar10 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_508);
  cVar6 = (**(code **)(*(longlong *)*puVar10 + 0x48))();
  if (plStack_500 != (longlong *)0x0) {
    LOCK();
    plVar3 = plStack_500 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*plStack_500)(plStack_500);
      LOCK();
      piVar2 = (int *)((longlong)plStack_500 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_500 + 8))(plStack_500);
      }
    }
  }
  iVar7 = 0;
  if (cVar6 != '\0') {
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
    lVar14 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar14 == 0) {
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
      iVar7 = *(int *)(lVar14 + 0x40);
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
      if (iVar7 < 5) {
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
        puStack_568 = (undefined1 *)CONCAT44(puStack_568._4_4_,0x23bf);
        FUN_18057a4b0(0x180879360,4,&UNK_1807db848,&UNK_1807db770);
      }
    }
    iVar7 = -0x1ffffff3;
  }
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  puVar10 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_4b0);
  cVar6 = (**(code **)(*(longlong *)*puVar10 + 0x40))();
  if (plStack_4a8 != (longlong *)0x0) {
    LOCK();
    plVar3 = plStack_4a8 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*plStack_4a8)(plStack_4a8);
      LOCK();
      piVar2 = (int *)((longlong)plStack_4a8 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_4a8 + 8))(plStack_4a8);
      }
    }
  }
  if (cVar6 != '\0') {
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
    lVar14 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar14 == 0) {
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
      iVar7 = *(int *)(lVar14 + 0x40);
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
      if (iVar7 < 5) {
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
        puStack_568 = (undefined1 *)CONCAT44(puStack_568._4_4_,0x23bf);
        FUN_18057a4b0(0x180879360,4,&UNK_1807db828,&UNK_1807db770);
      }
    }
    iVar7 = -0x1ffffff2;
  }
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  puVar10 = (undefined8 *)FUN_1805a8040(0x180879460,auStack_538);
  uStack_548 = 1;
  cVar6 = (**(code **)(*(longlong *)*puVar10 + 0x40))();
  if (cVar6 == '\0') {
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    puVar10 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_4e8);
    uStack_548 = 3;
    cVar6 = (**(code **)(*(longlong *)*puVar10 + 0x40))();
    if (cVar6 != '\0') goto code_r0x0001805f3ea2;
    bVar4 = false;
  }
  else {
code_r0x0001805f3ea2:
    bVar4 = true;
  }
  if (((uStack_548 & 2) != 0) &&
     (uStack_548 = uStack_548 & 0xfffffffd, plStack_4e0 != (longlong *)0x0)) {
    LOCK();
    plVar3 = plStack_4e0 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*plStack_4e0)(plStack_4e0);
      LOCK();
      piVar2 = (int *)((longlong)plStack_4e0 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_4e0 + 8))(plStack_4e0);
      }
    }
  }
  if (((uStack_548 & 1) != 0) &&
     (uStack_548 = uStack_548 & 0xfffffffe, plStack_530 != (longlong *)0x0)) {
    LOCK();
    plVar3 = plStack_530 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*plStack_530)(plStack_530);
      LOCK();
      piVar2 = (int *)((longlong)plStack_530 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_530 + 8))(plStack_530);
      }
    }
  }
  if (bVar4) {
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
    lVar14 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar14 == 0) {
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
      iVar7 = *(int *)(lVar14 + 0x40);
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
      if (iVar7 < 5) {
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
        puStack_568 = (undefined1 *)CONCAT44(puStack_568._4_4_,0x23c0);
        FUN_18057a4b0(0x180879360,4,&UNK_1807db808,&UNK_1807db770);
      }
    }
    iVar7 = -0x1ffffcdd;
  }
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  puVar10 = (undefined8 *)FUN_1805a8040(0x180879460,auStack_528);
  uStack_548 = uStack_548 | 4;
  cVar6 = (**(code **)(*(longlong *)*puVar10 + 0x48))();
  if (cVar6 == '\0') {
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    puVar10 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_4c8);
    uStack_548 = uStack_548 | 8;
    cVar6 = (**(code **)(*(longlong *)*puVar10 + 0x48))();
    if (cVar6 != '\0') goto code_r0x0001805f4100;
    bVar4 = false;
  }
  else {
code_r0x0001805f4100:
    bVar4 = true;
  }
  if (((uStack_548 & 8) != 0) &&
     (uStack_548 = uStack_548 & 0xfffffff7, plStack_4c0 != (longlong *)0x0)) {
    LOCK();
    plVar3 = plStack_4c0 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*plStack_4c0)(plStack_4c0);
      LOCK();
      piVar2 = (int *)((longlong)plStack_4c0 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_4c0 + 8))(plStack_4c0);
      }
    }
  }
  if (((uStack_548 & 4) != 0) && (plStack_520 != (longlong *)0x0)) {
    LOCK();
    plVar3 = plStack_520 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*plStack_520)(plStack_520);
      LOCK();
      piVar2 = (int *)((longlong)plStack_520 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_520 + 8))(plStack_520);
      }
    }
  }
  if (bVar4) {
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
    lVar14 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar14 == 0) {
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
      iVar7 = *(int *)(lVar14 + 0x40);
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
      if (iVar7 < 5) {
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
        puStack_568 = (undefined1 *)CONCAT44(puStack_568._4_4_,0x23c0);
        FUN_18057a4b0(0x180879360,4,&UNK_1807db7e8,&UNK_1807db770);
      }
    }
    iVar7 = -0x1ffffcdc;
  }
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  puVar10 = (undefined8 *)FUN_1805a80c0(0x180879460,auStack_518);
  cVar6 = (**(code **)(*(longlong *)*puVar10 + 0x40))();
  if (plStack_510 != (longlong *)0x0) {
    LOCK();
    plVar3 = plStack_510 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*plStack_510)(plStack_510);
      LOCK();
      piVar2 = (int *)((longlong)plStack_510 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_510 + 8))(plStack_510);
      }
    }
  }
  if (cVar6 != '\0') {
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
    lVar14 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar14 == 0) {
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
      iVar7 = *(int *)(lVar14 + 0x40);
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
      if (iVar7 < 5) {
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
        puStack_568 = (undefined1 *)CONCAT44(puStack_568._4_4_,0x23c1);
        FUN_18057a4b0(0x180879360,4,&UNK_1807db8d0,&UNK_1807db770);
      }
    }
    iVar7 = -0x1ffffcd7;
  }
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  puVar10 = (undefined8 *)FUN_1805a80c0(0x180879460,auStack_4f8);
  cVar6 = (**(code **)(*(longlong *)*puVar10 + 0x48))();
  uVar15 = extraout_XMM0_Da;
  if (plStack_4f0 != (longlong *)0x0) {
    LOCK();
    plVar3 = plStack_4f0 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      uVar15 = (**(code **)*plStack_4f0)(plStack_4f0);
      LOCK();
      piVar2 = (int *)((longlong)plStack_4f0 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        uVar15 = (**(code **)(*plStack_4f0 + 8))(plStack_4f0);
      }
    }
  }
  if (cVar6 == '\0') {
    if (iVar7 == 0) {
      iStack_544 = -1;
      puVar13 = &uStack_478;
      if (0xf < uStack_460) {
        puVar13 = (undefined1 *)CONCAT71(uStack_477,uStack_478);
      }
      if ((uRam00000001808793f0 & 1) == 0) {
        uRam00000001808793f0 = uRam00000001808793f0 | 1;
        FUN_18057a640();
        uVar15 = FUN_180745c88(&UNK_18075e4f0);
      }
      iVar7 = FUN_18057b930(uVar15,puVar13,&iStack_544);
      if (iVar7 == 0) {
        if (iStack_544 == 0) {
          FUN_180577de0(&uStack_498,&UNK_1807c90ad,0);
        }
        else {
          aiStack_540[0] = -1;
          puVar13 = &uStack_498;
          if (0xf < uStack_480) {
            puVar13 = (undefined1 *)CONCAT71(uStack_497,uStack_498);
          }
          puVar11 = &uStack_478;
          if (0xf < uStack_460) {
            puVar11 = (undefined1 *)CONCAT71(uStack_477,uStack_478);
          }
          uVar15 = extraout_XMM0_Da_00;
          if ((uRam00000001808793f0 & 1) == 0) {
            uRam00000001808793f0 = uRam00000001808793f0 | 1;
            FUN_18057a640();
            uVar15 = FUN_180745c88(&UNK_18075e4f0);
          }
          iVar8 = FUN_18057bcb0(uVar15,puVar11,puVar13,aiStack_540);
          iVar7 = aiStack_540[0];
          if ((iVar8 != 0) || (aiStack_540[0] != 1)) {
            cVar6 = FUN_18057a5b0(4);
            if (cVar6 != '\0') {
              uVar9 = FUN_18057a310();
              puStack_558 = (undefined1 *)CONCAT44(puStack_558._4_4_,iVar7);
              puStack_560 = (undefined *)CONCAT44(puStack_560._4_4_,iVar8);
              puStack_568 = (undefined1 *)CONCAT44(puStack_568._4_4_,0x23da);
              FUN_18057a4b0(uVar9,4,&UNK_1807db958,&UNK_1807db770);
            }
            goto code_r0x0001805f4966;
          }
        }
        acStack_438[0] = '\0';
        func_0x000180746610(acStack_438 + 1,0,0x3ff);
        uStack_440 = 0xf;
        uStack_448 = 0;
        uStack_458 = 0;
        FUN_180577de0(&uStack_458,&UNK_1807c90ad,0);
        puStack_558 = &uStack_458;
        if (0xf < uStack_440) {
          puStack_558 = (undefined1 *)CONCAT71(uStack_457,uStack_458);
        }
        puStack_560 = &uStack_498;
        if (0xf < uStack_480) {
          puStack_560 = (undefined *)CONCAT71(uStack_497,uStack_498);
        }
        puStack_568 = &uStack_478;
        if (0xf < uStack_460) {
          puStack_568 = (undefined1 *)CONCAT71(uStack_477,uStack_478);
        }
        uStack_550 = 1;
        _snprintf(acStack_438,0x3ff,&UNK_1807db948,0);
        if ((uRam0000000180879578 & 1) == 0) {
          uRam0000000180879578 = uRam0000000180879578 | 1;
          FUN_1805a6e80();
          FUN_180745c88(&UNK_18075e9f0);
        }
        puVar10 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_4d8);
        lVar14 = -1;
        do {
          lVar5 = lVar14 + 1;
          lVar14 = lVar14 + 1;
        } while (acStack_438[lVar5] != '\0');
        iVar7 = (**(code **)(*(longlong *)*puVar10 + 0x28))((longlong *)*puVar10,acStack_438);
        if (plStack_4d0 != (longlong *)0x0) {
          LOCK();
          plVar3 = plStack_4d0 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*plStack_4d0)(plStack_4d0);
            LOCK();
            piVar2 = (int *)((longlong)plStack_4d0 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_4d0 + 8))(plStack_4d0);
            }
          }
        }
        if ((iVar7 != 0) && (cVar6 = FUN_18057a5b0(4), cVar6 != '\0')) {
          uVar9 = FUN_18057a310();
          puStack_560 = &UNK_1807db928;
          puStack_568 = (undefined1 *)CONCAT44(puStack_568._4_4_,0x23ea);
          FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807db770);
        }
        if (0xf < uStack_440) {
          __3_YAXPEAX_Z(CONCAT71(uStack_457,uStack_458));
        }
        uStack_440 = 0xf;
        uStack_448 = 0;
        uStack_458 = 0;
      }
      else {
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18057a310();
          puStack_560 = (undefined *)CONCAT44(puStack_560._4_4_,iVar7);
          puStack_568 = (undefined1 *)CONCAT44(puStack_568._4_4_,0x23cc);
          FUN_18057a4b0(uVar9,4,&UNK_1807db868,&UNK_1807db770);
        }
      }
      goto code_r0x0001805f4966;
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
    lVar14 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar14 == 0) {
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
      iVar7 = *(int *)(lVar14 + 0x40);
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
      if (iVar7 < 5) {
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
        puStack_568 = (undefined1 *)CONCAT44(puStack_568._4_4_,0x23c1);
        FUN_18057a4b0(0x180879360,4,&UNK_1807db8a8,&UNK_1807db770);
      }
    }
  }
  cVar6 = FUN_18057a5b0(4);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    puStack_568 = (undefined1 *)CONCAT44(puStack_568._4_4_,0x23c4);
    FUN_18057a4b0(uVar9,4,&UNK_1807db890,&UNK_1807db770);
  }
code_r0x0001805f4966:
  if (0xf < uStack_480) {
    __3_YAXPEAX_Z(CONCAT71(uStack_497,uStack_498));
  }
  uStack_498 = 0;
  uStack_488 = 0;
  uStack_480 = 0xf;
  if (0xf < uStack_460) {
    __3_YAXPEAX_Z(CONCAT71(uStack_477,uStack_478));
  }
  if (in_RCX != 0) {
    LeaveCriticalSection(in_RCX);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_588);
  return;
}

