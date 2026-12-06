
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180663d80(undefined8 param_1,undefined4 param_2,longlong *param_3,undefined8 param_4)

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
  undefined **ppuVar10;
  uint uVar11;
  longlong *plVar12;
  undefined8 *puVar13;
  uint uVar14;
  undefined **ppuVar15;
  undefined8 *puVar16;
  longlong *plVar17;
  ulonglong uVar18;
  uint uVar19;
  undefined1 auStack_258 [32];
  undefined4 uStack_238;
  undefined *puStack_230;
  undefined *puStack_228;
  ulonglong uStack_220;
  undefined *puStack_218;
  ulonglong uStack_210;
  ulonglong uStack_208;
  undefined8 uStack_200;
  undefined8 uStack_1f8;
  char *pcStack_1f0;
  undefined1 *puStack_1e8;
  longlong lStack_1e0;
  undefined8 uStack_1d8;
  longlong *plStack_1d0;
  undefined8 uStack_1c8;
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
  undefined *puStack_160;
  undefined4 uStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  ulonglong uStack_110;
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
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_258;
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
  plStack_1d0 = param_3;
  uStack_1c8 = param_4;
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
  uStack_128 = 0;
  uStack_120 = 0x3000000000000;
  puStack_228 = &UNK_1807d7650;
  uStack_220 = CONCAT44(uStack_220._4_4_,7);
  puStack_d8 = puVar13;
  puStack_d0 = puVar13;
  FUN_180697150(&uStack_128,&puStack_228,0xbef,puVar13);
  uStack_f0 = 0xc05000000000000;
  uStack_f8 = 0x13;
  puVar6 = (undefined4 *)FUN_1805fdc00(puVar13,0x14);
  uVar3 = _UNK_1807e72d4;
  uVar2 = _UNK_1807e72d0;
  uVar1 = _UNK_1807e72cc;
  uStack_f0 = uStack_f0 & 0xffff000000000000 | (ulonglong)puVar6;
  *puVar6 = _UNK_1807e72c8;
  puVar6[1] = uVar1;
  puVar6[2] = uVar2;
  puVar6[3] = uVar3;
  *(undefined2 *)(puVar6 + 4) = _UNK_1807e72d8;
  *(undefined1 *)((longlong)puVar6 + 0x12) = UNK_1807e72da;
  *(undefined1 *)((longlong)puVar6 + 0x13) = 0;
  uStack_220 = 0x4050001807e72b0;
  puStack_228 = (undefined *)0xb;
  uVar19 = 0x10;
  uVar14 = (uint)uStack_128;
  if (uStack_128._4_4_ <= (uint)uStack_128) {
    if (uStack_128._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
      if (uVar11 <= uStack_128._4_4_) goto code_r0x000180663fab;
    }
    uVar7 = FUN_180697080(puVar13,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar7;
    uStack_128 = CONCAT44(uVar11,(uint)uStack_128);
    uVar14 = (uint)uStack_128;
  }
code_r0x000180663fab:
  puVar5 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar5 = puStack_228;
  puVar5[1] = uStack_220;
  puVar6 = (undefined4 *)((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_f8;
  puVar6[1] = uStack_f8._4_4_;
  puVar6[2] = (undefined4)uStack_f0;
  puVar6[3] = uStack_f0._4_4_;
  uStack_f0 = uStack_f0 & 0xffffffffffff;
  uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
  puStack_228 = &UNK_1807e72c0;
  uStack_220._0_4_ = 7;
  puStack_218 = &UNK_1807e71c4;
  uStack_210 = CONCAT44(uStack_210._4_4_,4);
  FUN_180696d80(&uStack_128,&puStack_218,&puStack_228,puVar13);
  puStack_228 = &UNK_1807e7128;
  uStack_220 = CONCAT44(uStack_220._4_4_,9);
  FUN_180697150(&uStack_128,&puStack_228,param_2,puVar13);
  uStack_220 = 0x4050001807d7690;
  puStack_228 = (undefined *)0x4;
  uVar14 = (uint)uStack_e8;
  if (uStack_e8._4_4_ <= (uint)uStack_e8) {
    if (uStack_e8._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_e8._4_4_ + 1 >> 1) + uStack_e8._4_4_;
      if (uVar11 <= uStack_e8._4_4_) goto code_r0x0001806640e0;
    }
    uVar7 = FUN_180697080(puVar13,uStack_e0 & 0xffffffffffff,(ulonglong)uStack_e8._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_e0 = uStack_e0 & 0xffff000000000000 | uVar7;
    uStack_e8 = CONCAT44(uVar11,(uint)uStack_e8);
    uVar14 = (uint)uStack_e8;
  }
code_r0x0001806640e0:
  puVar5 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_e0 & 0xffffffffffff));
  *puVar5 = puStack_228;
  puVar5[1] = uStack_220;
  puVar6 = (undefined4 *)((uStack_e8 & 0xffffffff) * 0x20 + 0x10 + (uStack_e0 & 0xffffffffffff));
  *puVar6 = (uint)uStack_128;
  puVar6[1] = uStack_128._4_4_;
  puVar6[2] = (undefined4)uStack_120;
  puVar6[3] = uStack_120._4_4_;
  uStack_120 = uStack_120 & 0xffffffffffff;
  uStack_e8 = CONCAT44(uStack_e8._4_4_,(uint)uStack_e8 + 1);
  uStack_118 = 0;
  uStack_110 = 0x3000000000000;
  puStack_228 = &UNK_1807e72e0;
  uStack_220 = CONCAT44(uStack_220._4_4_,0xc);
  FUN_180697290(&uStack_118,&puStack_228,param_3[1],puVar13);
  uStack_108 = 0;
  uStack_100 = 0x4000000000000;
  uStack_148 = 0;
  uStack_140 = 0x3000000000000;
  uStack_138 = 0;
  uStack_130 = 0x3000000000000;
  plVar12 = *(longlong **)*param_3;
  if (plVar12 != (longlong *)*param_3) {
    uStack_208 = 0x4000000000000;
    do {
      uStack_148 = 0;
      uStack_140 = 0x3000000000000;
      uVar7 = plVar12[7];
      plVar8 = plVar12 + 5;
      if (0xf < (ulonglong)plVar12[8]) {
        plVar8 = (longlong *)*plVar8;
      }
      plVar17 = (longlong *)&UNK_1807d45be;
      if (plVar8 != (longlong *)0x0) {
        plVar17 = plVar8;
      }
      uVar14 = (uint)uVar7;
      if (uVar14 < 0xe) {
        uStack_130._0_6_ = CONCAT15('\r' - (char)uVar7,(undefined5)uStack_130);
        uStack_130 = CONCAT26(0x1c05,(undefined6)uStack_130);
        puVar5 = &uStack_138;
      }
      else {
        uStack_130 = CONCAT26(0xc05,(undefined6)uStack_130);
        uStack_138 = CONCAT44(uStack_138._4_4_,uVar14);
        puVar5 = (undefined8 *)FUN_1805fdc00(puVar13,uVar14 + 1);
        uStack_130 = uStack_130 & 0xffff000000000000 | (ulonglong)puVar5;
      }
      func_0x000180746604(puVar5,plVar17,uVar7 & 0xffffffff);
      *(undefined1 *)((longlong)puVar5 + (uVar7 & 0xffffffff)) = 0;
      uStack_210 = 0x4050001807e72f0;
      puStack_218 = (undefined *)0xd;
      uVar14 = (uint)uStack_148;
      if (uStack_148._4_4_ <= (uint)uStack_148) {
        if (uStack_148._4_4_ == 0) {
          uVar11 = 0x10;
        }
        else {
          uVar11 = (uStack_148._4_4_ + 1 >> 1) + uStack_148._4_4_;
          if (uVar11 <= uStack_148._4_4_) goto code_r0x0001806642cd;
        }
        uVar7 = FUN_180697080(puVar13,uStack_140 & 0xffffffffffff,(ulonglong)uStack_148._4_4_ << 5,
                              (ulonglong)uVar11 << 5);
        uStack_140 = uStack_140 & 0xffff000000000000 | uVar7;
        uStack_148 = CONCAT44(uVar11,(uint)uStack_148);
        uVar14 = (uint)uStack_148;
      }
code_r0x0001806642cd:
      puVar5 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_140 & 0xffffffffffff));
      *puVar5 = puStack_218;
      puVar5[1] = uStack_210;
      uStack_210 = uStack_210 & 0xffffffffffff;
      puVar6 = (undefined4 *)
               ((uStack_148 & 0xffffffff) * 0x20 + 0x10 + (uStack_140 & 0xffffffffffff));
      *puVar6 = (undefined4)uStack_138;
      puVar6[1] = uStack_138._4_4_;
      puVar6[2] = (undefined4)uStack_130;
      puVar6[3] = uStack_130._4_4_;
      uStack_130 = uStack_130 & 0xffffffffffff;
      uStack_148 = CONCAT44(uStack_148._4_4_,(uint)uStack_148 + 1);
      puStack_1a0 = &UNK_1807e70e8;
      uStack_198 = 0xb;
      FUN_180697150(&uStack_148,&puStack_1a0,(int)plVar12[2],puVar13);
      if (*(int *)((longlong)plVar12 + 0x14) == 0) {
        puStack_1c0 = &UNK_1807c90a0;
        uStack_1b8 = 5;
        puStack_1b0 = &UNK_1807e7300;
        uStack_1a8 = 0xe;
        ppuVar15 = &puStack_1c0;
        ppuVar10 = &puStack_1b0;
      }
      else {
        puStack_160 = &UNK_1807c90a8;
        uStack_158 = 4;
        puStack_170 = &UNK_1807e7300;
        uStack_168 = 0xe;
        ppuVar15 = &puStack_160;
        ppuVar10 = &puStack_170;
      }
      FUN_180696d80(&uStack_148,ppuVar10,ppuVar15,puVar13);
      puStack_180 = &UNK_1807e73d0;
      uStack_178 = 8;
      FUN_180697150(&uStack_148,&puStack_180,(int)plVar12[3],puVar13);
      uVar7 = plVar12[0xb];
      plVar8 = plVar12 + 9;
      if (0xf < (ulonglong)plVar12[0xc]) {
        plVar8 = (longlong *)*plVar8;
      }
      plVar17 = (longlong *)&UNK_1807d45be;
      if (plVar8 != (longlong *)0x0) {
        plVar17 = plVar8;
      }
      uVar14 = (uint)uVar7;
      if (uVar14 < 0xe) {
        uStack_130._0_6_ = CONCAT15('\r' - (char)uVar7,(undefined5)uStack_130);
        uStack_130 = CONCAT26(0x1c05,(undefined6)uStack_130);
        puVar5 = &uStack_138;
      }
      else {
        uStack_130 = CONCAT26(0xc05,(undefined6)uStack_130);
        uStack_138 = CONCAT44(uStack_138._4_4_,uVar14);
        puVar5 = (undefined8 *)FUN_1805fdc00(puVar13,uVar14 + 1);
        uStack_130 = uStack_130 & 0xffff000000000000 | (ulonglong)puVar5;
      }
      func_0x000180746604(puVar5,plVar17,uVar7 & 0xffffffff);
      *(undefined1 *)((uVar7 & 0xffffffff) + (longlong)puVar5) = 0;
      uStack_220 = 0x4050001807e73e0;
      puStack_228 = (undefined *)0xd;
      uVar14 = (uint)uStack_148;
      if (uStack_148._4_4_ <= (uint)uStack_148) {
        if (uStack_148._4_4_ == 0) {
          uVar11 = 0x10;
        }
        else {
          uVar11 = (uStack_148._4_4_ + 1 >> 1) + uStack_148._4_4_;
          if (uVar11 <= uStack_148._4_4_) goto code_r0x0001806644e4;
        }
        uVar7 = FUN_180697080(puVar13,uStack_140 & 0xffffffffffff,(ulonglong)uStack_148._4_4_ << 5,
                              (ulonglong)uVar11 << 5);
        uStack_140 = uStack_140 & 0xffff000000000000 | uVar7;
        uStack_148 = CONCAT44(uVar11,(uint)uStack_148);
        uVar14 = (uint)uStack_148;
      }
code_r0x0001806644e4:
      puVar5 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_140 & 0xffffffffffff));
      *puVar5 = puStack_228;
      puVar5[1] = uStack_220;
      uStack_220 = uStack_220 & 0xffffffffffff;
      puVar6 = (undefined4 *)
               ((uStack_148 & 0xffffffff) * 0x20 + 0x10 + (uStack_140 & 0xffffffffffff));
      *puVar6 = (undefined4)uStack_138;
      puVar6[1] = uStack_138._4_4_;
      puVar6[2] = (undefined4)uStack_130;
      puVar6[3] = uStack_130._4_4_;
      uStack_130 = uStack_130 & 0xffffffffffff;
      uStack_148 = CONCAT44(uStack_148._4_4_,(uint)uStack_148 + 1);
      puStack_190 = &UNK_1807e73f0;
      uStack_188 = 10;
      FUN_180697150(&uStack_148,&puStack_190,*(undefined4 *)((longlong)plVar12 + 0x1c),puVar13);
      puStack_88 = (undefined8 *)&UNK_1807e7400;
      uStack_80 = CONCAT44(uStack_80._4_4_,8);
      FUN_180697150(&uStack_148,&puStack_88,(int)plVar12[4],puVar13);
      uVar7 = uStack_208;
      uVar14 = (uint)uStack_108;
      uVar18 = uStack_108 & 0xffffffff;
      if (uStack_108._4_4_ <= (uint)uStack_108) {
        if (uStack_108._4_4_ == 0) {
          uVar11 = 0x10;
        }
        else {
          uVar11 = (uStack_108._4_4_ + 1 >> 1) + uStack_108._4_4_;
          if (uVar11 <= uStack_108._4_4_) goto code_r0x0001806645e3;
        }
        uStack_208 = FUN_180697080(puVar13,uStack_208 & 0xffffffffffff,
                                   (ulonglong)uStack_108._4_4_ << 4,(ulonglong)uVar11 << 4);
        uStack_208 = uVar7 & 0xffff000000000000 | uStack_208;
        uStack_108 = (ulonglong)uVar11 << 0x20;
        uStack_100 = uStack_208;
      }
code_r0x0001806645e3:
      uStack_108 = CONCAT44(uStack_108._4_4_,uVar14 + 1);
      puVar6 = (undefined4 *)((uStack_208 & 0xffffffffffff) + uVar18 * 0x10);
      *puVar6 = (uint)uStack_148;
      puVar6[1] = uStack_148._4_4_;
      puVar6[2] = (undefined4)uStack_140;
      puVar6[3] = uStack_140._4_4_;
      uStack_140 = uStack_140 & 0xffffffffffff;
      plVar12 = (longlong *)*plVar12;
      param_4 = uStack_1c8;
    } while (plVar12 != (longlong *)*plStack_1d0);
  }
  uStack_220 = 0x4050001807e7368;
  puStack_228 = (undefined *)0xd;
  uVar14 = (uint)uStack_118;
  if (uStack_118._4_4_ <= (uint)uStack_118) {
    if (uStack_118._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_;
      if (uVar11 <= uStack_118._4_4_) goto code_r0x0001806646cb;
    }
    uVar7 = FUN_180697080(puVar13,uStack_110 & 0xffffffffffff,(ulonglong)uStack_118._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_110 = uStack_110 & 0xffff000000000000 | uVar7;
    uStack_118 = CONCAT44(uVar11,(uint)uStack_118);
    uVar14 = (uint)uStack_118;
  }
code_r0x0001806646cb:
  puVar5 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_110 & 0xffffffffffff));
  *puVar5 = puStack_228;
  puVar5[1] = uStack_220;
  puVar6 = (undefined4 *)((uStack_118 & 0xffffffff) * 0x20 + 0x10 + (uStack_110 & 0xffffffffffff));
  *puVar6 = (uint)uStack_108;
  puVar6[1] = uStack_108._4_4_;
  puVar6[2] = (undefined4)uStack_100;
  puVar6[3] = uStack_100._4_4_;
  uStack_100 = uStack_100 & 0xffffffffffff;
  uStack_118 = CONCAT44(uStack_118._4_4_,(uint)uStack_118 + 1);
  uStack_220 = 0x4050001807dd648;
  puStack_228 = (undefined *)0x4;
  uVar14 = (uint)uStack_e8;
  if ((uStack_e8._4_4_ <= (uint)uStack_e8) &&
     ((uStack_e8._4_4_ == 0 ||
      (uVar19 = (uStack_e8._4_4_ + 1 >> 1) + uStack_e8._4_4_, uStack_e8._4_4_ < uVar19)))) {
    uVar7 = FUN_180697080(puVar13,uStack_e0 & 0xffffffffffff,(ulonglong)uStack_e8._4_4_ << 5,
                          (ulonglong)uVar19 << 5);
    uStack_e0 = uStack_e0 & 0xffff000000000000 | uVar7;
    uStack_e8 = CONCAT44(uVar19,(uint)uStack_e8);
    uVar14 = (uint)uStack_e8;
  }
  puVar13 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_e0 & 0xffffffffffff));
  *puVar13 = puStack_228;
  puVar13[1] = uStack_220;
  puVar13 = (undefined8 *)((uStack_e8 & 0xffffffff) * 0x20 + 0x10 + (uStack_e0 & 0xffffffffffff));
  *puVar13 = uStack_118;
  puVar13[1] = uStack_110;
  uStack_110 = uStack_110 & 0xffffffffffff;
  uStack_e8 = CONCAT44(uStack_e8._4_4_,(uint)uStack_e8 + 1);
  uStack_200 = 0;
  uStack_1f8 = 0;
  pcStack_1f0 = (char *)0x0;
  puStack_1e8 = (undefined1 *)0x0;
  lStack_1e0 = 0;
  uStack_1d8 = 0x100;
  puStack_88 = &uStack_200;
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
      puStack_230 = &UNK_1807e7378;
      uStack_238 = 0x131;
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e7390);
    }
  }
  else {
    free(uStack_70);
    __3_YAXPEAX_Z(uStack_78);
    if (lStack_1e0 - (longlong)puStack_1e8 < 1) {
      FUN_1805fbdb0(&uStack_200,1);
    }
    *puStack_1e8 = 0;
    uStack_70 = 0xf;
    uStack_78 = 0;
    puStack_88 = (undefined8 *)((ulonglong)puStack_88 & 0xffffffffffffff00);
    if (*pcStack_1f0 != '\0') {
      puVar16 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar16 = (undefined8 *)((longlong)puVar16 + 1);
      } while (pcStack_1f0[(longlong)puVar16] != '\0');
    }
    FUN_180577de0(&puStack_88,pcStack_1f0,puVar16);
    FUN_1805814e0(param_4,&puStack_88);
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(puStack_88);
    }
  }
  free(pcStack_1f0);
  __3_YAXPEAX_Z(uStack_1f8);
  FUN_1805fb620(&uStack_e8);
  free(uStack_b8);
  __3_YAXPEAX_Z(uStack_c0);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_258);
  return;
}

