
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180668be0(undefined8 param_1,undefined4 param_2,longlong *param_3,undefined8 param_4)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined4 *puVar6;
  ulonglong uVar7;
  longlong *plVar8;
  undefined8 uVar9;
  undefined8 **ppuVar10;
  uint uVar11;
  longlong *plVar12;
  undefined8 *puVar13;
  uint uVar14;
  undefined **ppuVar15;
  undefined8 *puVar16;
  uint uVar17;
  longlong *plVar18;
  undefined1 auStack_298 [32];
  undefined4 uStack_278;
  undefined *puStack_270;
  undefined *puStack_268;
  ulonglong uStack_260;
  undefined8 uStack_258;
  ulonglong uStack_250;
  undefined8 uStack_248;
  ulonglong uStack_240;
  undefined8 uStack_238;
  undefined8 uStack_230;
  char *pcStack_228;
  undefined1 *puStack_220;
  longlong lStack_218;
  undefined8 uStack_210;
  undefined8 uStack_208;
  longlong *plStack_200;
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
  undefined8 *puStack_168;
  undefined4 uStack_160;
  undefined8 uStack_158;
  undefined8 uStack_150;
  ulonglong uStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  ulonglong uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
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
  undefined8 *puStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined4 uStack_50;
  undefined1 uStack_4c;
  ulonglong uStack_48;
  
  uStack_158 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_298;
  uStack_e8 = 0;
  puVar16 = (undefined8 *)0x0;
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
  uStack_208 = param_4;
  plStack_200 = param_3;
  puVar5 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar13 = puVar16;
  if (puVar5 != (undefined8 *)0x0) {
    *puVar5 = 0;
    puVar5[1] = 0x10000;
    puVar5[2] = 0;
    puVar5[3] = 0;
    puVar5[4] = 0;
    puVar13 = puVar5;
  }
  uStack_e8 = 0;
  uStack_e0 = 0x3000000000000;
  uStack_130 = 0;
  uStack_128 = 0x3000000000000;
  uStack_120 = &UNK_1807d7650;
  uStack_118 = CONCAT44(uStack_118._4_4_,7);
  puStack_d8 = puVar13;
  puStack_d0 = puVar13;
  FUN_180697150(&uStack_130,&uStack_120,0xbf1,puVar13);
  uStack_f8 = 0xc05000000000000;
  uStack_100 = 0x12;
  puVar6 = (undefined4 *)FUN_1805fdc00(puVar13,0x13);
  uVar3 = _UNK_1807e75e4;
  uVar2 = _UNK_1807e75e0;
  uVar1 = _UNK_1807e75dc;
  uStack_f8 = uStack_f8 & 0xffff000000000000 | (ulonglong)puVar6;
  *puVar6 = _UNK_1807e75d8;
  puVar6[1] = uVar1;
  puVar6[2] = uVar2;
  puVar6[3] = uVar3;
  *(undefined2 *)(puVar6 + 4) = _UNK_1807e75e8;
  *(undefined1 *)((longlong)puVar6 + 0x12) = 0;
  uStack_260 = 0x4050001807e72b0;
  puStack_268 = (undefined *)0xb;
  uVar17 = 0x10;
  uVar14 = (uint)uStack_130;
  if (uStack_130._4_4_ <= (uint)uStack_130) {
    if (uStack_130._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_130._4_4_ + 1 >> 1) + uStack_130._4_4_;
      if (uVar11 <= uStack_130._4_4_) goto code_r0x000180668e25;
    }
    uVar7 = FUN_180697080(puVar13,uStack_128 & 0xffffffffffff,(ulonglong)uStack_130._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_128 = uStack_128 & 0xffff000000000000 | uVar7;
    uStack_130 = CONCAT44(uVar11,(uint)uStack_130);
    uVar14 = (uint)uStack_130;
  }
code_r0x000180668e25:
  puVar5 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_128 & 0xffffffffffff));
  *puVar5 = puStack_268;
  puVar5[1] = uStack_260;
  puVar6 = (undefined4 *)((uStack_130 & 0xffffffff) * 0x20 + 0x10 + (uStack_128 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_100;
  puVar6[1] = uStack_100._4_4_;
  puVar6[2] = (undefined4)uStack_f8;
  puVar6[3] = uStack_f8._4_4_;
  uStack_f8 = uStack_f8 & 0xffffffffffff;
  uStack_130 = CONCAT44(uStack_130._4_4_,(uint)uStack_130 + 1);
  uStack_120 = &UNK_1807e72c0;
  uStack_118._0_4_ = 7;
  puStack_268 = &UNK_1807e71c4;
  uStack_260 = CONCAT44(uStack_260._4_4_,4);
  FUN_180696d80(&uStack_130,&puStack_268,&uStack_120,puVar13);
  uStack_120 = &UNK_1807e7128;
  uStack_118 = CONCAT44(uStack_118._4_4_,9);
  FUN_180697150(&uStack_130,&uStack_120,param_2,puVar13);
  uStack_260 = 0x4050001807d7690;
  puStack_268 = (undefined *)0x4;
  uVar14 = (uint)uStack_e8;
  if (uStack_e8._4_4_ <= (uint)uStack_e8) {
    if (uStack_e8._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_e8._4_4_ + 1 >> 1) + uStack_e8._4_4_;
      if (uVar11 <= uStack_e8._4_4_) goto code_r0x000180668f78;
    }
    uVar7 = FUN_180697080(puVar13,uStack_e0 & 0xffffffffffff,(ulonglong)uStack_e8._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_e0 = uStack_e0 & 0xffff000000000000 | uVar7;
    uStack_e8 = CONCAT44(uVar11,(uint)uStack_e8);
    uVar14 = (uint)uStack_e8;
  }
code_r0x000180668f78:
  puVar5 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_e0 & 0xffffffffffff));
  *puVar5 = puStack_268;
  puVar5[1] = uStack_260;
  puVar6 = (undefined4 *)((uStack_e8 & 0xffffffff) * 0x20 + 0x10 + (uStack_e0 & 0xffffffffffff));
  *puVar6 = (uint)uStack_130;
  puVar6[1] = uStack_130._4_4_;
  puVar6[2] = (undefined4)uStack_128;
  puVar6[3] = uStack_128._4_4_;
  uStack_128 = uStack_128 & 0xffffffffffff;
  uStack_e8 = CONCAT44(uStack_e8._4_4_,(uint)uStack_e8 + 1);
  uStack_110 = 0;
  uStack_108 = 0x3000000000000;
  uStack_120 = &UNK_1807e75f0;
  uStack_118 = CONCAT44(uStack_118._4_4_,9);
  FUN_180697290(&uStack_110,&uStack_120,param_3[1],puVar13);
  uStack_120 = (undefined *)0x0;
  uStack_118 = 0x4000000000000;
  uStack_150 = 0;
  uStack_148 = 0x3000000000000;
  uStack_140 = 0;
  uStack_138 = 0x3000000000000;
  plVar12 = *(longlong **)*param_3;
  if (plVar12 != (longlong *)*param_3) {
    do {
      uStack_150 = 0;
      uStack_148 = 0x3000000000000;
      puStack_1f8 = &UNK_1807e70e8;
      uStack_1f0 = 0xb;
      FUN_180697150(&uStack_150,&puStack_1f8,(int)plVar12[3],puVar13);
      puStack_178 = &UNK_1807e70f8;
      uStack_170 = 8;
      FUN_180697150(&uStack_150,&puStack_178,*(undefined4 *)((longlong)plVar12 + 0x24),puVar13);
      uVar7 = plVar12[7];
      plVar8 = plVar12 + 5;
      if (0xf < (ulonglong)plVar12[8]) {
        plVar8 = (longlong *)*plVar8;
      }
      plVar18 = (longlong *)&UNK_1807d45be;
      if (plVar8 != (longlong *)0x0) {
        plVar18 = plVar8;
      }
      uVar14 = (uint)uVar7;
      if (uVar14 < 0xe) {
        uStack_138._0_6_ = CONCAT15('\r' - (char)uVar7,(undefined5)uStack_138);
        uStack_138 = CONCAT26(0x1c05,(undefined6)uStack_138);
        puVar5 = &uStack_140;
      }
      else {
        uStack_138 = CONCAT26(0xc05,(undefined6)uStack_138);
        uStack_140 = CONCAT44(uStack_140._4_4_,uVar14);
        puVar5 = (undefined8 *)FUN_1805fdc00(puVar13,uVar14 + 1);
        uStack_138 = uStack_138 & 0xffff000000000000 | (ulonglong)puVar5;
      }
      func_0x000180746604(puVar5,plVar18,uVar7 & 0xffffffff);
      *(undefined1 *)((uVar7 & 0xffffffff) + (longlong)puVar5) = 0;
      uStack_250 = 0x4050001807e7108;
      uStack_258 = 10;
      uVar14 = (uint)uStack_150;
      if (uStack_150._4_4_ <= (uint)uStack_150) {
        if (uStack_150._4_4_ == 0) {
          uVar11 = 0x10;
        }
        else {
          uVar11 = (uStack_150._4_4_ + 1 >> 1) + uStack_150._4_4_;
          if (uVar11 <= uStack_150._4_4_) goto code_r0x0001806691c2;
        }
        uVar7 = FUN_180697080(puVar13,uStack_148 & 0xffffffffffff,(ulonglong)uStack_150._4_4_ << 5,
                              (ulonglong)uVar11 << 5);
        uStack_148 = uStack_148 & 0xffff000000000000 | uVar7;
        uStack_150 = CONCAT44(uVar11,(uint)uStack_150);
        uVar14 = (uint)uStack_150;
      }
code_r0x0001806691c2:
      puVar5 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_148 & 0xffffffffffff));
      *puVar5 = uStack_258;
      puVar5[1] = uStack_250;
      uStack_250 = uStack_250 & 0xffffffffffff;
      puVar6 = (undefined4 *)
               ((uStack_150 & 0xffffffff) * 0x20 + 0x10 + (uStack_148 & 0xffffffffffff));
      *puVar6 = (undefined4)uStack_140;
      puVar6[1] = uStack_140._4_4_;
      puVar6[2] = (undefined4)uStack_138;
      puVar6[3] = uStack_138._4_4_;
      uVar7 = plVar12[0xb];
      plVar8 = plVar12 + 9;
      if (0xf < (ulonglong)plVar12[0xc]) {
        plVar8 = (longlong *)*plVar8;
      }
      plVar18 = (longlong *)&UNK_1807d45be;
      if (plVar8 != (longlong *)0x0) {
        plVar18 = plVar8;
      }
      uVar14 = (uint)uVar7;
      if (uVar14 < 0xe) {
        uStack_138._0_6_ = CONCAT15('\r' - (char)uVar7,(undefined5)uStack_138);
        uStack_138 = CONCAT26(0x1c05,(undefined6)uStack_138);
        puVar5 = &uStack_140;
        uStack_150._0_4_ = (uint)uStack_150 + 1;
      }
      else {
        uStack_138 = CONCAT26(0xc05,(int6)uStack_138);
        uStack_140 = CONCAT44(uStack_140._4_4_,uVar14);
        uStack_150._0_4_ = (uint)uStack_150 + 1;
        puVar5 = (undefined8 *)FUN_1805fdc00(puVar13,uVar14 + 1);
        uStack_138 = uStack_138 & 0xffff000000000000 | (ulonglong)puVar5;
      }
      func_0x000180746604(puVar5,plVar18,uVar7 & 0xffffffff);
      *(undefined1 *)((uVar7 & 0xffffffff) + (longlong)puVar5) = 0;
      uStack_240 = 0x4050001807e7118;
      uStack_248 = 0xb;
      if (uStack_150._4_4_ <= (uint)uStack_150) {
        if (uStack_150._4_4_ == 0) {
          uVar14 = 0x10;
        }
        else {
          uVar14 = (uStack_150._4_4_ + 1 >> 1) + uStack_150._4_4_;
          if (uVar14 <= uStack_150._4_4_) goto code_r0x000180669320;
        }
        uVar7 = FUN_180697080(puVar13,uStack_148 & 0xffffffffffff,(ulonglong)uStack_150._4_4_ << 5,
                              (ulonglong)uVar14 << 5);
        uStack_148 = uStack_148 & 0xffff000000000000 | uVar7;
        uStack_150._4_4_ = uVar14;
      }
code_r0x000180669320:
      puVar5 = (undefined8 *)((ulonglong)(uint)uStack_150 * 0x20 + (uStack_148 & 0xffffffffffff));
      *puVar5 = uStack_248;
      puVar5[1] = uStack_240;
      uStack_240 = uStack_240 & 0xffffffffffff;
      puVar6 = (undefined4 *)
               ((ulonglong)(uint)uStack_150 * 0x20 + 0x10 + (uStack_148 & 0xffffffffffff));
      *puVar6 = (undefined4)uStack_140;
      puVar6[1] = uStack_140._4_4_;
      puVar6[2] = (undefined4)uStack_138;
      puVar6[3] = uStack_138._4_4_;
      uStack_138 = uStack_138 & 0xffffffffffff;
      uStack_150 = CONCAT44(uStack_150._4_4_,(uint)uStack_150 + 1);
      puStack_198 = &UNK_1807e7600;
      uStack_190 = 10;
      FUN_180697150(&uStack_150,&puStack_198,(int)plVar12[2],puVar13);
      if (*(int *)((longlong)plVar12 + 0x1c) == 0) {
        puStack_1e8 = &UNK_1807c90a0;
        uStack_1e0 = 5;
        puStack_1d8 = &UNK_1807e76c8;
        uStack_1d0 = 6;
        FUN_180696d80(&uStack_150,&puStack_1d8,&puStack_1e8,puVar13);
      }
      else {
        puStack_1c8 = &UNK_1807c90a8;
        uStack_1c0 = 4;
        puStack_1a8 = &UNK_1807e76c8;
        uStack_1a0 = 6;
        FUN_180696d80(&uStack_150,&puStack_1a8,&puStack_1c8,puVar13);
      }
      if ((int)plVar12[4] == 0) {
        puStack_188 = &UNK_1807c90a0;
        uStack_180 = 5;
        puStack_168 = (undefined8 *)&UNK_1807e76d0;
        uStack_160 = 9;
        ppuVar15 = &puStack_188;
        ppuVar10 = &puStack_168;
      }
      else {
        puStack_1b8 = &UNK_1807c90a8;
        uStack_1b0 = 4;
        puStack_88 = (undefined8 *)&UNK_1807e76d0;
        uStack_80 = CONCAT44(uStack_80._4_4_,9);
        ppuVar15 = &puStack_1b8;
        ppuVar10 = &puStack_88;
      }
      FUN_180696d80(&uStack_150,ppuVar10,ppuVar15,puVar13);
      uVar7 = plVar12[0x17];
      plVar8 = plVar12 + 0x15;
      if (0xf < (ulonglong)plVar12[0x18]) {
        plVar8 = (longlong *)*plVar8;
      }
      plVar18 = (longlong *)&UNK_1807d45be;
      if (plVar8 != (longlong *)0x0) {
        plVar18 = plVar8;
      }
      uVar14 = (uint)uVar7;
      if (uVar14 < 0xe) {
        uStack_138._0_6_ = CONCAT15('\r' - (char)uVar7,(undefined5)uStack_138);
        uStack_138 = CONCAT26(0x1c05,(undefined6)uStack_138);
        puVar5 = &uStack_140;
      }
      else {
        uStack_138 = CONCAT26(0xc05,(undefined6)uStack_138);
        uStack_140 = CONCAT44(uStack_140._4_4_,uVar14);
        puVar5 = (undefined8 *)FUN_1805fdc00(puVar13,uVar14 + 1);
        uStack_138 = uStack_138 & 0xffff000000000000 | (ulonglong)puVar5;
      }
      func_0x000180746604(puVar5,plVar18,uVar7 & 0xffffffff);
      *(undefined1 *)((uVar7 & 0xffffffff) + (longlong)puVar5) = 0;
      uStack_260 = 0x4050001807e71f8;
      puStack_268 = (undefined *)0xa;
      uVar14 = (uint)uStack_150;
      if (uStack_150._4_4_ <= (uint)uStack_150) {
        if (uStack_150._4_4_ == 0) {
          uVar11 = 0x10;
        }
        else {
          uVar11 = (uStack_150._4_4_ + 1 >> 1) + uStack_150._4_4_;
          if (uVar11 <= uStack_150._4_4_) goto code_r0x000180669584;
        }
        uVar7 = FUN_180697080(puVar13,uStack_148 & 0xffffffffffff,(ulonglong)uStack_150._4_4_ << 5,
                              (ulonglong)uVar11 << 5);
        uStack_148 = uStack_148 & 0xffff000000000000 | uVar7;
        uStack_150 = CONCAT44(uVar11,(uint)uStack_150);
        uVar14 = (uint)uStack_150;
      }
code_r0x000180669584:
      puVar5 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_148 & 0xffffffffffff));
      *puVar5 = puStack_268;
      puVar5[1] = uStack_260;
      uStack_260 = uStack_260 & 0xffffffffffff;
      puVar6 = (undefined4 *)
               ((uStack_150 & 0xffffffff) * 0x20 + 0x10 + (uStack_148 & 0xffffffffffff));
      *puVar6 = (undefined4)uStack_140;
      puVar6[1] = uStack_140._4_4_;
      puVar6[2] = (undefined4)uStack_138;
      puVar6[3] = uStack_138._4_4_;
      uStack_138 = uStack_138 & 0xffffffffffff;
      uStack_150 = CONCAT44(uStack_150._4_4_,(uint)uStack_150 + 1);
      FUN_180696e90(&uStack_120,&uStack_150);
      plVar12 = (longlong *)*plVar12;
      param_4 = uStack_208;
    } while (plVar12 != (longlong *)*plStack_200);
  }
  uStack_260 = 0x4050001807e76e0;
  puStack_268 = (undefined *)0xa;
  uVar14 = (uint)uStack_110;
  if (uStack_110._4_4_ <= (uint)uStack_110) {
    if (uStack_110._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_110._4_4_ + 1 >> 1) + uStack_110._4_4_;
      if (uVar11 <= uStack_110._4_4_) goto code_r0x0001806696a3;
    }
    uVar7 = FUN_180697080(puVar13,uStack_108 & 0xffffffffffff,(ulonglong)uStack_110._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_108 = uStack_108 & 0xffff000000000000 | uVar7;
    uStack_110 = CONCAT44(uVar11,(uint)uStack_110);
    uVar14 = (uint)uStack_110;
  }
code_r0x0001806696a3:
  puVar5 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_108 & 0xffffffffffff));
  *puVar5 = puStack_268;
  puVar5[1] = uStack_260;
  puVar6 = (undefined4 *)((uStack_110 & 0xffffffff) * 0x20 + 0x10 + (uStack_108 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_120;
  puVar6[1] = uStack_120._4_4_;
  puVar6[2] = (undefined4)uStack_118;
  puVar6[3] = uStack_118._4_4_;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_110 = CONCAT44(uStack_110._4_4_,(uint)uStack_110 + 1);
  uStack_260 = 0x4050001807dd648;
  puStack_268 = (undefined *)0x4;
  uVar14 = (uint)uStack_e8;
  if ((uStack_e8._4_4_ <= (uint)uStack_e8) &&
     ((uStack_e8._4_4_ == 0 ||
      (uVar17 = (uStack_e8._4_4_ + 1 >> 1) + uStack_e8._4_4_, uStack_e8._4_4_ < uVar17)))) {
    uVar7 = FUN_180697080(puVar13,uStack_e0 & 0xffffffffffff,(ulonglong)uStack_e8._4_4_ << 5,
                          (ulonglong)uVar17 << 5);
    uStack_e0 = uStack_e0 & 0xffff000000000000 | uVar7;
    uStack_e8 = CONCAT44(uVar17,(uint)uStack_e8);
    uVar14 = (uint)uStack_e8;
  }
  puVar13 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_e0 & 0xffffffffffff));
  *puVar13 = puStack_268;
  puVar13[1] = uStack_260;
  puVar13 = (undefined8 *)((uStack_e8 & 0xffffffff) * 0x20 + 0x10 + (uStack_e0 & 0xffffffffffff));
  *puVar13 = uStack_110;
  puVar13[1] = uStack_108;
  uStack_108 = uStack_108 & 0xffffffffffff;
  uStack_e8 = CONCAT44(uStack_e8._4_4_,(uint)uStack_e8 + 1);
  uStack_238 = 0;
  uStack_230 = 0;
  pcStack_228 = (char *)0x0;
  puStack_220 = (undefined1 *)0x0;
  lStack_218 = 0;
  uStack_210 = 0x100;
  puStack_88 = &uStack_238;
  uStack_80 = 0;
  uStack_78 = 0;
  uStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0x200;
  uStack_50 = 0x144;
  uStack_4c = 0;
  cVar4 = FUN_18063b3c0(&uStack_e8,&puStack_88);
  if (cVar4 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_78);
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_270 = &UNK_1807e7378;
      uStack_278 = 0x25f;
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e76f0);
    }
  }
  else {
    free(uStack_70);
    __3_YAXPEAX_Z(uStack_78);
    if (lStack_218 - (longlong)puStack_220 < 1) {
      FUN_1805fbdb0(&uStack_238,1);
    }
    *puStack_220 = 0;
    uStack_70 = 0xf;
    uStack_78 = 0;
    puStack_88 = (undefined8 *)((ulonglong)puStack_88 & 0xffffffffffffff00);
    if (*pcStack_228 != '\0') {
      puVar16 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar16 = (undefined8 *)((longlong)puVar16 + 1);
      } while (pcStack_228[(longlong)puVar16] != '\0');
    }
    FUN_180577de0(&puStack_88,pcStack_228,puVar16);
    FUN_1805814e0(param_4,&puStack_88);
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(puStack_88);
    }
  }
  free(pcStack_228);
  __3_YAXPEAX_Z(uStack_230);
  FUN_1805fb620(&uStack_e8);
  free(uStack_b8);
  __3_YAXPEAX_Z(uStack_c0);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_298);
  return;
}

