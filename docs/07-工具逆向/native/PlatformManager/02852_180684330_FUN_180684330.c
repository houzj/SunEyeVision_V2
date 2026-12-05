
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180684330(undefined8 param_1,undefined4 param_2,longlong *param_3,undefined4 param_4,
                  undefined8 **param_5)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined4 *puVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  uint uVar9;
  longlong *plVar10;
  uint uVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  uint uVar14;
  undefined1 auStack_1c8 [32];
  undefined4 uStack_1a8;
  undefined *puStack_1a0;
  undefined8 **ppuStack_198;
  undefined8 uStack_190;
  undefined4 uStack_188;
  undefined8 uStack_180;
  undefined8 uStack_178;
  char *pcStack_170;
  undefined1 *puStack_168;
  longlong lStack_160;
  undefined8 uStack_158;
  longlong *plStack_150;
  undefined8 uStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  ulonglong uStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined8 *puStack_f8;
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  ulonglong uStack_e0;
  undefined8 uStack_d8;
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined4 uStack_c0;
  undefined1 uStack_bc;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined8 *puStack_98;
  undefined8 *puStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined4 uStack_58;
  undefined8 uStack_50;
  ulonglong uStack_48;
  
  uStack_148 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1c8;
  ppuStack_198 = param_5;
  uStack_a8 = 0;
  puVar12 = (undefined8 *)0x0;
  uStack_a0 = 0;
  puStack_98 = (undefined8 *)0x0;
  puStack_90 = (undefined8 *)0x0;
  uStack_88 = 0;
  uStack_80 = 0;
  uStack_78 = 0;
  uStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0x400;
  uStack_58 = 0;
  uStack_50 = 0;
  uStack_188 = param_2;
  plStack_150 = param_3;
  puVar5 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar13 = puVar12;
  if (puVar5 != (undefined8 *)0x0) {
    *puVar5 = 0;
    puVar5[1] = 0x10000;
    puVar5[2] = 0;
    puVar5[3] = 0;
    puVar5[4] = 0;
    puVar13 = puVar5;
  }
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_130 = 0;
  uStack_128 = 0x3000000000000;
  uStack_140 = &UNK_1807d7650;
  uStack_138 = CONCAT44(uStack_138._4_4_,7);
  puStack_98 = puVar13;
  puStack_90 = puVar13;
  FUN_180697150(&uStack_130,&uStack_140,0xbfe,puVar13);
  uStack_b0 = 0xc05000000000000;
  uStack_b8 = 0x11;
  puVar6 = (undefined4 *)FUN_1805fdc00(puVar13,0x12);
  uVar3 = _UNK_1807e8af4;
  uVar2 = _UNK_1807e8af0;
  uVar1 = _UNK_1807e8aec;
  uStack_b0 = uStack_b0 & 0xffff000000000000 | (ulonglong)puVar6;
  *puVar6 = _UNK_1807e8ae8;
  puVar6[1] = uVar1;
  puVar6[2] = uVar2;
  puVar6[3] = uVar3;
  *(undefined1 *)(puVar6 + 4) = UNK_1807e8af8;
  *(undefined1 *)((longlong)puVar6 + 0x11) = 0;
  uStack_138 = 0x4050001807e72b0;
  uStack_140 = (undefined *)0xb;
  uVar9 = (uint)uStack_130;
  if (uStack_130._4_4_ <= (uint)uStack_130) {
    if (uStack_130._4_4_ == 0) {
      uVar14 = 0x10;
    }
    else {
      uVar14 = (uStack_130._4_4_ + 1 >> 1) + uStack_130._4_4_;
      if (uVar14 <= uStack_130._4_4_) goto code_r0x000180684535;
    }
    uVar7 = FUN_180697080(puVar13,uStack_128 & 0xffffffffffff,(ulonglong)uStack_130._4_4_ << 5,
                          (ulonglong)uVar14 << 5);
    uStack_128 = uStack_128 & 0xffff000000000000 | uVar7;
    uStack_130 = CONCAT44(uVar14,(uint)uStack_130);
    uVar9 = (uint)uStack_130;
  }
code_r0x000180684535:
  puVar5 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_128 & 0xffffffffffff));
  *puVar5 = uStack_140;
  puVar5[1] = uStack_138;
  puVar6 = (undefined4 *)((uStack_130 & 0xffffffff) * 0x20 + 0x10 + (uStack_128 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_b8;
  puVar6[1] = uStack_b8._4_4_;
  puVar6[2] = (undefined4)uStack_b0;
  puVar6[3] = uStack_b0._4_4_;
  uStack_b0 = uStack_b0 & 0xffffffffffff;
  uStack_130 = CONCAT44(uStack_130._4_4_,(uint)uStack_130 + 1);
  uStack_140 = &UNK_1807e72c0;
  uStack_138 = CONCAT44(uStack_138._4_4_,7);
  puStack_f8 = (undefined8 *)&UNK_1807e71c4;
  uStack_f0._0_4_ = 4;
  FUN_180696d80(&uStack_130,&puStack_f8,&uStack_140,puVar13);
  puStack_f8 = (undefined8 *)&UNK_1807e7128;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,9);
  FUN_180697150(&uStack_130,&puStack_f8,param_4,puVar13);
  uStack_138 = 0x4050001807d7690;
  uStack_140 = (undefined *)0x4;
  uVar9 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar14 = 0x10;
    }
    else {
      uVar14 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar14 <= uStack_a8._4_4_) goto code_r0x00018068466d;
    }
    uVar7 = FUN_180697080(puVar13,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar14 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar7;
    uStack_a8 = CONCAT44(uVar14,(uint)uStack_a8);
    uVar9 = (uint)uStack_a8;
  }
code_r0x00018068466d:
  puVar5 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar5 = uStack_140;
  puVar5[1] = uStack_138;
  puVar6 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar6 = (uint)uStack_130;
  puVar6[1] = uStack_130._4_4_;
  puVar6[2] = (undefined4)uStack_128;
  puVar6[3] = uStack_128._4_4_;
  uStack_128 = uStack_128 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_120 = 0;
  uStack_118 = 0x3000000000000;
  puStack_f8 = (undefined8 *)&UNK_1807e70f8;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,8);
  FUN_180697150(&uStack_120,&puStack_f8,uStack_188,puVar13);
  uStack_140 = (undefined *)0x0;
  uStack_138 = 0x4000000000000;
  uStack_110 = 0;
  uStack_108 = 0x3000000000000;
  plVar10 = *(longlong **)*param_3;
  if (plVar10 != (longlong *)*param_3) {
    uStack_140._4_4_ = 0;
    uStack_140._0_4_ = 0;
    uVar7 = uStack_138;
    uVar9 = uStack_140._4_4_;
    uVar14 = (uint)uStack_140;
    do {
      uVar11 = 0x10;
      uStack_110 = 0;
      uStack_108 = 0x3000000000000;
      puStack_f8 = (undefined8 *)&UNK_1807e8ab4;
      uStack_f0 = CONCAT44(uStack_f0._4_4_,5);
      FUN_180697150(&uStack_110,&puStack_f8,(int)plVar10[2],puVar13);
      if ((uVar9 <= uVar14) && ((uVar9 == 0 || (uVar11 = (uVar9 + 1 >> 1) + uVar9, uVar9 < uVar11)))
         ) {
        uVar8 = FUN_180697080(puVar13,uVar7 & 0xffffffffffff,(ulonglong)uVar9 << 4,
                              (ulonglong)uVar11 << 4);
        uVar7 = uVar7 & 0xffff000000000000 | uVar8;
        uStack_140 = (undefined *)((ulonglong)uVar11 << 0x20);
        uVar9 = uVar11;
        uStack_138 = uVar7;
      }
      uVar8 = (ulonglong)uVar14;
      uVar14 = uVar14 + 1;
      uStack_140 = (undefined *)CONCAT44(uStack_140._4_4_,uVar14);
      puVar6 = (undefined4 *)((uVar7 & 0xffffffffffff) + uVar8 * 0x10);
      *puVar6 = (undefined4)uStack_110;
      puVar6[1] = uStack_110._4_4_;
      puVar6[2] = (undefined4)uStack_108;
      puVar6[3] = uStack_108._4_4_;
      uStack_108 = uStack_108 & 0xffffffffffff;
      plVar10 = (longlong *)*plVar10;
      param_5 = ppuStack_198;
    } while (plVar10 != (longlong *)*plStack_150);
  }
  uVar14 = 0x10;
  uStack_190 = 0x4050001807e8ac0;
  ppuStack_198 = (undefined8 **)0x7;
  uVar9 = (uint)uStack_120;
  if (uStack_120._4_4_ <= (uint)uStack_120) {
    if (uStack_120._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
      if (uVar11 <= uStack_120._4_4_) goto code_r0x00018068488e;
    }
    uVar7 = FUN_180697080(puVar13,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar7;
    uStack_120 = CONCAT44(uVar11,(uint)uStack_120);
    uVar9 = (uint)uStack_120;
  }
code_r0x00018068488e:
  puVar5 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar5 = ppuStack_198;
  puVar5[1] = uStack_190;
  puVar6 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff));
  *puVar6 = (uint)uStack_140;
  puVar6[1] = uStack_140._4_4_;
  puVar6[2] = (undefined4)uStack_138;
  puVar6[3] = uStack_138._4_4_;
  uStack_138 = uStack_138 & 0xffffffffffff;
  uStack_120 = CONCAT44(uStack_120._4_4_,(uint)uStack_120 + 1);
  uStack_190 = 0x4050001807dd648;
  ppuStack_198 = (undefined8 **)0x4;
  uVar9 = (uint)uStack_a8;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar14 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar14)))) {
    uVar7 = FUN_180697080(puVar13,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar14 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar7;
    uStack_a8 = CONCAT44(uVar14,(uint)uStack_a8);
    uVar9 = (uint)uStack_a8;
  }
  puVar13 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar13 = ppuStack_198;
  puVar13[1] = uStack_190;
  puVar13 = (undefined8 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar13 = uStack_120;
  puVar13[1] = uStack_118;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_180 = 0;
  uStack_178 = 0;
  pcStack_170 = (char *)0x0;
  puStack_168 = (undefined1 *)0x0;
  lStack_160 = 0;
  uStack_158 = 0x100;
  puStack_f8 = &uStack_180;
  uStack_f0 = 0;
  uStack_e8 = 0;
  uStack_e0 = 0;
  uStack_d8 = 0;
  uStack_d0 = 0;
  uStack_c8 = 0x200;
  uStack_c0 = 0x144;
  uStack_bc = 0;
  cVar4 = FUN_18063b3c0(&uStack_a8,&puStack_f8);
  if (cVar4 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_e8);
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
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
      puStack_1a0 = &UNK_1807e7378;
      uStack_1a8 = 0xaf4;
      FUN_18057a4b0(0x180879360,4,&UNK_1807cc748,&UNK_1807e8a38);
    }
  }
  else {
    free(uStack_e0);
    __3_YAXPEAX_Z(uStack_e8);
    if (lStack_160 - (longlong)puStack_168 < 1) {
      FUN_1805fbdb0(&uStack_180,1);
    }
    *puStack_168 = 0;
    uStack_e0 = 0xf;
    uStack_e8 = 0;
    puStack_f8 = (undefined8 *)((ulonglong)puStack_f8 & 0xffffffffffffff00);
    if (*pcStack_170 != '\0') {
      puVar12 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar12 = (undefined8 *)((longlong)puVar12 + 1);
      } while (pcStack_170[(longlong)puVar12] != '\0');
    }
    FUN_180577de0(&puStack_f8,pcStack_170,puVar12);
    if (param_5 != &puStack_f8) {
      if ((undefined8 *)0xf < param_5[3]) {
        __3_YAXPEAX_Z(*param_5);
      }
      param_5[3] = (undefined8 *)0xf;
      param_5[2] = (undefined8 *)0x0;
      *(undefined1 *)param_5 = 0;
      FUN_180581c90(param_5,&puStack_f8);
    }
    if (0xf < uStack_e0) {
      __3_YAXPEAX_Z(puStack_f8);
    }
  }
  free(pcStack_170);
  __3_YAXPEAX_Z(uStack_178);
  if (puStack_90 != (undefined8 *)0x0) {
    FUN_1805fb6a0();
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1c8);
  return;
}

