
/* WARNING: Removing unreachable block (ram,0x000180599d20) */
/* WARNING: Removing unreachable block (ram,0x000180599d25) */
/* WARNING: Removing unreachable block (ram,0x000180599d2e) */
/* WARNING: Removing unreachable block (ram,0x000180599d52) */
/* WARNING: Removing unreachable block (ram,0x000180599d60) */
/* WARNING: Removing unreachable block (ram,0x000180599d66) */
/* WARNING: Removing unreachable block (ram,0x000180599d73) */
/* WARNING: Removing unreachable block (ram,0x000180599d38) */
/* WARNING: Removing unreachable block (ram,0x000180599d44) */
/* WARNING: Removing unreachable block (ram,0x000180599d50) */
/* WARNING: Removing unreachable block (ram,0x000180599d76) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180599600(longlong *param_1)

{
  int *piVar1;
  longlong *plVar2;
  longlong lVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  char cVar6;
  char cVar7;
  int iVar8;
  int iVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  longlong lVar12;
  longlong *plVar13;
  undefined8 uVar14;
  longlong lVar15;
  undefined1 *puVar16;
  undefined *puVar17;
  int iVar18;
  undefined4 uVar19;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined4 extraout_XMM0_Da_04;
  undefined4 extraout_XMM0_Da_05;
  undefined4 extraout_XMM0_Da_06;
  undefined1 auStack_7c8 [32];
  undefined8 **ppuStack_7a8;
  undefined8 **ppuStack_7a0;
  undefined8 *puStack_798;
  undefined8 **ppuStack_790;
  undefined8 **ppuStack_788;
  undefined8 **ppuStack_780;
  undefined8 *puStack_778;
  undefined8 *puStack_768;
  undefined8 uStack_760;
  undefined8 uStack_758;
  undefined4 uStack_750;
  undefined4 uStack_74c;
  undefined8 *puStack_748;
  undefined8 uStack_740;
  undefined8 *puStack_738;
  undefined8 uStack_730;
  undefined8 *puStack_728;
  undefined8 uStack_720;
  undefined8 *puStack_718;
  undefined8 uStack_710;
  undefined8 uStack_708;
  undefined8 uStack_700;
  undefined8 uStack_6f8;
  undefined8 uStack_6f0;
  undefined1 auStack_6e8 [8];
  undefined8 *apuStack_6e0 [2];
  undefined1 auStack_6d0 [4];
  int iStack_6cc;
  undefined4 auStack_6c8 [2];
  undefined8 auStack_6c0 [2];
  undefined8 *apuStack_6b0 [2];
  undefined8 *apuStack_6a0 [2];
  undefined8 uStack_690;
  undefined8 uStack_688;
  int iStack_680;
  undefined8 *puStack_678;
  undefined8 uStack_670;
  undefined1 auStack_668 [8];
  undefined8 uStack_660;
  undefined1 auStack_658 [16];
  undefined1 auStack_648 [8];
  undefined1 auStack_640 [8];
  undefined1 auStack_638 [8];
  undefined8 uStack_630;
  undefined1 auStack_628 [8];
  undefined1 auStack_620 [8];
  undefined1 auStack_618 [8];
  undefined1 auStack_610 [8];
  undefined1 auStack_608 [8];
  undefined1 uStack_600;
  undefined7 uStack_5ff;
  undefined8 uStack_5f0;
  ulonglong uStack_5e8;
  undefined1 uStack_5e0;
  undefined7 uStack_5df;
  undefined8 uStack_5d0;
  ulonglong uStack_5c8;
  undefined8 auStack_5c0 [3];
  ulonglong uStack_5a8;
  undefined8 *apuStack_5a0 [2];
  undefined8 uStack_590;
  ulonglong uStack_588;
  undefined4 auStack_580 [2];
  undefined1 auStack_578 [16];
  undefined8 uStack_568;
  undefined8 uStack_560;
  undefined4 uStack_558;
  undefined8 *apuStack_550 [2];
  undefined8 uStack_540;
  undefined8 uStack_538;
  undefined1 auStack_530 [32];
  undefined1 auStack_510 [32];
  undefined1 auStack_4f0 [32];
  undefined1 uStack_4d0;
  undefined8 uStack_4cf;
  undefined4 uStack_4c7;
  undefined2 uStack_4c3;
  undefined1 uStack_4c1;
  char acStack_4b8 [128];
  char acStack_438 [1024];
  ulonglong uStack_38;
  
  uStack_630 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_7c8;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar10 = FUN_18057a310();
    ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x18a);
    FUN_18057a4b0(uVar10,2,&UNK_1807ccb00,&UNK_1807ccb28);
  }
  acStack_4b8[0] = '\0';
  uVar19 = func_0x000180746610(acStack_4b8 + 1,0,0x7f);
  lVar12 = param_1[0xf];
  iVar9 = -1;
  iVar18 = -1;
  iStack_680 = -1;
  uStack_690 = 0;
  uStack_688 = 0;
  iStack_6cc = (int)lVar12;
  uStack_690 = FUN_1805a1a20(uVar19,0,0);
  uStack_560 = 0xf;
  uStack_568 = 0;
  auStack_578[0] = 0;
  auStack_580[0] = 0xffffffff;
  uVar19 = FUN_180577de0(auStack_578,&UNK_1807c90ad,0);
  uStack_558 = 0;
  uStack_670 = 0;
  puStack_678 = (undefined8 *)FUN_1805a1c40(uVar19,0,0);
  uStack_538 = 0xf;
  uStack_540 = 0;
  apuStack_550[0]._0_1_ = 0;
  FUN_180577de0(apuStack_550,&UNK_1807c90ad,0);
  uStack_4d0 = 0;
  uStack_4cf = 0;
  uStack_4c7 = 0;
  uStack_4c3 = 0;
  uStack_4c1 = 0;
  if ((uRam0000000180879458 & 1) == 0) {
    uRam0000000180879458 = uRam0000000180879458 | 1;
    uStack_758._0_4_ = 0xdabd8f1f;
    uStack_758._4_4_ = 0xcc1671b3;
    uStack_750 = 0x52530baf;
    uStack_74c = 0xdc30d29f;
    uRam0000000180879448 = 0xdabd8f1f;
    uRam000000018087944c = 0xcc1671b3;
    uRam0000000180879450 = 0x52530baf;
    uRam0000000180879454 = 0xdc30d29f;
    FUN_180745c88(&UNK_18075e6c0);
  }
  iVar8 = FUN_180590250(0x180879448,auStack_6d0,&uStack_4d0);
  if (iVar8 == 0) {
    FUN_180595e70(param_1,auStack_5c0);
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
    lVar3 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
      if (plVar13 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar13 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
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
      iVar8 = *(int *)(lVar3 + 0x40);
      if (plVar13 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar13 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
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
      if (iVar8 < 3) {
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
        ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1a6);
        FUN_18057a4b0(0x180879360,2,&UNK_1807ce290,&UNK_1807ce1b0);
      }
    }
    uRam00000001808794dc = 0;
    EnterCriticalSection(0x180879520);
    plVar13 = (longlong *)*plRam0000000180879548;
    *plRam0000000180879548 = (longlong)plRam0000000180879548;
    plRam0000000180879548[1] = (longlong)plRam0000000180879548;
    uRam0000000180879550 = 0;
    if (plVar13 != plRam0000000180879548) {
      do {
        plVar2 = (longlong *)*plVar13;
        if (0xf < (ulonglong)plVar13[6]) {
          __3_YAXPEAX_Z(plVar13[3]);
        }
        plVar13[6] = 0xf;
        plVar13[5] = 0;
        *(undefined1 *)(plVar13 + 3) = 0;
        __3_YAXPEAX_Z(plVar13);
        plVar13 = plVar2;
      } while (plVar2 != plRam0000000180879548);
    }
    LeaveCriticalSection(0x180879520);
    ResetEvent(uRam00000001808794c8);
    ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,(int)lVar12);
    _snprintf(acStack_4b8,0x7f,&UNK_1807cc7a0,0x7f8);
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    lVar12 = -1;
    do {
      lVar15 = lVar12 + 1;
      lVar3 = lVar12 + 1;
      lVar12 = lVar15;
    } while (acStack_4b8[lVar3] != '\0');
    iVar8 = FUN_1806203a0(0x1808f6af0,acStack_4b8,lVar15,1);
    if (iVar8 == 0) {
      uStack_5c8 = 0xf;
      uStack_5d0 = 0;
      uStack_5e0 = 0;
      puStack_748 = (undefined8 *)0x0;
      uStack_740 = 0;
      puStack_748 = (undefined8 *)FUN_1805a1a20(extraout_XMM0_Da,0,0);
      puStack_738 = (undefined8 *)0x0;
      uStack_730 = 0;
      puStack_738 = (undefined8 *)FUN_1805a1d90();
      uStack_6f0 = 0;
      uStack_6f8 = FUN_1805a1950(&uStack_6f8,0,0);
      puStack_728 = (undefined8 *)0x0;
      uStack_720 = 0;
      puStack_728 = (undefined8 *)FUN_1805a1d40();
      puStack_718 = (undefined8 *)0x0;
      uStack_710 = 0;
      puStack_718 = (undefined8 *)FUN_1805a1de0();
      puStack_768 = (undefined8 *)0x0;
      uStack_760 = 0;
      puStack_768 = (undefined8 *)FUN_1805a1d40();
      uStack_700 = 0;
      uStack_708 = FUN_1805a1c40(extraout_XMM0_Da_00,0,0);
      uStack_5e8 = 0xf;
      uStack_5f0 = 0;
      uStack_600 = 0;
      auStack_6e8[0] = 0;
      ppuStack_7a8 = (undefined8 **)auStack_6e8;
      iVar8 = FUN_1805943e0(param_1,auStack_5c0,&UNK_1807cc970,&uStack_600);
      if (iVar8 == 0) {
        cVar6 = FUN_18057a5b0(2);
        if (cVar6 != '\0') {
          uVar10 = FUN_18057a310();
          ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1c2);
          FUN_18057a4b0(uVar10,2,&UNK_1807ccba8,&UNK_1807ccb28);
        }
        uVar10 = uStack_5f0;
        puVar16 = &uStack_600;
        if (0xf < uStack_5e8) {
          puVar16 = (undefined1 *)CONCAT71(uStack_5ff,uStack_600);
        }
        uVar19 = FUN_1805901d0();
        cVar6 = FUN_1805904d0(uVar19,puVar16,uVar10);
        uVar10 = uStack_5f0;
        uVar19 = extraout_XMM0_Da_01;
        if (cVar6 != '\0') {
          uStack_588 = 0xf;
          uStack_590 = 0;
          apuStack_5a0[0]._0_1_ = 0;
          puVar16 = &uStack_600;
          if (0xf < uStack_5e8) {
            puVar16 = (undefined1 *)CONCAT71(uStack_5ff,uStack_600);
          }
          uVar19 = FUN_1805901d0();
          ppuStack_7a8 = apuStack_5a0;
          iVar8 = FUN_1805907b0(uVar19,puVar16,uVar10,&uStack_4d0);
          if (iVar8 != 0) {
            cVar6 = FUN_18057a5b0(4);
            if (cVar6 != '\0') {
              uVar10 = FUN_18057a310();
              ppuStack_7a0 = (undefined8 **)&UNK_1807cc870;
              ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1ca);
              FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807ccb28);
            }
            if (0xf < uStack_588) {
              __3_YAXPEAX_Z(CONCAT71(apuStack_5a0[0]._1_7_,apuStack_5a0[0]._0_1_));
            }
            uStack_588 = 0xf;
            uStack_590 = 0;
            apuStack_5a0[0]._0_1_ = 0;
            if (0xf < uStack_5e8) {
              __3_YAXPEAX_Z(CONCAT71(uStack_5ff,uStack_600));
            }
            uStack_5e8 = 0xf;
            uStack_5f0 = 0;
            uStack_600 = 0;
            FUN_18059ffc0(&uStack_708);
            __3_YAXPEAX_Z(uStack_708);
            FUN_18059fec0(&puStack_768,auStack_648,*puStack_768,puStack_768);
            __3_YAXPEAX_Z(puStack_768);
            FUN_18059fde0(&puStack_718,auStack_640,*puStack_718,puStack_718);
            __3_YAXPEAX_Z(puStack_718);
            FUN_18059fce0(&puStack_728,auStack_638,*puStack_728,puStack_728);
            __3_YAXPEAX_Z(puStack_728);
            FUN_18059fa80(&uStack_6f8);
            __3_YAXPEAX_Z(uStack_6f8);
            FUN_18059fc00(&puStack_738,auStack_658,*puStack_738,puStack_738);
            __3_YAXPEAX_Z(puStack_738);
            FUN_18059f380(&puStack_748);
            if (0xf < uStack_5c8) {
              __3_YAXPEAX_Z(CONCAT71(uStack_5df,uStack_5e0));
            }
            uStack_5c8 = 0xf;
            uStack_5d0 = 0;
            uStack_5e0 = 0;
            iVar9 = iVar18;
            goto code_r0x000180599b09;
          }
          __Swap_all__Container_base0_std__QEAAXAEAU12__Z(&uStack_600,apuStack_5a0);
          uVar19 = FUN_18059f840(&uStack_600,apuStack_5a0);
          uVar5 = uStack_5e8;
          uVar10 = uStack_5f0;
          uStack_5f0 = uStack_590;
          uStack_590 = uVar10;
          uStack_5e8 = uStack_588;
          uStack_588 = uVar5;
          if (0xf < uVar5) {
            uVar19 = __3_YAXPEAX_Z(CONCAT71(apuStack_5a0[0]._1_7_,apuStack_5a0[0]._0_1_));
          }
        }
        puStack_778 = &uStack_708;
        ppuStack_780 = &puStack_768;
        ppuStack_788 = &puStack_728;
        ppuStack_790 = &puStack_718;
        puStack_798 = &uStack_6f8;
        ppuStack_7a0 = &puStack_738;
        ppuStack_7a8 = &puStack_748;
        iVar8 = FUN_1805cc350(uVar19,&uStack_600,&uStack_5e0,auStack_580);
        if (iVar8 == 0) {
          iVar8 = FUN_180596400(extraout_XMM0_Da_02,&uStack_5e0);
          if (iVar8 == 0) {
            cVar7 = func_0x00018059ef70(&puStack_748);
            if (cVar7 == '\0') {
              ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,10);
              _snprintf(acStack_4b8,0x7f,&UNK_1807cc7a0,0x7fa);
              lVar12 = -1;
              do {
                lVar15 = lVar12 + 1;
                lVar3 = lVar12 + 1;
                lVar12 = lVar15;
              } while (acStack_4b8[lVar3] != '\0');
              uVar10 = FUN_180602790();
              iVar8 = FUN_1806203a0(uVar10,acStack_4b8,lVar15,1);
              if (iVar8 == 0) {
                iVar8 = (**(code **)(*param_1 + 0x78))(param_1,&puStack_748,auStack_580);
                if (iVar8 == 0) {
                  (**(code **)(*param_1 + 0x80))(param_1,&puStack_748);
                  if (iStack_6cc == 1) {
                    FUN_180596060(&puStack_748);
                  }
                  ppuStack_7a0 = apuStack_550;
                  ppuStack_7a8 = &puStack_748;
                  (**(code **)(*param_1 + 0x88))
                            (param_1,(int)param_1[0x2b],*(undefined4 *)((longlong)param_1 + 0x15c),
                             auStack_580);
                  FUN_18059f790(apuStack_6e0);
                  iVar8 = (**(code **)(*param_1 + 0x90))
                                    (param_1,&puStack_748,&uStack_690,apuStack_6e0);
                  if (iVar8 == 0) {
                    uVar10 = FUN_1805d32d0();
                    ppuStack_7a8 = apuStack_6e0;
                    iVar8 = FUN_1805fa2c0(uVar10,(int)param_1[0x1d],&uStack_708,&puStack_678);
                    if (iVar8 == 0) {
                      uVar10 = FUN_1805d32d0();
                      FUN_1805ebc00(uVar10,1);
                      uVar10 = func_0x000180596550(&uStack_690);
                      auStack_6c8[0] =
                           FUN_180594b20(extraout_XMM0_Da_03,uVar10,(int)param_1[0x10],
                                         *(undefined4 *)((longlong)param_1 + 0x84));
                      uVar10 = FUN_1805d32d0();
                      iVar8 = FUN_1805d87c0(uVar10,&uStack_690,&puStack_678);
                      if (iVar8 == 0) {
                        ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x14);
                        _snprintf(acStack_4b8,0x7f,&UNK_1807cc7a0,0x7fa);
                        lVar12 = -1;
                        do {
                          lVar15 = lVar12 + 1;
                          lVar3 = lVar12 + 1;
                          lVar12 = lVar15;
                        } while (acStack_4b8[lVar3] != '\0');
                        uVar10 = FUN_180602790();
                        iVar8 = FUN_1806203a0(uVar10,acStack_4b8,lVar15,1);
                        if (iVar8 == 0) {
                          uVar19 = FUN_18059f520(&uStack_758);
                          ppuStack_7a8 = (undefined8 **)&uStack_758;
                          iVar8 = FUN_1805c0fd0(uVar19,(int)param_1[0x1d],&puStack_728,apuStack_6e0)
                          ;
                          if (iVar8 == 0) {
                            func_0x00018059f7c0(apuStack_6e0,auStack_668,auStack_580);
                            uVar10 = func_0x000180596540(apuStack_6e0,auStack_618);
                            cVar7 = func_0x00018059f830(auStack_668,uVar10);
                            if (cVar7 == '\0') {
                              lVar12 = func_0x00018059f820(auStack_668);
                              iVar18 = *(int *)(lVar12 + 8);
                              FUN_18059b210(param_1,*(undefined4 *)((longlong)param_1 + 0x15c),
                                            iVar18,&uStack_758);
                              iVar8 = FUN_180595710(param_1,auStack_5c0,param_1 + 6);
                              if (iVar8 == 0) {
                                ppuStack_7a8 = (undefined8 **)CONCAT71(ppuStack_7a8._1_7_,1);
                                iVar8 = FUN_180594b80(extraout_XMM0_Da_04,&uStack_690,&puStack_678,
                                                      auStack_6c8);
                                if (iVar8 == 0) {
                                  ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x2d);
                                  _snprintf(acStack_4b8,0x7f,&UNK_1807cc7a0,0x7fa);
                                  lVar12 = -1;
                                  do {
                                    lVar15 = lVar12 + 1;
                                    lVar3 = lVar12 + 1;
                                    lVar12 = lVar15;
                                  } while (acStack_4b8[lVar3] != '\0');
                                  uVar10 = FUN_180602790();
                                  iVar8 = FUN_1806203a0(uVar10,acStack_4b8,lVar15,1);
                                  if (iVar8 == 0) {
                                    cVar7 = FUN_18057a5b0(2);
                                    uVar19 = extraout_XMM0_Da_05;
                                    if (cVar7 != '\0') {
                                      uVar10 = FUN_18057a310();
                                      ppuStack_7a8 = (undefined8 **)
                                                     CONCAT44(ppuStack_7a8._4_4_,0x21b);
                                      uVar19 = FUN_18057a4b0(uVar10,2,&UNK_1807ccd28,&UNK_1807ccb28)
                                      ;
                                    }
                                    iVar8 = FUN_1805962c0(uVar19,&puStack_678);
                                    if (iVar8 == 0) {
                                      iVar8 = FUN_18059b680(extraout_XMM0_Da_06,
                                                            *(undefined4 *)
                                                             ((longlong)param_1 + 0x15c),iVar18,
                                                            &uStack_758);
                                      if (iVar8 == 0) {
                                        uVar10 = FUN_1805a7250();
                                        FUN_1805a8680(uVar10,1);
                                        FUN_180577d30(auStack_530,&UNK_1807c90ad);
                                        uVar10 = FUN_1805d32d0();
                                        ppuStack_7a0 = apuStack_6e0;
                                        ppuStack_7a8 = (undefined8 **)(param_1 + 6);
                                        iVar8 = FUN_1805eda70(uVar10,iVar18,auStack_530,param_1 + 2)
                                        ;
                                        FUN_180577d70(auStack_530);
                                        if (iVar8 == 0) {
                                          FUN_18059f460(apuStack_6b0);
                                          uVar19 = FUN_18059f180(auStack_6c0);
                                          puStack_798 = auStack_6c0;
                                          ppuStack_7a0 = apuStack_6b0;
                                          ppuStack_7a8 = apuStack_6e0;
                                          FUN_1805c0e00(uVar19,(int)param_1[0x1d],&puStack_738,
                                                        &uStack_6f8);
                                          iVar8 = (**(code **)(*param_1 + 0x98))
                                                            (param_1,apuStack_6b0,auStack_6c0);
                                          if (iVar8 == 0) {
                                            uVar19 = FUN_18059f520(apuStack_6a0);
                                            ppuStack_7a8 = apuStack_6a0;
                                            FUN_1805c1c10(uVar19,(int)param_1[0x1d],&puStack_768,
                                                          apuStack_6e0);
                                            uVar10 = FUN_1805d32d0();
                                            FUN_1805f7550(uVar10,apuStack_6a0);
                                            iVar8 = FUN_18059c880(param_1,auStack_5c0,&uStack_5e0,
                                                                  apuStack_6e0);
                                            if (iVar8 == 0) {
                                              uVar10 = FUN_1805a7250();
                                              iVar8 = FUN_1805a8720(uVar10,auStack_6c8[0]);
                                              if (iVar8 == 0) {
                                                ppuStack_7a8 = (undefined8 **)
                                                               CONCAT44(ppuStack_7a8._4_4_,0x4b);
                                                _snprintf(acStack_4b8,0x7f,&UNK_1807cc7a0,0x7fa);
                                                lVar12 = -1;
                                                do {
                                                  lVar15 = lVar12 + 1;
                                                  lVar3 = lVar12 + 1;
                                                  lVar12 = lVar15;
                                                } while (acStack_4b8[lVar3] != '\0');
                                                uVar10 = FUN_180602790();
                                                iVar8 = FUN_1806203a0(uVar10,acStack_4b8,lVar15,1);
                                                if (iVar8 == 0) {
                                                  cVar7 = FUN_18057a5b0(2);
                                                  if (cVar7 != '\0') {
                                                    uVar10 = FUN_18057a310();
                                                    ppuStack_7a8 = (undefined8 **)
                                                                   CONCAT44(ppuStack_7a8._4_4_,0x248
                                                                           );
                                                    FUN_18057a4b0(uVar10,2,&UNK_1807cce50,
                                                                  &UNK_1807ccb28);
                                                  }
                                                  *(undefined1 *)((longlong)param_1 + 0xed) = 1;
                                                  (**(code **)(*param_1 + 0xa0))
                                                            (param_1,iVar18,apuStack_550);
                                                  uVar10 = FUN_1805d32d0();
                                                  iVar9 = FUN_1805d8500(uVar10,apuStack_6b0);
                                                  if (iVar9 != 0) {
                                                    FUN_180577d30(auStack_510,&UNK_1807cce38);
                                                    plVar13 = (longlong *)FUN_1805a7250();
                                                    (**(code **)(*plVar13 + 0x30))
                                                              (plVar13,0xffffffff,iVar9,auStack_510)
                                                    ;
                                                    FUN_180577d70(auStack_510);
                                                  }
                                                  ppuStack_7a8 = (undefined8 **)
                                                                 CONCAT44(ppuStack_7a8._4_4_,0x55);
                                                  _snprintf(acStack_4b8,0x7f,&UNK_1807cc7a0,0x7fa);
                                                  lVar12 = -1;
                                                  do {
                                                    lVar15 = lVar12 + 1;
                                                    lVar3 = lVar12 + 1;
                                                    lVar12 = lVar15;
                                                  } while (acStack_4b8[lVar3] != '\0');
                                                  uVar10 = FUN_180602790();
                                                  iVar8 = FUN_1806203a0(uVar10,acStack_4b8,lVar15,1)
                                                  ;
                                                  if (iVar8 == 0) {
                                                    uVar10 = FUN_1805d32d0();
                                                    iVar9 = FUN_1805d8700(uVar10,auStack_6c0);
                                                    if (iVar9 != 0) {
                                                      FUN_180577d30(auStack_4f0,&UNK_1807cce90);
                                                      plVar13 = (longlong *)FUN_1805a7250();
                                                      (**(code **)(*plVar13 + 0x30))
                                                                (plVar13,0xffffffff,iVar9,
                                                                 auStack_4f0);
                                                      FUN_180577d70(auStack_4f0);
                                                    }
                                                    ppuStack_7a8 = (undefined8 **)
                                                                   CONCAT44(ppuStack_7a8._4_4_,0x5a)
                                                    ;
                                                    _snprintf(acStack_4b8,0x7f,&UNK_1807cc7a0,0x7fa)
                                                    ;
                                                    lVar12 = -1;
                                                    do {
                                                      lVar15 = lVar12 + 1;
                                                      lVar3 = lVar12 + 1;
                                                      lVar12 = lVar15;
                                                    } while (acStack_4b8[lVar3] != '\0');
                                                    uVar10 = FUN_180602790();
                                                    iVar8 = FUN_1806203a0(uVar10,acStack_4b8,lVar15,
                                                                          1);
                                                    if (iVar8 == 0) {
                                                      (**(code **)(*param_1 + 0xb0))(param_1);
                                                      if (cVar6 != '\0') {
                                                        uVar10 = FUN_1805901d0();
                                                        FUN_180590a50(uVar10,&uStack_4d0);
                                                      }
                                                      iVar8 = 0;
                                                      FUN_180599150(apuStack_6a0);
                                                      FUN_18059f1b0(auStack_6c0);
                                                      FUN_1805990c0(apuStack_6b0);
                                                      FUN_1805990f0(&uStack_758);
                                                      FUN_18059b1e0(apuStack_6e0);
                                                      FUN_180577d70(&uStack_600);
                                                      FUN_18059f690(&uStack_708);
                                                      FUN_180599150(&puStack_768);
                                                      FUN_180599120(&puStack_718);
                                                      FUN_1805990f0(&puStack_728);
                                                      FUN_18059f1b0(&uStack_6f8);
                                                      FUN_1805990c0(&puStack_738);
                                                      FUN_18059f380(&puStack_748);
                                                      FUN_180577d70(&uStack_5e0);
                                                      FUN_180577d70(auStack_5c0);
                                                      goto code_r0x00018059b00c;
                                                    }
                                                    cVar6 = FUN_18057a5b0(4);
                                                    if (cVar6 != '\0') {
                                                      uVar10 = FUN_18057a310();
                                                      ppuStack_7a0 = (undefined8 **)
                                                                     CONCAT44(ppuStack_7a0._4_4_,
                                                                              0x5a);
                                                      ppuStack_7a8 = (undefined8 **)
                                                                     CONCAT44(ppuStack_7a8._4_4_,
                                                                              0x260);
                                                      goto code_r0x00018059ae20;
                                                    }
                                                  }
                                                  else {
                                                    cVar6 = FUN_18057a5b0(4);
                                                    if (cVar6 != '\0') {
                                                      uVar10 = FUN_18057a310();
                                                      ppuStack_7a0 = (undefined8 **)
                                                                     CONCAT44(ppuStack_7a0._4_4_,
                                                                              0x55);
                                                      ppuStack_7a8 = (undefined8 **)
                                                                     CONCAT44(ppuStack_7a8._4_4_,
                                                                              0x256);
                                                      goto code_r0x00018059ae20;
                                                    }
                                                  }
                                                }
                                                else {
                                                  cVar6 = FUN_18057a5b0(4);
                                                  if (cVar6 != '\0') {
                                                    uVar10 = FUN_18057a310();
                                                    ppuStack_7a0 = (undefined8 **)
                                                                   CONCAT44(ppuStack_7a0._4_4_,0x4b)
                                                    ;
                                                    ppuStack_7a8 = (undefined8 **)
                                                                   CONCAT44(ppuStack_7a8._4_4_,0x247
                                                                           );
code_r0x00018059ae20:
                                                    puVar17 = &UNK_1807ccc08;
                                                    goto code_r0x00018059ae2a;
                                                  }
                                                }
                                              }
                                              else {
                                                cVar6 = FUN_18057a5b0(4);
                                                if (cVar6 != '\0') {
                                                  uVar10 = FUN_18057a310();
                                                  ppuStack_7a0 = (undefined8 **)&UNK_1807cce00;
                                                  ppuStack_7a8 = (undefined8 **)
                                                                 CONCAT44(ppuStack_7a8._4_4_,0x244);
                                                  puVar17 = &UNK_1807cc748;
                                                  goto code_r0x00018059ae2a;
                                                }
                                              }
                                            }
                                            else {
                                              cVar6 = FUN_18057a5b0(4);
                                              if (cVar6 != '\0') {
                                                uVar10 = FUN_18057a310();
                                                ppuStack_7a0 = (undefined8 **)&UNK_1807cce20;
                                                ppuStack_7a8 = (undefined8 **)
                                                               CONCAT44(ppuStack_7a8._4_4_,0x240);
                                                puVar17 = &UNK_1807cc748;
code_r0x00018059ae2a:
                                                FUN_18057a4b0(uVar10,4,puVar17,&UNK_1807ccb28);
                                              }
                                            }
                                            FUN_180599150(apuStack_6a0);
                                          }
                                          else {
                                            cVar6 = FUN_18057a5b0(4);
                                            if (cVar6 != '\0') {
                                              uVar10 = FUN_18057a310();
                                              ppuStack_7a0 = (undefined8 **)&UNK_1807ccdc0;
                                              ppuStack_7a8 = (undefined8 **)
                                                             CONCAT44(ppuStack_7a8._4_4_,0x236);
                                              FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807ccb28);
                                            }
                                          }
                                          FUN_18059f1b0(auStack_6c0);
                                          FUN_1805990c0(apuStack_6b0);
                                        }
                                        else {
                                          cVar6 = FUN_18057a5b0(4);
                                          if (cVar6 != '\0') {
                                            uVar10 = FUN_18057a310();
                                            ppuStack_7a0 = (undefined8 **)&UNK_1807ccde0;
                                            ppuStack_7a8 = (undefined8 **)
                                                           CONCAT44(ppuStack_7a8._4_4_,0x22e);
                                            goto code_r0x00018059a6bd;
                                          }
                                        }
                                      }
                                      else {
                                        cVar6 = FUN_18057a5b0(4);
                                        if (cVar6 != '\0') {
                                          uVar10 = FUN_18057a310();
                                          ppuStack_7a0 = (undefined8 **)&UNK_1807ccd78;
                                          ppuStack_7a8 = (undefined8 **)
                                                         CONCAT44(ppuStack_7a8._4_4_,0x223);
                                          goto code_r0x00018059a6bd;
                                        }
                                      }
                                    }
                                    else {
                                      cVar6 = FUN_18057a5b0(4);
                                      if (cVar6 != '\0') {
                                        uVar10 = FUN_18057a310();
                                        ppuStack_7a0 = (undefined8 **)&UNK_1807ccd98;
                                        ppuStack_7a8 = (undefined8 **)
                                                       CONCAT44(ppuStack_7a8._4_4_,0x21f);
                                        goto code_r0x00018059a6bd;
                                      }
                                    }
                                  }
                                  else {
                                    cVar6 = FUN_18057a5b0(4);
                                    if (cVar6 != '\0') {
                                      uVar10 = FUN_18057a310();
                                      ppuStack_7a0 = (undefined8 **)
                                                     CONCAT44(ppuStack_7a0._4_4_,0x2d);
                                      ppuStack_7a8 = (undefined8 **)
                                                     CONCAT44(ppuStack_7a8._4_4_,0x21a);
                                      puVar17 = &UNK_1807ccc08;
                                      goto code_r0x00018059a6c4;
                                    }
                                  }
                                }
                                else {
                                  cVar6 = FUN_18057a5b0(4);
                                  if (cVar6 != '\0') {
                                    uVar10 = FUN_18057a310();
                                    ppuStack_7a0 = (undefined8 **)&UNK_1807ccd58;
                                    ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x217)
                                    ;
                                    goto code_r0x00018059a6bd;
                                  }
                                }
                              }
                              else {
                                cVar6 = FUN_18057a5b0(4);
                                if (cVar6 != '\0') {
                                  uVar10 = FUN_18057a310();
                                  ppuStack_7a0 = (undefined8 **)&UNK_1807ccce0;
                                  ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x213);
code_r0x00018059a6bd:
                                  puVar17 = &UNK_1807cc748;
code_r0x00018059a6c4:
                                  FUN_18057a4b0(uVar10,4,puVar17,&UNK_1807ccb28);
                                }
                              }
                            }
                            else {
                              cVar6 = FUN_18057a5b0(4);
                              if (cVar6 != '\0') {
                                uVar10 = FUN_18057a310();
                                ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x207);
                                FUN_18057a4b0(uVar10,4,&UNK_1807cccf8,&UNK_1807ccb28);
                              }
                              iVar8 = -0x1ffffcfe;
                            }
                          }
                          else {
                            cVar6 = FUN_18057a5b0(4);
                            iVar18 = iVar9;
                            if (cVar6 != '\0') {
                              uVar10 = FUN_18057a310();
                              ppuStack_7a0 = (undefined8 **)&UNK_1807ccc98;
                              ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x202);
                              goto code_r0x00018059a6bd;
                            }
                          }
                          FUN_1805990f0(&uStack_758);
                          iVar9 = iVar18;
                        }
                        else {
                          cVar6 = FUN_18057a5b0(4);
                          iVar9 = iVar18;
                          if (cVar6 != '\0') {
                            uVar10 = FUN_18057a310();
                            ppuStack_7a0 = (undefined8 **)CONCAT44(ppuStack_7a0._4_4_,0x14);
                            ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1fd);
                            puVar17 = &UNK_1807ccc08;
                            goto code_r0x00018059a4d5;
                          }
                        }
                      }
                      else {
                        cVar6 = FUN_18057a5b0(4);
                        iVar9 = iVar18;
                        if (cVar6 != '\0') {
                          uVar10 = FUN_18057a310();
                          ppuStack_7a0 = (undefined8 **)&UNK_1807cccb0;
                          ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1fa);
                          goto code_r0x00018059a4ce;
                        }
                      }
                    }
                    else {
                      cVar6 = FUN_18057a5b0(4);
                      iVar9 = iVar18;
                      if (cVar6 != '\0') {
                        uVar10 = FUN_18057a310();
                        ppuStack_7a0 = (undefined8 **)&UNK_1807ccc48;
                        ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1f0);
                        goto code_r0x00018059a4ce;
                      }
                    }
                  }
                  else {
                    cVar6 = FUN_18057a5b0(4);
                    if (cVar6 != '\0') {
                      uVar10 = FUN_18057a310();
                      ppuStack_7a0 = (undefined8 **)&UNK_1807ccc78;
                      ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1ec);
code_r0x00018059a4ce:
                      puVar17 = &UNK_1807cc748;
code_r0x00018059a4d5:
                      FUN_18057a4b0(uVar10,4,puVar17,&UNK_1807ccb28);
                      iVar9 = iVar18;
                    }
                  }
                  FUN_18059b1e0(apuStack_6e0);
                }
                else {
                  cVar6 = FUN_18057a5b0(4);
                  iVar9 = iVar18;
                  if (cVar6 != '\0') {
                    uVar10 = FUN_18057a310();
                    ppuStack_7a0 = (undefined8 **)&UNK_1807ccbf0;
                    ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1de);
                    goto code_r0x00018059a2b4;
                  }
                }
              }
              else {
                cVar6 = FUN_18057a5b0(4);
                iVar9 = iVar18;
                if (cVar6 != '\0') {
                  uVar10 = FUN_18057a310();
                  ppuStack_7a0 = (undefined8 **)CONCAT44(ppuStack_7a0._4_4_,10);
                  ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1da);
                  FUN_18057a4b0(uVar10,4,&UNK_1807ccc08,&UNK_1807ccb28);
                }
              }
            }
            else {
              cVar6 = FUN_18057a5b0(4);
              if (cVar6 != '\0') {
                uVar10 = FUN_18057a310();
                ppuStack_7a0 = (undefined8 **)&UNK_1807ccbc0;
                ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1d7);
                FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807ccb28);
              }
              iVar8 = -0x1ffffcfc;
              iVar9 = iVar18;
            }
          }
          else {
            cVar6 = FUN_18057a5b0(4);
            if (cVar6 != '\0') {
              uVar10 = FUN_18057a310();
              ppuStack_7a0 = (undefined8 **)&UNK_1807ccbd8;
              ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1d4);
code_r0x00018059a2b4:
              FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807ccb28);
              iVar9 = iVar18;
            }
          }
          FUN_180577d70(&uStack_600);
          FUN_18059f690(&uStack_708);
          FUN_180599150(&puStack_768);
        }
        else {
          cVar6 = FUN_18057a5b0(4);
          if (cVar6 != '\0') {
            uVar10 = FUN_18057a310();
            ppuStack_7a0 = (undefined8 **)&UNK_1807ccb90;
            ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1d0);
            FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807ccb28);
          }
          if (0xf < uStack_5e8) {
            __3_YAXPEAX_Z(CONCAT71(uStack_5ff,uStack_600));
          }
          uStack_5e8 = 0xf;
          uStack_5f0 = 0;
          uStack_600 = 0;
          FUN_18059ffc0(&uStack_708);
          __3_YAXPEAX_Z(uStack_708);
          puVar4 = puStack_768;
          puVar11 = (undefined8 *)func_0x000180578340(puStack_768);
          func_0x0001805a0190(&uStack_660,*puVar11);
          FUN_18059fec0(&puStack_768,auStack_628,uStack_660,puVar4);
          func_0x000180596600(&puStack_768);
        }
        FUN_180599120(&puStack_718);
        FUN_1805990f0(&puStack_728);
        FUN_18059f1b0(&uStack_6f8);
        FUN_1805990c0(&puStack_738);
        FUN_18059f380(&puStack_748);
        FUN_180577d70(&uStack_5e0);
        FUN_180577d70(auStack_5c0);
        goto code_r0x00018059aedc;
      }
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar10 = FUN_18057a310();
        ppuStack_7a0 = (undefined8 **)&UNK_1807ccb48;
        ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1c0);
        FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807ccb28);
      }
      if (0xf < uStack_5e8) {
        __3_YAXPEAX_Z(CONCAT71(uStack_5ff,uStack_600));
      }
      uStack_5e8 = 0xf;
      uStack_5f0 = 0;
      uStack_600 = 0;
      FUN_18059ffc0(&uStack_708);
      __3_YAXPEAX_Z(uStack_708);
      cVar6 = *(char *)((longlong)puStack_768[1] + 0x19);
      plVar13 = (longlong *)puStack_768[1];
      iVar9 = iStack_680;
      while (iStack_680 = iVar9, cVar6 == '\0') {
        FUN_1805a1bd0(&puStack_768,plVar13[2]);
        plVar2 = (longlong *)*plVar13;
        FUN_18059f090(plVar13 + 5);
        __3_YAXPEAX_Z(plVar13[5]);
        __3_YAXPEAX_Z(plVar13);
        plVar13 = plVar2;
        iVar9 = iStack_680;
        cVar6 = *(char *)((longlong)plVar2 + 0x19);
      }
      puStack_768[1] = puStack_768;
      *puStack_768 = puStack_768;
      puStack_768[2] = puStack_768;
      uStack_760 = 0;
      __3_YAXPEAX_Z(puStack_768);
      FUN_18059fde0(&puStack_718,auStack_620,*puStack_718,puStack_718);
      __3_YAXPEAX_Z(puStack_718);
      FUN_18059fce0(&puStack_728,auStack_610,*puStack_728,puStack_728);
      __3_YAXPEAX_Z(puStack_728);
      FUN_18059fa80(&uStack_6f8);
      __3_YAXPEAX_Z(uStack_6f8);
      FUN_18059fc00(&puStack_738,auStack_608,*puStack_738,puStack_738);
      __3_YAXPEAX_Z(puStack_738);
      FUN_18059f380(&puStack_748);
      if (0xf < uStack_5c8) {
        __3_YAXPEAX_Z(CONCAT71(uStack_5df,uStack_5e0));
      }
      uStack_5c8 = 0xf;
      uStack_5d0 = 0;
      uStack_5e0 = 0;
    }
    else {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar10 = FUN_18057a310();
        ppuStack_7a0 = (undefined8 **)&UNK_1807ccb60;
        ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1af);
        FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807ccb28);
        iVar9 = iVar18;
      }
    }
code_r0x000180599b09:
    if (0xf < uStack_5a8) {
      __3_YAXPEAX_Z(auStack_5c0[0]);
    }
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar10 = FUN_18057a310();
      ppuStack_7a0 = (undefined8 **)&UNK_1807cc758;
      ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,0x1a5);
      FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807ccb28);
      iVar9 = iVar18;
    }
  }
code_r0x00018059aedc:
  plVar13 = (longlong *)FUN_1805a7250();
  (**(code **)(*plVar13 + 0x18))(plVar13,iVar8);
  if (iVar9 != -1) {
    uVar10 = func_0x000180577f10(auStack_578);
    uVar14 = FUN_1805d32d0();
    FUN_1805ee340(uVar14,iVar9,uVar10);
  }
  ppuStack_7a0 = &puStack_678;
  ppuStack_7a8 = (undefined8 **)CONCAT44(ppuStack_7a8._4_4_,iVar9);
  FUN_18059e900(param_1,(int)param_1[0x2b],&uStack_690,*(undefined4 *)((longlong)param_1 + 0x15c));
  iVar18 = iVar9;
code_r0x00018059b00c:
  uVar10 = FUN_1805d32d0();
  FUN_1805ebc00(uVar10,0);
  ppuStack_7a8._0_4_ = 100;
  _snprintf(acStack_4b8,0x7f,&UNK_1807cc7a0,0x7fa);
  lVar12 = -1;
  do {
    lVar15 = lVar12 + 1;
    lVar3 = lVar12 + 1;
    lVar12 = lVar15;
  } while (acStack_4b8[lVar3] != '\0');
  uVar10 = FUN_180602790();
  FUN_1806203a0(uVar10,acStack_4b8,lVar15,1);
  *(undefined1 *)((longlong)param_1 + 0x7d) = 0;
  acStack_438[0] = '\0';
  func_0x000180746610(acStack_438 + 1,0,0x3ff);
  uVar10 = func_0x000180577f10(apuStack_550);
  puStack_798 = (undefined8 *)func_0x000180577f10(param_1 + 2);
  iVar9 = iStack_6cc;
  ppuStack_788 = (undefined8 **)CONCAT44(ppuStack_788._4_4_,iVar18);
  ppuStack_790 = (undefined8 **)CONCAT44(ppuStack_790._4_4_,iVar8);
  ppuStack_7a0._0_4_ = iStack_6cc;
  ppuStack_7a8._0_4_ = (undefined4)param_1[0x2b];
  ppuStack_780 = (undefined8 **)uVar10;
  _snprintf(acStack_438,0x3ff,&UNK_1807cce78,0x7f9);
  lVar12 = -1;
  do {
    lVar15 = lVar12 + 1;
    lVar3 = lVar12 + 1;
    lVar12 = lVar15;
  } while (acStack_438[lVar3] != '\0');
  uVar10 = FUN_180602790();
  FUN_1806203a0(uVar10,acStack_438,lVar15,1);
  uVar10 = FUN_1805a7250();
  FUN_1805a8c90(uVar10,2,iVar9);
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar10 = FUN_18057a310();
    ppuStack_7a8._0_4_ = 0x291;
    ppuStack_7a0._0_4_ = iVar8;
    FUN_18057a4b0(uVar10,2,&UNK_1807cced0,&UNK_1807ccb28);
  }
  FUN_180577d70(apuStack_550);
  FUN_18059f690(&puStack_678);
  FUN_180597100(auStack_580);
  FUN_18059f380(&uStack_690);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_7c8);
  return;
}

