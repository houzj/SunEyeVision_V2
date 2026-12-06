
/* WARNING: Removing unreachable block (ram,0x0001805ab01c) */
/* WARNING: Removing unreachable block (ram,0x0001805ab021) */
/* WARNING: Removing unreachable block (ram,0x0001805ab02a) */
/* WARNING: Removing unreachable block (ram,0x0001805ab04e) */
/* WARNING: Removing unreachable block (ram,0x0001805ab058) */
/* WARNING: Removing unreachable block (ram,0x0001805ab05e) */
/* WARNING: Removing unreachable block (ram,0x0001805ab06b) */
/* WARNING: Removing unreachable block (ram,0x0001805ab034) */
/* WARNING: Removing unreachable block (ram,0x0001805ab040) */
/* WARNING: Removing unreachable block (ram,0x0001805ab04c) */
/* WARNING: Removing unreachable block (ram,0x0001805ab06e) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805aa6f0(longlong *param_1)

{
  int *piVar1;
  longlong *plVar2;
  byte bVar3;
  longlong *plVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 uVar11;
  undefined8 **ppuVar12;
  longlong *plVar13;
  longlong **pplVar14;
  undefined1 *puVar15;
  longlong lVar16;
  longlong *plVar17;
  longlong lVar18;
  longlong lVar19;
  undefined *puVar21;
  undefined4 uVar22;
  undefined8 extraout_XMM0_Qa;
  undefined8 extraout_XMM0_Qa_00;
  undefined8 extraout_XMM0_Qa_01;
  undefined8 extraout_XMM0_Qa_02;
  undefined8 extraout_XMM0_Qa_03;
  undefined8 extraout_XMM0_Qa_04;
  undefined8 extraout_XMM0_Qa_05;
  undefined8 extraout_XMM0_Qa_06;
  undefined8 extraout_XMM0_Qa_07;
  undefined1 auStack_818 [32];
  undefined8 **ppuStack_7f8;
  undefined8 **ppuStack_7f0;
  undefined8 **ppuStack_7e8;
  undefined8 **ppuStack_7e0;
  undefined8 **ppuStack_7d8;
  longlong **pplStack_7d0;
  undefined8 **ppuStack_7c8;
  longlong **pplStack_7c0;
  undefined8 **ppuStack_7b8;
  undefined8 *puStack_7a8;
  undefined8 uStack_7a0;
  undefined8 *puStack_798;
  undefined8 uStack_790;
  char acStack_788 [8];
  longlong *plStack_780;
  undefined8 uStack_778;
  longlong *plStack_770;
  undefined8 uStack_768;
  undefined8 *puStack_760;
  undefined8 uStack_758;
  undefined8 *puStack_750;
  undefined8 uStack_748;
  longlong *plStack_740;
  undefined8 uStack_738;
  undefined8 *puStack_730;
  undefined8 uStack_728;
  undefined8 *puStack_720;
  undefined8 uStack_718;
  undefined8 *puStack_710;
  undefined8 uStack_708;
  undefined8 *puStack_700;
  undefined8 uStack_6f8;
  undefined4 uStack_6f0;
  longlong lStack_6e8;
  longlong **pplStack_6e0;
  undefined1 auStack_6d8 [16];
  undefined8 uStack_6c8;
  undefined8 uStack_6c0;
  undefined1 auStack_6b8 [8];
  undefined1 auStack_6b0 [8];
  undefined1 auStack_6a8 [16];
  undefined1 auStack_698 [8];
  undefined1 auStack_690 [8];
  undefined1 auStack_688 [8];
  undefined1 auStack_680 [8];
  undefined8 uStack_678;
  undefined1 auStack_670 [8];
  undefined1 auStack_668 [32];
  undefined1 uStack_648;
  undefined7 uStack_647;
  undefined8 uStack_638;
  ulonglong uStack_630;
  undefined8 auStack_628 [3];
  ulonglong uStack_610;
  undefined8 *apuStack_608 [4];
  undefined1 auStack_5e8 [16];
  undefined8 uStack_5d8;
  undefined8 uStack_5d0;
  undefined2 auStack_5c8 [8];
  undefined8 uStack_5b8;
  undefined8 uStack_5b0;
  undefined1 auStack_5a8 [16];
  undefined8 uStack_598;
  undefined8 uStack_590;
  undefined8 *apuStack_588 [4];
  undefined1 uStack_568;
  undefined7 uStack_567;
  undefined8 uStack_558;
  ulonglong uStack_550;
  undefined1 uStack_548;
  undefined7 uStack_547;
  undefined8 uStack_538;
  ulonglong uStack_530;
  undefined1 uStack_528;
  undefined7 uStack_527;
  undefined8 uStack_518;
  ulonglong uStack_510;
  undefined8 *apuStack_508 [4];
  undefined8 uStack_4e8;
  undefined8 uStack_4e0;
  undefined4 uStack_4d8;
  undefined1 auStack_4d0 [16];
  undefined8 uStack_4c0;
  undefined8 uStack_4b8;
  undefined1 auStack_4b0 [16];
  undefined8 uStack_4a0;
  undefined8 uStack_498;
  undefined1 auStack_488 [32];
  undefined8 auStack_468 [3];
  ulonglong uStack_450;
  undefined1 uStack_448;
  undefined8 uStack_447;
  undefined4 uStack_43f;
  undefined2 uStack_43b;
  undefined1 uStack_439;
  char acStack_438 [1024];
  ulonglong uStack_38;
  longlong lVar20;
  
  uStack_678 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_818;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0xb2);
    FUN_18057a4b0(uVar9,2,&UNK_1807cea10,&UNK_1807cea80);
  }
  acStack_438[0] = '\0';
  func_0x000180746610(acStack_438 + 1,0,0x3ff);
  uVar22 = (undefined4)param_1[0xf];
  uStack_5d0 = 0xf;
  lVar19 = 0;
  uStack_5d8 = 0;
  auStack_5e8[0] = 0;
  uStack_6f0 = uVar22;
  FUN_180577de0(auStack_5e8,&UNK_1807c90ad,0);
  uStack_4b8 = 0xf;
  uStack_4c0 = 0;
  auStack_4d0[0] = 0;
  uStack_498 = 0xf;
  uStack_4a0 = 0;
  auStack_4b0[0] = 0;
  uStack_4e8 = _UNK_1807ee870;
  uStack_4e0 = _UNK_1807ee878;
  uStack_4d8 = 0;
  FUN_180577de0(auStack_4d0,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_4b0,&UNK_1807c90ad,0);
  uStack_590 = 0xf;
  uStack_598 = 0;
  auStack_5a8[0] = 0;
  FUN_180577de0(auStack_5a8,&UNK_1807c90ad,0);
  lStack_6e8 = 0;
  uStack_5b0 = 7;
  uStack_5b8 = 0;
  auStack_5c8[0] = 0;
  FUN_180582c10(auStack_5c8,&UNK_1807c92c0,0);
  pplStack_6e0 = (longlong **)0x0;
  uStack_448 = 0;
  uStack_447 = 0;
  uStack_43f = 0;
  uStack_43b = 0;
  uStack_439 = 0;
  if ((uRam0000000180879458 & 1) == 0) {
    uRam0000000180879458 = uRam0000000180879458 | 1;
    puStack_7a8 = (undefined8 *)0xcc1671b3dabd8f1f;
    uStack_7a0 = 0xdc30d29f52530baf;
    uRam0000000180879448 = 0xcc1671b3dabd8f1f;
    uRam0000000180879450 = 0xdc30d29f52530baf;
    FUN_180745c88(&UNK_18075e6c0);
  }
  iVar7 = FUN_180590250(0x180879448,acStack_788,&uStack_448);
  if (iVar7 != 0) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      ppuStack_7f0 = (undefined8 **)&UNK_1807cc758;
      ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,199);
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807cea80);
    }
    goto code_r0x0001805abcbe;
  }
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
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
  plVar13 = plRam0000000180879370;
  lVar20 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar20 == 0) {
    if (plVar13 != (longlong *)0x0) {
      LOCK();
      plVar17 = plVar13 + 1;
      *(int *)plVar17 = (int)*plVar17 + -1;
      UNLOCK();
      if ((int)*plVar17 == 0) {
        (**(code **)*plVar13)(plVar13);
        LOCK();
        piVar1 = (int *)((longlong)plVar13 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar13 + 8))(plVar13);
        }
      }
    }
  }
  else {
    iVar7 = *(int *)(lVar20 + 0x40);
    if (plVar13 != (longlong *)0x0) {
      LOCK();
      plVar17 = plVar13 + 1;
      *(int *)plVar17 = (int)*plVar17 + -1;
      UNLOCK();
      if ((int)*plVar17 == 0) {
        (**(code **)*plVar13)(plVar13);
        LOCK();
        piVar1 = (int *)((longlong)plVar13 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar13 + 8))(plVar13);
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
      ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x177);
      FUN_18057a4b0(0x180879360,2,&UNK_1807ce168,&UNK_1807ce140);
    }
  }
  uRam00000001808794d8 = 0;
  uRam0000000180879570 = 0;
  EnterCriticalSection(0x1808794e8);
  plVar13 = (longlong *)*plRam0000000180879510;
  *plRam0000000180879510 = (longlong)plRam0000000180879510;
  plRam0000000180879510[1] = (longlong)plRam0000000180879510;
  uRam0000000180879518 = 0;
  if (plVar13 != plRam0000000180879510) {
    do {
      plVar17 = (longlong *)*plVar13;
      if (0xf < (ulonglong)plVar13[6]) {
        __3_YAXPEAX_Z(plVar13[3]);
      }
      plVar13[6] = 0xf;
      plVar13[5] = 0;
      *(undefined1 *)(plVar13 + 3) = 0;
      __3_YAXPEAX_Z(plVar13);
      plVar13 = plVar17;
    } while (plVar17 != plRam0000000180879510);
  }
  LeaveCriticalSection(0x1808794e8);
  ResetEvent(uRam00000001808794c0);
  ppuStack_7f0 = (undefined8 **)CONCAT44(ppuStack_7f0._4_4_,(int)param_1[0x2a]);
  ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,uVar22);
  _snprintf(acStack_438,0x3ff,&UNK_1807cea40,0x7fc);
  if ((uRam00000001808f6ae8 & 1) == 0) {
    uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
    FUN_180602280();
    FUN_180745c88(&UNK_18075ed20);
  }
  lVar20 = -1;
  do {
    lVar18 = lVar20 + 1;
    lVar16 = lVar20 + 1;
    lVar20 = lVar18;
  } while (acStack_438[lVar16] != '\0');
  FUN_1806203a0(0x1808f6af0,acStack_438,lVar18,1);
  FUN_180595cb0(param_1,auStack_628,auStack_5a8);
  uStack_6c0 = 0xf;
  uStack_6c8 = 0;
  auStack_6d8[0] = 0;
  uVar9 = FUN_180577f30(auStack_6d8,auStack_628,0,0xffffffffffffffff);
  cVar6 = FUN_180593cd0(uVar9,auStack_6d8);
  if (cVar6 == '\0') {
    iVar7 = FUN_1805922b0();
    if (iVar7 != 0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar9 = FUN_18057a310();
        ppuStack_7f0 = (undefined8 **)&UNK_1807ceae0;
        ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0xd9);
        FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807cea80);
      }
      goto code_r0x0001805aaca3;
    }
    uStack_778 = 0;
    plStack_780 = (longlong *)FUN_18058c5d0(extraout_XMM0_Qa,0,0);
    uStack_748 = 0;
    puStack_750 = (undefined8 *)FUN_1805a1a20(extraout_XMM0_Qa_00,0,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_18069b540(0x1808f6a10,&puStack_750,&plStack_780);
    puStack_798 = (undefined8 *)0x0;
    uStack_790 = 0;
    puStack_798 = (undefined8 *)FUN_1805b3340();
    FUN_1805b1310(extraout_XMM0_Qa_01,&puStack_750,&puStack_798);
    GetCurrentProcessId();
    puVar10 = (undefined8 *)FUN_18058f9c0(auStack_468);
    uVar8 = GetCurrentProcessId();
    if (0xf < (ulonglong)puVar10[3]) {
      puVar10 = (undefined8 *)*puVar10;
    }
    ppuStack_7e8 = (undefined8 **)CONCAT44(ppuStack_7e8._4_4_,(int)param_1[0x2a]);
    ppuStack_7f0 = (undefined8 **)CONCAT44(ppuStack_7f0._4_4_,uVar8);
    ppuStack_7f8 = (undefined8 **)&UNK_1807ceaa8;
    _snprintf(acStack_438,0x3ff,&UNK_1807cc800,puVar10);
    if (0xf < uStack_450) {
      __3_YAXPEAX_Z(auStack_468[0]);
    }
    if (acStack_438[0] != '\0') {
      lVar20 = -1;
      do {
        lVar19 = lVar20 + 1;
        lVar16 = lVar20 + 1;
        lVar20 = lVar19;
      } while (acStack_438[lVar16] != '\0');
    }
    FUN_180577de0(auStack_5e8,acStack_438,lVar19);
    uVar9 = FUN_1806ab720(&uStack_568,&UNK_1807cb7a0);
    uVar11 = FUN_1805b2700(extraout_XMM0_Qa_02,&uStack_548);
    uVar11 = FUN_180583260(&uStack_528,uVar11,&UNK_1807c95b8);
    FUN_1805a1e80(&uStack_648,uVar11,uVar9);
    if (0xf < uStack_510) {
      __3_YAXPEAX_Z(CONCAT71(uStack_527,uStack_528));
    }
    uStack_510 = 0xf;
    uStack_518 = 0;
    uStack_528 = 0;
    if (0xf < uStack_530) {
      __3_YAXPEAX_Z(CONCAT71(uStack_547,uStack_548));
    }
    uStack_530 = 0xf;
    uStack_538 = 0;
    uStack_548 = 0;
    if (0xf < uStack_550) {
      __3_YAXPEAX_Z(CONCAT71(uStack_567,uStack_568));
    }
    uStack_550 = 0xf;
    uStack_558 = 0;
    uStack_568 = 0;
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    ppuStack_7f8 = &puStack_750;
    iVar7 = FUN_1805efbf0(0x180879580,(int)param_1[0x2a],&uStack_648,auStack_5e8);
    if (iVar7 == 0) {
      ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x14);
      _snprintf(acStack_438,0x3ff,&UNK_1807cc7a0,0x7fe);
      if ((uRam00000001808f6ae8 & 1) == 0) {
        uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
        FUN_180602280();
        FUN_180745c88(&UNK_18075ed20);
      }
      lVar19 = -1;
      do {
        lVar16 = lVar19 + 1;
        lVar20 = lVar19 + 1;
        lVar19 = lVar16;
      } while (acStack_438[lVar20] != '\0');
      iVar7 = FUN_1806203a0(0x1808f6af0,acStack_438,lVar16,1);
      if (iVar7 == 0) {
        uStack_7a0 = 0;
        puStack_7a8 = (undefined8 *)FUN_1805a1a20(extraout_XMM0_Qa_03,0,0);
        puStack_730 = (undefined8 *)0x0;
        uStack_728 = 0;
        puStack_730 = (undefined8 *)FUN_1805a1d90();
        uStack_6f8 = 0;
        puStack_700 = (undefined8 *)FUN_1805a1950(&puStack_700,0,0);
        puStack_720 = (longlong *)0x0;
        uStack_718 = 0;
        puStack_720 = (undefined8 *)FUN_1805a1d40();
        puStack_760 = (undefined8 *)0x0;
        uStack_758 = 0;
        puStack_760 = (undefined8 *)FUN_1805a1de0();
        plStack_740 = (longlong *)0x0;
        uStack_738 = 0;
        plStack_740 = (longlong *)FUN_1805a1950(&plStack_740,0,0);
        plStack_770 = (longlong *)0x0;
        uStack_768 = 0;
        plStack_770 = (longlong *)FUN_1805a1d40();
        uStack_708 = 0;
        puStack_710 = (undefined8 *)FUN_1805a1c40(extraout_XMM0_Qa_04,0,0);
        if ((uRam000000018087957c & 1) == 0) {
          uRam000000018087957c = uRam000000018087957c | 1;
          FUN_1805d2e40();
          FUN_180745c88(&UNK_18075ec30);
        }
        pplStack_7c0 = &plStack_780;
        ppuStack_7c8 = &puStack_710;
        pplStack_7d0 = &plStack_770;
        ppuStack_7d8 = &plStack_740;
        ppuStack_7e0 = &puStack_760;
        ppuStack_7e8 = &puStack_720;
        ppuStack_7f0 = &puStack_700;
        ppuStack_7f8 = &puStack_730;
        iVar7 = FUN_1805eec10(0x180879580,(int)param_1[0x2a],&uStack_4e8,&puStack_7a8);
        if (iVar7 == 0) {
          ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x28);
          _snprintf(acStack_438,0x3ff,&UNK_1807cc7a0,0x7fe);
          if ((uRam00000001808f6ae8 & 1) == 0) {
            uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
            FUN_180602280();
            FUN_180745c88(&UNK_18075ed20);
          }
          lVar19 = -1;
          do {
            lVar16 = lVar19 + 1;
            lVar20 = lVar19 + 1;
            lVar19 = lVar16;
          } while (acStack_438[lVar20] != '\0');
          iVar7 = FUN_1806203a0(0x1808f6af0,acStack_438,lVar16,1);
          if (iVar7 == 0) {
            uVar9 = func_0x000180577d10(apuStack_608);
            ppuStack_7b8 = &puStack_710;
            pplStack_7c0 = &plStack_770;
            ppuStack_7c8 = &puStack_798;
            pplStack_7d0 = &plStack_740;
            ppuStack_7d8 = &puStack_720;
            ppuStack_7e0 = &puStack_760;
            ppuStack_7e8 = &puStack_700;
            ppuStack_7f0 = &puStack_730;
            ppuStack_7f8 = &puStack_7a8;
            iVar7 = FUN_1805cd170(uVar9,apuStack_608,&uStack_4e8,&puStack_750);
            if (iVar7 == 0) {
              if (acStack_788[0] != '\0') {
                func_0x000180577d10(apuStack_508);
                FUN_1805901d0();
                uVar9 = func_0x000180577f20(apuStack_608);
                uVar11 = func_0x000180577f10(apuStack_608);
                ppuStack_7f8 = apuStack_508;
                iVar7 = FUN_180590640(extraout_XMM0_Qa_05,uVar11,uVar9,&uStack_448);
                if (iVar7 != 0) {
                  cVar6 = FUN_18057a5b0(4);
                  if (cVar6 != '\0') {
                    uVar9 = FUN_18057a310();
                    ppuStack_7f0 = (undefined8 **)&UNK_1807cc870;
                    ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x10d);
                    FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807cea80);
                  }
                  FUN_180577d70(apuStack_508);
                  goto code_r0x0001805ab72f;
                }
                FUN_18059ee70(apuStack_608,apuStack_508);
                FUN_180577d70(apuStack_508);
              }
              cVar6 = FUN_18057a5b0(2);
              uVar9 = extraout_XMM0_Qa_06;
              if (cVar6 != '\0') {
                uVar9 = FUN_18057a310();
                ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x115);
                uVar9 = FUN_18057a4b0(uVar9,2,&UNK_1807ceb08,&UNK_1807cea80);
              }
              iVar7 = FUN_180593130(uVar9,auStack_628,auStack_5c8);
              if (iVar7 == 0) {
                uVar9 = func_0x000180577f10(auStack_628);
                uVar11 = FUN_18057a7a0();
                lStack_6e8 = FUN_18057edd0(uVar11,uVar9);
                if (lStack_6e8 == 0) {
                  cVar6 = FUN_18057a5b0(4);
                  if (cVar6 != '\0') {
                    ppuVar12 = (undefined8 **)func_0x000180577f10(auStack_628);
                    uVar9 = FUN_18057a310();
                    ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x11f);
                    ppuStack_7f0 = ppuVar12;
                    FUN_18057a4b0(uVar9,4,&UNK_1807cc900,&UNK_1807cea80);
                  }
                  iVar7 = -0x1ffffdff;
                }
                else {
                  iVar7 = FUN_1805aff10(param_1,&lStack_6e8,&plStack_780);
                  if (iVar7 == 0) {
                    ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x3c);
                    _snprintf(acStack_438,0x3ff,&UNK_1807cc7a0,0x7fe);
                    lVar19 = -1;
                    do {
                      lVar16 = lVar19 + 1;
                      lVar20 = lVar19 + 1;
                      lVar19 = lVar16;
                    } while (acStack_438[lVar20] != '\0');
                    uVar9 = FUN_180602790();
                    iVar7 = FUN_1806203a0(uVar9,acStack_438,lVar16,1);
                    if (iVar7 == 0) {
                      func_0x000180577d10(apuStack_588);
                      if ((char)param_1[1] != '\0') {
                        cVar6 = FUN_18057a5b0(3);
                        if (cVar6 != '\0') {
                          uVar9 = FUN_18057a310();
                          ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x133);
                          FUN_18057a4b0(uVar9,3,&UNK_1807cebf8,&UNK_1807cea80);
                        }
                        FUN_180577d70(apuStack_588);
                        FUN_180577d70(apuStack_608);
                        FUN_18059f690(&puStack_710);
                        FUN_180599150(&plStack_770);
                        FUN_18059f1b0(&plStack_740);
                        FUN_180599120(&puStack_760);
                        FUN_1805990f0(&puStack_720);
                        FUN_18059f1b0(&puStack_700);
                        FUN_1805990c0(&puStack_730);
                        FUN_18059f380(&puStack_7a8);
                        FUN_180577d70(&uStack_648);
                        FUN_1805abf60(&puStack_798);
                        FUN_18059f380(&puStack_750);
                        FUN_18058c520(&plStack_780);
                        FUN_180577d70(auStack_628);
                        goto code_r0x0001805abe97;
                      }
                      uVar9 = func_0x000180596550(&puStack_7a8);
                      iVar7 = FUN_180594ea0(param_1,uVar9,&pplStack_6e0);
                      if (iVar7 == 0) {
                        ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x50);
                        _snprintf(acStack_438,0x3ff,&UNK_1807cc7a0,0x7fe);
                        lVar19 = -1;
                        do {
                          lVar16 = lVar19 + 1;
                          lVar20 = lVar19 + 1;
                          lVar19 = lVar16;
                        } while (acStack_438[lVar20] != '\0');
                        uVar9 = FUN_180602790();
                        iVar7 = FUN_1806203a0(uVar9,acStack_438,lVar16,1);
                        if (iVar7 == 0) {
                          uVar9 = FUN_1805b2700(extraout_XMM0_Qa_07,auStack_668);
                          pplStack_7d0 = pplStack_6e0;
                          ppuStack_7d8 = (undefined8 **)&UNK_1807cec28;
                          ppuStack_7e8 = apuStack_588;
                          ppuStack_7f0 = (undefined8 **)&UNK_1807cebb0;
                          ppuStack_7f8 = apuStack_608;
                          iVar7 = FUN_180595880(param_1,&lStack_6e8,uVar9);
                          if (iVar7 == 0) {
                            if (acStack_788[0] != '\0') {
                              uVar9 = FUN_1805901d0();
                              FUN_180590a50(uVar9,&uStack_448);
                            }
                          }
                          else {
                            cVar6 = FUN_18057a5b0(4);
                            if (cVar6 != '\0') {
                              uVar9 = FUN_18057a310();
                              ppuStack_7f0 = (undefined8 **)&UNK_1807cc958;
                              ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x14b);
                              goto code_r0x0001805abb53;
                            }
                          }
                        }
                        else {
                          cVar6 = FUN_18057a5b0(4);
                          if (cVar6 != '\0') {
                            uVar9 = FUN_18057a310();
                            ppuStack_7f0 = (undefined8 **)CONCAT44(ppuStack_7f0._4_4_,0x50);
                            ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x141);
                            puVar21 = &UNK_1807ceb50;
                            goto code_r0x0001805abb5a;
                          }
                        }
                      }
                      else {
                        cVar6 = FUN_18057a5b0(4);
                        if (cVar6 != '\0') {
                          uVar9 = FUN_18057a310();
                          ppuStack_7f0 = (undefined8 **)&UNK_1807cc938;
                          ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x13d);
code_r0x0001805abb53:
                          puVar21 = &UNK_1807cc748;
code_r0x0001805abb5a:
                          FUN_18057a4b0(uVar9,4,puVar21,&UNK_1807cea80);
                        }
                      }
                      FUN_180577d70(apuStack_588);
                    }
                    else {
                      cVar6 = FUN_18057a5b0(4);
                      if (cVar6 != '\0') {
                        uVar9 = FUN_18057a310();
                        ppuStack_7f0 = (undefined8 **)CONCAT44(ppuStack_7f0._4_4_,0x3c);
                        ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x129);
                        puVar21 = &UNK_1807ceb50;
                        goto code_r0x0001805ab71d;
                      }
                    }
                  }
                  else {
                    cVar6 = FUN_18057a5b0(4);
                    if (cVar6 != '\0') {
                      uVar9 = FUN_18057a310();
                      ppuStack_7f0 = (undefined8 **)&UNK_1807ceb30;
                      ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x125);
                      goto code_r0x0001805ab716;
                    }
                  }
                }
              }
              else {
                cVar6 = FUN_18057a5b0(4);
                if (cVar6 != '\0') {
                  uVar9 = FUN_18057a310();
                  ppuStack_7f0 = (undefined8 **)&UNK_1807cc8a8;
                  ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x119);
                  goto code_r0x0001805ab716;
                }
              }
            }
            else {
              cVar6 = FUN_18057a5b0(4);
              if (cVar6 != '\0') {
                uVar9 = FUN_18057a310();
                ppuStack_7f0 = (undefined8 **)&UNK_1807cc888;
                ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x106);
code_r0x0001805ab716:
                puVar21 = &UNK_1807cc748;
code_r0x0001805ab71d:
                FUN_18057a4b0(uVar9,4,puVar21,&UNK_1807cea80);
              }
            }
code_r0x0001805ab72f:
            FUN_180577d70(apuStack_608);
            FUN_18059f690(&puStack_710);
            FUN_180599150(&plStack_770);
            FUN_18059f1b0(&plStack_740);
            FUN_180599120(&puStack_760);
          }
          else {
            cVar6 = FUN_18057a5b0(4);
            if (cVar6 != '\0') {
              uVar9 = FUN_18057a310();
              ppuStack_7f0 = (undefined8 **)CONCAT44(ppuStack_7f0._4_4_,0x28);
              ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x101);
              FUN_18057a4b0(uVar9,4,&UNK_1807ceb50,&UNK_1807cea80);
            }
            FUN_18059ffc0(&puStack_710);
            __3_YAXPEAX_Z(puStack_710);
            FUN_18059fec0(&plStack_770,auStack_680,*plStack_770,plStack_770);
            __3_YAXPEAX_Z(plStack_770);
            FUN_18059fa80(&plStack_740);
            __3_YAXPEAX_Z(plStack_740);
            FUN_18059fde0(&puStack_760,auStack_690,*puStack_760,puStack_760);
            __3_YAXPEAX_Z(puStack_760);
          }
          FUN_1805990f0(&puStack_720);
          FUN_18059f1b0(&puStack_700);
          FUN_1805990c0(&puStack_730);
          FUN_18059f380(&puStack_7a8);
          FUN_180577d70(&uStack_648);
          FUN_1805abf60(&puStack_798);
          FUN_18059f380(&puStack_750);
          FUN_18058c520(&plStack_780);
          FUN_180577d70(auStack_628);
          goto code_r0x0001805abcbe;
        }
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18057a310();
          ppuStack_7f0 = (undefined8 **)&UNK_1807ceb90;
          ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0xfd);
          FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807cea80);
        }
        FUN_18059ffc0(&puStack_710);
        __3_YAXPEAX_Z(puStack_710);
        FUN_18059fec0(&plStack_770,auStack_688,*plStack_770,plStack_770);
        __3_YAXPEAX_Z(plStack_770);
        FUN_18059fa80(&plStack_740);
        __3_YAXPEAX_Z(plStack_740);
        FUN_18059fde0(&puStack_760,auStack_6b8,*puStack_760,puStack_760);
        __3_YAXPEAX_Z(puStack_760);
        FUN_18059fce0(&puStack_720,auStack_698,*puStack_720,puStack_720);
        __3_YAXPEAX_Z(puStack_720);
        FUN_18059fa80(&puStack_700);
        __3_YAXPEAX_Z(puStack_700);
        FUN_18059fc00(&puStack_730,auStack_6b0,*puStack_730,puStack_730);
        __3_YAXPEAX_Z(puStack_730);
        FUN_18059f380(&puStack_7a8);
        if (0xf < uStack_630) {
          __3_YAXPEAX_Z(CONCAT71(uStack_647,uStack_648));
        }
        puVar15 = auStack_6a8;
      }
      else {
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18057a310();
          ppuStack_7f0 = (undefined8 **)CONCAT44(ppuStack_7f0._4_4_,0x14);
          ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0xf0);
          FUN_18057a4b0(uVar9,4,&UNK_1807ceb50,&UNK_1807cea80);
        }
        if (0xf < uStack_630) {
          __3_YAXPEAX_Z(CONCAT71(uStack_647,uStack_648));
        }
        puVar15 = auStack_670;
      }
      uStack_630 = 0xf;
      uStack_638 = 0;
      uStack_648 = 0;
      FUN_1805b2c70(&puStack_798,puVar15,*puStack_798,puStack_798);
      __3_YAXPEAX_Z(puStack_798);
      FUN_18059f380(&puStack_750);
      FUN_18058c540(&plStack_780);
      __3_YAXPEAX_Z(plStack_780);
      goto code_r0x0001805aaca3;
    }
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      ppuStack_7f0 = (undefined8 **)&UNK_1807ceab8;
      ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0xec);
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807cea80);
    }
    if (0xf < uStack_630) {
      __3_YAXPEAX_Z(CONCAT71(uStack_647,uStack_648));
    }
    uStack_630 = 0xf;
    uStack_638 = 0;
    uStack_648 = 0;
    FUN_1805b3240(&puStack_798,puStack_798[1]);
    puStack_798[1] = puStack_798;
    *puStack_798 = puStack_798;
    puStack_798[2] = puStack_798;
    uStack_790 = 0;
    __3_YAXPEAX_Z(puStack_798);
    FUN_18059f380(&puStack_750);
    plVar13 = (longlong *)*plStack_780;
    *plStack_780 = (longlong)plStack_780;
    plStack_780[1] = (longlong)plStack_780;
    plVar17 = plStack_780;
    if (plVar13 != plStack_780) {
      do {
        plVar4 = (longlong *)*plVar13;
        plVar5 = (longlong *)plVar13[3];
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar5 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          plVar17 = plStack_780;
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar1 = (int *)((longlong)plVar5 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar17 = plStack_780;
            if (*piVar1 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
              plVar17 = plStack_780;
            }
          }
        }
        __3_YAXPEAX_Z(plVar13);
        plVar13 = plVar4;
      } while (plVar4 != plVar17);
    }
    __3_YAXPEAX_Z(plVar17);
    uVar22 = uStack_6f0;
    if (0xf < uStack_610) {
      __3_YAXPEAX_Z(auStack_628[0]);
      uVar22 = uStack_6f0;
    }
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      ppuStack_7f0 = (undefined8 **)&UNK_1807cc7c8;
      ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0xd5);
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807cea80);
    }
    iVar7 = -0x1ffffdef;
code_r0x0001805aaca3:
    if (0xf < uStack_610) {
      __3_YAXPEAX_Z(auStack_628[0]);
    }
  }
code_r0x0001805abcbe:
  uVar9 = FUN_18057a7a0();
  FUN_18057f200(uVar9,&lStack_6e8);
  if (iVar7 != 0) {
    func_0x000180581540(param_1 + 2,&UNK_1807c90ad);
    plVar13 = (longlong *)FUN_1805a7250();
    (**(code **)(*plVar13 + 0x10))(plVar13,iVar7);
    uVar9 = FUN_1805d32d0();
    FUN_1805f0040(uVar9,(int)param_1[0x2a]);
  }
  ppuStack_7f8._0_4_ = 100;
  _snprintf(acStack_438,0x3ff,&UNK_1807cc7a0,0x7fe);
  lVar19 = -1;
  do {
    lVar16 = lVar19 + 1;
    lVar20 = lVar19 + 1;
    lVar19 = lVar16;
  } while (acStack_438[lVar20] != '\0');
  uVar9 = FUN_180602790();
  FUN_1806203a0(uVar9,acStack_438,lVar16,1);
  *(undefined1 *)((longlong)param_1 + 0x7c) = 0;
  pplVar14 = (longlong **)func_0x000180577f10(auStack_5a8);
  bVar3 = *(byte *)(param_1 + 10);
  ppuStack_7e8 = (undefined8 **)func_0x000180577f10(param_1 + 2);
  ppuStack_7d8 = (undefined8 **)CONCAT44(ppuStack_7d8._4_4_,(uint)bVar3);
  ppuStack_7e0 = (undefined8 **)CONCAT44(ppuStack_7e0._4_4_,iVar7);
  ppuStack_7f0 = (undefined8 **)CONCAT44(ppuStack_7f0._4_4_,uVar22);
  ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,(int)param_1[0x2a]);
  pplStack_7d0 = pplVar14;
  _snprintf(acStack_438,0x3ff,&UNK_1807cc9a8,0x7fd);
  lVar19 = -1;
  do {
    lVar16 = lVar19 + 1;
    lVar20 = lVar19 + 1;
    lVar19 = lVar16;
  } while (acStack_438[lVar20] != '\0');
  uVar9 = FUN_180602790();
  FUN_1806203a0(uVar9,acStack_438,lVar16,1);
  uVar9 = FUN_1805a7250();
  FUN_1805a8c90(uVar9,1,uVar22);
  uVar9 = (**(code **)(*param_1 + 0x58))(param_1,param_1 + 0x13,auStack_5e8);
  FUN_1805937c0(uVar9,iVar7,auStack_5c8);
  uVar9 = func_0x000180581770(auStack_488);
  FUN_1805921b0(uVar9,auStack_488);
  uVar9 = func_0x0001805818c0(auStack_488);
  FUN_18058ded0(uVar9);
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    ppuStack_7f0 = (undefined8 **)CONCAT44(ppuStack_7f0._4_4_,iVar7);
    ppuStack_7f8 = (undefined8 **)CONCAT44(ppuStack_7f8._4_4_,0x17e);
    FUN_18057a4b0(uVar9,2,&UNK_1807cebc8,&UNK_1807cea80);
  }
  FUN_1805817e0(auStack_488);
code_r0x0001805abe97:
  FUN_1805817e0(auStack_5c8);
  FUN_180577d70(auStack_5a8);
  FUN_1805abf00(&uStack_4e8);
  FUN_180577d70(auStack_5e8);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_818);
  return;
}

