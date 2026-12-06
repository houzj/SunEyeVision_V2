
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180624070(undefined8 param_1,undefined8 param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong lVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined4 uVar10;
  undefined1 auStack_4d8 [32];
  undefined1 *puStack_4b8;
  undefined1 *puStack_4b0;
  undefined4 uStack_4a8;
  undefined1 auStack_498 [8];
  longlong *plStack_490;
  undefined8 uStack_488;
  undefined4 uStack_478;
  undefined4 uStack_474;
  undefined1 uStack_470;
  undefined7 uStack_46f;
  undefined8 uStack_460;
  ulonglong uStack_458;
  undefined1 uStack_450;
  undefined7 uStack_44f;
  undefined8 uStack_440;
  ulonglong uStack_438;
  char acStack_428 [1024];
  ulonglong uStack_28;
  longlong lVar9;
  
  uStack_488 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_4d8;
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar7 = FUN_18057a310();
    puStack_4b8 = (undefined1 *)CONCAT44(puStack_4b8._4_4_,0x1278);
    FUN_18057a4b0(uVar7,2,&UNK_1807d0250,&UNK_1807e09b8);
  }
  acStack_428[0] = '\0';
  func_0x000180746610(acStack_428 + 1,0,0x3ff);
  uStack_458 = 0xf;
  lVar8 = 0;
  uStack_460 = 0;
  uStack_470 = 0;
  uStack_438 = 0xf;
  uStack_440 = 0;
  uStack_450 = 0;
  uStack_478 = 0;
  uStack_474 = 1;
  FUN_180577de0(&uStack_470,&UNK_1807c90ad,0);
  FUN_180577de0(&uStack_450,&UNK_1807c90ad,0);
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  uVar10 = FUN_1805a8000(0x180879460,auStack_498);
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
    uVar10 = FUN_180745c88(&UNK_18075e4e0);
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
        uVar10 = (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          uVar10 = (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
  }
  else {
    iVar6 = *(int *)(lVar9 + 0x40);
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar3 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        uVar10 = (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          uVar10 = (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
    if (iVar6 < 3) {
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
      puStack_4b8 = (undefined1 *)CONCAT44(puStack_4b8._4_4_,0x3bc);
      uVar10 = FUN_18057a4b0(0x180879360,2,&UNK_1807d0250,&UNK_1807d0170);
    }
  }
  iVar6 = FUN_1805c9ec0(uVar10,&uStack_478);
  if (iVar6 != 0) {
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
      iVar6 = *(int *)(lVar9 + 0x40);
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
        puStack_4b8 = (undefined1 *)CONCAT44(puStack_4b8._4_4_,0x3c4);
        FUN_18057a4b0(0x180879360,3,&UNK_1807d0278,&UNK_1807d0170);
      }
    }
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
    iVar6 = *(int *)(lVar9 + 0x40);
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
    if (iVar6 < 3) {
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
      puStack_4b8 = (undefined1 *)CONCAT44(puStack_4b8._4_4_,0x3ca);
      FUN_18057a4b0(0x180879360,2,&UNK_1807d0200,&UNK_1807d0170);
    }
  }
  if (plStack_490 != (longlong *)0x0) {
    LOCK();
    plVar3 = plStack_490 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*plStack_490)(plStack_490);
      LOCK();
      piVar2 = (int *)((longlong)plStack_490 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_490 + 8))(plStack_490);
      }
    }
  }
  puStack_4b0 = &uStack_450;
  if (0xf < uStack_438) {
    puStack_4b0 = (undefined1 *)CONCAT71(uStack_44f,uStack_450);
  }
  puStack_4b8 = &uStack_470;
  if (0xf < uStack_458) {
    puStack_4b8 = (undefined1 *)CONCAT71(uStack_46f,uStack_470);
  }
  uStack_4a8 = uStack_474;
  _snprintf(acStack_428,0x3ff,&UNK_1807e09a8,uStack_478);
  if (0xf < uStack_438) {
    __3_YAXPEAX_Z(CONCAT71(uStack_44f,uStack_450));
  }
  uStack_438 = 0xf;
  uStack_440 = 0;
  uStack_450 = 0;
  if (0xf < uStack_458) {
    __3_YAXPEAX_Z(CONCAT71(uStack_46f,uStack_470));
  }
  if (acStack_428[0] != '\0') {
    lVar9 = -1;
    do {
      lVar8 = lVar9 + 1;
      lVar4 = lVar9 + 1;
      lVar9 = lVar8;
    } while (acStack_428[lVar4] != '\0');
  }
  FUN_180577de0(param_2,acStack_428,lVar8);
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar7 = FUN_18057a310();
    puStack_4b8 = (undefined1 *)CONCAT44(puStack_4b8._4_4_,0x128e);
    FUN_18057a4b0(uVar7,2,&UNK_1807d0200,&UNK_1807e09b8);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_4d8);
  return;
}

