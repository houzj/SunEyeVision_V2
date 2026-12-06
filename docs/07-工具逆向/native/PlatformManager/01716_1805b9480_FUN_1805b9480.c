
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b9480(longlong param_1)

{
  int *piVar1;
  int iVar2;
  longlong *plVar3;
  double dVar4;
  double dVar5;
  longlong lVar6;
  char cVar7;
  char cVar8;
  int iVar9;
  undefined8 uVar10;
  ulonglong uVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  longlong *plVar14;
  longlong lVar15;
  undefined1 *puVar16;
  longlong lVar17;
  undefined *puVar18;
  undefined4 uVar19;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined4 extraout_XMM0_Da_04;
  undefined4 extraout_XMM0_Da_05;
  undefined4 extraout_XMM0_Da_06;
  undefined4 extraout_XMM0_Da_07;
  undefined4 extraout_XMM0_Da_08;
  undefined4 extraout_XMM0_Da_09;
  undefined1 auStack_8d8 [32];
  undefined8 **ppuStack_8b8;
  undefined8 *puStack_8b0;
  undefined8 *puStack_8a8;
  undefined8 **ppuStack_8a0;
  undefined8 **ppuStack_898;
  undefined8 **ppuStack_890;
  undefined4 *puStack_888;
  undefined8 **ppuStack_880;
  undefined8 **ppuStack_878;
  undefined8 **ppuStack_870;
  undefined8 *puStack_868;
  undefined8 **ppuStack_860;
  undefined8 **ppuStack_858;
  undefined1 *puStack_850;
  undefined4 uStack_848;
  undefined1 auStack_844 [4];
  undefined8 *puStack_840;
  undefined8 uStack_838;
  undefined8 uStack_830;
  undefined8 uStack_828;
  undefined8 *puStack_820;
  undefined8 uStack_818;
  undefined8 *puStack_810;
  undefined8 uStack_808;
  undefined8 *puStack_800;
  undefined8 uStack_7f8;
  undefined8 *puStack_7f0;
  undefined8 uStack_7e8;
  undefined8 uStack_7e0;
  undefined8 uStack_7d8;
  undefined8 uStack_7d0;
  undefined8 uStack_7c8;
  undefined8 *puStack_7c0;
  undefined8 uStack_7b8;
  undefined8 *puStack_7b0;
  undefined8 uStack_7a8;
  undefined8 *puStack_7a0;
  undefined8 uStack_798;
  undefined8 *puStack_790;
  undefined8 uStack_788;
  longlong lStack_780;
  longlong lStack_778;
  longlong lStack_770;
  longlong lStack_768;
  undefined8 uStack_760;
  undefined8 uStack_758;
  undefined1 auStack_750 [8];
  undefined1 auStack_748 [8];
  undefined1 auStack_740 [8];
  undefined1 auStack_738 [8];
  undefined1 auStack_730 [8];
  undefined1 auStack_728 [8];
  undefined1 auStack_720 [8];
  undefined1 auStack_718 [8];
  undefined1 auStack_710 [8];
  undefined1 auStack_708 [8];
  undefined1 auStack_700 [8];
  undefined8 uStack_6f8;
  longlong lStack_6e8;
  undefined1 auStack_6e0 [16];
  undefined8 uStack_6d0;
  undefined8 uStack_6c8;
  undefined1 auStack_6c0 [16];
  undefined8 uStack_6b0;
  undefined8 uStack_6a8;
  longlong lStack_698;
  undefined1 auStack_690 [16];
  undefined8 uStack_680;
  undefined8 uStack_678;
  undefined1 auStack_670 [16];
  undefined8 uStack_660;
  undefined8 uStack_658;
  undefined1 uStack_648;
  undefined7 uStack_647;
  undefined8 uStack_638;
  ulonglong uStack_630;
  undefined8 auStack_628 [3];
  ulonglong uStack_610;
  undefined1 uStack_608;
  undefined7 uStack_607;
  undefined8 uStack_5f8;
  ulonglong uStack_5f0;
  undefined1 auStack_5e8 [8];
  undefined1 uStack_5e0;
  undefined7 uStack_5df;
  undefined8 uStack_5d0;
  ulonglong uStack_5c8;
  undefined1 uStack_5c0;
  undefined7 uStack_5bf;
  undefined8 uStack_5b0;
  ulonglong uStack_5a8;
  undefined4 uStack_598;
  undefined1 uStack_594;
  undefined1 auStack_590 [16];
  undefined8 uStack_580;
  undefined8 uStack_578;
  undefined1 auStack_570 [16];
  undefined8 uStack_560;
  undefined8 uStack_558;
  undefined1 auStack_548 [16];
  undefined8 uStack_538;
  undefined8 uStack_530;
  undefined1 auStack_528 [32];
  undefined1 auStack_508 [32];
  undefined1 auStack_4e8 [32];
  undefined1 auStack_4c8 [32];
  undefined1 auStack_4a8 [32];
  undefined1 auStack_488 [32];
  undefined1 uStack_468;
  undefined8 uStack_467;
  undefined4 uStack_45f;
  undefined2 uStack_45b;
  undefined1 uStack_459;
  char acStack_458 [1024];
  ulonglong uStack_58;
  
  uStack_6f8 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_8d8;
  cVar7 = FUN_18057a5b0(2);
  if (cVar7 != '\0') {
    plVar14 = (longlong *)(param_1 + 0x10);
    if (0xf < *(ulonglong *)(param_1 + 0x28)) {
      plVar14 = (longlong *)*plVar14;
    }
    uVar10 = FUN_18057a310();
    ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x546);
    puStack_8b0 = plVar14;
    FUN_18057a4b0(uVar10,2,&UNK_1807d0750,&UNK_1807d0728);
  }
  acStack_458[0] = '\0';
  uVar19 = func_0x000180746610(acStack_458 + 1,0,0x3ff);
  iVar2 = *(int *)(param_1 + 0x78);
  uStack_758 = 0;
  uStack_760 = FUN_180596c10(uVar19,0,0);
  uStack_530 = 0xf;
  uStack_538 = 0;
  auStack_548[0] = 0;
  FUN_180577de0(auStack_548,&UNK_1807c90ad,0);
  uStack_848 = *(undefined4 *)(param_1 + 0x80);
  lStack_778 = 0;
  lStack_780 = 0;
  uStack_6c8 = 0xf;
  uStack_6d0 = 0;
  auStack_6e0[0] = 0;
  uStack_6a8 = 0xf;
  uStack_6b0 = 0;
  auStack_6c0[0] = 0;
  lStack_6e8 = 0;
  FUN_180577de0(auStack_6e0,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_6c0,&UNK_1807c90ad,0);
  uStack_678 = 0xf;
  uStack_680 = 0;
  auStack_690[0] = 0;
  uStack_658 = 0xf;
  uStack_660 = 0;
  auStack_670[0] = 0;
  lStack_698 = 0;
  FUN_180577de0(auStack_670,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_690,&UNK_1807c90ad,0);
  QueryPerformanceCounter(&lStack_770);
  QueryPerformanceFrequency(&lStack_768);
  dVar5 = ((double)lStack_770 / (double)lStack_768) * _UNK_1807ee850;
  FUN_180595e70(param_1,auStack_628);
  if ((undefined8 *)(param_1 + 0x290) != auStack_628) {
    FUN_180577f30((undefined8 *)(param_1 + 0x290),auStack_628,0,0xffffffffffffffff);
  }
  cVar7 = *(char *)(param_1 + 0x170);
  while (((cVar7 != '\0' &&
          (uVar11 = GetTickCount64(), uVar11 < (ulonglong)(longlong)*(int *)(param_1 + 0x1c0))) &&
         (*(char *)(param_1 + 8) == '\0'))) {
    Sleep(100);
    cVar7 = *(char *)(param_1 + 0x170);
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
  plVar14 = plRam0000000180879370;
  lVar15 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar15 == 0) {
    if (plVar14 != (longlong *)0x0) {
      LOCK();
      plVar3 = plVar14 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*plVar14)(plVar14);
        LOCK();
        piVar1 = (int *)((longlong)plVar14 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar14 + 8))(plVar14);
        }
      }
    }
  }
  else {
    iVar9 = *(int *)(lVar15 + 0x40);
    if (plVar14 != (longlong *)0x0) {
      LOCK();
      plVar3 = plVar14 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*plVar14)(plVar14);
        LOCK();
        piVar1 = (int *)((longlong)plVar14 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar14 + 8))(plVar14);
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
      ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x1a6);
      FUN_18057a4b0(0x180879360,2,&UNK_1807ce290,&UNK_1807ce1b0);
    }
  }
  uRam00000001808794dc = 0;
  EnterCriticalSection(0x180879520);
  plVar14 = (longlong *)*plRam0000000180879548;
  *plRam0000000180879548 = (longlong)plRam0000000180879548;
  plRam0000000180879548[1] = (longlong)plRam0000000180879548;
  uRam0000000180879550 = 0;
  if (plVar14 != plRam0000000180879548) {
    do {
      plVar3 = (longlong *)*plVar14;
      if (0xf < (ulonglong)plVar14[6]) {
        __3_YAXPEAX_Z(plVar14[3]);
      }
      plVar14[6] = 0xf;
      plVar14[5] = 0;
      *(undefined1 *)(plVar14 + 3) = 0;
      __3_YAXPEAX_Z(plVar14);
      plVar14 = plVar3;
    } while (plVar3 != plRam0000000180879548);
  }
  LeaveCriticalSection(0x180879520);
  ResetEvent(uRam00000001808794c8);
  *(undefined4 *)(param_1 + 0x174) = 0;
  if (*(ulonglong *)(param_1 + 0x28) < 0x10) {
    puStack_8b0 = (undefined8 *)(param_1 + 0x10);
  }
  else {
    puStack_8b0 = *(undefined8 **)(param_1 + 0x10);
  }
  ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,iVar2);
  _snprintf(acStack_458,0x3ff,&UNK_1807cd860,0x7e8);
  if ((uRam00000001808f6ae8 & 1) == 0) {
    uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
    FUN_180602280();
    FUN_180745c88(&UNK_18075ed20);
  }
  lVar15 = -1;
  do {
    lVar17 = lVar15 + 1;
    lVar6 = lVar15 + 1;
    lVar15 = lVar17;
  } while (acStack_458[lVar6] != '\0');
  iVar9 = FUN_1806203a0(0x1808f6af0,acStack_458,lVar17,1);
  if (iVar9 == 0) {
    uStack_630 = 0xf;
    uStack_638 = 0;
    uStack_648 = 0;
    auStack_844[0] = 0;
    ppuStack_8b8 = (undefined8 **)auStack_844;
    iVar9 = FUN_1805943e0(param_1,auStack_628,&UNK_1807cb8a0,&uStack_648);
    if (iVar9 != 0) {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar10 = FUN_18057a310();
        puStack_8b0 = (undefined8 *)&UNK_1807d0700;
        ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x56b);
        puVar18 = &UNK_1807cc748;
code_r0x0001805b9a83:
        FUN_18057a4b0(uVar10,4,puVar18,&UNK_1807d0728);
      }
code_r0x0001805b9a95:
      if (0xf < uStack_630) {
        __3_YAXPEAX_Z(CONCAT71(uStack_647,uStack_648));
      }
code_r0x0001805b9ab3:
      uStack_638 = 0;
      uStack_630 = 0xf;
      uStack_648 = 0;
      goto code_r0x0001805b99e9;
    }
    *(undefined4 *)(param_1 + 0x174) = 0xf;
    ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0xf);
    _snprintf(acStack_458,0x3ff,&UNK_1807cc7a0,0x7ea);
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    lVar15 = -1;
    do {
      lVar17 = lVar15 + 1;
      lVar6 = lVar15 + 1;
      lVar15 = lVar17;
    } while (acStack_458[lVar6] != '\0');
    iVar9 = FUN_1806203a0(0x1808f6af0,acStack_458,lVar17,1);
    if (iVar9 != 0) {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar10 = FUN_18057a310();
        puStack_8b0 = (undefined8 *)CONCAT44(puStack_8b0._4_4_,*(undefined4 *)(param_1 + 0x174));
        ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x56e);
        puVar18 = &UNK_1807d07e0;
        goto code_r0x0001805b9a83;
      }
      goto code_r0x0001805b9a95;
    }
    uVar19 = extraout_XMM0_Da;
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      uVar19 = FUN_180745c88(&UNK_18075e9f0);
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
      uVar19 = FUN_180745c88(&UNK_18075e4e0);
    }
    plVar14 = plRam0000000180879370;
    lVar15 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar15 == 0) {
      if (plVar14 != (longlong *)0x0) {
        LOCK();
        plVar3 = plVar14 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          uVar19 = (**(code **)*plVar14)(plVar14);
          LOCK();
          piVar1 = (int *)((longlong)plVar14 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            uVar19 = (**(code **)(*plVar14 + 8))(plVar14);
          }
        }
      }
    }
    else {
      iVar9 = *(int *)(lVar15 + 0x40);
      if (plVar14 != (longlong *)0x0) {
        LOCK();
        plVar3 = plVar14 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          uVar19 = (**(code **)*plVar14)(plVar14);
          LOCK();
          piVar1 = (int *)((longlong)plVar14 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            uVar19 = (**(code **)(*plVar14 + 8))(plVar14);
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
        puStack_8b0 = (undefined8 *)CONCAT44(puStack_8b0._4_4_,(uint)bRam0000000180879558);
        ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x1c7);
        uVar19 = FUN_18057a4b0(0x180879360,2,&UNK_1807ce2d8,&UNK_1807ce378);
      }
    }
    if (bRam0000000180879558 != 0) {
      bRam0000000180879558 = 0;
      uVar19 = ResetEvent(uRam00000001808794d0);
    }
    FUN_1805b4ed0(uVar19,0);
    cVar7 = FUN_18057a5b0(2);
    if (cVar7 != '\0') {
      uVar10 = FUN_18057a310();
      ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x579);
      FUN_18057a4b0(uVar10,2,&UNK_1807d0830,&UNK_1807d0728);
    }
    uVar10 = uStack_638;
    uStack_468 = 0;
    uStack_467 = 0;
    uStack_45f = 0;
    uStack_45b = 0;
    uStack_459 = 0;
    puVar16 = &uStack_648;
    if (0xf < uStack_630) {
      puVar16 = (undefined1 *)CONCAT71(uStack_647,uStack_648);
    }
    uVar19 = FUN_1805901d0();
    cVar7 = FUN_1805904d0(uVar19,puVar16,uVar10);
    uVar10 = uStack_638;
    uVar19 = extraout_XMM0_Da_00;
    if (cVar7 != '\0') {
      uStack_5a8 = 0xf;
      uStack_5b0 = 0;
      uStack_5c0 = 0;
      puVar16 = &uStack_648;
      if (0xf < uStack_630) {
        puVar16 = (undefined1 *)CONCAT71(uStack_647,uStack_648);
      }
      uVar19 = FUN_1805901d0();
      ppuStack_8b8 = (undefined8 **)&uStack_5c0;
      iVar9 = FUN_1805907b0(uVar19,puVar16,uVar10,&uStack_468);
      if (iVar9 == 0) {
        uVar19 = FUN_18059f840(&uStack_648,&uStack_5c0);
        uVar11 = uStack_630;
        uVar10 = uStack_638;
        uStack_638 = uStack_5b0;
        uStack_5b0 = uVar10;
        uStack_630 = uStack_5a8;
        uStack_5a8 = uVar11;
        if (0xf < uVar11) {
          uVar19 = __3_YAXPEAX_Z(CONCAT71(uStack_5bf,uStack_5c0));
        }
        goto code_r0x0001805b9f26;
      }
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar10 = FUN_18057a310();
        puStack_8b0 = (undefined8 *)&UNK_1807d0798;
        ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x581);
        FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807d0728);
      }
      if (0xf < uStack_5a8) {
        __3_YAXPEAX_Z(CONCAT71(uStack_5bf,uStack_5c0));
      }
      uStack_5a8 = 0xf;
      uStack_5b0 = 0;
      uStack_5c0 = 0;
      if (0xf < uStack_630) {
        __3_YAXPEAX_Z(CONCAT71(uStack_647,uStack_648));
      }
      goto code_r0x0001805b9ab3;
    }
code_r0x0001805b9f26:
    uStack_838 = 0;
    puStack_840 = (undefined8 *)FUN_1805a1a20(uVar19,0,0);
    uStack_7d0 = 0;
    uStack_7c8 = 0;
    uStack_7d0 = FUN_1805a1d90();
    uStack_828 = 0;
    uStack_830 = FUN_1805a1950(&uStack_830,0,0);
    puStack_790 = (undefined8 *)0x0;
    uStack_788 = 0;
    puStack_790 = (undefined8 *)FUN_1805a1de0();
    uStack_798 = 0;
    puStack_7a0 = (undefined8 *)FUN_1805befe0(extraout_XMM0_Da_01,0,0);
    puStack_800 = (undefined8 *)0x0;
    uStack_7f8 = 0;
    puStack_800 = (undefined8 *)FUN_1805a1d40();
    uStack_5f0 = 0xf;
    uStack_5f8 = 0;
    uStack_608 = 0;
    uStack_578 = 0xf;
    uStack_580 = 0;
    auStack_590[0] = 0;
    uStack_558 = 0xf;
    uStack_560 = 0;
    auStack_570[0] = 0;
    uStack_598 = 0;
    uStack_594 = 0;
    FUN_180577de0(auStack_590,&UNK_1807cf620,0xc);
    FUN_180577de0(auStack_570,&UNK_1807cf620,0xc);
    uStack_7a8 = 0;
    puStack_7b0 = (undefined8 *)FUN_1805a1950(&puStack_7b0,0,0);
    puStack_7f0 = (undefined8 *)0x0;
    uStack_7e8 = 0;
    puStack_7f0 = (undefined8 *)FUN_1805a1d40();
    uStack_808 = 0;
    puStack_810 = (undefined8 *)FUN_1805a1c40(extraout_XMM0_Da_02,0,0);
    puStack_820 = (undefined8 *)0x0;
    uStack_818 = 0;
    puStack_820 = (undefined8 *)FUN_1805a1d90();
    uStack_7d8 = 0;
    uStack_7e0 = FUN_1805a1950(&uStack_7e0,0,0);
    puStack_7c0 = (undefined8 *)0x0;
    uStack_7b8 = 0;
    puStack_7c0 = (undefined8 *)FUN_1805a1d40();
    uStack_5c8 = 0xf;
    uStack_5d0 = 0;
    uStack_5e0 = 0;
    auStack_5e8[0] = 0;
    uVar19 = FUN_180577de0(&uStack_5e0,&UNK_1807c90ad,0);
    puStack_850 = auStack_5e8;
    ppuStack_858 = &puStack_810;
    ppuStack_860 = &puStack_7c0;
    puStack_868 = &uStack_7e0;
    ppuStack_870 = &puStack_820;
    ppuStack_878 = &puStack_7f0;
    ppuStack_880 = &puStack_7b0;
    puStack_888 = &uStack_598;
    ppuStack_890 = &puStack_800;
    ppuStack_898 = &puStack_7a0;
    ppuStack_8a0 = &puStack_790;
    puStack_8a8 = &uStack_830;
    puStack_8b0 = &uStack_7d0;
    ppuStack_8b8 = &puStack_840;
    iVar9 = FUN_1805c59d0(uVar19,&uStack_648,auStack_548,&uStack_608);
    if (iVar9 == 0) {
      iVar9 = FUN_180596400(extraout_XMM0_Da_03,auStack_548);
      if (iVar9 == 0) {
        iVar9 = FUN_1805bb2c0(extraout_XMM0_Da_04,&puStack_840,&puStack_7a0);
        if (iVar9 == 0) {
          func_0x0001805bcfa0(extraout_XMM0_Da_05,&puStack_800,&puStack_840);
          if (iVar2 == 1) {
            FUN_180596060(&puStack_840);
          }
          puVar12 = (undefined8 *)func_0x000180596540(&puStack_820,auStack_710);
          puVar13 = (undefined8 *)func_0x000180596530(&puStack_820,auStack_728);
          FUN_1805bf080(&uStack_7d0,*puVar13,*puVar12);
          puVar12 = (undefined8 *)func_0x000180596540(&uStack_830,auStack_700);
          uVar10 = *puVar12;
          puVar12 = (undefined8 *)func_0x000180596540(&uStack_7e0,auStack_718);
          puVar13 = (undefined8 *)func_0x000180596530(&uStack_7e0,auStack_748);
          ppuStack_8b8 = (undefined8 **)*puVar12;
          FUN_1805a1f00(&uStack_830,auStack_740,uVar10,*puVar13);
          uVar10 = FUN_1805d32d0();
          ppuStack_890 = &puStack_810;
          ppuStack_898 = &puStack_7c0;
          ppuStack_8a0 = &puStack_7b0;
          puStack_8a8 = &uStack_830;
          puStack_8b0 = &uStack_7d0;
          ppuStack_8b8 = &puStack_7f0;
          iVar9 = FUN_1805ea240(uVar10,&puStack_7a0,&puStack_840,&puStack_800);
          if (iVar9 == 0) {
            uVar10 = func_0x000180596550(&puStack_840);
            uStack_848 = FUN_180594b20(extraout_XMM0_Da_06,uVar10,*(undefined4 *)(param_1 + 0x80),
                                       *(undefined4 *)(param_1 + 0x84));
            FUN_1805960d0(param_1);
            lStack_6e8 = param_1;
            FUN_180577db0(auStack_6e0,auStack_548);
            FUN_180577db0(auStack_6c0,auStack_628);
            iVar9 = FUN_1806020e0(&lStack_778,FUN_1805b4590,&lStack_6e8);
            if (iVar9 == 0) {
              if (lStack_778 != 0) {
                FUN_180602170(&lStack_778);
              }
              FUN_180596200(param_1);
              lStack_698 = param_1;
              FUN_180577db0(auStack_690,auStack_628);
              FUN_180577db0(auStack_670,param_1 + 0x30);
              iVar9 = FUN_1806020e0(&lStack_780,FUN_1805b43f0,&lStack_698);
              if (iVar9 == 0) {
                if (lStack_780 != 0) {
                  FUN_180602170(&lStack_780);
                }
                uVar10 = FUN_1805a7250();
                iVar9 = FUN_1805a8830(uVar10,uStack_848);
                if (iVar9 == 0) {
                  FUN_180577db0(param_1 + 0x150,&uStack_608);
                  uVar10 = FUN_1805d32d0();
                  FUN_1805ebc00(uVar10,1);
                  uVar10 = FUN_1805d32d0();
                  iVar9 = FUN_1805dc480(uVar10,&puStack_7a0);
                  if (iVar9 == 0) {
                    cVar8 = FUN_18057a5b0(2);
                    if (cVar8 != '\0') {
                      uVar10 = FUN_18057a310();
                      ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x5cf);
                      FUN_18057a4b0(uVar10,2,&UNK_1807d0948,&UNK_1807d0728);
                    }
                    uVar10 = FUN_1805d32d0();
                    iVar9 = FUN_1805d87c0(uVar10,&puStack_840,&puStack_810);
                    if (iVar9 == 0) {
                      *(undefined4 *)(param_1 + 0x174) = 0x1e;
                      ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x1e);
                      _snprintf(acStack_458,0x3ff,&UNK_1807cc7a0,0x7ea);
                      lVar15 = -1;
                      do {
                        lVar17 = lVar15 + 1;
                        lVar6 = lVar15 + 1;
                        lVar15 = lVar17;
                      } while (acStack_458[lVar6] != '\0');
                      uVar10 = FUN_180602790();
                      iVar9 = FUN_1806203a0(uVar10,acStack_458,lVar17,1);
                      if (iVar9 == 0) {
                        ppuStack_8b8 = (undefined8 **)((ulonglong)ppuStack_8b8 & 0xffffffffffffff00)
                        ;
                        iVar9 = FUN_180594b80(extraout_XMM0_Da_07,&puStack_840,&puStack_810,
                                              &uStack_848);
                        if (iVar9 == 0) {
                          iVar9 = FUN_1805962c0(extraout_XMM0_Da_08,&puStack_810);
                          if (iVar9 != 0) {
                            FUN_180577d30(auStack_4e8,&UNK_1807d0a80);
                            plVar14 = (longlong *)FUN_1805a7250();
                            (**(code **)(*plVar14 + 0x30))(plVar14,0xffffffff,iVar9,auStack_4e8);
                            FUN_180577d70(auStack_4e8);
                          }
                          uVar10 = FUN_1805d32d0();
                          iVar9 = FUN_1805e87d0(uVar10,&puStack_7b0);
                          if (iVar9 != 0) {
                            FUN_180577d30(auStack_488,&UNK_1807ceee0);
                            plVar14 = (longlong *)FUN_1805a7250();
                            (**(code **)(*plVar14 + 0x30))(plVar14,0xffffffff,iVar9,auStack_488);
                            FUN_180577d70(auStack_488);
                          }
                          uVar10 = FUN_1805d32d0();
                          iVar9 = FUN_1805ec1b0(uVar10,&puStack_7f0);
                          if (iVar9 != 0) {
                            FUN_180577d30(auStack_508,&UNK_1807d0a08);
                            plVar14 = (longlong *)FUN_1805a7250();
                            (**(code **)(*plVar14 + 0x30))(plVar14,0xffffffff,iVar9,auStack_508);
                            FUN_180577d70(auStack_508);
                          }
                          *(undefined4 *)(param_1 + 0x174) = 0x32;
                          ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x32);
                          _snprintf(acStack_458,0x3ff,&UNK_1807cc7a0,0x7ea);
                          lVar15 = -1;
                          do {
                            lVar17 = lVar15 + 1;
                            lVar6 = lVar15 + 1;
                            lVar15 = lVar17;
                          } while (acStack_458[lVar6] != '\0');
                          uVar10 = FUN_180602790();
                          iVar9 = FUN_1806203a0(uVar10,acStack_458,lVar17,1);
                          if (iVar9 == 0) {
                            cVar8 = FUN_18057a5b0(2);
                            if (cVar8 != '\0') {
                              uVar10 = FUN_18057a310();
                              ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x5f5);
                              FUN_18057a4b0(uVar10,2,&UNK_1807d0a18,&UNK_1807d0728);
                            }
                            uVar10 = FUN_1805a7250();
                            FUN_1805a8680(uVar10,0);
                            iVar9 = FUN_1805bb3d0(param_1,auStack_628,auStack_548);
                            if (iVar9 == 0) {
                              FUN_1805bba40(param_1,auStack_628);
                              uVar10 = FUN_1805d32d0();
                              FUN_1805fac90(uVar10,auStack_5e8);
                              uVar10 = FUN_1805a7250();
                              iVar9 = FUN_1805a8720(uVar10,uStack_848);
                              if (iVar9 == 0) {
                                *(undefined4 *)(param_1 + 0x174) = 0x4b;
                                ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x4b);
                                _snprintf(acStack_458,0x3ff,&UNK_1807cc7a0,0x7ea);
                                lVar15 = -1;
                                do {
                                  lVar17 = lVar15 + 1;
                                  lVar6 = lVar15 + 1;
                                  lVar15 = lVar17;
                                } while (acStack_458[lVar6] != '\0');
                                uVar10 = FUN_180602790();
                                iVar9 = FUN_1806203a0(uVar10,acStack_458,lVar17,1);
                                if (iVar9 == 0) {
                                  cVar8 = FUN_18057a5b0(2);
                                  if (cVar8 != '\0') {
                                    uVar10 = FUN_18057a310();
                                    ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x613)
                                    ;
                                    FUN_18057a4b0(uVar10,2,&UNK_1807d0aa0,&UNK_1807d0728);
                                  }
                                  uVar10 = FUN_1805d32d0();
                                  iVar9 = FUN_1805d8500(uVar10,&uStack_7d0);
                                  if (iVar9 != 0) {
                                    FUN_180577d30(auStack_4a8,&UNK_1807cce38);
                                    plVar14 = (longlong *)FUN_1805a7250();
                                    (**(code **)(*plVar14 + 0x30))
                                              (plVar14,0xffffffff,iVar9,auStack_4a8);
                                    FUN_180577d70(auStack_4a8);
                                  }
                                  *(undefined4 *)(param_1 + 0x174) = 0x55;
                                  ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x55);
                                  _snprintf(acStack_458,0x3ff,&UNK_1807cc7a0,0x7ea);
                                  lVar15 = -1;
                                  do {
                                    lVar17 = lVar15 + 1;
                                    lVar6 = lVar15 + 1;
                                    lVar15 = lVar17;
                                  } while (acStack_458[lVar6] != '\0');
                                  uVar10 = FUN_180602790();
                                  iVar9 = FUN_1806203a0(uVar10,acStack_458,lVar17,1);
                                  if (iVar9 == 0) {
                                    uVar10 = FUN_1805d32d0();
                                    iVar9 = FUN_1805d8700(uVar10,&uStack_830);
                                    if (iVar9 != 0) {
                                      FUN_180577d30(auStack_528,&UNK_1807cce90);
                                      plVar14 = (longlong *)FUN_1805a7250();
                                      (**(code **)(*plVar14 + 0x30))
                                                (plVar14,0xffffffff,iVar9,auStack_528);
                                      FUN_180577d70(auStack_528);
                                    }
                                    *(undefined4 *)(param_1 + 0x174) = 0x5a;
                                    ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x5a);
                                    _snprintf(acStack_458,0x3ff,&UNK_1807cc7a0,0x7ea);
                                    lVar15 = -1;
                                    do {
                                      lVar17 = lVar15 + 1;
                                      lVar6 = lVar15 + 1;
                                      lVar15 = lVar17;
                                    } while (acStack_458[lVar6] != '\0');
                                    uVar10 = FUN_180602790();
                                    iVar9 = FUN_1806203a0(uVar10,acStack_458,lVar17,1);
                                    if (iVar9 == 0) {
                                      FUN_180595210(extraout_XMM0_Da_09,&puStack_840);
                                      iVar9 = FUN_180596170(param_1,uStack_848);
                                      if (iVar9 == 0) {
                                        iVar9 = FUN_180596230(param_1,uStack_848);
                                        if (iVar9 != 0) {
                                          FUN_180577d30(auStack_4c8,&UNK_1807d0be8);
                                          plVar14 = (longlong *)FUN_1805a7250();
                                          (**(code **)(*plVar14 + 0x30))
                                                    (plVar14,0xffffffff,iVar9,auStack_4c8);
                                          FUN_180577d70(auStack_4c8);
                                        }
                                        cVar8 = FUN_18057a5b0(2);
                                        if (cVar8 != '\0') {
                                          uVar10 = FUN_18057a310();
                                          ppuStack_8b8 = (undefined8 **)
                                                         CONCAT44(ppuStack_8b8._4_4_,0x639);
                                          FUN_18057a4b0(uVar10,2,&UNK_1807d0c00,&UNK_1807d0728);
                                        }
                                        uVar10 = FUN_180602790();
                                        FUN_18062f870(uVar10,0);
                                        uVar10 = FUN_1805a7250();
                                        FUN_1805a9760(uVar10);
                                        if (cVar7 != '\0') {
                                          uVar10 = FUN_1805901d0();
                                          FUN_180590a50(uVar10,&uStack_468);
                                        }
                                        if (iVar2 == 1) {
                                          uVar10 = FUN_180602790();
                                          FUN_18062dd80(uVar10);
                                        }
                                        iVar9 = 0;
                                        FUN_180597100(auStack_5e8);
                                        FUN_180599150(&puStack_7c0);
                                        FUN_18059f1b0(&uStack_7e0);
                                        FUN_1805990c0(&puStack_820);
                                        FUN_18059f690(&puStack_810);
                                        FUN_1805990f0(&puStack_7f0);
                                        FUN_18059f1b0(&puStack_7b0);
                                        FUN_1805a4f20(&uStack_598);
                                        FUN_180577d70(&uStack_608);
                                        FUN_1805990f0(&puStack_800);
                                        FUN_1805bef20(&puStack_7a0);
                                        FUN_180599120(&puStack_790);
                                        FUN_18059f1b0(&uStack_830);
                                        FUN_1805990c0(&uStack_7d0);
                                        FUN_18059f380(&puStack_840);
                                        FUN_180577d70(&uStack_648);
                                        FUN_180577d70(auStack_628);
                                        goto code_r0x0001805bb075;
                                      }
                                      cVar7 = FUN_18057a5b0(4);
                                      if (cVar7 != '\0') {
                                        uVar10 = FUN_18057a310();
                                        puStack_8b0 = (undefined8 *)&UNK_1807d0ad8;
                                        ppuStack_8b8 = (undefined8 **)
                                                       CONCAT44(ppuStack_8b8._4_4_,0x631);
                                        goto code_r0x0001805badec;
                                      }
                                    }
                                    else {
                                      cVar7 = FUN_18057a5b0(4);
                                      if (cVar7 != '\0') {
                                        uVar10 = FUN_18057a310();
                                        puStack_8b0 = (undefined8 *)
                                                      CONCAT44(puStack_8b0._4_4_,
                                                               *(undefined4 *)(param_1 + 0x174));
                                        ppuStack_8b8 = (undefined8 **)
                                                       CONCAT44(ppuStack_8b8._4_4_,0x62a);
                                        puVar18 = &UNK_1807d07e0;
                                        goto code_r0x0001805badf3;
                                      }
                                    }
                                  }
                                  else {
                                    cVar7 = FUN_18057a5b0(4);
                                    if (cVar7 != '\0') {
                                      uVar10 = FUN_18057a310();
                                      puStack_8b0 = (undefined8 *)
                                                    CONCAT44(puStack_8b0._4_4_,
                                                             *(undefined4 *)(param_1 + 0x174));
                                      ppuStack_8b8 = (undefined8 **)
                                                     CONCAT44(ppuStack_8b8._4_4_,0x621);
                                      puVar18 = &UNK_1807d07e0;
                                      goto code_r0x0001805badf3;
                                    }
                                  }
                                }
                                else {
                                  cVar7 = FUN_18057a5b0(4);
                                  if (cVar7 != '\0') {
                                    uVar10 = FUN_18057a310();
                                    puStack_8b0 = (undefined8 *)
                                                  CONCAT44(puStack_8b0._4_4_,
                                                           *(undefined4 *)(param_1 + 0x174));
                                    ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x611)
                                    ;
                                    puVar18 = &UNK_1807d07e0;
                                    goto code_r0x0001805badf3;
                                  }
                                }
                              }
                              else {
                                cVar7 = FUN_18057a5b0(4);
                                if (cVar7 != '\0') {
                                  uVar10 = FUN_18057a310();
                                  puStack_8b0 = (undefined8 *)&UNK_1807d0b40;
                                  ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x60e);
                                  goto code_r0x0001805badec;
                                }
                              }
                            }
                            else {
                              cVar7 = FUN_18057a5b0(4);
                              if (cVar7 != '\0') {
                                uVar10 = FUN_18057a310();
                                puStack_8b0 = (undefined8 *)&UNK_1807d0b08;
                                ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x5fc);
                                goto code_r0x0001805badec;
                              }
                            }
                          }
                          else {
                            cVar7 = FUN_18057a5b0(4);
                            if (cVar7 != '\0') {
                              uVar10 = FUN_18057a310();
                              puStack_8b0 = (undefined8 *)
                                            CONCAT44(puStack_8b0._4_4_,
                                                     *(undefined4 *)(param_1 + 0x174));
                              ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x5f3);
                              puVar18 = &UNK_1807d07e0;
                              goto code_r0x0001805badf3;
                            }
                          }
                        }
                        else {
                          cVar7 = FUN_18057a5b0(4);
                          if (cVar7 != '\0') {
                            uVar10 = FUN_18057a310();
                            puStack_8b0 = (undefined8 *)&UNK_1807d0a50;
                            ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x5da);
                            goto code_r0x0001805badec;
                          }
                        }
                      }
                      else {
                        cVar7 = FUN_18057a5b0(4);
                        if (cVar7 != '\0') {
                          uVar10 = FUN_18057a310();
                          puStack_8b0 = (undefined8 *)
                                        CONCAT44(puStack_8b0._4_4_,*(undefined4 *)(param_1 + 0x174))
                          ;
                          ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x5d6);
                          puVar18 = &UNK_1807d07e0;
                          goto code_r0x0001805badf3;
                        }
                      }
                    }
                    else {
                      cVar7 = FUN_18057a5b0(4);
                      if (cVar7 != '\0') {
                        uVar10 = FUN_18057a310();
                        puStack_8b0 = (undefined8 *)&UNK_1807d0988;
                        ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x5d3);
                        goto code_r0x0001805badec;
                      }
                    }
                  }
                  else {
                    cVar7 = FUN_18057a5b0(4);
                    if (cVar7 != '\0') {
                      uVar10 = FUN_18057a310();
                      puStack_8b0 = (undefined8 *)&UNK_1807d09e0;
                      ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x5ce);
                      goto code_r0x0001805badec;
                    }
                  }
                }
                else {
                  cVar7 = FUN_18057a5b0(4);
                  if (cVar7 != '\0') {
                    uVar10 = FUN_18057a310();
                    puStack_8b0 = (undefined8 *)&UNK_1807d09c0;
                    ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x5c5);
                    FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807d0728);
                  }
                  iVar9 = -0x1fffffe3;
                }
              }
              else {
                cVar7 = FUN_18057a5b0(4);
                if (cVar7 != '\0') {
                  uVar10 = FUN_18057a310();
                  puStack_8b0 = (undefined8 *)&UNK_1807d08b0;
                  ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x5c0);
                  goto code_r0x0001805badec;
                }
              }
            }
            else {
              cVar7 = FUN_18057a5b0(4);
              if (cVar7 != '\0') {
                uVar10 = FUN_18057a310();
                puStack_8b0 = (undefined8 *)&UNK_1807d0878;
                ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x5b7);
                goto code_r0x0001805badec;
              }
            }
          }
          else {
            cVar7 = FUN_18057a5b0(4);
            if (cVar7 != '\0') {
              uVar10 = FUN_18057a310();
              puStack_8b0 = (undefined8 *)&UNK_1807d0910;
              ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x5ac);
              goto code_r0x0001805badec;
            }
          }
        }
        else {
          cVar7 = FUN_18057a5b0(4);
          if (cVar7 != '\0') {
            uVar10 = FUN_18057a310();
            puStack_8b0 = (undefined8 *)&UNK_1807d08e8;
            ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x59c);
            goto code_r0x0001805badec;
          }
        }
      }
      else {
        cVar7 = FUN_18057a5b0(4);
        if (cVar7 != '\0') {
          uVar10 = FUN_18057a310();
          puStack_8b0 = (undefined8 *)&UNK_1807ccbd8;
          ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x599);
code_r0x0001805badec:
          puVar18 = &UNK_1807cc748;
code_r0x0001805badf3:
          FUN_18057a4b0(uVar10,4,puVar18,&UNK_1807d0728);
        }
      }
      FUN_180597100(auStack_5e8);
      FUN_180599150(&puStack_7c0);
      FUN_18059f1b0(&uStack_7e0);
      FUN_1805990c0(&puStack_820);
      FUN_18059f690(&puStack_810);
      FUN_1805990f0(&puStack_7f0);
      FUN_18059f1b0(&puStack_7b0);
      FUN_1805a4f20(&uStack_598);
      FUN_180577d70(&uStack_608);
      FUN_1805990f0(&puStack_800);
      FUN_1805bef20(&puStack_7a0);
      FUN_180599120(&puStack_790);
    }
    else {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar10 = FUN_18057a310();
        puStack_8b0 = (undefined8 *)&UNK_1807d07c0;
        ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x596);
        FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807d0728);
      }
      if (0xf < uStack_5c8) {
        __3_YAXPEAX_Z(CONCAT71(uStack_5df,uStack_5e0));
      }
      uStack_5c8 = 0xf;
      uStack_5d0 = 0;
      uStack_5e0 = 0;
      FUN_18059fec0(&puStack_7c0,auStack_738,*puStack_7c0,puStack_7c0);
      __3_YAXPEAX_Z(puStack_7c0);
      FUN_18059fa80(&uStack_7e0);
      __3_YAXPEAX_Z(uStack_7e0);
      FUN_18059fc00(&puStack_820,auStack_708,*puStack_820,puStack_820);
      __3_YAXPEAX_Z(puStack_820);
      FUN_18059ffc0(&puStack_810);
      __3_YAXPEAX_Z(puStack_810);
      FUN_18059fce0(&puStack_7f0,auStack_750,*puStack_7f0,puStack_7f0);
      __3_YAXPEAX_Z(puStack_7f0);
      FUN_18059fa80(&puStack_7b0);
      __3_YAXPEAX_Z(puStack_7b0);
      FUN_1805a4f20(&uStack_598);
      if (0xf < uStack_5f0) {
        __3_YAXPEAX_Z(CONCAT71(uStack_607,uStack_608));
      }
      uStack_5f0 = 0xf;
      uStack_5f8 = 0;
      uStack_608 = 0;
      FUN_18059fce0(&puStack_800,auStack_730,*puStack_800,puStack_800);
      __3_YAXPEAX_Z(puStack_800);
      FUN_1805bef40(&puStack_7a0);
      __3_YAXPEAX_Z(puStack_7a0);
      FUN_18059fde0(&puStack_790,auStack_720,*puStack_790,puStack_790);
      __3_YAXPEAX_Z(puStack_790);
    }
    FUN_18059f1b0(&uStack_830);
    FUN_1805990c0(&uStack_7d0);
    FUN_18059f380(&puStack_840);
    FUN_180577d70(&uStack_648);
    FUN_180577d70(auStack_628);
  }
  else {
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      uVar10 = FUN_18057a310();
      puStack_8b0 = (undefined8 *)&UNK_1807d06c8;
      ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x565);
      FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807d0728);
    }
code_r0x0001805b99e9:
    if (0xf < uStack_610) {
      __3_YAXPEAX_Z(auStack_628[0]);
    }
  }
  plVar14 = (longlong *)FUN_1805a7250();
  (**(code **)(*plVar14 + 0x18))(plVar14,iVar9);
  uVar10 = FUN_1805d32d0();
  uVar19 = FUN_1805e6700(uVar10);
  FUN_1805b4ed0(uVar19,1);
  FUN_1805b73a0(param_1);
code_r0x0001805bb075:
  if (lStack_778 != 0) {
    FUN_180602130(&lStack_778,uStack_848);
  }
  if (lStack_780 != 0) {
    FUN_180602130(&lStack_780,uStack_848);
  }
  uVar10 = FUN_1805d32d0();
  FUN_1805ebc00(uVar10,0);
  *(int *)(param_1 + 0x178) = iVar9;
  *(undefined4 *)(param_1 + 0x174) = 100;
  ppuStack_8b8._0_4_ = 100;
  _snprintf(acStack_458,0x3ff,&UNK_1807cc7a0,0x7ea);
  lVar15 = -1;
  do {
    lVar17 = lVar15 + 1;
    lVar6 = lVar15 + 1;
    lVar15 = lVar17;
  } while (acStack_458[lVar6] != '\0');
  uVar10 = FUN_180602790();
  FUN_1806203a0(uVar10,acStack_458,lVar17,1);
  *(undefined1 *)(param_1 + 0x7d) = 0;
  uVar10 = FUN_1805d32d0();
  cVar7 = FUN_1805f7740(uVar10);
  if (cVar7 != '\0') {
    iVar9 = -0x1ffffccd;
  }
  puStack_8a8 = (undefined8 *)func_0x000180577f10(param_1 + 0x10);
  puStack_8b0 = (undefined8 *)CONCAT44(puStack_8b0._4_4_,iVar9);
  ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,iVar2);
  _snprintf(acStack_458,0x3ff,&UNK_1807d0b78,0x7e9);
  lVar15 = -1;
  do {
    lVar17 = lVar15 + 1;
    lVar6 = lVar15 + 1;
    lVar15 = lVar17;
  } while (acStack_458[lVar6] != '\0');
  uVar10 = FUN_180602790();
  FUN_1806203a0(uVar10,acStack_458,lVar17,1);
  dVar4 = (double)FUN_18058c620();
  uVar10 = FUN_180602790();
  uVar10 = func_0x000180628660(uVar10);
  FUN_1806000c0(uVar10);
  uVar10 = FUN_1805a7250();
  FUN_1805a8c90(uVar10,2,iVar2);
  if ((iVar9 == 0) || (iVar9 == -0x1ffffccd)) {
    FUN_1805bc0f0(param_1,auStack_548);
  }
  *(undefined1 *)(param_1 + 0x170) = 0;
  *(undefined1 *)(param_1 + 0x248) = 0;
  cVar7 = FUN_18057a5b0(2);
  if (cVar7 != '\0') {
    uVar10 = FUN_18057a310();
    puStack_8b0 = (undefined8 *)CONCAT44(puStack_8b0._4_4_,iVar9);
    ppuStack_8b8 = (undefined8 **)CONCAT44(ppuStack_8b8._4_4_,0x688);
    puStack_8a8 = (undefined8 *)(dVar4 - dVar5);
    FUN_18057a4b0(uVar10,2,&UNK_1807d0b90,&UNK_1807d0728);
  }
  FUN_180591f10();
  FUN_1805a4f20(&lStack_698);
  FUN_1805a4f20(&lStack_6e8);
  FUN_1806020b0(&lStack_780);
  FUN_1806020b0(&lStack_778);
  FUN_180577d70(auStack_548);
  FUN_180596510(&uStack_760);
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_8d8);
  return;
}

