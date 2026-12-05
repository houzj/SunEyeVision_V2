
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18066bfd0(undefined8 param_1,undefined4 param_2,undefined4 param_3,undefined *param_4,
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
  longlong lVar10;
  undefined8 uVar11;
  uint uVar12;
  uint uVar13;
  int iVar14;
  undefined *puVar15;
  ulonglong uVar16;
  undefined8 *puVar17;
  uint uVar18;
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
  ulonglong uStack_120;
  undefined8 *puStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  ulonglong uStack_100;
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  undefined4 uStack_e0;
  undefined1 uStack_dc;
  undefined8 uStack_d8;
  undefined8 uStack_d0;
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
  puVar17 = (undefined8 *)0x0;
  if (puVar6 != (undefined8 *)0x0) {
    *puVar6 = 0;
    puVar6[1] = 0x10000;
    puVar6[2] = 0;
    puVar6[3] = 0;
    puVar6[4] = 0;
    puVar17 = puVar6;
  }
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_138 = 0;
  uStack_130 = 0x3000000000000;
  puStack_118 = (undefined8 *)&UNK_1807d7650;
  uStack_110 = CONCAT44(uStack_110._4_4_,7);
  puStack_98 = puVar17;
  puStack_90 = puVar17;
  FUN_180697150(&uStack_138,&puStack_118,0xbc0,puVar17);
  uStack_b0 = 0xc05000000000000;
  uStack_b8 = 0x15;
  puVar7 = (undefined4 *)FUN_1805fdc00(puVar17,0x16);
  uVar4 = _UNK_1807e78a4;
  uVar3 = _UNK_1807e78a0;
  uVar2 = _UNK_1807e789c;
  uStack_b0 = uStack_b0 & 0xffff000000000000 | (ulonglong)puVar7;
  *puVar7 = _UNK_1807e7898;
  puVar7[1] = uVar2;
  puVar7[2] = uVar3;
  puVar7[3] = uVar4;
  puVar7[4] = _UNK_1807e78a8;
  *(undefined1 *)(puVar7 + 5) = UNK_1807e78ac;
  *(undefined1 *)((longlong)puVar7 + 0x15) = 0;
  uStack_140 = 0x4050001807e72b0;
  uStack_148 = (undefined *)0xb;
  uVar18 = 0x10;
  uVar12 = (uint)uStack_138;
  if (uStack_138._4_4_ <= (uint)uStack_138) {
    if (uStack_138._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_138._4_4_ + 1 >> 1) + uStack_138._4_4_;
      if (uVar13 <= uStack_138._4_4_) goto code_r0x00018066c1d7;
    }
    uVar8 = FUN_180697080(puVar17,uStack_130 & 0xffffffffffff,(ulonglong)uStack_138._4_4_ << 5,
                          (ulonglong)uVar13 << 5);
    uStack_130 = uStack_130 & 0xffff000000000000 | uVar8;
    uStack_138 = CONCAT44(uVar13,(uint)uStack_138);
    uVar12 = (uint)uStack_138;
  }
code_r0x00018066c1d7:
  puVar6 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_130 & 0xffffffffffff));
  *puVar6 = uStack_148;
  puVar6[1] = uStack_140;
  puVar7 = (undefined4 *)((uStack_138 & 0xffffffff) * 0x20 + 0x10 + (uStack_130 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_b8;
  puVar7[1] = uStack_b8._4_4_;
  puVar7[2] = (undefined4)uStack_b0;
  puVar7[3] = uStack_b0._4_4_;
  uStack_b0 = uStack_b0 & 0xffffffffffff;
  uStack_138 = CONCAT44(uStack_138._4_4_,(uint)uStack_138 + 1);
  puStack_118 = (undefined8 *)&UNK_1807e72c0;
  uStack_110._0_4_ = 7;
  uStack_148 = &UNK_1807e71c4;
  uStack_140 = CONCAT44(uStack_140._4_4_,4);
  FUN_180696d80(&uStack_138,&uStack_148,&puStack_118,puVar17);
  puStack_118 = (undefined8 *)&UNK_1807e7128;
  uStack_110 = CONCAT44(uStack_110._4_4_,9);
  FUN_180697150(&uStack_138,&puStack_118,param_2,puVar17);
  uStack_140 = 0x4050001807d7690;
  uStack_148 = (undefined *)0x4;
  uVar12 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar13 <= uStack_a8._4_4_) goto code_r0x00018066c305;
    }
    uVar8 = FUN_180697080(puVar17,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar13 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar8;
    uStack_a8 = CONCAT44(uVar13,(uint)uStack_a8);
    uVar12 = (uint)uStack_a8;
  }
code_r0x00018066c305:
  puVar6 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar6 = uStack_148;
  puVar6[1] = uStack_140;
  puVar7 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar7 = (uint)uStack_138;
  puVar7[1] = uStack_138._4_4_;
  puVar7[2] = (undefined4)uStack_130;
  puVar7[3] = uStack_130._4_4_;
  uStack_130 = uStack_130 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_128 = 0;
  uStack_120 = 0x3000000000000;
  puStack_118 = (undefined8 *)&UNK_1807e70f8;
  uStack_110._0_4_ = 8;
  FUN_180697150(&uStack_128,&puStack_118,param_3,puVar17);
  puStack_118 = (undefined8 *)&UNK_1807e7728;
  uStack_110._0_4_ = 8;
  FUN_180697150(&uStack_128,&puStack_118,1,puVar17);
  uStack_148 = (undefined *)0x0;
  uStack_140 = 0x4000000000000;
  uStack_c8 = 0;
  uStack_c0 = 0x3000000000000;
  uStack_d8 = 0;
  uStack_d0 = 0x3000000000000;
  puStack_118 = (undefined8 *)&UNK_1807e7734;
  uStack_110 = CONCAT44(uStack_110._4_4_,5);
  FUN_180697150(&uStack_c8,&puStack_118,0,puVar17);
  uStack_d8 = 0;
  puVar6 = (undefined8 *)0xffffffffffffffff;
  uVar8 = 0xffffffffffffffff;
  do {
    uVar16 = uVar8;
    uVar8 = uVar16 + 1;
  } while (param_4[uVar8] != '\0');
  puVar15 = &UNK_1807d45be;
  if (param_4 != (undefined *)0x0) {
    puVar15 = param_4;
  }
  if ((uint)uVar8 < 0xe) {
    uStack_d0 = CONCAT26(0x1c05,(uint6)(byte)(0xd - (char)uVar8) << 0x28);
    puVar9 = &uStack_d8;
  }
  else {
    uStack_d0 = 0xc05000000000000;
    uStack_d8 = uVar8 & 0xffffffff;
    puVar9 = (undefined8 *)FUN_1805fdc00(puVar17,(int)uVar16 + 2);
    uStack_d0 = uStack_d0 & 0xffff000000000000 | (ulonglong)puVar9;
  }
  func_0x000180746604(puVar9,puVar15,uVar8 & 0xffffffff);
  *(undefined1 *)((longlong)puVar9 + (uVar8 & 0xffffffff)) = 0;
  uVar8 = uStack_c0;
  uStack_110 = 0x4050001807e773c;
  puStack_118 = (undefined8 *)0x4;
  uVar12 = (uint)uStack_c8;
  uVar16 = uStack_c8 & 0xffffffff;
  if (uStack_c8._4_4_ <= (uint)uStack_c8) {
    if (uStack_c8._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_c8._4_4_ + 1 >> 1) + uStack_c8._4_4_;
      if (uVar13 <= uStack_c8._4_4_) goto code_r0x00018066c51d;
    }
    uStack_c0 = FUN_180697080(puVar17,uStack_c0 & 0xffffffffffff,(ulonglong)uStack_c8._4_4_ << 5,
                              (ulonglong)uVar13 << 5);
    uStack_c0 = uVar8 & 0xffff000000000000 | uStack_c0;
    uStack_c8 = (ulonglong)uVar13 << 0x20;
  }
code_r0x00018066c51d:
  uVar8 = uStack_140;
  lVar10 = uVar16 * 0x20;
  puVar9 = (undefined8 *)(lVar10 + (uStack_c0 & 0xffffffffffff));
  *puVar9 = puStack_118;
  puVar9[1] = uStack_110;
  puVar7 = (undefined4 *)(lVar10 + 0x10 + (uStack_c0 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_d8;
  puVar7[1] = uStack_d8._4_4_;
  puVar7[2] = (undefined4)uStack_d0;
  puVar7[3] = uStack_d0._4_4_;
  uStack_d0 = uStack_d0 & 0xffffffffffff;
  iVar14 = uVar12 + 1;
  uVar12 = (uint)uStack_148;
  uVar16 = (ulonglong)uStack_148 & 0xffffffff;
  uStack_c8._0_4_ = iVar14;
  if (uStack_148._4_4_ <= (uint)uStack_148) {
    if (uStack_148._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_148._4_4_ + 1 >> 1) + uStack_148._4_4_;
      if (uVar13 <= uStack_148._4_4_) goto code_r0x00018066c5bc;
    }
    uStack_140 = FUN_180697080(puVar17,uStack_140 & 0xffffffffffff,(ulonglong)uStack_148._4_4_ << 4,
                               (ulonglong)uVar13 << 4);
    uStack_140 = uVar8 & 0xffff000000000000 | uStack_140;
    uStack_148 = (undefined *)((ulonglong)uVar13 << 0x20);
  }
code_r0x00018066c5bc:
  iVar14 = uVar12 + 1;
  piVar1 = (int *)((uStack_140 & 0xffffffffffff) + uVar16 * 0x10);
  *piVar1 = (uint)uStack_c8;
  piVar1[1] = uStack_c8._4_4_;
  piVar1[2] = (int)uStack_c0;
  piVar1[3] = uStack_c0._4_4_;
  uStack_c0 = uStack_c0 & 0xffffffffffff;
  uStack_110 = 0x4050001807e7860;
  puStack_118 = (undefined8 *)0x9;
  uVar12 = (uint)uStack_128;
  uStack_148._0_4_ = iVar14;
  if (uStack_128._4_4_ <= (uint)uStack_128) {
    if (uStack_128._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
      if (uVar13 <= uStack_128._4_4_) goto code_r0x00018066c674;
    }
    uVar8 = FUN_180697080(puVar17,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar13 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar8;
    uStack_128 = CONCAT44(uVar13,(uint)uStack_128);
    uVar12 = (uint)uStack_128;
  }
code_r0x00018066c674:
  puVar9 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar9 = puStack_118;
  puVar9[1] = uStack_110;
  piVar1 = (int *)((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
  *piVar1 = (uint)uStack_148;
  piVar1[1] = uStack_148._4_4_;
  piVar1[2] = (int)uStack_140;
  piVar1[3] = uStack_140._4_4_;
  uStack_140 = uStack_140 & 0xffffffffffff;
  uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
  uStack_110 = 0x4050001807dd648;
  puStack_118 = (undefined8 *)0x4;
  uVar12 = (uint)uStack_a8;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar18 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar18)))) {
    uVar8 = FUN_180697080(puVar17,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar18 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar8;
    uStack_a8 = CONCAT44(uVar18,(uint)uStack_a8);
    uVar12 = (uint)uStack_a8;
  }
  puVar17 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar17 = puStack_118;
  puVar17[1] = uStack_110;
  puVar17 = (undefined8 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar17 = uStack_128;
  puVar17[1] = uStack_120;
  uStack_120 = uStack_120 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_188 = 0;
  uStack_180 = 0;
  pcStack_178 = (char *)0x0;
  puStack_170 = (undefined1 *)0x0;
  lStack_168 = 0;
  uStack_160 = 0x100;
  puStack_118 = &uStack_188;
  uStack_110 = 0;
  uStack_108 = 0;
  uStack_100 = 0;
  uStack_f8 = 0;
  uStack_f0 = 0;
  uStack_e8 = 0x200;
  uStack_e0 = 0x144;
  uStack_dc = 0;
  cVar5 = FUN_18063b3c0(&uStack_a8,&puStack_118);
  if (cVar5 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_108);
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar11 = FUN_18057a310();
      puStack_190 = &UNK_1807e7378;
      uStack_198 = 0x2ec;
      FUN_18057a4b0(uVar11,4,&UNK_1807cc748,&UNK_1807e77d8);
    }
  }
  else {
    free(uStack_100);
    __3_YAXPEAX_Z(uStack_108);
    if (lStack_168 - (longlong)puStack_170 < 1) {
      FUN_1805fbdb0(&uStack_188,1);
    }
    *puStack_170 = 0;
    uStack_100 = 0xf;
    uStack_108 = 0;
    puStack_118 = (undefined8 *)((ulonglong)puStack_118 & 0xffffffffffffff00);
    cVar5 = *pcStack_178;
    puVar17 = (undefined8 *)0x0;
    while (cVar5 != '\0') {
      puVar6 = (undefined8 *)((longlong)puVar6 + 1);
      puVar17 = puVar6;
      cVar5 = pcStack_178[(longlong)puVar6];
    }
    FUN_180577de0(&puStack_118,pcStack_178,puVar17);
    FUN_1805814e0(uStack_158,&puStack_118);
    if (0xf < uStack_100) {
      __3_YAXPEAX_Z(puStack_118);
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

