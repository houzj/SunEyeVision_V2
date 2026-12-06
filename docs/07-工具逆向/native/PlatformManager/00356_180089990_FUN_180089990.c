
undefined8 FUN_180089990(int param_1,longlong param_2,uint *param_3,longlong param_4)

{
  byte bVar1;
  undefined1 uVar2;
  uint uVar3;
  undefined *puVar4;
  int iVar5;
  uint uVar6;
  longlong lVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined8 uVar10;
  longlong lVar11;
  longlong lVar12;
  longlong lVar13;
  longlong lVar14;
  longlong lVar15;
  longlong lVar16;
  longlong lVar17;
  longlong lVar18;
  longlong lVar19;
  undefined1 *puVar20;
  undefined1 *puVar21;
  undefined1 *puVar22;
  undefined1 *puVar23;
  undefined1 *puVar24;
  undefined *apuStack_760 [5];
  uint auStack_738 [2];
  undefined *puStack_730;
  undefined1 auStack_728 [8];
  undefined8 uStack_720;
  undefined *puStack_718;
  undefined4 uStack_70c;
  undefined8 uStack_708;
  undefined *puStack_700;
  undefined4 uStack_6f4;
  undefined8 uStack_6f0;
  undefined *puStack_6e8;
  undefined4 uStack_6dc;
  undefined8 uStack_6d8;
  undefined8 uStack_6d0;
  undefined8 uStack_6c8;
  undefined8 uStack_6c0;
  undefined *puStack_6b8;
  undefined4 uStack_6ac;
  undefined8 uStack_6a8;
  undefined4 uStack_69c;
  uint uStack_698;
  uint uStack_694;
  uint uStack_690;
  uint uStack_68c;
  uint uStack_688;
  int iStack_684;
  undefined8 uStack_680;
  undefined8 uStack_678;
  undefined4 uStack_66c;
  undefined1 *puStack_668;
  uint uStack_660;
  uint uStack_65c;
  uint uStack_658;
  uint uStack_654;
  undefined *puStack_650;
  undefined8 uStack_648;
  undefined8 uStack_640;
  undefined *puStack_638;
  undefined8 uStack_630;
  undefined8 uStack_628;
  undefined *puStack_620;
  undefined8 uStack_618;
  undefined8 uStack_610;
  undefined *puStack_608;
  undefined8 uStack_600;
  undefined8 uStack_5f8;
  undefined *puStack_5f0;
  undefined8 uStack_5e8;
  undefined8 uStack_5e0;
  undefined *puStack_5d8;
  undefined4 uStack_5cc;
  undefined8 uStack_5c8;
  undefined *puStack_5c0;
  undefined8 uStack_5b8;
  undefined8 uStack_5b0;
  undefined *puStack_5a8;
  undefined8 uStack_5a0;
  undefined8 uStack_598;
  undefined4 uStack_58c;
  uint uStack_588;
  uint uStack_584;
  uint uStack_580;
  uint uStack_57c;
  undefined8 uStack_578;
  undefined4 uStack_56c;
  undefined1 *puStack_568;
  uint uStack_55c;
  uint uStack_558;
  uint uStack_554;
  undefined8 uStack_550;
  undefined8 uStack_548;
  undefined8 uStack_540;
  undefined8 uStack_538;
  undefined8 uStack_530;
  undefined *puStack_528;
  undefined8 uStack_520;
  undefined8 uStack_518;
  undefined1 auStack_50e [6];
  undefined8 uStack_508;
  undefined8 uStack_500;
  undefined1 uStack_4f8;
  undefined1 auStack_4e8 [1024];
  undefined8 uStack_e8;
  longlong lStack_e0;
  int iStack_d4;
  longlong lStack_d0;
  uint *puStack_c8;
  longlong lStack_c0;
  ulonglong uStack_b8;
  longlong lStack_b0;
  undefined8 *puStack_a8;
  ulonglong uStack_a0;
  ulonglong uStack_98;
  longlong lStack_90;
  undefined1 *puStack_88;
  ulonglong uStack_80;
  ulonglong uStack_78;
  longlong lStack_70;
  undefined1 *puStack_68;
  ulonglong uStack_60;
  ulonglong uStack_58;
  longlong lStack_50;
  undefined1 *puStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  longlong lStack_30;
  undefined1 *puStack_28;
  ulonglong uStack_20;
  
  lStack_e0 = 0;
  uStack_e8 = 0;
  apuStack_760[2] = &UNK_1800899ed;
  iStack_d4 = param_1;
  lStack_d0 = param_2;
  puStack_c8 = param_3;
  lStack_c0 = param_4;
  uStack_518 = func_0x000180746610(auStack_4e8,0,0x400);
  uStack_508 = 0;
  uStack_500 = 0;
  uStack_4f8 = 0;
  apuStack_760[2] = &UNK_180089a12;
  lStack_e0 = FUN_180001d3c();
  apuStack_760[2] = &UNK_180089a37;
  uStack_520 = FUN_180001cb0(SUB84((double)*(uint *)(lStack_d0 + 0x3d),0));
  apuStack_760[2] = &UNK_180089a59;
  uVar8 = func_0x000180090170(&UNK_1807c4032,auStack_50e);
  apuStack_760[2] = &UNK_180089a77;
  FUN_180001c38(lStack_e0,uVar8,uStack_520);
  puVar24 = auStack_728;
  if ((iStack_d4 == 0) || (iStack_d4 == 1)) {
    puStack_528 = &UNK_1807c40aa;
    apuStack_760[2] = &UNK_180089abd;
    uStack_530 = FUN_180001cb0(SUB84((double)*(uint *)(lStack_d0 + 0x34),0));
    uStack_538 = 0x10;
    puStack_730 = &UNK_180089ade;
    lVar9 = FUN_180746640();
    lVar9 = -lVar9;
    *(undefined **)((longlong)apuStack_760 + lVar9 + 0x10) = &UNK_180089af7;
    uVar10 = func_0x000180090170(&UNK_1807c4038,auStack_728 + lVar9);
    lVar11 = lStack_e0;
    uVar8 = uStack_530;
    *(undefined **)((longlong)apuStack_760 + lVar9 + 0x10) = &UNK_180089b15;
    FUN_180001c38(lVar11,uVar10,uVar8);
    uVar3 = *(uint *)(lStack_d0 + 0x30);
    *(undefined **)((longlong)apuStack_760 + lVar9 + 0x10) = &UNK_180089b35;
    uStack_540 = FUN_180001cb0(SUB84((double)uVar3,0));
    uVar8 = uStack_538;
    *(undefined **)(auStack_728 + lVar9 + -8) = &UNK_180089b4f;
    lVar11 = FUN_180746640(uVar8);
    lVar11 = -lVar11;
    *(undefined **)((longlong)apuStack_760 + lVar11 + lVar9 + 0x10) = &UNK_180089b68;
    uVar10 = func_0x000180090170(&UNK_1807c4048,auStack_728 + lVar11 + lVar9);
    lVar12 = lStack_e0;
    uVar8 = uStack_540;
    *(undefined **)((longlong)apuStack_760 + lVar11 + lVar9 + 0x10) = &UNK_180089b86;
    FUN_180001c38(lVar12,uVar10,uVar8);
    uVar3 = *(uint *)(lStack_d0 + 0x38);
    *(undefined **)((longlong)apuStack_760 + lVar11 + lVar9 + 0x10) = &UNK_180089ba6;
    uStack_548 = FUN_180001cb0(SUB84((double)uVar3,0));
    uStack_550 = 0x20;
    *(undefined **)(auStack_728 + lVar11 + lVar9 + -8) = &UNK_180089bc9;
    lVar12 = FUN_180746640();
    lVar12 = -lVar12;
    *(undefined **)((longlong)apuStack_760 + lVar12 + lVar11 + lVar9 + 0x10) = &UNK_180089be2;
    uVar10 = func_0x000180090170(&UNK_1807c4054,auStack_728 + lVar12 + lVar11 + lVar9);
    lVar13 = lStack_e0;
    uVar8 = uStack_548;
    *(undefined **)((longlong)apuStack_760 + lVar12 + lVar11 + lVar9 + 0x10) = &UNK_180089c00;
    FUN_180001c38(lVar13,uVar10,uVar8);
    uStack_554 = (uint)*(byte *)(lStack_d0 + 0xd);
    uStack_558 = (uint)*(byte *)(lStack_d0 + 0xc);
    uStack_55c = (uint)*(ushort *)(lStack_d0 + 0xe);
    *(undefined **)(auStack_728 + lVar12 + lVar11 + lVar9 + -8) = &UNK_180089c3b;
    lVar13 = FUN_180746640();
    lVar13 = -lVar13;
    *(undefined **)((longlong)apuStack_760 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
         &UNK_180089c54;
    uVar8 = func_0x000180090170(&UNK_1807c406b,auStack_728 + lVar13 + lVar12 + lVar11 + lVar9);
    *(uint *)((longlong)auStack_738 + lVar13 + lVar12 + lVar11 + lVar9) = uStack_558;
    uVar6 = uStack_554;
    uVar3 = uStack_55c;
    puStack_568 = auStack_4e8;
    *(undefined **)((longlong)apuStack_760 + lVar13 + lVar12 + lVar11 + lVar9) = &UNK_180089c8a;
    uStack_56c = func_0x000180746616(auStack_4e8,uVar8,uVar3,uVar6);
    puVar23 = puStack_568;
    *(undefined **)((longlong)apuStack_760 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
         &UNK_180089ca0;
    uStack_578 = FUN_180001ce4(puVar23);
    uVar8 = uStack_550;
    *(undefined **)(auStack_728 + lVar13 + lVar12 + lVar11 + lVar9 + -8) = &UNK_180089cba;
    lVar14 = FUN_180746640(uVar8);
    lVar14 = -lVar14;
    *(undefined **)((longlong)apuStack_760 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
         &UNK_180089cd3;
    uVar10 = func_0x000180090170(&UNK_1807c4074,
                                 auStack_728 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9);
    lVar15 = lStack_e0;
    uVar8 = uStack_578;
    *(undefined **)((longlong)apuStack_760 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
         &UNK_180089cf1;
    FUN_180001c38(lVar15,uVar10,uVar8);
    uStack_57c = (uint)*(byte *)(lStack_d0 + 9);
    uStack_580 = (uint)*(byte *)(lStack_d0 + 0xb);
    uStack_584 = (uint)*(byte *)(lStack_d0 + 10);
    uStack_588 = (uint)*(byte *)(lStack_d0 + 8);
    *(undefined **)(auStack_728 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -8) = &UNK_180089d38;
    lVar15 = FUN_180746640();
    lVar15 = -lVar15;
    *(undefined **)
     ((longlong)apuStack_760 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
         &UNK_180089d51;
    uVar8 = func_0x000180090170(&UNK_1807c408a,
                                auStack_728 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9);
    *(uint *)(auStack_728 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -8) = uStack_580;
    *(uint *)((longlong)auStack_738 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9) =
         uStack_584;
    puVar23 = puStack_568;
    uVar6 = uStack_57c;
    uVar3 = uStack_588;
    *(undefined **)((longlong)apuStack_760 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9) =
         &UNK_180089d8b;
    uStack_58c = func_0x000180746616(puVar23,uVar8,uVar3,uVar6);
    puVar23 = puStack_568;
    *(undefined **)
     ((longlong)apuStack_760 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
         &UNK_180089da1;
    uStack_598 = FUN_180001ce4(puVar23);
    uVar8 = uStack_550;
    *(undefined **)(auStack_728 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -8) =
         &UNK_180089dbb;
    lVar16 = FUN_180746640(uVar8);
    lVar16 = -lVar16;
    *(undefined **)
     ((longlong)apuStack_760 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
         &UNK_180089dd4;
    uVar10 = func_0x000180090170(&UNK_1807c4096,
                                 auStack_728 +
                                 lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9);
    lVar17 = lStack_e0;
    uVar8 = uStack_598;
    *(undefined **)
     ((longlong)apuStack_760 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
         &UNK_180089df2;
    FUN_180001c38(lVar17,uVar10,uVar8);
    bVar1 = *(byte *)(lStack_d0 + 4);
    *(undefined **)
     ((longlong)apuStack_760 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
         &UNK_180089e10;
    uStack_5a0 = FUN_180001cb0(SUB84((double)bVar1,0));
    uVar8 = uStack_538;
    *(undefined **)(auStack_728 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -8)
         = &UNK_180089e2a;
    lVar17 = FUN_180746640(uVar8);
    puVar4 = puStack_528;
    lVar17 = -lVar17;
    puVar21 = auStack_728 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9;
    *(undefined **)
     ((longlong)apuStack_760 +
     lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) = &UNK_180089e43;
    uVar10 = func_0x000180090170(puVar4,auStack_728 +
                                        lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11
                                                                                              + 
                                                  lVar9);
    lVar18 = lStack_e0;
    uVar8 = uStack_5a0;
    *(undefined **)
     ((longlong)apuStack_760 +
     lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) = &UNK_180089e61;
    FUN_180001c38(lVar18,uVar10,uVar8);
    if (*(char *)(lStack_d0 + 4) == '\x02') {
      if (puStack_c8 != (uint *)0x0) {
        uVar3 = *puStack_c8;
        puStack_5a8 = &UNK_1807c40ca;
        *(undefined **)
         ((longlong)apuStack_760 +
         lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
             &UNK_180089eb0;
        uStack_5b0 = FUN_180001cb0(SUB84((double)uVar3,0));
        *(undefined **)
         (auStack_728 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -8) =
             &UNK_180089eca;
        lVar18 = FUN_180746640(0x20);
        lVar18 = -lVar18;
        *(undefined **)
         ((longlong)apuStack_760 +
         lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
             &UNK_180089ee3;
        uVar10 = func_0x000180090170(&UNK_1807c40b9,
                                     auStack_728 +
                                     lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + 
                                                  lVar11 + lVar9);
        lVar19 = lStack_e0;
        uVar8 = uStack_5b0;
        *(undefined **)
         ((longlong)apuStack_760 +
         lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
             &UNK_180089f01;
        FUN_180001c38(lVar19,uVar10,uVar8);
        uVar3 = puStack_c8[1];
        *(undefined **)
         ((longlong)apuStack_760 +
         lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
             &UNK_180089f21;
        uStack_5b8 = FUN_180001cb0(SUB84((double)uVar3,0));
        *(undefined **)
         (auStack_728 +
         lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -8) =
             &UNK_180089f3d;
        lVar19 = FUN_180746640(0x10);
        puVar4 = puStack_5a8;
        lVar19 = -lVar19;
        puVar21 = auStack_728 +
                  lVar19 + lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + 
                                                  lVar9;
        *(undefined **)
         ((longlong)apuStack_760 +
         lVar19 + lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 +
         0x10) = &UNK_180089f56;
        uVar10 = func_0x000180090170(puVar4,auStack_728 +
                                            lVar19 + lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + 
                                                  lVar13 + lVar12 + lVar11 + lVar9);
        lVar7 = lStack_e0;
        uVar8 = uStack_5b8;
        *(undefined **)
         ((longlong)apuStack_760 +
         lVar19 + lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 +
         0x10) = &UNK_180089f74;
        FUN_180001c38(lVar7,uVar10,uVar8);
      }
    }
    else {
      puStack_5c0 = &UNK_1807c40ca;
      *(undefined **)
       ((longlong)apuStack_760 +
       lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) = &UNK_180089f97
      ;
      uStack_5c8 = FUN_180001cb0(0);
      *(undefined **)
       (auStack_728 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -8) =
           &UNK_180089fb1;
      lVar18 = FUN_180746640(0x10);
      puVar4 = puStack_5c0;
      lVar18 = -lVar18;
      puVar21 = auStack_728 +
                lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9;
      *(undefined **)
       ((longlong)apuStack_760 +
       lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
           &UNK_180089fca;
      uVar10 = func_0x000180090170(puVar4,auStack_728 +
                                          lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + 
                                                  lVar12 + lVar11 + lVar9);
      lVar19 = lStack_e0;
      uVar8 = uStack_5c8;
      *(undefined **)
       ((longlong)apuStack_760 +
       lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + 0x10) =
           &UNK_180089fe8;
      FUN_180001c38(lVar19,uVar10,uVar8);
    }
    if (lStack_c0 == 0) {
      puStack_5f0 = &UNK_1807c40e4;
      *(undefined **)(puVar21 + -0x28) = &UNK_18008a195;
      uStack_5f8 = FUN_180001cb0(0);
      *(undefined **)(puVar21 + -8) = &UNK_18008a1af;
      lVar9 = FUN_180746640(0x10);
      lVar9 = -lVar9;
      *(undefined **)(puVar21 + lVar9 + -0x28) = &UNK_18008a1c8;
      uVar10 = func_0x000180090170(&UNK_1807c40d5,(longlong)puVar21 + lVar9);
      lVar11 = lStack_e0;
      uVar8 = uStack_5f8;
      *(undefined **)(puVar21 + lVar9 + -0x28) = &UNK_18008a1e6;
      FUN_180001c38(lVar11,uVar10,uVar8);
      *(undefined **)(puVar21 + lVar9 + -0x28) = &UNK_18008a1f2;
      uStack_600 = FUN_180001ce4(&UNK_180776670);
      *(undefined **)(puVar21 + lVar9 + -8) = &UNK_18008a20e;
      lVar11 = FUN_180746640(0x20);
      puVar4 = puStack_5f0;
      lVar11 = -lVar11;
      puVar22 = puVar21 + lVar11 + lVar9;
      *(undefined **)(puVar21 + lVar11 + lVar9 + -0x28) = &UNK_18008a227;
      uVar10 = func_0x000180090170(puVar4,puVar21 + lVar11 + lVar9);
      lVar12 = lStack_e0;
      uVar8 = uStack_600;
      *(undefined **)(puVar21 + lVar11 + lVar9 + -0x28) = &UNK_18008a245;
      FUN_180001c38(lVar12,uVar10,uVar8);
    }
    else {
      puStack_a8 = &uStack_508;
      uStack_a0 = 8;
      lStack_b0 = lStack_c0;
      for (uStack_b8 = 0; uStack_b8 < uStack_a0; uStack_b8 = uStack_b8 + 1) {
        uVar2 = *(undefined1 *)(lStack_b0 + uStack_b8);
        lVar9 = (longlong)puStack_a8 + uStack_b8 * 2;
        *(undefined **)(puVar21 + -0x28) = &UNK_18008a07b;
        uStack_5cc = func_0x000180746616(lVar9,&UNK_1807c4227,uVar2);
      }
      bVar1 = *(byte *)(lStack_c0 + 8);
      puStack_5d8 = &UNK_1807c40e4;
      *(undefined **)(puVar21 + -0x28) = &UNK_18008a0c2;
      uStack_5e0 = FUN_180001cb0(SUB84((double)bVar1,0));
      *(undefined **)(puVar21 + -8) = &UNK_18008a0dc;
      lVar9 = FUN_180746640(0x10);
      lVar9 = -lVar9;
      *(undefined **)(puVar21 + lVar9 + -0x28) = &UNK_18008a0f5;
      uVar10 = func_0x000180090170(&UNK_1807c40d5,(longlong)puVar21 + lVar9);
      lVar11 = lStack_e0;
      uVar8 = uStack_5e0;
      *(undefined **)(puVar21 + lVar9 + -0x28) = &UNK_18008a113;
      FUN_180001c38(lVar11,uVar10,uVar8);
      *(undefined **)(puVar21 + lVar9 + -0x28) = &UNK_18008a11f;
      uStack_5e8 = FUN_180001ce4(&uStack_508);
      *(undefined **)(puVar21 + lVar9 + -8) = &UNK_18008a13b;
      lVar11 = FUN_180746640(0x20);
      puVar4 = puStack_5d8;
      lVar11 = -lVar11;
      puVar22 = puVar21 + lVar11 + lVar9;
      *(undefined **)(puVar21 + lVar11 + lVar9 + -0x28) = &UNK_18008a154;
      uVar10 = func_0x000180090170(puVar4,puVar21 + lVar11 + lVar9);
      lVar12 = lStack_e0;
      uVar8 = uStack_5e8;
      *(undefined **)(puVar21 + lVar11 + lVar9 + -0x28) = &UNK_18008a172;
      FUN_180001c38(lVar12,uVar10,uVar8);
    }
    if (*(char *)(lStack_d0 + 5) == '\0') {
      puStack_608 = &UNK_1807c40fa;
      uStack_610 = 0x10;
      *(undefined **)(puVar22 + -8) = &UNK_18008a281;
      lVar9 = FUN_180746640();
      lVar9 = -lVar9;
      *(undefined **)(puVar22 + lVar9 + -0x28) = &UNK_18008a29a;
      uVar8 = func_0x000180090170(&UNK_1807c40f7,(longlong)puVar22 + lVar9);
      *(undefined **)(puVar22 + lVar9 + -0x28) = &UNK_18008a2a2;
      uStack_618 = FUN_180001ce4(uVar8);
      uVar8 = uStack_610;
      *(undefined **)(puVar22 + lVar9 + -8) = &UNK_18008a2bc;
      lVar11 = FUN_180746640(uVar8);
      puVar4 = puStack_608;
      lVar11 = -lVar11;
      *(undefined **)(puVar22 + lVar11 + lVar9 + -0x28) = &UNK_18008a2d5;
      uVar10 = func_0x000180090170(puVar4,puVar22 + lVar11 + lVar9);
      lVar12 = lStack_e0;
      uVar8 = uStack_618;
      *(undefined **)(puVar22 + lVar11 + lVar9 + -0x28) = &UNK_18008a2f3;
      FUN_180001c38(lVar12,uVar10,uVar8);
      puVar23 = puVar22 + lVar11 + lVar9;
    }
    else if (*(char *)(lStack_d0 + 5) == '\x01') {
      puStack_620 = &UNK_1807c40fa;
      uStack_628 = 0x10;
      *(undefined **)(puVar22 + -8) = &UNK_18008a334;
      lVar9 = FUN_180746640();
      lVar9 = -lVar9;
      *(undefined **)(puVar22 + lVar9 + -0x28) = &UNK_18008a34d;
      uVar8 = func_0x000180090170(&UNK_1807c4107,(longlong)puVar22 + lVar9);
      *(undefined **)(puVar22 + lVar9 + -0x28) = &UNK_18008a355;
      uStack_630 = FUN_180001ce4(uVar8);
      uVar8 = uStack_628;
      *(undefined **)(puVar22 + lVar9 + -8) = &UNK_18008a36c;
      lVar11 = FUN_180746640(uVar8);
      puVar4 = puStack_620;
      lVar11 = -lVar11;
      *(undefined **)(puVar22 + lVar11 + lVar9 + -0x28) = &UNK_18008a385;
      uVar10 = func_0x000180090170(puVar4,puVar22 + lVar11 + lVar9);
      lVar12 = lStack_e0;
      uVar8 = uStack_630;
      *(undefined **)(puVar22 + lVar11 + lVar9 + -0x28) = &UNK_18008a3a0;
      FUN_180001c38(lVar12,uVar10,uVar8);
      puVar23 = puVar22 + lVar11 + lVar9;
    }
    else {
      puVar23 = puVar22;
      if (*(char *)(lStack_d0 + 5) == '\x02') {
        puStack_638 = &UNK_1807c40fa;
        uStack_640 = 0x10;
        *(undefined **)(puVar22 + -8) = &UNK_18008a3db;
        lVar9 = FUN_180746640();
        lVar9 = -lVar9;
        *(undefined **)(puVar22 + lVar9 + -0x28) = &UNK_18008a3f4;
        uVar8 = func_0x000180090170(&UNK_1807c410a,(longlong)puVar22 + lVar9);
        *(undefined **)(puVar22 + lVar9 + -0x28) = &UNK_18008a3fc;
        uStack_648 = FUN_180001ce4(uVar8);
        uVar8 = uStack_640;
        *(undefined **)(puVar22 + lVar9 + -8) = &UNK_18008a410;
        lVar11 = FUN_180746640(uVar8);
        puVar4 = puStack_638;
        lVar11 = -lVar11;
        puVar23 = puVar22 + lVar11 + lVar9;
        *(undefined **)(puVar22 + lVar11 + lVar9 + -0x28) = &UNK_18008a426;
        uVar10 = func_0x000180090170(puVar4,puVar22 + lVar11 + lVar9);
        lVar12 = lStack_e0;
        uVar8 = uStack_648;
        *(undefined **)(puVar22 + lVar11 + lVar9 + -0x28) = &UNK_18008a441;
        FUN_180001c38(lVar12,uVar10,uVar8);
      }
    }
    puStack_650 = &UNK_1807c4143;
    uStack_654 = (uint)*(byte *)(lStack_d0 + 0x11);
    uStack_658 = (uint)*(byte *)(lStack_d0 + 0x13);
    uStack_65c = (uint)*(byte *)(lStack_d0 + 0x12);
    uStack_660 = (uint)*(byte *)(lStack_d0 + 0x10);
    *(undefined **)(puVar23 + -8) = &UNK_18008a491;
    lVar9 = FUN_180746640();
    lVar9 = -lVar9;
    *(undefined **)(puVar23 + lVar9 + -0x28) = &UNK_18008a4aa;
    uVar8 = func_0x000180090170(&UNK_1807c408a,(longlong)puVar23 + lVar9);
    *(uint *)(puVar23 + lVar9 + -8) = uStack_658;
    *(uint *)(puVar23 + lVar9 + -0x10) = uStack_65c;
    uVar6 = uStack_654;
    uVar3 = uStack_660;
    puStack_668 = auStack_4e8;
    *(undefined **)(puVar23 + lVar9 + -0x38) = &UNK_18008a4dc;
    uStack_66c = func_0x000180746616(auStack_4e8,uVar8,uVar3,uVar6);
    puVar20 = puStack_668;
    *(undefined **)(puVar23 + lVar9 + -0x28) = &UNK_18008a4ec;
    uStack_678 = FUN_180001ce4(puVar20);
    uStack_680 = 0x20;
    *(undefined **)(puVar23 + lVar9 + -8) = &UNK_18008a509;
    lVar11 = FUN_180746640();
    lVar11 = -lVar11;
    *(undefined **)(puVar23 + lVar11 + lVar9 + -0x28) = &UNK_18008a522;
    uVar10 = func_0x000180090170(&UNK_1807c4114,puVar23 + lVar11 + lVar9);
    lVar12 = lStack_e0;
    uVar8 = uStack_678;
    *(undefined **)(puVar23 + lVar11 + lVar9 + -0x28) = &UNK_18008a53d;
    FUN_180001c38(lVar12,uVar10,uVar8);
    iStack_684 = *(ushort *)(lStack_d0 + 0x26) + 1;
    uStack_688 = (uint)*(ushort *)(lStack_d0 + 0x2e);
    uStack_68c = (uint)*(ushort *)(lStack_d0 + 0x2c);
    uStack_690 = (uint)*(ushort *)(lStack_d0 + 0x2a);
    uStack_694 = (uint)*(ushort *)(lStack_d0 + 0x28);
    uStack_698 = (uint)*(ushort *)(lStack_d0 + 0x24);
    *(undefined **)(puVar23 + lVar11 + lVar9 + -8) = &UNK_18008a585;
    lVar12 = FUN_180746640();
    lVar12 = -lVar12;
    *(undefined **)(puVar23 + lVar12 + lVar11 + lVar9 + -0x28) = &UNK_18008a59e;
    uVar8 = func_0x000180090170(&UNK_1807c4125,puVar23 + lVar12 + lVar11 + lVar9);
    *(uint *)(puVar23 + lVar12 + lVar11 + lVar9 + -8) = uStack_688;
    *(uint *)(puVar23 + lVar12 + lVar11 + lVar9 + -0x10) = uStack_68c;
    *(uint *)(puVar23 + lVar12 + lVar11 + lVar9 + -0x18) = uStack_690;
    *(uint *)(puVar23 + lVar12 + lVar11 + lVar9 + -0x20) = uStack_694;
    puVar20 = puStack_668;
    iVar5 = iStack_684;
    uVar3 = uStack_698;
    *(undefined **)(puVar23 + lVar12 + lVar11 + lVar9 + -0x48) = &UNK_18008a5d9;
    uStack_69c = func_0x000180746616(puVar20,uVar8,uVar3,iVar5);
    puVar20 = puStack_668;
    *(undefined **)(puVar23 + lVar12 + lVar11 + lVar9 + -0x28) = &UNK_18008a5e9;
    uStack_6a8 = FUN_180001ce4(puVar20);
    uVar8 = uStack_680;
    *(undefined **)(puVar23 + lVar12 + lVar11 + lVar9 + -8) = &UNK_18008a5fd;
    lVar13 = FUN_180746640(uVar8);
    puVar4 = puStack_650;
    lVar13 = -lVar13;
    *(undefined **)(puVar23 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) = &UNK_18008a613;
    uVar10 = func_0x000180090170(puVar4,puVar23 + lVar13 + lVar12 + lVar11 + lVar9);
    lVar14 = lStack_e0;
    uVar8 = uStack_6a8;
    *(undefined **)(puVar23 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) = &UNK_18008a62e;
    FUN_180001c38(lVar14,uVar10,uVar8);
    puStack_88 = auStack_4e8;
    lStack_90 = lStack_d0 + 0x14;
    uStack_80 = 0x10;
    for (uStack_98 = 0; uStack_98 < uStack_80; uStack_98 = uStack_98 + 1) {
      uVar2 = *(undefined1 *)(lStack_90 + uStack_98);
      puVar20 = puStack_88 + uStack_98 * 2;
      *(undefined **)(puVar23 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) = &UNK_18008a6b7;
      uStack_6ac = func_0x000180746616(puVar20,&UNK_1807c4227,uVar2);
    }
    puStack_6b8 = &UNK_1807c4167;
    *(undefined **)(puVar23 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) = &UNK_18008a6f3;
    uStack_6c0 = FUN_180001ce4(auStack_4e8);
    uStack_6c8 = 0x10;
    *(undefined **)(puVar23 + lVar13 + lVar12 + lVar11 + lVar9 + -8) = &UNK_18008a70e;
    lVar14 = FUN_180746640();
    lVar14 = -lVar14;
    *(undefined **)(puVar23 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) = &UNK_18008a727;
    uVar10 = func_0x000180090170(&UNK_1807c4154,puVar23 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9)
    ;
    lVar15 = lStack_e0;
    uVar8 = uStack_6c0;
    *(undefined **)(puVar23 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) = &UNK_18008a742;
    FUN_180001c38(lVar15,uVar10,uVar8);
    bVar1 = *(byte *)(lStack_d0 + 0x3c);
    *(undefined **)(puVar23 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) = &UNK_18008a760;
    uStack_6d0 = FUN_180001cb0(SUB84((double)bVar1,0));
    uVar8 = uStack_6c8;
    *(undefined **)(puVar23 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -8) = &UNK_18008a774;
    lVar15 = FUN_180746640(uVar8);
    lVar15 = -lVar15;
    *(undefined **)(puVar23 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) =
         &UNK_18008a78d;
    uVar10 = func_0x000180090170(&UNK_1807c415c,
                                 puVar23 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9);
    lVar16 = lStack_e0;
    uVar8 = uStack_6d0;
    *(undefined **)(puVar23 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) =
         &UNK_18008a7a8;
    FUN_180001c38(lVar16,uVar10,uVar8);
    lVar16 = lStack_d0 + 0x41;
    *(undefined **)(puVar23 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) =
         &UNK_18008a7c3;
    uStack_6d8 = FUN_180001ce4(lVar16);
    uVar8 = uStack_6c8;
    *(undefined **)(puVar23 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -8) =
         &UNK_18008a7d7;
    lVar16 = FUN_180746640(uVar8);
    puVar4 = puStack_6b8;
    lVar16 = -lVar16;
    *(undefined **)(puVar23 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) =
         &UNK_18008a7ed;
    uVar10 = func_0x000180090170(puVar4,puVar23 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + 
                                                  lVar11 + lVar9);
    lVar17 = lStack_e0;
    uVar8 = uStack_6d8;
    *(undefined **)(puVar23 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) =
         &UNK_18008a808;
    FUN_180001c38(lVar17,uVar10,uVar8);
    puStack_68 = auStack_4e8;
    lStack_70 = lStack_d0 + 0x41;
    uStack_60 = 0x80;
    for (uStack_78 = 0; uStack_78 < uStack_60; uStack_78 = uStack_78 + 1) {
      uVar2 = *(undefined1 *)(lStack_70 + uStack_78);
      puVar20 = puStack_68 + uStack_78 * 2;
      *(undefined **)(puVar23 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28)
           = &UNK_18008a891;
      uStack_6dc = func_0x000180746616(puVar20,&UNK_1807c4227,uVar2);
    }
    puStack_6e8 = &UNK_1807c4171;
    *(undefined **)(puVar23 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) =
         &UNK_18008a8cd;
    uStack_6f0 = FUN_180001ce4(auStack_4e8);
    *(undefined **)(puVar23 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -8) =
         &UNK_18008a8e4;
    lVar17 = FUN_180746640(0x10);
    puVar4 = puStack_6e8;
    lVar17 = -lVar17;
    *(undefined **)
     (puVar23 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) =
         &UNK_18008a8fa;
    uVar10 = func_0x000180090170(puVar4,puVar23 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + 
                                                  lVar12 + lVar11 + lVar9);
    lVar18 = lStack_e0;
    uVar8 = uStack_6f0;
    *(undefined **)
     (puVar23 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) =
         &UNK_18008a915;
    FUN_180001c38(lVar18,uVar10,uVar8);
    puStack_48 = auStack_4e8;
    lStack_50 = lStack_d0 + 0xc1;
    uStack_40 = 0x80;
    for (uStack_58 = 0; uStack_58 < uStack_40; uStack_58 = uStack_58 + 1) {
      uVar2 = *(undefined1 *)(lStack_50 + uStack_58);
      puVar20 = puStack_48 + uStack_58 * 2;
      *(undefined **)
       (puVar23 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) =
           &UNK_18008a9a5;
      uStack_6f4 = func_0x000180746616(puVar20,&UNK_1807c4227,uVar2);
    }
    puStack_700 = &UNK_1807c417b;
    *(undefined **)
     (puVar23 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) =
         &UNK_18008a9e1;
    uStack_708 = FUN_180001ce4(auStack_4e8);
    *(undefined **)
     (puVar23 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -8) =
         &UNK_18008a9f8;
    lVar18 = FUN_180746640(0x10);
    puVar4 = puStack_700;
    lVar18 = -lVar18;
    puVar24 = puVar23 + lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + 
                                                  lVar9;
    *(undefined **)
     (puVar23 +
     lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) =
         &UNK_18008aa0e;
    uVar10 = func_0x000180090170(puVar4,puVar23 + lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + 
                                                  lVar13 + lVar12 + lVar11 + lVar9);
    lVar19 = lStack_e0;
    uVar8 = uStack_708;
    *(undefined **)
     (puVar23 +
     lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar12 + lVar11 + lVar9 + -0x28) =
         &UNK_18008aa29;
    FUN_180001c38(lVar19,uVar10,uVar8);
  }
  else if ((iStack_d4 == 4) || (iStack_d4 == 5)) {
    puStack_28 = auStack_4e8;
    lStack_30 = lStack_d0 + 0x14;
    uStack_20 = 0x10;
    for (uStack_38 = 0; uStack_38 < uStack_20; uStack_38 = uStack_38 + 1) {
      apuStack_760[2] = &UNK_18008aad1;
      uStack_70c = func_0x000180746616(puStack_28 + uStack_38 * 2,&UNK_1807c4227,
                                       *(undefined1 *)(lStack_30 + uStack_38));
    }
    puStack_718 = &UNK_1807c4186;
    apuStack_760[2] = &UNK_18008ab0d;
    uStack_720 = FUN_180001ce4(auStack_4e8);
    puStack_730 = &UNK_18008ab24;
    lVar9 = FUN_180746640(0x10);
    puVar4 = puStack_718;
    lVar9 = -lVar9;
    puVar24 = auStack_728 + lVar9;
    *(undefined **)((longlong)apuStack_760 + lVar9 + 0x10) = &UNK_18008ab3a;
    uVar10 = func_0x000180090170(puVar4,auStack_728 + lVar9);
    lVar11 = lStack_e0;
    uVar8 = uStack_720;
    *(undefined **)((longlong)apuStack_760 + lVar9 + 0x10) = &UNK_18008ab55;
    FUN_180001c38(lVar11,uVar10,uVar8);
  }
  lVar9 = lStack_e0;
  *(undefined **)(puVar24 + -0x28) = &UNK_18008ab6e;
  uStack_e8 = func_0x0001800024dc(lVar9);
  lVar9 = lStack_e0;
  if (lStack_e0 != 0) {
    *(undefined **)(puVar24 + -0x28) = &UNK_18008ab97;
    FUN_180001158(lVar9);
  }
  return uStack_e8;
}

