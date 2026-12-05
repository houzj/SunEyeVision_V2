
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806723f0(undefined8 param_1,longlong *param_2,undefined4 param_3,undefined8 **param_4)

{
  int *piVar1;
  int iVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  char cVar6;
  undefined8 *puVar7;
  undefined4 *puVar8;
  ulonglong uVar9;
  longlong *plVar10;
  undefined8 **ppuVar11;
  uint uVar12;
  longlong *plVar13;
  undefined8 *puVar14;
  uint uVar15;
  undefined **ppuVar16;
  undefined8 *puVar17;
  longlong *plVar18;
  uint uVar19;
  ulonglong uVar20;
  undefined1 auStack_268 [32];
  undefined4 uStack_248;
  undefined *puStack_240;
  undefined *puStack_238;
  ulonglong uStack_230;
  ulonglong uStack_228;
  undefined8 uStack_220;
  undefined8 uStack_218;
  char *pcStack_210;
  undefined1 *puStack_208;
  longlong lStack_200;
  undefined8 uStack_1f8;
  undefined8 **ppuStack_1f0;
  longlong *plStack_1e8;
  undefined *puStack_1e0;
  undefined4 uStack_1d8;
  undefined *puStack_1d0;
  undefined4 uStack_1c8;
  undefined *puStack_1c0;
  undefined4 uStack_1b8;
  undefined *puStack_1b0;
  undefined4 uStack_1a8;
  undefined *puStack_1a0;
  undefined4 uStack_198;
  undefined *puStack_190;
  undefined4 uStack_188;
  undefined *puStack_180;
  undefined4 uStack_178;
  undefined *puStack_170;
  undefined4 uStack_168;
  undefined8 *puStack_160;
  undefined4 uStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined8 uStack_140;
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
  
  uStack_150 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_268;
  uStack_e8 = 0;
  puVar17 = (undefined8 *)0x0;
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
  ppuStack_1f0 = param_4;
  plStack_1e8 = param_2;
  puVar7 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar14 = puVar17;
  if (puVar7 != (undefined8 *)0x0) {
    *puVar7 = 0;
    puVar7[1] = 0x10000;
    puVar7[2] = 0;
    puVar7[3] = 0;
    puVar7[4] = 0;
    puVar14 = puVar7;
  }
  uStack_e8 = 0;
  uStack_e0 = 0x3000000000000;
  uStack_138 = 0;
  uStack_130 = 0x3000000000000;
  puStack_238 = &UNK_1807d7650;
  uStack_230 = CONCAT44(uStack_230._4_4_,7);
  puStack_d8 = puVar14;
  puStack_d0 = puVar14;
  FUN_180697150(&uStack_138,&puStack_238,0xbf0,puVar14);
  uStack_f0 = 0xc05000000000000;
  uVar19 = 0x10;
  uVar12 = 0x10;
  uStack_f8 = 0x10;
  puVar8 = (undefined4 *)FUN_1805fdc00(puVar14,0x11);
  uVar5 = _UNK_1807e7c34;
  uVar4 = _UNK_1807e7c30;
  uVar3 = _UNK_1807e7c2c;
  uStack_f0 = uStack_f0 & 0xffff000000000000 | (ulonglong)puVar8;
  *puVar8 = _UNK_1807e7c28;
  puVar8[1] = uVar3;
  puVar8[2] = uVar4;
  puVar8[3] = uVar5;
  *(undefined1 *)(puVar8 + 4) = 0;
  uStack_230 = 0x4050001807e72b0;
  puStack_238 = (undefined *)0xb;
  uVar15 = (uint)uStack_138;
  if ((uStack_138._4_4_ <= (uint)uStack_138) &&
     ((uStack_138._4_4_ == 0 ||
      (uVar12 = (uStack_138._4_4_ + 1 >> 1) + uStack_138._4_4_, uStack_138._4_4_ < uVar12)))) {
    uVar9 = FUN_180697080(puVar14,uStack_130 & 0xffffffffffff,(ulonglong)uStack_138._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_130 = uStack_130 & 0xffff000000000000 | uVar9;
    uStack_138 = CONCAT44(uVar12,(uint)uStack_138);
    uVar15 = (uint)uStack_138;
  }
  puVar7 = (undefined8 *)((ulonglong)uVar15 * 0x20 + (uStack_130 & 0xffffffffffff));
  *puVar7 = puStack_238;
  puVar7[1] = uStack_230;
  puVar8 = (undefined4 *)((uStack_138 & 0xffffffff) * 0x20 + 0x10 + (uStack_130 & 0xffffffffffff));
  *puVar8 = (undefined4)uStack_f8;
  puVar8[1] = uStack_f8._4_4_;
  puVar8[2] = (undefined4)uStack_f0;
  puVar8[3] = uStack_f0._4_4_;
  uStack_f0 = uStack_f0 & 0xffffffffffff;
  uStack_138 = CONCAT44(uStack_138._4_4_,(uint)uStack_138 + 1);
  puStack_238 = &UNK_1807e72c0;
  uStack_230._0_4_ = 7;
  uStack_118 = &UNK_1807e71c4;
  uStack_110 = CONCAT44(uStack_110._4_4_,4);
  FUN_180696d80(&uStack_138,&uStack_118,&puStack_238,puVar14);
  puStack_238 = &UNK_1807e7128;
  uStack_230 = CONCAT44(uStack_230._4_4_,9);
  FUN_180697150(&uStack_138,&puStack_238,param_3,puVar14);
  uStack_230 = 0x4050001807d7690;
  puStack_238 = (undefined *)0x4;
  uVar15 = (uint)uStack_e8;
  if (uStack_e8._4_4_ <= (uint)uStack_e8) {
    if (uStack_e8._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_e8._4_4_ + 1 >> 1) + uStack_e8._4_4_;
      if (uVar12 <= uStack_e8._4_4_) goto code_r0x000180672760;
    }
    uVar9 = FUN_180697080(puVar14,uStack_e0 & 0xffffffffffff,(ulonglong)uStack_e8._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_e0 = uStack_e0 & 0xffff000000000000 | uVar9;
    uStack_e8 = CONCAT44(uVar12,(uint)uStack_e8);
    uVar15 = (uint)uStack_e8;
  }
code_r0x000180672760:
  puVar7 = (undefined8 *)((ulonglong)uVar15 * 0x20 + (uStack_e0 & 0xffffffffffff));
  *puVar7 = puStack_238;
  puVar7[1] = uStack_230;
  puVar8 = (undefined4 *)((uStack_e8 & 0xffffffff) * 0x20 + 0x10 + (uStack_e0 & 0xffffffffffff));
  *puVar8 = (uint)uStack_138;
  puVar8[1] = uStack_138._4_4_;
  puVar8[2] = (undefined4)uStack_130;
  puVar8[3] = uStack_130._4_4_;
  uStack_130 = uStack_130 & 0xffffffffffff;
  uStack_e8 = CONCAT44(uStack_e8._4_4_,(uint)uStack_e8 + 1);
  uStack_128 = 0;
  uStack_120 = 0x3000000000000;
  puStack_238 = &UNK_1807e7c40;
  uStack_230 = CONCAT44(uStack_230._4_4_,7);
  FUN_180697290(&uStack_128,&puStack_238,param_2[1],puVar14);
  uStack_118 = (undefined *)0x0;
  uStack_110 = 0x4000000000000;
  uStack_148._0_4_ = 0;
  uStack_148._4_4_ = 0;
  uStack_140 = 0x3000000000000;
  uStack_108 = 0;
  uStack_100 = 0x3000000000000;
  plVar13 = *(longlong **)*param_2;
  if (plVar13 != (longlong *)*param_2) {
    uStack_228 = 0x4000000000000;
    do {
      uStack_148 = 0;
      uStack_140 = 0x3000000000000;
      puStack_1e0 = &UNK_1807e70e8;
      uStack_1d8 = 0xb;
      FUN_180697150(&uStack_148,&puStack_1e0,(int)plVar13[3],puVar14);
      puStack_170 = &UNK_1807e765c;
      uStack_168 = 6;
      FUN_180697150(&uStack_148,&puStack_170,*(undefined4 *)((longlong)plVar13 + 0x24),puVar14);
      if (*(int *)((longlong)plVar13 + 0x1c) == 0) {
        puStack_1c0 = &UNK_1807c90a0;
        uStack_1b8 = 5;
        puStack_1d0 = &UNK_1807e76c8;
        uStack_1c8 = 6;
        FUN_180696d80(&uStack_148,&puStack_1d0,&puStack_1c0,puVar14);
      }
      else {
        puStack_1b0 = &UNK_1807c90a8;
        uStack_1a8 = 4;
        puStack_1a0 = &UNK_1807e76c8;
        uStack_198 = 6;
        FUN_180696d80(&uStack_148,&puStack_1a0,&puStack_1b0,puVar14);
      }
      if ((int)plVar13[4] == 0) {
        puStack_180 = &UNK_1807c90a0;
        uStack_178 = 5;
        puStack_160 = (undefined8 *)&UNK_1807e76d0;
        uStack_158 = 9;
        ppuVar16 = &puStack_180;
        ppuVar11 = &puStack_160;
      }
      else {
        puStack_190 = &UNK_1807c90a8;
        uStack_188 = 4;
        puStack_88 = (undefined8 *)&UNK_1807e76d0;
        uStack_80 = CONCAT44(uStack_80._4_4_,9);
        ppuVar16 = &puStack_190;
        ppuVar11 = &puStack_88;
      }
      FUN_180696d80(&uStack_148,ppuVar11,ppuVar16,puVar14);
      uVar9 = plVar13[0x17];
      plVar10 = plVar13 + 0x15;
      if (0xf < (ulonglong)plVar13[0x18]) {
        plVar10 = (longlong *)*plVar10;
      }
      plVar18 = (longlong *)&UNK_1807d45be;
      if (plVar10 != (longlong *)0x0) {
        plVar18 = plVar10;
      }
      uVar15 = (uint)uVar9;
      if (uVar15 < 0xe) {
        uStack_100._0_6_ = CONCAT15('\r' - (char)uVar9,(undefined5)uStack_100);
        uStack_100 = CONCAT26(0x1c05,(undefined6)uStack_100);
        puVar7 = &uStack_108;
      }
      else {
        uStack_100 = CONCAT26(0xc05,(undefined6)uStack_100);
        uStack_108 = CONCAT44(uStack_108._4_4_,uVar15);
        puVar7 = (undefined8 *)FUN_1805fdc00(puVar14,uVar15 + 1);
        uStack_100 = uStack_100 & 0xffff000000000000 | (ulonglong)puVar7;
      }
      func_0x000180746604(puVar7,plVar18,uVar9 & 0xffffffff);
      *(undefined1 *)((uVar9 & 0xffffffff) + (longlong)puVar7) = 0;
      uStack_230 = 0x4050001807e71f8;
      puStack_238 = (undefined *)0xa;
      uVar15 = (uint)uStack_148;
      if (uStack_148._4_4_ <= (uint)uStack_148) {
        if (uStack_148._4_4_ == 0) {
          uVar12 = 0x10;
        }
        else {
          uVar12 = (uStack_148._4_4_ + 1 >> 1) + uStack_148._4_4_;
          if (uVar12 <= uStack_148._4_4_) goto code_r0x000180672a82;
        }
        uVar9 = FUN_180697080(puVar14,uStack_140 & 0xffffffffffff,(ulonglong)uStack_148._4_4_ << 5,
                              (ulonglong)uVar12 << 5);
        uStack_140 = uStack_140 & 0xffff000000000000 | uVar9;
        uStack_148 = CONCAT44(uVar12,(uint)uStack_148);
        uVar15 = (uint)uStack_148;
      }
code_r0x000180672a82:
      uVar9 = uStack_228;
      puVar7 = (undefined8 *)((ulonglong)uVar15 * 0x20 + (uStack_140 & 0xffffffffffff));
      *puVar7 = puStack_238;
      puVar7[1] = uStack_230;
      uStack_230 = uStack_230 & 0xffffffffffff;
      puVar8 = (undefined4 *)
               ((uStack_148 & 0xffffffff) * 0x20 + 0x10 + (uStack_140 & 0xffffffffffff));
      *puVar8 = (undefined4)uStack_108;
      puVar8[1] = uStack_108._4_4_;
      puVar8[2] = (undefined4)uStack_100;
      puVar8[3] = uStack_100._4_4_;
      uStack_100 = uStack_100 & 0xffffffffffff;
      iVar2 = (uint)uStack_148 + 1;
      uVar15 = (uint)uStack_118;
      uVar20 = (ulonglong)uStack_118 & 0xffffffff;
      uStack_148._0_4_ = iVar2;
      if (uStack_118._4_4_ <= (uint)uStack_118) {
        if (uStack_118._4_4_ == 0) {
          uVar12 = 0x10;
        }
        else {
          uVar12 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_;
          if (uVar12 <= uStack_118._4_4_) goto code_r0x000180672b2c;
        }
        uStack_228 = FUN_180697080(puVar14,uStack_228 & 0xffffffffffff,
                                   (ulonglong)uStack_118._4_4_ << 4,(ulonglong)uVar12 << 4);
        uStack_228 = uVar9 & 0xffff000000000000 | uStack_228;
        uStack_118 = (undefined *)((ulonglong)uVar12 << 0x20);
        uStack_110 = uStack_228;
      }
code_r0x000180672b2c:
      uStack_118 = (undefined *)CONCAT44(uStack_118._4_4_,uVar15 + 1);
      piVar1 = (int *)((uStack_228 & 0xffffffffffff) + uVar20 * 0x10);
      *piVar1 = (uint)uStack_148;
      piVar1[1] = uStack_148._4_4_;
      piVar1[2] = (int)uStack_140;
      piVar1[3] = uStack_140._4_4_;
      uStack_140 = uStack_140 & 0xffffffffffff;
      plVar13 = (longlong *)*plVar13;
      param_4 = ppuStack_1f0;
    } while (plVar13 != (longlong *)*plStack_1e8);
  }
  uStack_230 = 0x4050001807e7c48;
  puStack_238 = (undefined *)0x8;
  uVar15 = (uint)uStack_128;
  if (uStack_128._4_4_ <= (uint)uStack_128) {
    if (uStack_128._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
      if (uVar12 <= uStack_128._4_4_) goto code_r0x000180672c24;
    }
    uVar9 = FUN_180697080(puVar14,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar9;
    uStack_128 = CONCAT44(uVar12,(uint)uStack_128);
    uVar15 = (uint)uStack_128;
  }
code_r0x000180672c24:
  puVar7 = (undefined8 *)((ulonglong)uVar15 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar7 = puStack_238;
  puVar7[1] = uStack_230;
  puVar8 = (undefined4 *)((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
  *puVar8 = (uint)uStack_118;
  puVar8[1] = uStack_118._4_4_;
  puVar8[2] = (undefined4)uStack_110;
  puVar8[3] = uStack_110._4_4_;
  uStack_110 = uStack_110 & 0xffffffffffff;
  uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
  uStack_230 = 0x4050001807dd648;
  puStack_238 = (undefined *)0x4;
  uVar15 = (uint)uStack_e8;
  if ((uStack_e8._4_4_ <= (uint)uStack_e8) &&
     ((uStack_e8._4_4_ == 0 ||
      (uVar19 = (uStack_e8._4_4_ + 1 >> 1) + uStack_e8._4_4_, uStack_e8._4_4_ < uVar19)))) {
    uVar9 = FUN_180697080(puVar14,uStack_e0 & 0xffffffffffff,(ulonglong)uStack_e8._4_4_ << 5,
                          (ulonglong)uVar19 << 5);
    uStack_e0 = uStack_e0 & 0xffff000000000000 | uVar9;
    uStack_e8 = CONCAT44(uVar19,(uint)uStack_e8);
    uVar15 = (uint)uStack_e8;
  }
  puVar14 = (undefined8 *)((ulonglong)uVar15 * 0x20 + (uStack_e0 & 0xffffffffffff));
  *puVar14 = puStack_238;
  puVar14[1] = uStack_230;
  puVar14 = (undefined8 *)((uStack_e8 & 0xffffffff) * 0x20 + 0x10 + (uStack_e0 & 0xffffffffffff));
  *puVar14 = uStack_128;
  puVar14[1] = uStack_120;
  uStack_120 = uStack_120 & 0xffffffffffff;
  uStack_e8 = CONCAT44(uStack_e8._4_4_,(uint)uStack_e8 + 1);
  uStack_220 = 0;
  uStack_218 = 0;
  pcStack_210 = (char *)0x0;
  puStack_208 = (undefined1 *)0x0;
  lStack_200 = 0;
  uStack_1f8 = 0x100;
  puStack_88 = &uStack_220;
  uStack_80 = 0;
  uStack_78 = 0;
  uStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0x200;
  uStack_50 = 0x144;
  uStack_4c = 0;
  cVar6 = FUN_18063b3c0(&uStack_e8,&puStack_88);
  if (cVar6 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_78);
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        uRam0000000180879368 = 0;
        uRam0000000180879370 = 0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      puStack_240 = &UNK_1807e7378;
      uStack_248 = 0x484;
      FUN_18057a4b0(0x180879360,4,&UNK_1807cc748,&UNK_1807e7cb0);
    }
  }
  else {
    free(uStack_70);
    __3_YAXPEAX_Z(uStack_78);
    if (lStack_200 - (longlong)puStack_208 < 1) {
      FUN_1805fbdb0(&uStack_220,1);
    }
    *puStack_208 = 0;
    uStack_70 = 0xf;
    uStack_78 = 0;
    puStack_88 = (undefined8 *)((ulonglong)puStack_88 & 0xffffffffffffff00);
    if (*pcStack_210 != '\0') {
      puVar17 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar17 = (undefined8 *)((longlong)puVar17 + 1);
      } while (pcStack_210[(longlong)puVar17] != '\0');
    }
    FUN_180577de0(&puStack_88,pcStack_210,puVar17);
    if (param_4 != &puStack_88) {
      if ((undefined8 *)0xf < param_4[3]) {
        __3_YAXPEAX_Z(*param_4);
      }
      param_4[3] = (undefined8 *)0xf;
      param_4[2] = (undefined8 *)0x0;
      *(undefined1 *)param_4 = 0;
      FUN_180581c90(param_4,&puStack_88);
    }
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(puStack_88);
    }
  }
  free(pcStack_210);
  __3_YAXPEAX_Z(uStack_218);
  FUN_1805fb620(&uStack_e8);
  free(uStack_b8);
  __3_YAXPEAX_Z(uStack_c0);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_268);
  return;
}

