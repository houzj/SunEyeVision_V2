
/* WARNING: Type propagation algorithm not settling */

undefined4 FUN_180086930(undefined8 param_1,undefined2 *param_2)

{
  longlong lVar1;
  undefined *puVar2;
  longlong lVar3;
  int iVar4;
  longlong lVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined8 uVar8;
  longlong lVar9;
  longlong lVar10;
  ulonglong uVar11;
  undefined2 *puVar12;
  longlong lVar13;
  longlong lVar14;
  longlong lVar15;
  longlong lVar16;
  longlong lVar17;
  longlong lVar18;
  undefined1 *puVar19;
  undefined1 *puVar21;
  undefined1 *puVar22;
  undefined1 *puVar23;
  undefined *apuStack_290 [4];
  undefined *puStack_270;
  undefined1 auStack_268 [8];
  undefined *puStack_260;
  undefined *puStack_258;
  undefined *puStack_250;
  undefined8 uStack_248;
  undefined *puStack_240;
  undefined8 uStack_238;
  undefined *puStack_230;
  undefined *puStack_228;
  undefined *puStack_220;
  undefined *puStack_218;
  undefined8 uStack_210;
  undefined *puStack_208;
  undefined *puStack_200;
  undefined *puStack_1f8;
  undefined8 uStack_1f0;
  undefined *puStack_1e8;
  undefined *puStack_1e0;
  undefined *puStack_1d8;
  undefined8 uStack_1d0;
  undefined *puStack_1c8;
  undefined8 uStack_1c0;
  undefined *puStack_1b8;
  undefined *puStack_1b0;
  undefined *puStack_1a8;
  undefined8 uStack_1a0;
  undefined *puStack_198;
  undefined *puStack_190;
  undefined *puStack_188;
  undefined *puStack_180;
  undefined *puStack_178;
  undefined *puStack_170;
  undefined *puStack_168;
  undefined *puStack_160;
  longlong lStack_158;
  longlong lStack_150;
  undefined4 uStack_144;
  undefined8 uStack_140;
  undefined2 *puStack_138;
  int iStack_12c;
  longlong lStack_128;
  char acStack_11a [2];
  longlong lStack_118;
  undefined2 *puStack_110;
  undefined8 uStack_108;
  int iStack_100;
  int iStack_fc;
  longlong lStack_f8;
  longlong lStack_f0;
  undefined2 *puStack_e8;
  undefined8 uStack_e0;
  int iStack_d8;
  int iStack_d4;
  longlong lStack_d0;
  longlong lStack_c8;
  undefined2 *puStack_c0;
  undefined8 uStack_b8;
  int iStack_b0;
  int iStack_ac;
  longlong lStack_a8;
  longlong lStack_a0;
  undefined2 *puStack_98;
  undefined8 uStack_90;
  int iStack_88;
  int iStack_84;
  longlong lStack_80;
  longlong lStack_78;
  undefined2 *puStack_70;
  undefined8 uStack_68;
  int iStack_60;
  int iStack_5c;
  longlong lStack_58;
  longlong lStack_50;
  undefined2 *puStack_48;
  undefined8 uStack_40;
  int iStack_38;
  int iStack_34;
  longlong lStack_30;
  longlong lStack_28;
  undefined2 *puStack_20;
  undefined8 uStack_18;
  int iStack_c;
  undefined1 *puVar20;
  
  uStack_144 = 0xffffffff;
  lStack_150 = 0;
  lStack_158 = 0;
  apuStack_290[0] = &UNK_180086988;
  uStack_140 = param_1;
  puStack_138 = param_2;
  func_0x000180746610(param_2,0,0xbe);
  apuStack_290[0] = &UNK_18008699c;
  lStack_150 = func_0x0001800024d0(uStack_140);
  puVar23 = auStack_268;
  if (lStack_150 == 0) goto code_r0x0001800889a5;
  puStack_160 = &UNK_1807c3f5b;
  puStack_270 = &UNK_1800869d2;
  lVar5 = FUN_180746640();
  puVar2 = puStack_160;
  lVar5 = -lVar5;
  *(undefined **)((longlong)apuStack_290 + lVar5) = &UNK_1800869eb;
  uVar6 = func_0x000180090170(puVar2,auStack_268 + lVar5);
  lVar9 = lStack_150;
  *(undefined **)((longlong)apuStack_290 + lVar5) = &UNK_180086a02;
  lStack_158 = FUN_180001bbc(lVar9,uVar6);
  lVar9 = lVar5 + -0x268;
  puVar23 = auStack_268 + lVar5;
  if (lStack_158 == 0) goto code_r0x0001800889a5;
  puStack_110 = puStack_138 + 2;
  lStack_118 = *(longlong *)(lStack_158 + 0x20);
  uStack_108 = 8;
  for (lStack_128 = 0; lStack_128 != 8; lStack_128 = lStack_128 + 1) {
    for (iStack_12c = 0; iStack_12c != 2; iStack_12c = iStack_12c + 1) {
      if ((*(char *)(lStack_118 + lStack_128 * 2 + (longlong)iStack_12c) < '0') ||
         ('9' < *(char *)(lStack_118 + lStack_128 * 2 + (longlong)iStack_12c))) {
        if ((*(char *)(lStack_118 + lStack_128 * 2 + (longlong)iStack_12c) < 'A') ||
           ('F' < *(char *)(lStack_118 + lStack_128 * 2 + (longlong)iStack_12c))) {
          if ((*(char *)(lStack_118 + lStack_128 * 2 + (longlong)iStack_12c) < 'a') ||
             ('f' < *(char *)(lStack_118 + lStack_128 * 2 + (longlong)iStack_12c))) {
            iStack_100 = -1;
            goto code_r0x000180086cb3;
          }
          acStack_11a[iStack_12c] =
               *(char *)(lStack_118 + lStack_128 * 2 + (longlong)iStack_12c) + -0x57;
        }
        else {
          acStack_11a[iStack_12c] =
               *(char *)(lStack_118 + lStack_128 * 2 + (longlong)iStack_12c) + -0x37;
        }
      }
      else {
        acStack_11a[iStack_12c] =
             *(char *)(lStack_118 + lStack_128 * 2 + (longlong)iStack_12c) + -0x30;
      }
    }
    *(char *)((longlong)puStack_110 + lStack_128) = acStack_11a[0] * '\x10' + acStack_11a[1];
  }
  iStack_100 = 0;
code_r0x000180086cb3:
  puVar23 = auStack_268 + lVar5;
  if (iStack_100 != 0) goto code_r0x0001800889a5;
  puStack_168 = &UNK_1807c3f71;
  *(undefined **)(auStack_268 + lVar5 + -8) = &UNK_180086cdd;
  lVar7 = FUN_180746640();
  puVar2 = puStack_168;
  lVar7 = -lVar7;
  lVar10 = lVar7 + lVar9;
  lVar1 = lVar7 + lVar9;
  *(undefined **)((longlong)apuStack_290 + lVar7 + lVar5) = &UNK_180086cf6;
  uVar6 = func_0x000180090170(puVar2,auStack_268 + lVar7 + lVar5);
  lVar13 = lStack_150;
  *(undefined **)((longlong)apuStack_290 + lVar7 + lVar5) = &UNK_180086d0d;
  lStack_158 = FUN_180001bbc(lVar13,uVar6);
  puVar23 = auStack_268 + lVar7 + lVar5;
  if (lStack_158 == 0) goto code_r0x0001800889a5;
  puStack_170 = &UNK_1807c3f6b;
  *(undefined **)(auStack_268 + lVar7 + lVar5 + -8) = &UNK_180086d40;
  lVar5 = FUN_180746640();
  puVar2 = puStack_170;
  lVar5 = -lVar5;
  *(undefined **)((longlong)apuStack_290 + lVar5 + lVar7 + lVar9 + 0x268) = &UNK_180086d56;
  uVar8 = func_0x000180090170(puVar2,auStack_268 + lVar5 + lVar7 + lVar9 + 0x268);
  uVar6 = *(undefined8 *)(lStack_158 + 0x20);
  *(undefined **)((longlong)apuStack_290 + lVar5 + lVar7 + lVar9 + 0x268) = &UNK_180086d71;
  iVar4 = func_0x0001807466d6(uVar6,uVar8);
  if (iVar4 == 0) {
    *puStack_138 = 0;
    puStack_178 = &UNK_1807c3f68;
    *(undefined **)(auStack_268 + lVar5 + lVar7 + lVar9 + 0x260) = &UNK_180086da1;
    lVar9 = FUN_180746640(&UNK_1807c3f68,0x10);
    puVar2 = puStack_178;
    lVar9 = -lVar9;
    puVar19 = auStack_268 + lVar9 + lVar5 + lVar10 + 0x268;
    puVar20 = auStack_268 + lVar9 + lVar5 + lVar10 + 0x268;
    *(undefined **)((longlong)apuStack_290 + lVar9 + lVar5 + lVar10 + 0x268) = &UNK_180086db7;
    uVar6 = func_0x000180090170(puVar2,auStack_268 + lVar9 + lVar5 + lVar10 + 0x268);
    lVar7 = lStack_150;
    *(undefined **)((longlong)apuStack_290 + lVar9 + lVar5 + lVar10 + 0x268) = &UNK_180086dce;
    lStack_158 = FUN_180001bbc(lVar7,uVar6);
    puVar23 = auStack_268 + lVar9 + lVar5 + lVar10 + 0x268;
    if (lStack_158 == 0) goto code_r0x0001800889a5;
    puStack_e8 = puStack_138 + 6;
    lStack_f0 = *(longlong *)(lStack_158 + 0x20);
    uStack_e0 = 0x10;
    for (lStack_f8 = 0; lStack_f8 != 0x10; lStack_f8 = lStack_f8 + 1) {
      for (iStack_fc = 0; iStack_fc != 2; iStack_fc = iStack_fc + 1) {
        if ((*(char *)(lStack_f0 + lStack_f8 * 2 + (longlong)iStack_fc) < '0') ||
           ('9' < *(char *)(lStack_f0 + lStack_f8 * 2 + (longlong)iStack_fc))) {
          if ((*(char *)(lStack_f0 + lStack_f8 * 2 + (longlong)iStack_fc) < 'A') ||
             ('F' < *(char *)(lStack_f0 + lStack_f8 * 2 + (longlong)iStack_fc))) {
            if ((*(char *)(lStack_f0 + lStack_f8 * 2 + (longlong)iStack_fc) < 'a') ||
               ('f' < *(char *)(lStack_f0 + lStack_f8 * 2 + (longlong)iStack_fc))) {
              iStack_d8 = -1;
              iVar4 = iStack_d8;
              goto joined_r0x000180087a19;
            }
            acStack_11a[iStack_fc] =
                 *(char *)(lStack_f0 + lStack_f8 * 2 + (longlong)iStack_fc) + -0x57;
          }
          else {
            acStack_11a[iStack_fc] =
                 *(char *)(lStack_f0 + lStack_f8 * 2 + (longlong)iStack_fc) + -0x37;
          }
        }
        else {
          acStack_11a[iStack_fc] =
               *(char *)(lStack_f0 + lStack_f8 * 2 + (longlong)iStack_fc) + -0x30;
        }
      }
      *(char *)((longlong)puStack_e8 + lStack_f8) = acStack_11a[0] * '\x10' + acStack_11a[1];
    }
    iStack_d8 = 0;
    iVar4 = iStack_d8;
joined_r0x000180087a19:
    puVar23 = puVar20;
    puVar21 = puVar19;
    if (iVar4 != 0) goto code_r0x0001800889a5;
  }
  else {
    puStack_180 = &UNK_1807c3f83;
    *(undefined **)(auStack_268 + lVar5 + lVar7 + lVar9 + 0x260) = &UNK_1800870ab;
    lVar9 = FUN_180746640();
    puVar2 = puStack_180;
    lVar9 = -lVar9;
    *(undefined **)((longlong)apuStack_290 + lVar9 + lVar5 + lVar1 + 0x268) = &UNK_1800870c1;
    uVar8 = func_0x000180090170(puVar2,auStack_268 + lVar9 + lVar5 + lVar1 + 0x268);
    uVar6 = *(undefined8 *)(lStack_158 + 0x20);
    *(undefined **)((longlong)apuStack_290 + lVar9 + lVar5 + lVar1 + 0x268) = &UNK_1800870dc;
    iVar4 = func_0x0001807466d6(uVar6,uVar8);
    if (iVar4 == 0) {
      *puStack_138 = 1;
      puStack_188 = &UNK_1807c3f68;
      *(undefined **)(auStack_268 + lVar9 + lVar5 + lVar1 + 0x260) = &UNK_18008710c;
      lVar7 = FUN_180746640(&UNK_1807c3f68,0x10);
      puVar2 = puStack_188;
      lVar7 = -lVar7;
      *(undefined **)((longlong)apuStack_290 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
           &UNK_180087122;
      uVar6 = func_0x000180090170(puVar2,auStack_268 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268);
      lVar10 = lStack_150;
      *(undefined **)((longlong)apuStack_290 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
           &UNK_180087139;
      lStack_158 = FUN_180001bbc(lVar10,uVar6);
      puVar23 = auStack_268 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
      if (lStack_158 == 0) goto code_r0x0001800889a5;
      puStack_c0 = puStack_138 + 6;
      lStack_c8 = *(longlong *)(lStack_158 + 0x20);
      uStack_b8 = 0x10;
      for (lStack_d0 = 0; lStack_d0 != 0x10; lStack_d0 = lStack_d0 + 1) {
        for (iStack_d4 = 0; iStack_d4 != 2; iStack_d4 = iStack_d4 + 1) {
          if ((*(char *)(lStack_c8 + lStack_d0 * 2 + (longlong)iStack_d4) < '0') ||
             ('9' < *(char *)(lStack_c8 + lStack_d0 * 2 + (longlong)iStack_d4))) {
            if ((*(char *)(lStack_c8 + lStack_d0 * 2 + (longlong)iStack_d4) < 'A') ||
               ('F' < *(char *)(lStack_c8 + lStack_d0 * 2 + (longlong)iStack_d4))) {
              if ((*(char *)(lStack_c8 + lStack_d0 * 2 + (longlong)iStack_d4) < 'a') ||
                 ('f' < *(char *)(lStack_c8 + lStack_d0 * 2 + (longlong)iStack_d4))) {
                iStack_b0 = -1;
                goto code_r0x0001800873ea;
              }
              acStack_11a[iStack_d4] =
                   *(char *)(lStack_c8 + lStack_d0 * 2 + (longlong)iStack_d4) + -0x57;
            }
            else {
              acStack_11a[iStack_d4] =
                   *(char *)(lStack_c8 + lStack_d0 * 2 + (longlong)iStack_d4) + -0x37;
            }
          }
          else {
            acStack_11a[iStack_d4] =
                 *(char *)(lStack_c8 + lStack_d0 * 2 + (longlong)iStack_d4) + -0x30;
          }
        }
        *(char *)((longlong)puStack_c0 + lStack_d0) = acStack_11a[0] * '\x10' + acStack_11a[1];
      }
      iStack_b0 = 0;
code_r0x0001800873ea:
      puVar23 = auStack_268 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
      if (iStack_b0 != 0) goto code_r0x0001800889a5;
      puStack_190 = &UNK_1807c3f8a;
      *(undefined **)(auStack_268 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260) = &UNK_180087411;
      lVar10 = FUN_180746640();
      puVar2 = puStack_190;
      lVar10 = -lVar10;
      *(undefined **)((longlong)apuStack_290 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
           &UNK_180087427;
      uVar6 = func_0x000180090170(puVar2,auStack_268 +
                                         lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268);
      lVar13 = lStack_150;
      *(undefined **)((longlong)apuStack_290 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
           &UNK_18008743e;
      lStack_158 = FUN_180001bbc(lVar13,uVar6);
      puVar23 = auStack_268 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
      if (lStack_158 == 0) goto code_r0x0001800889a5;
      uVar6 = *(undefined8 *)(lStack_158 + 0x20);
      *(undefined **)((longlong)apuStack_290 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
           &UNK_180087470;
      uVar11 = func_0x00018074668e(uVar6);
      puVar23 = auStack_268 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
      if (0x3f < uVar11) goto code_r0x0001800889a5;
      uVar6 = *(undefined8 *)(lStack_158 + 0x20);
      puVar12 = puStack_138 + 0xe;
      puStack_198 = &UNK_1807c3f8d;
      *(undefined **)((longlong)apuStack_290 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
           &UNK_1800874b0;
      uStack_1a0 = func_0x0001807466a6(puVar12,uVar6);
      *(undefined **)(auStack_268 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260) = &UNK_1800874c9
      ;
      lVar13 = FUN_180746640(0x10);
      puVar2 = puStack_198;
      lVar13 = -lVar13;
      *(undefined **)
       ((longlong)apuStack_290 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
           &UNK_1800874df;
      uVar6 = func_0x000180090170(puVar2,auStack_268 +
                                         lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268);
      lVar14 = lStack_150;
      *(undefined **)
       ((longlong)apuStack_290 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
           &UNK_1800874f6;
      lStack_158 = FUN_180001bbc(lVar14,uVar6);
      if (lStack_158 == 0) {
        lStack_158 = 0;
        puVar23 = auStack_268 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
        goto code_r0x0001800889a5;
      }
      puStack_138[0x2e] = (short)(int)*(double *)(lStack_158 + 0x30);
      puVar21 = auStack_268 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
    }
    else {
      puStack_1a8 = &UNK_1807c3f92;
      *(undefined **)(auStack_268 + lVar9 + lVar5 + lVar1 + 0x260) = &UNK_180087548;
      lVar7 = FUN_180746640();
      puVar2 = puStack_1a8;
      lVar7 = -lVar7;
      *(undefined **)((longlong)apuStack_290 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
           &UNK_18008755e;
      uVar8 = func_0x000180090170(puVar2,auStack_268 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268);
      uVar6 = *(undefined8 *)(lStack_158 + 0x20);
      *(undefined **)((longlong)apuStack_290 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
           &UNK_180087579;
      iVar4 = func_0x0001807466d6(uVar6,uVar8);
      if (iVar4 == 0) {
        *puStack_138 = 2;
        puStack_1b0 = &UNK_1807c3f9f;
        *(undefined **)(auStack_268 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260) = &UNK_1800875a9;
        lVar10 = FUN_180746640(&UNK_1807c3f9f,0x10);
        puVar2 = puStack_1b0;
        lVar10 = -lVar10;
        *(undefined **)((longlong)apuStack_290 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
             &UNK_1800875bf;
        uVar6 = func_0x000180090170(puVar2,auStack_268 +
                                           lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268);
        lVar13 = lStack_150;
        *(undefined **)((longlong)apuStack_290 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
             &UNK_1800875d6;
        lStack_158 = FUN_180001bbc(lVar13,uVar6);
        puVar23 = auStack_268 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
        if (lStack_158 == 0) goto code_r0x0001800889a5;
        uVar6 = *(undefined8 *)(lStack_158 + 0x20);
        *(undefined **)((longlong)apuStack_290 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
             &UNK_180087603;
        uVar11 = func_0x00018074668e(uVar6);
        puVar23 = auStack_268 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
        if (0x2f < uVar11) goto code_r0x0001800889a5;
        uVar6 = *(undefined8 *)(lStack_158 + 0x20);
        puVar12 = puStack_138 + 0x3f;
        puStack_1b8 = &UNK_1807c3f98;
        *(undefined **)((longlong)apuStack_290 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
             &UNK_180087643;
        uStack_1c0 = func_0x0001807466a6(puVar12,uVar6);
        *(undefined **)(auStack_268 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260) =
             &UNK_18008765c;
        lVar13 = FUN_180746640(0x10);
        puVar2 = puStack_1b8;
        lVar13 = -lVar13;
        *(undefined **)
         ((longlong)apuStack_290 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
             &UNK_180087672;
        uVar6 = func_0x000180090170(puVar2,auStack_268 +
                                           lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268);
        lVar14 = lStack_150;
        *(undefined **)
         ((longlong)apuStack_290 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
             &UNK_180087689;
        lStack_158 = FUN_180001bbc(lVar14,uVar6);
        puVar23 = auStack_268 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
        if ((lStack_158 == 0) ||
           (puVar23 = auStack_268 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268,
           *(longlong *)(lStack_158 + 0x20) == 0)) goto code_r0x0001800889a5;
        uVar6 = *(undefined8 *)(lStack_158 + 0x20);
        *(undefined **)
         ((longlong)apuStack_290 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
             &UNK_1800876c8;
        uVar11 = func_0x00018074668e(uVar6);
        puVar23 = auStack_268 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
        if (100 < uVar11) goto code_r0x0001800889a5;
        uVar6 = *(undefined8 *)(lStack_158 + 0x20);
        puVar12 = puStack_138 + 6;
        puStack_1c8 = &UNK_1807c3fac;
        *(undefined **)
         ((longlong)apuStack_290 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
             &UNK_180087708;
        uStack_1d0 = func_0x0001807466a6(puVar12,uVar6);
        *(undefined **)(auStack_268 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260) =
             &UNK_180087721;
        lVar14 = FUN_180746640(0x10);
        puVar2 = puStack_1c8;
        lVar14 = -lVar14;
        uVar6 = lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
        puVar20 = auStack_268 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
        *(undefined **)
         ((longlong)apuStack_290 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U
         ) = &UNK_180087737;
        uVar8 = func_0x000180090170(puVar2,auStack_268 +
                                           lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1
                                           + 0x268);
        lVar15 = lStack_150;
        *(undefined **)
         ((longlong)apuStack_290 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U
         ) = &UNK_18008774e;
        lStack_158 = FUN_180001bbc(lVar15,uVar8);
        puVar21 = (undefined1 *)
                  ((longlong)auStack_268 +
                  lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U);
        if ((lStack_158 != 0) &&
           (puVar21 = (undefined1 *)
                      ((longlong)auStack_268 +
                      lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U),
           *(longlong *)(lStack_158 + 0x20) != 0)) {
          puStack_98 = puStack_138 + 0x57;
          lStack_a0 = *(longlong *)(lStack_158 + 0x20);
          uStack_90 = 0x10;
          for (lStack_a8 = 0; lStack_a8 != 0x10; lStack_a8 = lStack_a8 + 1) {
            for (iStack_ac = 0; iStack_ac != 2; iStack_ac = iStack_ac + 1) {
              if ((*(char *)(lStack_a0 + lStack_a8 * 2 + (longlong)iStack_ac) < '0') ||
                 ('9' < *(char *)(lStack_a0 + lStack_a8 * 2 + (longlong)iStack_ac))) {
                if ((*(char *)(lStack_a0 + lStack_a8 * 2 + (longlong)iStack_ac) < 'A') ||
                   ('F' < *(char *)(lStack_a0 + lStack_a8 * 2 + (longlong)iStack_ac))) {
                  if ((*(char *)(lStack_a0 + lStack_a8 * 2 + (longlong)iStack_ac) < 'a') ||
                     ('f' < *(char *)(lStack_a0 + lStack_a8 * 2 + (longlong)iStack_ac))) {
                    iStack_88 = -1;
                    puVar19 = (undefined1 *)((longlong)auStack_268 + uVar6);
                    iVar4 = iStack_88;
                    goto joined_r0x000180087a19;
                  }
                  acStack_11a[iStack_ac] =
                       *(char *)(lStack_a0 + lStack_a8 * 2 + (longlong)iStack_ac) + -0x57;
                }
                else {
                  acStack_11a[iStack_ac] =
                       *(char *)(lStack_a0 + lStack_a8 * 2 + (longlong)iStack_ac) + -0x37;
                }
              }
              else {
                acStack_11a[iStack_ac] =
                     *(char *)(lStack_a0 + lStack_a8 * 2 + (longlong)iStack_ac) + -0x30;
              }
            }
            *(char *)((longlong)puStack_98 + lStack_a8) = acStack_11a[0] * '\x10' + acStack_11a[1];
          }
          iStack_88 = 0;
          puVar19 = (undefined1 *)((longlong)auStack_268 + uVar6);
          iVar4 = iStack_88;
          goto joined_r0x000180087a19;
        }
      }
      else {
        puStack_1d8 = &UNK_1807c3fb6;
        *(undefined **)(auStack_268 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260) = &UNK_180087a43;
        lVar10 = FUN_180746640();
        puVar2 = puStack_1d8;
        lVar10 = -lVar10;
        *(undefined **)((longlong)apuStack_290 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
             &UNK_180087a59;
        uVar8 = func_0x000180090170(puVar2,auStack_268 +
                                           lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268);
        uVar6 = *(undefined8 *)(lStack_158 + 0x20);
        *(undefined **)((longlong)apuStack_290 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
             &UNK_180087a74;
        iVar4 = func_0x0001807466d6(uVar6,uVar8);
        if (iVar4 == 0) {
          *puStack_138 = 3;
          puStack_1e0 = &UNK_1807c3f9f;
          *(undefined **)(auStack_268 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260) =
               &UNK_180087aa4;
          lVar13 = FUN_180746640(&UNK_1807c3f9f,0x10);
          puVar2 = puStack_1e0;
          lVar13 = -lVar13;
          *(undefined **)
           ((longlong)apuStack_290 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
               &UNK_180087aba;
          uVar6 = func_0x000180090170(puVar2,auStack_268 +
                                             lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268
                                     );
          lVar14 = lStack_150;
          *(undefined **)
           ((longlong)apuStack_290 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
               &UNK_180087ad1;
          lStack_158 = FUN_180001bbc(lVar14,uVar6);
          puVar23 = auStack_268 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
          if (lStack_158 == 0) goto code_r0x0001800889a5;
          uVar6 = *(undefined8 *)(lStack_158 + 0x20);
          *(undefined **)
           ((longlong)apuStack_290 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
               &UNK_180087afe;
          uVar11 = func_0x00018074668e(uVar6);
          puVar23 = auStack_268 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
          if (0x2f < uVar11) goto code_r0x0001800889a5;
          uVar6 = *(undefined8 *)(lStack_158 + 0x20);
          puVar12 = puStack_138 + 0x3f;
          puStack_1e8 = &UNK_1807c3fac;
          *(undefined **)
           ((longlong)apuStack_290 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
               &UNK_180087b3e;
          uStack_1f0 = func_0x0001807466a6(puVar12,uVar6);
          *(undefined **)(auStack_268 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260) =
               &UNK_180087b57;
          lVar14 = FUN_180746640(0x10);
          puVar2 = puStack_1e8;
          lVar14 = -lVar14;
          uVar6 = lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
          puVar19 = (undefined1 *)((longlong)auStack_268 + uVar6);
          puVar20 = auStack_268 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
          *(undefined **)
           ((longlong)apuStack_290 +
           lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) = &UNK_180087b6d;
          uVar8 = func_0x000180090170(puVar2,auStack_268 +
                                             lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + 
                                                  lVar1 + 0x268);
          lVar15 = lStack_150;
          *(undefined **)
           ((longlong)apuStack_290 +
           lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) = &UNK_180087b84;
          lStack_158 = FUN_180001bbc(lVar15,uVar8);
          puVar21 = (undefined1 *)
                    ((longlong)auStack_268 +
                    lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U);
          if ((lStack_158 != 0) &&
             (puVar21 = (undefined1 *)
                        ((longlong)auStack_268 +
                        lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U),
             *(longlong *)(lStack_158 + 0x20) != 0)) {
            puStack_70 = puStack_138 + 0x57;
            lStack_78 = *(longlong *)(lStack_158 + 0x20);
            uStack_68 = 0x10;
            for (lStack_80 = 0; lStack_80 != 0x10; lStack_80 = lStack_80 + 1) {
              for (iStack_84 = 0; iStack_84 != 2; iStack_84 = iStack_84 + 1) {
                if ((*(char *)(lStack_78 + lStack_80 * 2 + (longlong)iStack_84) < '0') ||
                   ('9' < *(char *)(lStack_78 + lStack_80 * 2 + (longlong)iStack_84))) {
                  if ((*(char *)(lStack_78 + lStack_80 * 2 + (longlong)iStack_84) < 'A') ||
                     ('F' < *(char *)(lStack_78 + lStack_80 * 2 + (longlong)iStack_84))) {
                    if ((*(char *)(lStack_78 + lStack_80 * 2 + (longlong)iStack_84) < 'a') ||
                       ('f' < *(char *)(lStack_78 + lStack_80 * 2 + (longlong)iStack_84))) {
                      iStack_60 = -1;
                      puVar19 = (undefined1 *)((longlong)auStack_268 + uVar6);
                      iVar4 = iStack_60;
                      goto joined_r0x000180087a19;
                    }
                    acStack_11a[iStack_84] =
                         *(char *)(lStack_78 + lStack_80 * 2 + (longlong)iStack_84) + -0x57;
                  }
                  else {
                    acStack_11a[iStack_84] =
                         *(char *)(lStack_78 + lStack_80 * 2 + (longlong)iStack_84) + -0x37;
                  }
                }
                else {
                  acStack_11a[iStack_84] =
                       *(char *)(lStack_78 + lStack_80 * 2 + (longlong)iStack_84) + -0x30;
                }
              }
              *(char *)((longlong)puStack_70 + lStack_80) = acStack_11a[0] * '\x10' + acStack_11a[1]
              ;
            }
            iStack_60 = 0;
            iVar4 = iStack_60;
            goto joined_r0x000180087a19;
          }
        }
        else {
          puStack_1f8 = &UNK_1807c3fd1;
          *(undefined **)(auStack_268 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260) =
               &UNK_180087e79;
          lVar13 = FUN_180746640();
          puVar2 = puStack_1f8;
          lVar13 = -lVar13;
          *(undefined **)
           ((longlong)apuStack_290 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
               &UNK_180087e8f;
          uVar8 = func_0x000180090170(puVar2,auStack_268 +
                                             lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268
                                     );
          uVar6 = *(undefined8 *)(lStack_158 + 0x20);
          *(undefined **)
           ((longlong)apuStack_290 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268) =
               &UNK_180087eaa;
          iVar4 = func_0x0001807466d6(uVar6,uVar8);
          if (iVar4 == 0) {
            *puStack_138 = 4;
            puStack_200 = &UNK_1807c3fac;
            *(undefined **)(auStack_268 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260) =
                 &UNK_180087eda;
            lVar14 = FUN_180746640(&UNK_1807c3fac,0x10);
            puVar2 = puStack_200;
            lVar14 = -lVar14;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) = &UNK_180087ef0;
            uVar6 = func_0x000180090170(puVar2,auStack_268 +
                                               lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + 
                                                  lVar1 + 0x268);
            lVar15 = lStack_150;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) = &UNK_180087f07;
            lStack_158 = FUN_180001bbc(lVar15,uVar6);
            puVar23 = (undefined1 *)
                      ((longlong)auStack_268 +
                      lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U);
            if (lStack_158 == 0) goto code_r0x0001800889a5;
            uVar6 = *(undefined8 *)(lStack_158 + 0x20);
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) = &UNK_180087f34;
            uVar11 = func_0x00018074668e(uVar6);
            puVar23 = (undefined1 *)
                      ((longlong)auStack_268 +
                      lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U);
            if (uVar11 < 0x20) goto code_r0x0001800889a5;
            puStack_48 = puStack_138 + 6;
            lStack_50 = *(longlong *)(lStack_158 + 0x20);
            uStack_40 = 0x10;
            for (lStack_58 = 0; lStack_58 != 0x10; lStack_58 = lStack_58 + 1) {
              for (iStack_5c = 0; iStack_5c != 2; iStack_5c = iStack_5c + 1) {
                if ((*(char *)(lStack_50 + lStack_58 * 2 + (longlong)iStack_5c) < '0') ||
                   ('9' < *(char *)(lStack_50 + lStack_58 * 2 + (longlong)iStack_5c))) {
                  if ((*(char *)(lStack_50 + lStack_58 * 2 + (longlong)iStack_5c) < 'A') ||
                     ('F' < *(char *)(lStack_50 + lStack_58 * 2 + (longlong)iStack_5c))) {
                    if ((*(char *)(lStack_50 + lStack_58 * 2 + (longlong)iStack_5c) < 'a') ||
                       ('f' < *(char *)(lStack_50 + lStack_58 * 2 + (longlong)iStack_5c))) {
                      iStack_38 = -1;
                      goto code_r0x0001800881da;
                    }
                    acStack_11a[iStack_5c] =
                         *(char *)(lStack_50 + lStack_58 * 2 + (longlong)iStack_5c) + -0x57;
                  }
                  else {
                    acStack_11a[iStack_5c] =
                         *(char *)(lStack_50 + lStack_58 * 2 + (longlong)iStack_5c) + -0x37;
                  }
                }
                else {
                  acStack_11a[iStack_5c] =
                       *(char *)(lStack_50 + lStack_58 * 2 + (longlong)iStack_5c) + -0x30;
                }
              }
              *(char *)((longlong)puStack_48 + lStack_58) = acStack_11a[0] * '\x10' + acStack_11a[1]
              ;
            }
            iStack_38 = 0;
code_r0x0001800881da:
            puVar23 = auStack_268 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268
            ;
            if (iStack_38 != 0) goto code_r0x0001800889a5;
            puStack_208 = &UNK_1807c3fc4;
            *(undefined **)
             (auStack_268 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260) =
                 &UNK_180088201;
            lVar15 = FUN_180746640();
            puVar2 = puStack_208;
            lVar15 = -lVar15;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) =
                 &UNK_180088217;
            uVar6 = func_0x000180090170(puVar2,(longlong)auStack_268 +
                                               lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + 
                                                  lVar5 + lVar1 + 0x268U);
            lVar16 = lStack_150;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) =
                 &UNK_18008822e;
            lStack_158 = FUN_180001bbc(lVar16,uVar6);
            puVar23 = auStack_268 +
                      lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
            if ((lStack_158 == 0) ||
               (puVar23 = auStack_268 +
                          lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268,
               *(longlong *)(lStack_158 + 0x20) == 0)) goto code_r0x0001800889a5;
            uVar6 = *(undefined8 *)(lStack_158 + 0x20);
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) =
                 &UNK_18008826d;
            uVar11 = func_0x00018074668e(uVar6);
            puVar23 = auStack_268 +
                      lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
            if (0x40 < uVar11) goto code_r0x0001800889a5;
            uVar6 = *(undefined8 *)(lStack_158 + 0x20);
            puVar12 = puStack_138 + 0x3f;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) =
                 &UNK_1800882a6;
            uStack_210 = func_0x0001807466a6(puVar12,uVar6);
            puVar21 = (undefined1 *)
                      ((longlong)auStack_268 +
                      lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U);
          }
          else {
            puStack_218 = &UNK_1807c3fd7;
            *(undefined **)(auStack_268 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260) =
                 &UNK_1800882c8;
            lVar14 = FUN_180746640();
            puVar2 = puStack_218;
            lVar14 = -lVar14;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) = &UNK_1800882de;
            uVar8 = func_0x000180090170(puVar2,auStack_268 +
                                               lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + 
                                                  lVar1 + 0x268);
            uVar6 = *(undefined8 *)(lStack_158 + 0x20);
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) = &UNK_1800882f9;
            iVar4 = func_0x0001807466d6(uVar6,uVar8);
            puVar23 = auStack_268 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268
            ;
            if (iVar4 != 0) goto code_r0x0001800889a5;
            *puStack_138 = 5;
            puStack_220 = &UNK_1807c3fac;
            *(undefined **)
             (auStack_268 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260) =
                 &UNK_180088329;
            lVar15 = FUN_180746640(&UNK_1807c3fac,0x10);
            puVar2 = puStack_220;
            lVar15 = -lVar15;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) =
                 &UNK_18008833f;
            uVar6 = func_0x000180090170(puVar2,(longlong)auStack_268 +
                                               lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + 
                                                  lVar5 + lVar1 + 0x268U);
            lVar16 = lStack_150;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) =
                 &UNK_180088356;
            lStack_158 = FUN_180001bbc(lVar16,uVar6);
            puVar23 = auStack_268 +
                      lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
            if (lStack_158 == 0) goto code_r0x0001800889a5;
            uVar6 = *(undefined8 *)(lStack_158 + 0x20);
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) =
                 &UNK_180088383;
            uVar11 = func_0x00018074668e(uVar6);
            puVar23 = auStack_268 +
                      lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268;
            if (uVar11 < 0x20) goto code_r0x0001800889a5;
            puStack_20 = puStack_138 + 6;
            lStack_28 = *(longlong *)(lStack_158 + 0x20);
            uStack_18 = 0x10;
            for (lStack_30 = 0; lStack_30 != 0x10; lStack_30 = lStack_30 + 1) {
              for (iStack_34 = 0; iStack_34 != 2; iStack_34 = iStack_34 + 1) {
                if ((*(char *)(lStack_28 + lStack_30 * 2 + (longlong)iStack_34) < '0') ||
                   ('9' < *(char *)(lStack_28 + lStack_30 * 2 + (longlong)iStack_34))) {
                  if ((*(char *)(lStack_28 + lStack_30 * 2 + (longlong)iStack_34) < 'A') ||
                     ('F' < *(char *)(lStack_28 + lStack_30 * 2 + (longlong)iStack_34))) {
                    if ((*(char *)(lStack_28 + lStack_30 * 2 + (longlong)iStack_34) < 'a') ||
                       ('f' < *(char *)(lStack_28 + lStack_30 * 2 + (longlong)iStack_34))) {
                      iStack_c = -1;
                      goto code_r0x000180088629;
                    }
                    acStack_11a[iStack_34] =
                         *(char *)(lStack_28 + lStack_30 * 2 + (longlong)iStack_34) + -0x57;
                  }
                  else {
                    acStack_11a[iStack_34] =
                         *(char *)(lStack_28 + lStack_30 * 2 + (longlong)iStack_34) + -0x37;
                  }
                }
                else {
                  acStack_11a[iStack_34] =
                       *(char *)(lStack_28 + lStack_30 * 2 + (longlong)iStack_34) + -0x30;
                }
              }
              *(char *)((longlong)puStack_20 + lStack_30) = acStack_11a[0] * '\x10' + acStack_11a[1]
              ;
            }
            iStack_c = 0;
code_r0x000180088629:
            puVar23 = (undefined1 *)
                      ((longlong)auStack_268 +
                      lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U);
            if (iStack_c != 0) goto code_r0x0001800889a5;
            puStack_228 = &UNK_1807c3fc4;
            *(undefined **)
             ((longlong)auStack_268 +
             lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260U) =
                 &UNK_180088650;
            lVar16 = FUN_180746640();
            puVar2 = puStack_228;
            lVar16 = -lVar16;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) =
                 &UNK_180088666;
            uVar6 = func_0x000180090170(puVar2,(longlong)auStack_268 +
                                               lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + 
                                                  lVar9 + lVar5 + lVar1 + 0x268U);
            lVar17 = lStack_150;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) =
                 &UNK_18008867d;
            lStack_158 = FUN_180001bbc(lVar17,uVar6);
            puVar23 = auStack_268 +
                      lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 +
                      0x268;
            if ((lStack_158 == 0) ||
               (puVar23 = auStack_268 +
                          lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1
                          + 0x268, *(longlong *)(lStack_158 + 0x20) == 0))
            goto code_r0x0001800889a5;
            uVar6 = *(undefined8 *)(lStack_158 + 0x20);
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) =
                 &UNK_1800886bc;
            uVar11 = func_0x00018074668e(uVar6);
            puVar23 = auStack_268 +
                      lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 +
                      0x268;
            if (0x40 < uVar11) goto code_r0x0001800889a5;
            uVar6 = *(undefined8 *)(lStack_158 + 0x20);
            puVar12 = puStack_138 + 0x3f;
            puStack_230 = &UNK_1807c3f8a;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x268U) =
                 &UNK_1800886fc;
            uStack_238 = func_0x0001807466a6(puVar12,uVar6);
            *(undefined **)
             (auStack_268 +
             lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 + 0x260) =
                 &UNK_180088715;
            lVar17 = FUN_180746640(0x10);
            puVar2 = puStack_230;
            lVar17 = -lVar17;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 +
             0x268U) = &UNK_18008872b;
            uVar6 = func_0x000180090170(puVar2,(longlong)auStack_268 +
                                               lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar10 +
                                                                                            lVar7 + 
                                                  lVar9 + lVar5 + lVar1 + 0x268U);
            lVar18 = lStack_150;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 +
             0x268U) = &UNK_180088742;
            lStack_158 = FUN_180001bbc(lVar18,uVar6);
            puVar23 = auStack_268 +
                      lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + 
                                                  lVar1 + 0x268;
            if (lStack_158 == 0) goto code_r0x0001800889a5;
            uVar6 = *(undefined8 *)(lStack_158 + 0x20);
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 +
             0x268U) = &UNK_180088774;
            uVar11 = func_0x00018074668e(uVar6);
            puVar23 = auStack_268 +
                      lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + 
                                                  lVar1 + 0x268;
            if (0x3f < uVar11) goto code_r0x0001800889a5;
            uVar6 = *(undefined8 *)(lStack_158 + 0x20);
            puVar12 = puStack_138 + 0xe;
            puStack_240 = &UNK_1807c3f8d;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 +
             0x268U) = &UNK_1800887b4;
            uStack_248 = func_0x0001807466a6(puVar12,uVar6);
            *(undefined **)
             (auStack_268 +
             lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + lVar1 +
             0x260) = &UNK_1800887cd;
            lVar18 = FUN_180746640(0x10);
            puVar2 = puStack_240;
            lVar18 = -lVar18;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + 
                                                  lVar1 + 0x268U) = &UNK_1800887e3;
            uVar6 = func_0x000180090170(puVar2,(longlong)auStack_268 +
                                               lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 +
                                                                                            lVar10 +
                                                                                            lVar7 + 
                                                  lVar9 + lVar5 + lVar1 + 0x268U);
            lVar3 = lStack_150;
            *(undefined **)
             ((longlong)apuStack_290 +
             lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 + lVar5 + 
                                                  lVar1 + 0x268U) = &UNK_1800887fa;
            lStack_158 = FUN_180001bbc(lVar3,uVar6);
            if (lStack_158 == 0) {
              lStack_158 = 0;
              puVar23 = auStack_268 +
                        lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9
                                                                                               + 
                                                  lVar5 + lVar1 + 0x268;
              goto code_r0x0001800889a5;
            }
            puStack_138[0x2e] = (short)(int)*(double *)(lStack_158 + 0x30);
            puVar21 = auStack_268 +
                      lVar18 + lVar17 + lVar16 + lVar15 + lVar14 + lVar13 + lVar10 + lVar7 + lVar9 +
                                                                                             lVar5 +
                                                                                             lVar1 +
                      0x268;
          }
        }
      }
    }
  }
  puStack_250 = &UNK_1807c3f80;
  *(undefined **)(puVar21 + -8) = &UNK_18008886a;
  lVar5 = FUN_180746640();
  puVar2 = puStack_250;
  lVar5 = -lVar5;
  *(undefined **)(puVar21 + lVar5 + -0x28) = &UNK_180088880;
  uVar6 = func_0x000180090170(puVar2,(longlong)puVar21 + lVar5);
  lVar9 = lStack_150;
  *(undefined **)(puVar21 + lVar5 + -0x28) = &UNK_180088897;
  lStack_158 = FUN_180001bbc(lVar9,uVar6);
  puVar23 = puVar21 + lVar5;
  if ((lStack_158 != 0) && (puVar23 = puVar21 + lVar5, *(longlong *)(lStack_158 + 0x20) != 0)) {
    puStack_258 = &UNK_1807c3f50;
    *(undefined **)(puVar21 + lVar5 + -8) = &UNK_1800888dc;
    lVar9 = FUN_180746640();
    puVar2 = puStack_258;
    lVar9 = -lVar9;
    puVar22 = puVar21 + lVar9 + lVar5;
    *(undefined **)(puVar21 + lVar9 + lVar5 + -0x28) = &UNK_1800888f2;
    uVar8 = func_0x000180090170(puVar2,puVar21 + lVar9 + lVar5);
    uVar6 = *(undefined8 *)(lStack_158 + 0x20);
    *(undefined **)(puVar21 + lVar9 + lVar5 + -0x28) = &UNK_18008890d;
    iVar4 = func_0x0001807466d6(uVar6,uVar8);
    if (iVar4 == 0) {
      puStack_138[1] = 1;
    }
    else {
      puStack_260 = &UNK_1807c3f57;
      *(undefined **)(puVar21 + lVar9 + lVar5 + -8) = &UNK_180088941;
      lVar7 = FUN_180746640();
      puVar2 = puStack_260;
      lVar7 = -lVar7;
      puVar22 = puVar21 + lVar7 + lVar9 + lVar5;
      puVar23 = puVar21 + lVar7 + lVar9 + lVar5;
      *(undefined **)(puVar21 + lVar7 + lVar9 + lVar5 + -0x28) = &UNK_180088957;
      uVar8 = func_0x000180090170(puVar2,puVar21 + lVar7 + lVar9 + lVar5);
      uVar6 = *(undefined8 *)(lStack_158 + 0x20);
      *(undefined **)(puVar21 + lVar7 + lVar9 + lVar5 + -0x28) = &UNK_180088972;
      iVar4 = func_0x0001807466d6(uVar6,uVar8);
      if (iVar4 != 0) goto code_r0x0001800889a5;
      puStack_138[1] = 3;
    }
    uStack_144 = 0;
    puVar23 = puVar22;
  }
code_r0x0001800889a5:
  lVar5 = lStack_150;
  if (lStack_150 != 0) {
    *(undefined **)(puVar23 + -0x28) = &UNK_1800889c3;
    FUN_180001158(lVar5);
  }
  return uStack_144;
}

