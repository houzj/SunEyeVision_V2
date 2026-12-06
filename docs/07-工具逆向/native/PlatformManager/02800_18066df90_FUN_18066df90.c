
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18066df90(undefined8 param_1,undefined4 param_2,undefined *param_3,undefined4 param_4,
                  undefined8 param_5)

{
  int *piVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  char cVar5;
  undefined8 *puVar6;
  undefined4 *puVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  undefined8 uVar10;
  uint uVar11;
  uint uVar12;
  int iVar13;
  undefined *puVar14;
  ulonglong uVar15;
  undefined8 *puVar16;
  uint uVar17;
  undefined1 auStack_1b8 [32];
  undefined4 uStack_198;
  undefined *puStack_190;
  undefined8 uStack_188;
  undefined8 uStack_180;
  char *pcStack_178;
  undefined1 *puStack_170;
  longlong lStack_168;
  undefined8 uStack_160;
  undefined8 uStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  ulonglong uStack_110;
  undefined8 *puStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  ulonglong uStack_f0;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  undefined4 uStack_d0;
  undefined1 uStack_cc;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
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
  
  uStack_150 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1b8;
  uStack_158 = param_5;
  uStack_a8 = 0;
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
  puVar6 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar16 = (undefined8 *)0x0;
  if (puVar6 != (undefined8 *)0x0) {
    *puVar6 = 0;
    puVar6[1] = 0x10000;
    puVar6[2] = 0;
    puVar6[3] = 0;
    puVar6[4] = 0;
    puVar16 = puVar6;
  }
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_138 = 0;
  uStack_130 = 0x3000000000000;
  puStack_108 = (undefined8 *)&UNK_1807d7650;
  uStack_100 = CONCAT44(uStack_100._4_4_,7);
  puStack_98 = puVar16;
  puStack_90 = puVar16;
  FUN_180697150(&uStack_138,&puStack_108,0xbc6,puVar16);
  uStack_b0 = 0xc05000000000000;
  uStack_b8 = 0x21;
  puVar7 = (undefined4 *)FUN_1805fdc00(puVar16,0x22);
  uVar4 = _UNK_1807e78fc;
  uVar3 = _UNK_1807e78f8;
  uVar2 = _UNK_1807e78f4;
  uStack_b0 = uStack_b0 & 0xffff000000000000 | (ulonglong)puVar7;
  *puVar7 = _UNK_1807e78f0;
  puVar7[1] = uVar2;
  puVar7[2] = uVar3;
  puVar7[3] = uVar4;
  uVar4 = _UNK_1807e790c;
  uVar3 = _UNK_1807e7908;
  uVar2 = _UNK_1807e7904;
  puVar7[4] = _UNK_1807e7900;
  puVar7[5] = uVar2;
  puVar7[6] = uVar3;
  puVar7[7] = uVar4;
  *(undefined1 *)(puVar7 + 8) = UNK_1807e7910;
  *(undefined1 *)((longlong)puVar7 + 0x21) = 0;
  uStack_140 = 0x4050001807e72b0;
  uStack_148 = (undefined *)0xb;
  uVar17 = 0x10;
  uVar11 = (uint)uStack_138;
  if (uStack_138._4_4_ <= (uint)uStack_138) {
    if (uStack_138._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_138._4_4_ + 1 >> 1) + uStack_138._4_4_;
      if (uVar12 <= uStack_138._4_4_) goto code_r0x00018066e19a;
    }
    uVar8 = FUN_180697080(puVar16,uStack_130 & 0xffffffffffff,(ulonglong)uStack_138._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_130 = uStack_130 & 0xffff000000000000 | uVar8;
    uStack_138 = CONCAT44(uVar12,(uint)uStack_138);
    uVar11 = (uint)uStack_138;
  }
code_r0x00018066e19a:
  puVar6 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_130 & 0xffffffffffff));
  *puVar6 = uStack_148;
  puVar6[1] = uStack_140;
  puVar7 = (undefined4 *)((uStack_138 & 0xffffffff) * 0x20 + 0x10 + (uStack_130 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_b8;
  puVar7[1] = uStack_b8._4_4_;
  puVar7[2] = (undefined4)uStack_b0;
  puVar7[3] = uStack_b0._4_4_;
  uStack_b0 = uStack_b0 & 0xffffffffffff;
  uStack_138 = CONCAT44(uStack_138._4_4_,(uint)uStack_138 + 1);
  puStack_108 = (undefined8 *)&UNK_1807e72c0;
  uStack_100._0_4_ = 7;
  uStack_148 = &UNK_1807e71c4;
  uStack_140 = CONCAT44(uStack_140._4_4_,4);
  FUN_180696d80(&uStack_138,&uStack_148,&puStack_108,puVar16);
  puStack_108 = (undefined8 *)&UNK_1807e7128;
  uStack_100 = CONCAT44(uStack_100._4_4_,9);
  FUN_180697150(&uStack_138,&puStack_108,param_4,puVar16);
  uStack_140 = 0x4050001807d7690;
  uStack_148 = (undefined *)0x4;
  uVar11 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar12 <= uStack_a8._4_4_) goto code_r0x00018066e2c8;
    }
    uVar8 = FUN_180697080(puVar16,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar8;
    uStack_a8 = CONCAT44(uVar12,(uint)uStack_a8);
    uVar11 = (uint)uStack_a8;
  }
code_r0x00018066e2c8:
  puVar6 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar6 = uStack_148;
  puVar6[1] = uStack_140;
  puVar7 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar7 = (uint)uStack_138;
  puVar7[1] = uStack_138._4_4_;
  puVar7[2] = (undefined4)uStack_130;
  puVar7[3] = uStack_130._4_4_;
  uStack_130 = uStack_130 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_148 = (undefined *)0x0;
  uStack_140 = 0x4000000000000;
  uStack_c8 = 0;
  uStack_c0 = 0x3000000000000;
  uStack_118 = 0;
  uStack_110 = 0x3000000000000;
  uStack_128 = 0;
  uStack_120 = 0x3000000000000;
  puStack_108 = (undefined8 *)&UNK_1807e7914;
  uStack_100._0_4_ = 6;
  FUN_180697150(&uStack_118,&puStack_108,1,puVar16);
  puStack_108 = (undefined8 *)&UNK_1807e7734;
  uStack_100._0_4_ = 5;
  FUN_180697150(&uStack_128,&puStack_108,0,puVar16);
  puStack_108 = (undefined8 *)&UNK_1807e7278;
  uStack_100 = CONCAT44(uStack_100._4_4_,0xb);
  FUN_180697150(&uStack_128,&puStack_108,param_2,puVar16);
  uStack_c8 = 0;
  puVar6 = (undefined8 *)0xffffffffffffffff;
  uVar8 = 0xffffffffffffffff;
  do {
    uVar15 = uVar8;
    uVar8 = uVar15 + 1;
  } while (param_3[uVar8] != '\0');
  puVar14 = &UNK_1807d45be;
  if (param_3 != (undefined *)0x0) {
    puVar14 = param_3;
  }
  if ((uint)uVar8 < 0xe) {
    uStack_c0 = CONCAT26(0x1c05,(uint6)(byte)(0xd - (char)uVar8) << 0x28);
    puVar9 = &uStack_c8;
  }
  else {
    uStack_c0 = 0xc05000000000000;
    uStack_c8 = uVar8 & 0xffffffff;
    puVar9 = (undefined8 *)FUN_1805fdc00(puVar16,(int)uVar15 + 2);
    uStack_c0 = uStack_c0 & 0xffff000000000000 | (ulonglong)puVar9;
  }
  func_0x000180746604(puVar9,puVar14,uVar8 & 0xffffffff);
  *(undefined1 *)((longlong)puVar9 + (uVar8 & 0xffffffff)) = 0;
  uStack_100 = 0x4050001807e7a10;
  puStack_108 = (undefined8 *)0xa;
  uVar11 = (uint)uStack_128;
  if (uStack_128._4_4_ <= (uint)uStack_128) {
    if (uStack_128._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
      if (uVar12 <= uStack_128._4_4_) goto code_r0x00018066e4d4;
    }
    uVar8 = FUN_180697080(puVar16,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar8;
    uStack_128 = CONCAT44(uVar12,(uint)uStack_128);
    uVar11 = (uint)uStack_128;
  }
code_r0x00018066e4d4:
  uVar8 = uStack_140;
  puVar9 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar9 = puStack_108;
  puVar9[1] = uStack_100;
  puVar7 = (undefined4 *)((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_c8;
  puVar7[1] = uStack_c8._4_4_;
  puVar7[2] = (undefined4)uStack_c0;
  puVar7[3] = uStack_c0._4_4_;
  uStack_c0 = uStack_c0 & 0xffffffffffff;
  iVar13 = (uint)uStack_128 + 1;
  uVar11 = (uint)uStack_148;
  uVar15 = (ulonglong)uStack_148 & 0xffffffff;
  uStack_128._0_4_ = iVar13;
  if (uStack_148._4_4_ <= (uint)uStack_148) {
    if (uStack_148._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_148._4_4_ + 1 >> 1) + uStack_148._4_4_;
      if (uVar12 <= uStack_148._4_4_) goto code_r0x00018066e573;
    }
    uStack_140 = FUN_180697080(puVar16,uStack_140 & 0xffffffffffff,(ulonglong)uStack_148._4_4_ << 4,
                               (ulonglong)uVar12 << 4);
    uStack_140 = uVar8 & 0xffff000000000000 | uStack_140;
    uStack_148 = (undefined *)((ulonglong)uVar12 << 0x20);
  }
code_r0x00018066e573:
  iVar13 = uVar11 + 1;
  piVar1 = (int *)((uStack_140 & 0xffffffffffff) + uVar15 * 0x10);
  *piVar1 = (uint)uStack_128;
  piVar1[1] = uStack_128._4_4_;
  piVar1[2] = (int)uStack_120;
  piVar1[3] = uStack_120._4_4_;
  uStack_120 = uStack_120 & 0xffffffffffff;
  uStack_100 = 0x4050001807e7a20;
  puStack_108 = (undefined8 *)0x7;
  uVar11 = (uint)uStack_118;
  uStack_148._0_4_ = iVar13;
  if (uStack_118._4_4_ <= (uint)uStack_118) {
    if (uStack_118._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_;
      if (uVar12 <= uStack_118._4_4_) goto code_r0x00018066e62b;
    }
    uVar8 = FUN_180697080(puVar16,uStack_110 & 0xffffffffffff,(ulonglong)uStack_118._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_110 = uStack_110 & 0xffff000000000000 | uVar8;
    uStack_118 = CONCAT44(uVar12,(uint)uStack_118);
    uVar11 = (uint)uStack_118;
  }
code_r0x00018066e62b:
  puVar9 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_110 & 0xffffffffffff));
  *puVar9 = puStack_108;
  puVar9[1] = uStack_100;
  piVar1 = (int *)((uStack_118 & 0xffffffff) * 0x20 + 0x10 + (uStack_110 & 0xffffffffffff));
  *piVar1 = (uint)uStack_148;
  piVar1[1] = uStack_148._4_4_;
  piVar1[2] = (int)uStack_140;
  piVar1[3] = uStack_140._4_4_;
  uStack_140 = uStack_140 & 0xffffffffffff;
  uStack_118 = CONCAT44(uStack_118._4_4_,(uint)uStack_118 + 1);
  uStack_100 = 0x4050001807dd648;
  puStack_108 = (undefined8 *)0x4;
  uVar11 = (uint)uStack_a8;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar17 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar17)))) {
    uVar8 = FUN_180697080(puVar16,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar17 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar8;
    uStack_a8 = CONCAT44(uVar17,(uint)uStack_a8);
    uVar11 = (uint)uStack_a8;
  }
  puVar16 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar16 = puStack_108;
  puVar16[1] = uStack_100;
  puVar16 = (undefined8 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar16 = uStack_118;
  puVar16[1] = uStack_110;
  uStack_110 = uStack_110 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_188 = 0;
  uStack_180 = 0;
  pcStack_178 = (char *)0x0;
  puStack_170 = (undefined1 *)0x0;
  lStack_168 = 0;
  uStack_160 = 0x100;
  puStack_108 = &uStack_188;
  uStack_100 = 0;
  uStack_f8 = 0;
  uStack_f0 = 0;
  uStack_e8 = 0;
  uStack_e0 = 0;
  uStack_d8 = 0x200;
  uStack_d0 = 0x144;
  uStack_cc = 0;
  cVar5 = FUN_18063b3c0(&uStack_a8,&puStack_108);
  if (cVar5 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_f8);
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar10 = FUN_18057a310();
      puStack_190 = &UNK_1807e7378;
      uStack_198 = 0x389;
      FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807e7a28);
    }
  }
  else {
    free(uStack_f0);
    __3_YAXPEAX_Z(uStack_f8);
    if (lStack_168 - (longlong)puStack_170 < 1) {
      FUN_1805fbdb0(&uStack_188,1);
    }
    *puStack_170 = 0;
    uStack_f0 = 0xf;
    uStack_f8 = 0;
    puStack_108 = (undefined8 *)((ulonglong)puStack_108 & 0xffffffffffffff00);
    cVar5 = *pcStack_178;
    puVar16 = (undefined8 *)0x0;
    while (cVar5 != '\0') {
      puVar6 = (undefined8 *)((longlong)puVar6 + 1);
      puVar16 = puVar6;
      cVar5 = pcStack_178[(longlong)puVar6];
    }
    FUN_180577de0(&puStack_108,pcStack_178,puVar16);
    FUN_1805814e0(uStack_158,&puStack_108);
    if (0xf < uStack_f0) {
      __3_YAXPEAX_Z(puStack_108);
    }
  }
  free(pcStack_178);
  __3_YAXPEAX_Z(uStack_180);
  FUN_1805fb620(&uStack_a8);
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1b8);
  return;
}

