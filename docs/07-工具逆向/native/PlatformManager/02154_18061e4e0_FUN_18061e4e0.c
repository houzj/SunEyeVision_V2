
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18061e4e0(undefined8 param_1,undefined8 param_2)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  int iVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  longlong lVar7;
  char cVar8;
  undefined4 uVar9;
  undefined8 uVar10;
  undefined8 ****ppppuVar11;
  undefined8 *puVar12;
  undefined *puVar13;
  longlong lVar14;
  longlong lVar15;
  undefined8 *puVar16;
  undefined4 uVar17;
  undefined1 auStack_568 [32];
  undefined8 ***pppuStack_548;
  undefined8 ***pppuStack_540;
  undefined4 uStack_538;
  undefined8 ***pppuStack_530;
  undefined4 uStack_528;
  undefined4 uStack_524;
  undefined4 auStack_520 [2];
  undefined8 *puStack_518;
  undefined8 uStack_510;
  undefined8 uStack_508;
  undefined8 uStack_500;
  undefined8 ***apppuStack_4f8 [2];
  undefined8 **ppuStack_4e8;
  undefined8 **ppuStack_4e0;
  undefined8 ***apppuStack_4d8 [2];
  undefined8 **ppuStack_4c8;
  undefined8 **ppuStack_4c0;
  undefined8 ***apppuStack_4b8 [2];
  undefined8 **ppuStack_4a8;
  undefined8 **ppuStack_4a0;
  undefined8 auStack_498 [3];
  ulonglong uStack_480;
  undefined8 auStack_478 [3];
  ulonglong uStack_460;
  undefined8 auStack_458 [3];
  ulonglong uStack_440;
  char acStack_438 [1024];
  ulonglong uStack_38;
  
  uStack_500 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_568;
  uStack_508 = param_2;
  cVar8 = FUN_18057a5b0(2);
  if (cVar8 != '\0') {
    uVar10 = FUN_18057a310();
    pppuStack_548 = (undefined8 ***)CONCAT44(pppuStack_548._4_4_,0xf2e);
    FUN_18057a4b0(uVar10,2,&UNK_1807dfc68,&UNK_1807dfc90);
  }
  acStack_438[0] = '\0';
  func_0x000180746610(acStack_438 + 1,0,0x3ff);
  FUN_180577de0(param_2,&UNK_1807d8b24,3);
  ppuStack_4a0 = (undefined8 ***)0xf;
  ppuStack_4a8 = (undefined8 ***)0x0;
  apppuStack_4b8[0] = (undefined8 ***)((ulonglong)apppuStack_4b8[0] & 0xffffffffffffff00);
  FUN_180577de0(apppuStack_4b8,&UNK_1807c90ad,0);
  ppuStack_4c0 = (undefined8 ***)0xf;
  ppuStack_4c8 = (undefined8 ***)0x0;
  apppuStack_4d8[0] = (undefined8 ***)((ulonglong)apppuStack_4d8[0] & 0xffffffffffffff00);
  FUN_180577de0(apppuStack_4d8,&UNK_1807c90ad,0);
  ppuStack_4e0 = (undefined8 ***)0xf;
  ppuStack_4e8 = (undefined8 ***)0x0;
  apppuStack_4f8[0] = (undefined8 ***)((ulonglong)apppuStack_4f8[0] & 0xffffffffffffff00);
  uVar17 = FUN_180577de0(apppuStack_4f8,&UNK_1807c90ad,0);
  uStack_510 = 0;
  puStack_518 = (undefined8 *)FUN_18058c5d0(uVar17,0,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_180699da0(0x1808f6a10,&puStack_518);
  puVar16 = puStack_518;
  for (puVar12 = (undefined8 *)*puStack_518; puVar12 != puVar16; puVar12 = (undefined8 *)*puVar12) {
    uVar17 = (**(code **)(*(longlong *)puVar12[2] + 0x58))();
    uVar9 = (**(code **)(*(longlong *)puVar12[2] + 0xf0))();
    uStack_524 = 2;
    ppppuVar11 = (undefined8 ****)
                 (**(code **)(*(longlong *)puVar12[2] + 0x78))
                           ((longlong *)puVar12[2],auStack_498,&uStack_524);
    if (apppuStack_4b8 != ppppuVar11) {
      if ((undefined8 ***)0xf < ppuStack_4a0) {
        __3_YAXPEAX_Z(apppuStack_4b8[0]);
      }
      ppuStack_4a0 = (undefined8 **)0xf;
      ppuStack_4a8 = (undefined8 **)0x0;
      apppuStack_4b8[0] = (undefined8 ***)((ulonglong)apppuStack_4b8[0] & 0xffffffffffffff00);
      if (ppppuVar11[3] < (undefined8 ***)0x10) {
        if (ppppuVar11[2] != (undefined8 ***)0xffffffffffffffff) {
          memmove(apppuStack_4b8,ppppuVar11);
        }
      }
      else {
        apppuStack_4b8[0] = *ppppuVar11;
        *ppppuVar11 = (undefined8 ***)0x0;
      }
      ppuStack_4a8 = ppppuVar11[2];
      ppuStack_4a0 = ppppuVar11[3];
      ppppuVar11[3] = (undefined8 ***)0xf;
      ppppuVar11[2] = (undefined8 ***)0x0;
      *(undefined1 *)ppppuVar11 = 0;
    }
    if (0xf < uStack_480) {
      __3_YAXPEAX_Z(auStack_498[0]);
    }
    auStack_520[0] = 1;
    ppppuVar11 = (undefined8 ****)
                 (**(code **)(*(longlong *)puVar12[2] + 0x78))
                           ((longlong *)puVar12[2],auStack_458,auStack_520);
    if (apppuStack_4d8 != ppppuVar11) {
      if ((undefined8 ***)0xf < ppuStack_4c0) {
        __3_YAXPEAX_Z(apppuStack_4d8[0]);
      }
      ppuStack_4c0 = (undefined8 **)0xf;
      ppuStack_4c8 = (undefined8 **)0x0;
      apppuStack_4d8[0] = (undefined8 ***)((ulonglong)apppuStack_4d8[0] & 0xffffffffffffff00);
      if (ppppuVar11[3] < (undefined8 ***)0x10) {
        if (ppppuVar11[2] != (undefined8 ***)0xffffffffffffffff) {
          memmove(apppuStack_4d8,ppppuVar11);
        }
      }
      else {
        apppuStack_4d8[0] = *ppppuVar11;
        *ppppuVar11 = (undefined8 ***)0x0;
      }
      ppuStack_4c8 = ppppuVar11[2];
      ppuStack_4c0 = ppppuVar11[3];
      ppppuVar11[3] = (undefined8 ***)0xf;
      ppppuVar11[2] = (undefined8 ***)0x0;
      *(undefined1 *)ppppuVar11 = 0;
    }
    if (0xf < uStack_440) {
      __3_YAXPEAX_Z(auStack_458[0]);
    }
    uStack_528 = 3;
    ppppuVar11 = (undefined8 ****)
                 (**(code **)(*(longlong *)puVar12[2] + 0x78))
                           ((longlong *)puVar12[2],auStack_478,&uStack_528);
    if (apppuStack_4f8 != ppppuVar11) {
      if ((undefined8 ***)0xf < ppuStack_4e0) {
        __3_YAXPEAX_Z(apppuStack_4f8[0]);
      }
      ppuStack_4e0 = (undefined8 **)0xf;
      ppuStack_4e8 = (undefined8 **)0x0;
      apppuStack_4f8[0] = (undefined8 ***)((ulonglong)apppuStack_4f8[0] & 0xffffffffffffff00);
      if (ppppuVar11[3] < (undefined8 ***)0x10) {
        if (ppppuVar11[2] != (undefined8 ***)0xffffffffffffffff) {
          memmove(apppuStack_4f8,ppppuVar11);
        }
      }
      else {
        apppuStack_4f8[0] = *ppppuVar11;
        *ppppuVar11 = (undefined8 ***)0x0;
      }
      ppuStack_4e8 = ppppuVar11[2];
      ppuStack_4e0 = ppppuVar11[3];
      ppppuVar11[3] = (undefined8 ***)0xf;
      ppppuVar11[2] = (undefined8 ***)0x0;
      *(undefined1 *)ppppuVar11 = 0;
    }
    if (0xf < uStack_460) {
      __3_YAXPEAX_Z(auStack_478[0]);
    }
    func_0x000180746610(acStack_438,0,0x400);
    puVar13 = &UNK_1807dfd28;
    if ((undefined8 *)*puVar16 != puVar12) {
      puVar13 = &UNK_1807dfd18;
    }
    pppuStack_530 = apppuStack_4f8;
    if ((undefined8 ***)0xf < ppuStack_4e0) {
      pppuStack_530 = apppuStack_4f8[0];
    }
    pppuStack_540 = apppuStack_4d8;
    if ((undefined8 ***)0xf < ppuStack_4c0) {
      pppuStack_540 = apppuStack_4d8[0];
    }
    pppuStack_548 = apppuStack_4b8;
    if ((undefined8 ***)0xf < ppuStack_4a0) {
      pppuStack_548 = apppuStack_4b8[0];
    }
    uStack_538 = uVar9;
    _snprintf(acStack_438,0x3ff,puVar13,uVar17);
    lVar15 = 0;
    if (acStack_438[0] != '\0') {
      lVar14 = -1;
      do {
        lVar7 = lVar14 + 1;
        lVar15 = lVar14 + 1;
        lVar14 = lVar14 + 1;
      } while (acStack_438[lVar7] != '\0');
    }
    FUN_180581e20(uStack_508,acStack_438,lVar15);
  }
  puVar12 = (undefined8 *)*puVar16;
  *puVar16 = puVar16;
  puVar16[1] = puVar16;
  if (puVar12 != puVar16) {
    do {
      puVar5 = (undefined8 *)*puVar12;
      plVar6 = (longlong *)puVar12[3];
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar6 + 1;
        lVar15 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar16 = puStack_518;
        if ((int)lVar15 == 1) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          iVar3 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar16 = puStack_518;
          if (iVar3 == 1) {
            (**(code **)(*plVar6 + 8))(plVar6);
            puVar16 = puStack_518;
          }
        }
      }
      __3_YAXPEAX_Z(puVar12);
      puVar12 = puVar5;
    } while (puVar5 != puVar16);
  }
  __3_YAXPEAX_Z(puVar16);
  if ((undefined8 ***)0xf < ppuStack_4e0) {
    __3_YAXPEAX_Z(apppuStack_4f8[0]);
  }
  ppuStack_4e0 = (undefined8 **)0xf;
  ppuStack_4e8 = (undefined8 **)0x0;
  apppuStack_4f8[0] = (undefined8 ***)((ulonglong)apppuStack_4f8[0] & 0xffffffffffffff00);
  if ((undefined8 ***)0xf < ppuStack_4c0) {
    __3_YAXPEAX_Z(apppuStack_4d8[0]);
  }
  ppuStack_4c0 = (undefined8 **)0xf;
  ppuStack_4c8 = (undefined8 **)0x0;
  apppuStack_4d8[0] = (undefined8 ***)((ulonglong)apppuStack_4d8[0] & 0xffffffffffffff00);
  if ((undefined8 ***)0xf < ppuStack_4a0) {
    __3_YAXPEAX_Z(apppuStack_4b8[0]);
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
  plVar6 = plRam0000000180879370;
  lVar15 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar15 == 0) {
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      lVar15 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar15 == 1) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        iVar3 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar3 == 1) {
          (**(code **)(*plVar6 + 8))(plVar6);
        }
      }
    }
  }
  else {
    iVar3 = *(int *)(lVar15 + 0x40);
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      lVar15 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar15 == 1) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        iVar4 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar4 == 1) {
          (**(code **)(*plVar6 + 8))(plVar6);
        }
      }
    }
    if (iVar3 < 3) {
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
      pppuStack_548 = (undefined8 ***)CONCAT44(pppuStack_548._4_4_,0xf69);
      FUN_18057a4b0(0x180879360,2,&UNK_1807dfcb8,&UNK_1807dfc90);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_568);
  return;
}

