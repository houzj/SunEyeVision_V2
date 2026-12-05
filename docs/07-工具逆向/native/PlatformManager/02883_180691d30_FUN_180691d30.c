
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180691d30(undefined8 param_1,undefined8 *param_2,longlong *param_3,undefined4 param_4,
                  undefined8 param_5)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined4 *puVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  undefined8 uVar10;
  undefined **ppuVar11;
  uint uVar12;
  longlong *plVar13;
  undefined8 *puVar14;
  uint uVar15;
  undefined **ppuVar16;
  longlong *plVar17;
  uint uVar18;
  undefined8 *puVar19;
  undefined1 auStack_2a8 [32];
  undefined4 uStack_288;
  undefined *puStack_280;
  undefined *puStack_278;
  ulonglong uStack_270;
  undefined8 uStack_268;
  ulonglong uStack_260;
  undefined8 uStack_258;
  ulonglong uStack_250;
  longlong lStack_248;
  undefined8 uStack_240;
  char *pcStack_238;
  undefined1 *puStack_230;
  longlong lStack_228;
  undefined8 uStack_220;
  undefined8 uStack_218;
  longlong *plStack_210;
  undefined *puStack_208;
  undefined4 uStack_200;
  undefined *puStack_1f8;
  undefined4 uStack_1f0;
  undefined *puStack_1e8;
  undefined4 uStack_1e0;
  undefined *puStack_1d8;
  undefined4 uStack_1d0;
  undefined *puStack_1c8;
  undefined4 uStack_1c0;
  undefined *puStack_1b8;
  undefined4 uStack_1b0;
  undefined *puStack_1a8;
  undefined4 uStack_1a0;
  undefined *puStack_198;
  undefined4 uStack_190;
  undefined *puStack_188;
  undefined4 uStack_180;
  undefined *puStack_178;
  undefined4 uStack_170;
  undefined *puStack_168;
  undefined4 uStack_160;
  longlong *plStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  ulonglong uStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  ulonglong uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  ulonglong uStack_e0;
  undefined8 *puStack_d8;
  undefined8 *puStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined4 uStack_98;
  undefined8 uStack_90;
  longlong *plStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined4 uStack_50;
  undefined1 uStack_4c;
  ulonglong uStack_48;
  
  uStack_150 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_2a8;
  uStack_218 = param_5;
  uStack_e8 = 0;
  puVar19 = (undefined8 *)0x0;
  uStack_e0 = 0;
  puStack_d8 = (undefined8 *)0x0;
  puStack_d0 = (undefined8 *)0x0;
  uStack_c8 = 0;
  uStack_c0 = 0;
  uStack_b8 = 0;
  uStack_b0 = 0;
  uStack_a8 = 0;
  uStack_a0 = 0x400;
  uStack_98 = 0;
  uStack_90 = 0;
  plStack_210 = param_3;
  plStack_158 = param_3;
  puVar5 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar14 = puVar19;
  if (puVar5 != (undefined8 *)0x0) {
    *puVar5 = 0;
    puVar5[1] = 0x10000;
    puVar5[2] = 0;
    puVar5[3] = 0;
    puVar5[4] = 0;
    puVar14 = puVar5;
  }
  uStack_e8 = 0;
  uStack_e0 = 0x3000000000000;
  uStack_118 = 0;
  uStack_110 = 0x3000000000000;
  uStack_108 = &UNK_1807d7650;
  uStack_100 = CONCAT44(uStack_100._4_4_,7);
  puStack_d8 = puVar14;
  puStack_d0 = puVar14;
  FUN_180697150(&uStack_118,&uStack_108,0xc23,puVar14);
  uStack_f0 = 0xc05000000000000;
  uStack_f8 = 0x18;
  puVar6 = (undefined4 *)FUN_1805fdc00(puVar14,0x19);
  uVar3 = _UNK_1807e94cc;
  uVar2 = _UNK_1807e94c8;
  uVar1 = _UNK_1807e94c4;
  uStack_f0 = uStack_f0 & 0xffff000000000000 | (ulonglong)puVar6;
  *puVar6 = _UNK_1807e94c0;
  puVar6[1] = uVar1;
  puVar6[2] = uVar2;
  puVar6[3] = uVar3;
  *(undefined8 *)(puVar6 + 4) = _UNK_1807e94d0;
  *(undefined1 *)(puVar6 + 6) = 0;
  uStack_270 = 0x4050001807e72b0;
  puStack_278 = (undefined *)0xb;
  uVar18 = 0x10;
  uVar15 = (uint)uStack_118;
  if (uStack_118._4_4_ <= (uint)uStack_118) {
    if (uStack_118._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_;
      if (uVar12 <= uStack_118._4_4_) goto code_r0x000180691faa;
    }
    uVar7 = FUN_180697080(puVar14,uStack_110 & 0xffffffffffff,(ulonglong)uStack_118._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_110 = uStack_110 & 0xffff000000000000 | uVar7;
    uStack_118 = CONCAT44(uVar12,(uint)uStack_118);
    uVar15 = (uint)uStack_118;
  }
code_r0x000180691faa:
  puVar5 = (undefined8 *)((ulonglong)uVar15 * 0x20 + (uStack_110 & 0xffffffffffff));
  *puVar5 = puStack_278;
  puVar5[1] = uStack_270;
  puVar6 = (undefined4 *)((uStack_118 & 0xffffffff) * 0x20 + 0x10 + (uStack_110 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_f8;
  puVar6[1] = uStack_f8._4_4_;
  puVar6[2] = (undefined4)uStack_f0;
  puVar6[3] = uStack_f0._4_4_;
  uStack_f0 = uStack_f0 & 0xffffffffffff;
  uStack_118 = CONCAT44(uStack_118._4_4_,(uint)uStack_118 + 1);
  uStack_108 = &UNK_1807e72c0;
  uStack_100._0_4_ = 7;
  puStack_278 = &UNK_1807e71c4;
  uStack_270 = CONCAT44(uStack_270._4_4_,4);
  FUN_180696d80(&uStack_118,&puStack_278,&uStack_108,puVar14);
  uStack_108 = &UNK_1807e7128;
  uStack_100 = CONCAT44(uStack_100._4_4_,9);
  FUN_180697150(&uStack_118,&uStack_108,param_4,puVar14);
  uStack_270 = 0x4050001807d7690;
  puStack_278 = (undefined *)0x4;
  uVar15 = (uint)uStack_e8;
  if (uStack_e8._4_4_ <= (uint)uStack_e8) {
    if (uStack_e8._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_e8._4_4_ + 1 >> 1) + uStack_e8._4_4_;
      if (uVar12 <= uStack_e8._4_4_) goto code_r0x000180692115;
    }
    uVar7 = FUN_180697080(puVar14,uStack_e0 & 0xffffffffffff,(ulonglong)uStack_e8._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_e0 = uStack_e0 & 0xffff000000000000 | uVar7;
    uStack_e8 = CONCAT44(uVar12,(uint)uStack_e8);
    uVar15 = (uint)uStack_e8;
  }
code_r0x000180692115:
  puVar5 = (undefined8 *)((ulonglong)uVar15 * 0x20 + (uStack_e0 & 0xffffffffffff));
  *puVar5 = puStack_278;
  puVar5[1] = uStack_270;
  puVar6 = (undefined4 *)((uStack_e8 & 0xffffffff) * 0x20 + 0x10 + (uStack_e0 & 0xffffffffffff));
  *puVar6 = (uint)uStack_118;
  puVar6[1] = uStack_118._4_4_;
  puVar6[2] = (undefined4)uStack_110;
  puVar6[3] = uStack_110._4_4_;
  uStack_110 = uStack_110 & 0xffffffffffff;
  uStack_e8 = CONCAT44(uStack_e8._4_4_,(uint)uStack_e8 + 1);
  uStack_128 = 0;
  uStack_120 = 0x3000000000000;
  uStack_138 = 0;
  uVar7 = param_2[2];
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  puVar5 = (undefined8 *)&UNK_1807d45be;
  if (param_2 != (undefined8 *)0x0) {
    puVar5 = param_2;
  }
  if ((uint)uVar7 < 0xe) {
    uStack_130._0_6_ = (uint6)(byte)(0xd - (char)uVar7) << 0x28;
    uStack_130 = CONCAT26(0x1c05,(int6)uStack_130);
    puVar8 = &uStack_138;
  }
  else {
    uStack_130 = 0xc05000000000000;
    uStack_138 = uVar7 & 0xffffffff;
    puVar8 = (undefined8 *)FUN_1805fdc00(puVar14,(uint)uVar7 + 1);
    uStack_130 = uStack_130 & 0xffff000000000000 | (ulonglong)puVar8;
  }
  func_0x000180746604(puVar8,puVar5,uVar7 & 0xffffffff);
  *(undefined1 *)((longlong)puVar8 + (uVar7 & 0xffffffff)) = 0;
  uStack_270 = 0x4050001807e93f0;
  puStack_278 = (undefined *)0x1a;
  uVar15 = (uint)uStack_128;
  if (uStack_128._4_4_ <= (uint)uStack_128) {
    if (uStack_128._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
      if (uVar12 <= uStack_128._4_4_) goto code_r0x0001806922bb;
    }
    uVar7 = FUN_180697080(puVar14,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar7;
    uStack_128 = CONCAT44(uVar12,(uint)uStack_128);
    uVar15 = (uint)uStack_128;
  }
code_r0x0001806922bb:
  puVar5 = (undefined8 *)((ulonglong)uVar15 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar5 = puStack_278;
  puVar5[1] = uStack_270;
  puVar6 = (undefined4 *)((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_138;
  puVar6[1] = uStack_138._4_4_;
  puVar6[2] = (undefined4)uStack_130;
  puVar6[3] = uStack_130._4_4_;
  uStack_130 = uStack_130 & 0xffffffffffff;
  uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
  uStack_108 = &UNK_1807e75f0;
  uStack_100 = CONCAT44(uStack_100._4_4_,9);
  FUN_180697290(&uStack_128,&uStack_108,param_3[1],puVar14);
  uStack_108 = (undefined *)0x0;
  uStack_100 = 0x4000000000000;
  uStack_148 = 0;
  uStack_140 = 0x3000000000000;
  uStack_138 = 0;
  uStack_130 = 0x3000000000000;
  plVar13 = *(longlong **)*param_3;
  if (plVar13 != (longlong *)*param_3) {
    do {
      uStack_148 = 0;
      uStack_140 = 0x3000000000000;
      puStack_208 = &UNK_1807e70e8;
      uStack_200 = 0xb;
      FUN_180697150(&uStack_148,&puStack_208,(int)plVar13[3],puVar14);
      puStack_198 = &UNK_1807e70f8;
      uStack_190 = 8;
      FUN_180697150(&uStack_148,&puStack_198,*(undefined4 *)((longlong)plVar13 + 0x24),puVar14);
      uVar7 = plVar13[7];
      plVar9 = plVar13 + 5;
      if (0xf < (ulonglong)plVar13[8]) {
        plVar9 = (longlong *)*plVar9;
      }
      plVar17 = (longlong *)&UNK_1807d45be;
      if (plVar9 != (longlong *)0x0) {
        plVar17 = plVar9;
      }
      uVar15 = (uint)uVar7;
      if (uVar15 < 0xe) {
        uStack_130._0_6_ = CONCAT15('\r' - (char)uVar7,(undefined5)uStack_130);
        uStack_130 = CONCAT26(0x1c05,(int6)uStack_130);
        puVar5 = &uStack_138;
      }
      else {
        uStack_130 = CONCAT26(0xc05,(int6)uStack_130);
        uStack_138 = CONCAT44(uStack_138._4_4_,uVar15);
        puVar5 = (undefined8 *)FUN_1805fdc00(puVar14,uVar15 + 1);
        uStack_130 = uStack_130 & 0xffff000000000000 | (ulonglong)puVar5;
      }
      func_0x000180746604(puVar5,plVar17,uVar7 & 0xffffffff);
      *(undefined1 *)((uVar7 & 0xffffffff) + (longlong)puVar5) = 0;
      uStack_260 = 0x4050001807e7108;
      uStack_268 = 10;
      uVar15 = (uint)uStack_148;
      if (uStack_148._4_4_ <= (uint)uStack_148) {
        if (uStack_148._4_4_ == 0) {
          uVar12 = 0x10;
        }
        else {
          uVar12 = (uStack_148._4_4_ + 1 >> 1) + uStack_148._4_4_;
          if (uVar12 <= uStack_148._4_4_) goto code_r0x0001806924f0;
        }
        uVar7 = FUN_180697080(puVar14,uStack_140 & 0xffffffffffff,(ulonglong)uStack_148._4_4_ << 5,
                              (ulonglong)uVar12 << 5);
        uStack_140 = uStack_140 & 0xffff000000000000 | uVar7;
        uStack_148 = CONCAT44(uVar12,(uint)uStack_148);
        uVar15 = (uint)uStack_148;
      }
code_r0x0001806924f0:
      puVar5 = (undefined8 *)((ulonglong)uVar15 * 0x20 + (uStack_140 & 0xffffffffffff));
      *puVar5 = uStack_268;
      puVar5[1] = uStack_260;
      uStack_260 = uStack_260 & 0xffffffffffff;
      puVar6 = (undefined4 *)
               ((uStack_148 & 0xffffffff) * 0x20 + 0x10 + (uStack_140 & 0xffffffffffff));
      *puVar6 = (undefined4)uStack_138;
      puVar6[1] = uStack_138._4_4_;
      puVar6[2] = (undefined4)uStack_130;
      puVar6[3] = uStack_130._4_4_;
      uVar7 = plVar13[0xb];
      plVar9 = plVar13 + 9;
      if (0xf < (ulonglong)plVar13[0xc]) {
        plVar9 = (longlong *)*plVar9;
      }
      plVar17 = (longlong *)&UNK_1807d45be;
      if (plVar9 != (longlong *)0x0) {
        plVar17 = plVar9;
      }
      uVar15 = (uint)uVar7;
      if (uVar15 < 0xe) {
        uStack_130._0_6_ = CONCAT15('\r' - (char)uVar7,(undefined5)uStack_130);
        uStack_130 = CONCAT26(0x1c05,(int6)uStack_130);
        puVar5 = &uStack_138;
        uStack_148._0_4_ = (uint)uStack_148 + 1;
      }
      else {
        uStack_130 = CONCAT26(0xc05,(int6)uStack_130);
        uStack_138 = CONCAT44(uStack_138._4_4_,uVar15);
        uStack_148._0_4_ = (uint)uStack_148 + 1;
        puVar5 = (undefined8 *)FUN_1805fdc00(puVar14,uVar15 + 1);
        uStack_130 = uStack_130 & 0xffff000000000000 | (ulonglong)puVar5;
      }
      func_0x000180746604(puVar5,plVar17,uVar7 & 0xffffffff);
      *(undefined1 *)((longlong)puVar5 + (uVar7 & 0xffffffff)) = 0;
      uStack_250 = 0x4050001807e7118;
      uStack_258 = 0xb;
      if (uStack_148._4_4_ <= (uint)uStack_148) {
        if (uStack_148._4_4_ == 0) {
          uVar15 = 0x10;
        }
        else {
          uVar15 = (uStack_148._4_4_ + 1 >> 1) + uStack_148._4_4_;
          if (uVar15 <= uStack_148._4_4_) goto code_r0x000180692658;
        }
        uVar7 = FUN_180697080(puVar14,uStack_140 & 0xffffffffffff,(ulonglong)uStack_148._4_4_ << 5,
                              (ulonglong)uVar15 << 5);
        uStack_140 = uStack_140 & 0xffff000000000000 | uVar7;
        uStack_148._4_4_ = uVar15;
      }
code_r0x000180692658:
      puVar5 = (undefined8 *)((ulonglong)(uint)uStack_148 * 0x20 + (uStack_140 & 0xffffffffffff));
      *puVar5 = uStack_258;
      puVar5[1] = uStack_250;
      uStack_250 = uStack_250 & 0xffffffffffff;
      puVar6 = (undefined4 *)
               ((ulonglong)(uint)uStack_148 * 0x20 + 0x10 + (uStack_140 & 0xffffffffffff));
      *puVar6 = (undefined4)uStack_138;
      puVar6[1] = uStack_138._4_4_;
      puVar6[2] = (undefined4)uStack_130;
      puVar6[3] = uStack_130._4_4_;
      uStack_130 = uStack_130 & 0xffffffffffff;
      uStack_148 = CONCAT44(uStack_148._4_4_,(uint)uStack_148 + 1);
      puStack_1d8 = &UNK_1807e7600;
      uStack_1d0 = 10;
      FUN_180697150(&uStack_148,&puStack_1d8,(int)plVar13[2],puVar14);
      if (*(int *)((longlong)plVar13 + 0x1c) == 0) {
        puStack_1f8 = &UNK_1807c90a0;
        uStack_1f0 = 5;
        puStack_1e8 = &UNK_1807e76c8;
        uStack_1e0 = 6;
        FUN_180696d80(&uStack_148,&puStack_1e8,&puStack_1f8,puVar14);
      }
      else {
        puStack_1a8 = &UNK_1807c90a8;
        uStack_1a0 = 4;
        puStack_188 = &UNK_1807e76c8;
        uStack_180 = 6;
        FUN_180696d80(&uStack_148,&puStack_188,&puStack_1a8,puVar14);
      }
      if ((int)plVar13[4] == 0) {
        puStack_168 = &UNK_1807c90a0;
        uStack_160 = 5;
        puStack_178 = &UNK_1807e76d0;
        uStack_170 = 9;
        ppuVar16 = &puStack_168;
        ppuVar11 = &puStack_178;
      }
      else {
        puStack_1b8 = &UNK_1807c90a8;
        uStack_1b0 = 4;
        puStack_1c8 = &UNK_1807e76d0;
        uStack_1c0 = 9;
        ppuVar16 = &puStack_1b8;
        ppuVar11 = &puStack_1c8;
      }
      FUN_180696d80(&uStack_148,ppuVar11,ppuVar16,puVar14);
      plVar9 = plVar13 + 0x15;
      if (0xf < (ulonglong)plVar13[0x18]) {
        plVar9 = (longlong *)*plVar9;
      }
      plStack_88 = (longlong *)&UNK_1807d45be;
      if (plVar9 != (longlong *)0x0) {
        plStack_88 = plVar9;
      }
      uStack_80 = CONCAT44(uStack_80._4_4_,(int)plVar13[0x17]);
      FUN_1805fdb70(&uStack_138,&plStack_88,puVar14);
      uStack_270 = 0x4050001807e71f8;
      puStack_278 = (undefined *)0xa;
      uVar15 = (uint)uStack_148;
      if (uStack_148._4_4_ <= (uint)uStack_148) {
        if (uStack_148._4_4_ == 0) {
          uVar12 = 0x10;
        }
        else {
          uVar12 = (uStack_148._4_4_ + 1 >> 1) + uStack_148._4_4_;
          if (uVar12 <= uStack_148._4_4_) goto code_r0x00018069285d;
        }
        uVar7 = FUN_180697080(puVar14,uStack_140 & 0xffffffffffff,(ulonglong)uStack_148._4_4_ << 5,
                              (ulonglong)uVar12 << 5);
        uStack_140 = uStack_140 & 0xffff000000000000 | uVar7;
        uStack_148 = CONCAT44(uVar12,(uint)uStack_148);
        uVar15 = (uint)uStack_148;
      }
code_r0x00018069285d:
      puVar5 = (undefined8 *)((ulonglong)uVar15 * 0x20 + (uStack_140 & 0xffffffffffff));
      *puVar5 = puStack_278;
      puVar5[1] = uStack_270;
      uStack_270 = uStack_270 & 0xffffffffffff;
      puVar6 = (undefined4 *)
               ((uStack_148 & 0xffffffff) * 0x20 + 0x10 + (uStack_140 & 0xffffffffffff));
      *puVar6 = (undefined4)uStack_138;
      puVar6[1] = uStack_138._4_4_;
      puVar6[2] = (undefined4)uStack_130;
      puVar6[3] = uStack_130._4_4_;
      uStack_130 = uStack_130 & 0xffffffffffff;
      uStack_148 = CONCAT44(uStack_148._4_4_,(uint)uStack_148 + 1);
      FUN_180696e90(&uStack_108,&uStack_148,puVar14);
      plVar13 = (longlong *)*plVar13;
      param_3 = plStack_210;
    } while (plVar13 != (longlong *)*plStack_210);
  }
  uStack_270 = 0x4050001807e76e0;
  puStack_278 = (undefined *)0xa;
  uVar15 = (uint)uStack_128;
  if (uStack_128._4_4_ <= (uint)uStack_128) {
    if (uStack_128._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
      if (uVar12 <= uStack_128._4_4_) goto code_r0x000180692970;
    }
    uVar7 = FUN_180697080(puVar14,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar7;
    uStack_128 = CONCAT44(uVar12,(uint)uStack_128);
    uVar15 = (uint)uStack_128;
  }
code_r0x000180692970:
  puVar5 = (undefined8 *)((ulonglong)uVar15 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar5 = puStack_278;
  puVar5[1] = uStack_270;
  puVar6 = (undefined4 *)((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_108;
  puVar6[1] = uStack_108._4_4_;
  puVar6[2] = (undefined4)uStack_100;
  puVar6[3] = uStack_100._4_4_;
  uStack_100 = uStack_100 & 0xffffffffffff;
  uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
  uStack_270 = 0x4050001807dd648;
  puStack_278 = (undefined *)0x4;
  uVar15 = (uint)uStack_e8;
  if ((uStack_e8._4_4_ <= (uint)uStack_e8) &&
     ((uStack_e8._4_4_ == 0 ||
      (uVar18 = (uStack_e8._4_4_ + 1 >> 1) + uStack_e8._4_4_, uStack_e8._4_4_ < uVar18)))) {
    uVar7 = FUN_180697080(puVar14,uStack_e0 & 0xffffffffffff,(ulonglong)uStack_e8._4_4_ << 5,
                          (ulonglong)uVar18 << 5);
    uStack_e0 = uStack_e0 & 0xffff000000000000 | uVar7;
    uStack_e8 = CONCAT44(uVar18,(uint)uStack_e8);
    uVar15 = (uint)uStack_e8;
  }
  puVar14 = (undefined8 *)((ulonglong)uVar15 * 0x20 + (uStack_e0 & 0xffffffffffff));
  *puVar14 = puStack_278;
  puVar14[1] = uStack_270;
  puVar14 = (undefined8 *)((uStack_e8 & 0xffffffff) * 0x20 + 0x10 + (uStack_e0 & 0xffffffffffff));
  *puVar14 = uStack_128;
  puVar14[1] = uStack_120;
  uStack_120 = uStack_120 & 0xffffffffffff;
  uStack_e8 = CONCAT44(uStack_e8._4_4_,(uint)uStack_e8 + 1);
  lStack_248 = 0;
  uStack_240 = 0;
  pcStack_238 = (char *)0x0;
  puStack_230 = (undefined1 *)0x0;
  lStack_228 = 0;
  uStack_220 = 0x100;
  plStack_88 = &lStack_248;
  uStack_80 = 0;
  uStack_78 = 0;
  uStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0x200;
  uStack_50 = 0x144;
  uStack_4c = 0;
  cVar4 = FUN_18063b3c0(&uStack_e8,&plStack_88);
  if (cVar4 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_78);
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar10 = FUN_18057a310();
      puStack_280 = &UNK_1807e7378;
      uStack_288 = 0xf17;
      FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807e9410);
    }
    free(pcStack_238);
    __3_YAXPEAX_Z(uStack_240);
    FUN_1805fb620(&uStack_e8);
    free(uStack_b8);
    __3_YAXPEAX_Z(uStack_c0);
    FUN_18059f380(param_3);
  }
  else {
    free(uStack_70);
    __3_YAXPEAX_Z(uStack_78);
    if (lStack_228 - (longlong)puStack_230 < 1) {
      FUN_1805fbdb0(&lStack_248,1);
    }
    *puStack_230 = 0;
    uStack_70 = 0xf;
    uStack_78 = 0;
    plStack_88 = (longlong *)((ulonglong)plStack_88 & 0xffffffffffffff00);
    if (*pcStack_238 != '\0') {
      puVar19 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar19 = (undefined8 *)((longlong)puVar19 + 1);
      } while (pcStack_238[(longlong)puVar19] != '\0');
    }
    FUN_180577de0(&plStack_88,pcStack_238,puVar19);
    FUN_1805814e0(uStack_218,&plStack_88);
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(plStack_88);
    }
    free(pcStack_238);
    __3_YAXPEAX_Z(uStack_240);
    FUN_1805fb620(&uStack_e8);
    free(uStack_b8);
    __3_YAXPEAX_Z(uStack_c0);
    FUN_18059f380(param_3);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_2a8);
  return;
}

