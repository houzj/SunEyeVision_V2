
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18066b530(undefined8 param_1,undefined4 param_2,undefined4 param_3,undefined *param_4,
                  undefined *param_5,undefined8 param_6)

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
  ulonglong uVar10;
  undefined8 uVar11;
  uint uVar12;
  uint uVar13;
  ulonglong uVar14;
  undefined8 *puVar16;
  uint uVar17;
  int iVar18;
  undefined *puVar19;
  undefined1 auStack_1d8 [32];
  undefined4 uStack_1b8;
  undefined *puStack_1b0;
  undefined *puStack_1a8;
  undefined8 uStack_1a0;
  undefined8 *puStack_198;
  undefined8 uStack_190;
  undefined8 uStack_188;
  char *pcStack_180;
  undefined1 *puStack_178;
  longlong lStack_170;
  undefined8 uStack_168;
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
  undefined8 uStack_110;
  ulonglong uStack_108;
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
  ulonglong uVar15;
  
  uStack_158 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1d8;
  uStack_160 = param_6;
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
  uStack_120 = 0;
  uStack_118 = 0x3000000000000;
  uStack_150 = &UNK_1807d7650;
  uStack_148 = CONCAT44(uStack_148._4_4_,7);
  puStack_98 = puVar16;
  puStack_90 = puVar16;
  FUN_180697150(&uStack_120,&uStack_150,0xbbf,puVar16);
  uStack_b0 = 0xc05000000000000;
  uStack_b8 = 0x15;
  puVar7 = (undefined4 *)FUN_1805fdc00(puVar16,0x16);
  uVar4 = _UNK_1807e771c;
  uVar3 = _UNK_1807e7718;
  uVar2 = _UNK_1807e7714;
  uStack_b0 = uStack_b0 & 0xffff000000000000 | (ulonglong)puVar7;
  *puVar7 = _UNK_1807e7710;
  puVar7[1] = uVar2;
  puVar7[2] = uVar3;
  puVar7[3] = uVar4;
  puVar7[4] = _UNK_1807e7720;
  *(undefined1 *)(puVar7 + 5) = UNK_1807e7724;
  *(undefined1 *)((longlong)puVar7 + 0x15) = 0;
  uStack_148 = 0x4050001807e72b0;
  uStack_150 = (undefined *)0xb;
  uVar17 = 0x10;
  uVar12 = (uint)uStack_120;
  if (uStack_120._4_4_ <= (uint)uStack_120) {
    if (uStack_120._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
      if (uVar13 <= uStack_120._4_4_) goto code_r0x00018066b73d;
    }
    uVar8 = FUN_180697080(puVar16,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                          (ulonglong)uVar13 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar8;
    uStack_120 = CONCAT44(uVar13,(uint)uStack_120);
    uVar12 = (uint)uStack_120;
  }
code_r0x00018066b73d:
  puVar6 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar6 = uStack_150;
  puVar6[1] = uStack_148;
  puVar7 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_b8;
  puVar7[1] = uStack_b8._4_4_;
  puVar7[2] = (undefined4)uStack_b0;
  puVar7[3] = uStack_b0._4_4_;
  uStack_b0 = uStack_b0 & 0xffffffffffff;
  uStack_120 = CONCAT44(uStack_120._4_4_,(uint)uStack_120 + 1);
  uStack_150 = &UNK_1807e72c0;
  uStack_148._0_4_ = 7;
  uStack_130 = &UNK_1807e71c4;
  uStack_128 = CONCAT44(uStack_128._4_4_,4);
  FUN_180696d80(&uStack_120,&uStack_130,&uStack_150,puVar16);
  uStack_150 = &UNK_1807e7128;
  uStack_148 = CONCAT44(uStack_148._4_4_,9);
  FUN_180697150(&uStack_120,&uStack_150,param_2,puVar16);
  uStack_148 = 0x4050001807d7690;
  uStack_150 = (undefined *)0x4;
  uVar12 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar13 <= uStack_a8._4_4_) goto code_r0x00018066b861;
    }
    uVar8 = FUN_180697080(puVar16,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar13 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar8;
    uStack_a8 = CONCAT44(uVar13,(uint)uStack_a8);
    uVar12 = (uint)uStack_a8;
  }
code_r0x00018066b861:
  puVar6 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar6 = uStack_150;
  puVar6[1] = uStack_148;
  puVar7 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar7 = (uint)uStack_120;
  puVar7[1] = uStack_120._4_4_;
  puVar7[2] = (undefined4)uStack_118;
  puVar7[3] = uStack_118._4_4_;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_110 = 0;
  uStack_108 = 0x3000000000000;
  uStack_150 = &UNK_1807e70f8;
  uStack_148._0_4_ = 8;
  FUN_180697150(&uStack_110,&uStack_150,param_3,puVar16);
  uStack_150 = &UNK_1807e7728;
  uStack_148 = CONCAT44(uStack_148._4_4_,8);
  FUN_180697150(&uStack_110,&uStack_150,1,puVar16);
  uStack_150 = (undefined *)0x0;
  uStack_148 = 0x4000000000000;
  uStack_130._0_4_ = 0;
  uStack_130._4_4_ = 0;
  uStack_128 = 0x3000000000000;
  uStack_140 = 0;
  uStack_138 = 0x3000000000000;
  puStack_f8 = (undefined8 *)&UNK_1807e7734;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,5);
  FUN_180697150(&uStack_130,&puStack_f8,0,puVar16);
  uStack_140 = 0;
  puVar6 = (undefined8 *)0xffffffffffffffff;
  uVar8 = 0xffffffffffffffff;
  do {
    uVar10 = uVar8;
    uVar8 = uVar10 + 1;
  } while (param_4[uVar8] != '\0');
  puVar19 = &UNK_1807d45be;
  if (param_4 != (undefined *)0x0) {
    puVar19 = param_4;
  }
  if ((uint)uVar8 < 0xe) {
    uStack_138._0_6_ = (uint6)(byte)(0xd - (char)uVar8) << 0x28;
    uStack_138 = CONCAT26(0x1c05,(int6)uStack_138);
    puVar9 = &uStack_140;
  }
  else {
    uStack_138 = 0xc05000000000000;
    uStack_140 = uVar8 & 0xffffffff;
    puVar9 = (undefined8 *)FUN_1805fdc00(puVar16,(int)uVar10 + 2);
    uStack_138 = uStack_138 & 0xffff000000000000 | (ulonglong)puVar9;
  }
  func_0x000180746604(puVar9,puVar19,uVar8 & 0xffffffff);
  *(undefined1 *)((uVar8 & 0xffffffff) + (longlong)puVar9) = 0;
  uVar8 = uStack_128;
  uStack_1a0 = 0x4050001807e773c;
  puStack_1a8 = (undefined *)0x4;
  uVar10 = (ulonglong)uStack_130._4_4_;
  if (uStack_130._4_4_ <= (uint)uStack_130) {
    if (uStack_130._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_130._4_4_ + 1 >> 1) + uStack_130._4_4_;
      if (uVar12 <= uStack_130._4_4_) goto code_r0x00018066ba81;
    }
    uVar10 = FUN_180697080(puVar16,uStack_128 & 0xffffffffffff,uVar10 << 5,(ulonglong)uVar12 << 5);
    uStack_128 = uVar8 & 0xffff000000000000 | uVar10;
    uVar10 = (ulonglong)uVar12;
    uStack_130._4_4_ = uVar12;
  }
code_r0x00018066ba81:
  uVar8 = uStack_128;
  puStack_f8 = (undefined8 *)(uStack_128 & 0xffffffffffff);
  puStack_f8[(ulonglong)(uint)uStack_130 * 4] = puStack_1a8;
  (puStack_f8 + (ulonglong)(uint)uStack_130 * 4)[1] = uStack_1a0;
  puVar9 = puStack_f8 + (ulonglong)(uint)uStack_130 * 4 + 2;
  *(undefined4 *)puVar9 = (undefined4)uStack_140;
  *(undefined4 *)((longlong)puVar9 + 4) = uStack_140._4_4_;
  *(undefined4 *)(puVar9 + 1) = (undefined4)uStack_138;
  *(undefined4 *)((longlong)puVar9 + 0xc) = uStack_138._4_4_;
  uStack_130._0_4_ = (uint)uStack_130 + 1;
  uStack_140 = 0;
  uVar14 = 0xffffffffffffffff;
  do {
    uVar15 = uVar14;
    uVar14 = uVar15 + 1;
  } while (param_5[uVar14] != '\0');
  puStack_1a8 = &UNK_1807d45be;
  if (param_5 != (undefined *)0x0) {
    puStack_1a8 = param_5;
  }
  if ((uint)uVar14 < 0xe) {
    uStack_138._0_6_ = (uint6)(byte)(0xd - (char)uVar14) << 0x28;
    uStack_138 = CONCAT26(0x1c05,(int6)uStack_138);
    puStack_198 = &uStack_140;
  }
  else {
    uStack_138 = 0xc05000000000000;
    uStack_140 = uVar14 & 0xffffffff;
    puStack_198 = (undefined8 *)FUN_1805fdc00(puVar16,(int)uVar15 + 2);
    uStack_138 = uStack_138 & 0xffff000000000000 | (ulonglong)puStack_198;
  }
  func_0x000180746604(puStack_198,puStack_1a8,uVar14 & 0xffffffff);
  *(undefined1 *)((uVar14 & 0xffffffff) + (longlong)puStack_198) = 0;
  uStack_1a0 = 0x4050001807e7858;
  puStack_1a8 = (undefined *)0x5;
  uVar12 = (uint)uVar10;
  if (uVar12 <= (uint)uStack_130) {
    if (uVar12 == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uVar12 + 1 >> 1) + uVar12;
      if (uVar13 <= uVar12) goto code_r0x00018066bbe7;
    }
    uVar10 = FUN_180697080(puVar16,puStack_f8,uVar10 << 5,(ulonglong)uVar13 << 5);
    uVar8 = uVar8 & 0xffff000000000000 | uVar10;
    uStack_128 = uVar8;
    uStack_130._4_4_ = uVar13;
  }
code_r0x00018066bbe7:
  uVar10 = uStack_148;
  puVar9 = (undefined8 *)((ulonglong)(uint)uStack_130 * 0x20 + (uVar8 & 0xffffffffffff));
  *puVar9 = puStack_1a8;
  puVar9[1] = uStack_1a0;
  puVar7 = (undefined4 *)((ulonglong)(uint)uStack_130 * 0x20 + 0x10 + (uVar8 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_140;
  puVar7[1] = uStack_140._4_4_;
  puVar7[2] = (undefined4)uStack_138;
  puVar7[3] = uStack_138._4_4_;
  uStack_138 = uStack_138 & 0xffffffffffff;
  uStack_130._0_4_ = (uint)uStack_130 + 1;
  uVar12 = (uint)uStack_150;
  uVar8 = (ulonglong)uStack_150 & 0xffffffff;
  if (uStack_150._4_4_ <= (uint)uStack_150) {
    if (uStack_150._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_150._4_4_ + 1 >> 1) + uStack_150._4_4_;
      if (uVar13 <= uStack_150._4_4_) goto code_r0x00018066bc7e;
    }
    uVar14 = FUN_180697080(puVar16,uStack_148 & 0xffffffffffff,(ulonglong)uStack_150._4_4_ << 4,
                           (ulonglong)uVar13 << 4);
    uStack_148 = uVar10 & 0xffff000000000000 | uVar14;
    uStack_150 = (undefined *)((ulonglong)uVar13 << 0x20);
  }
code_r0x00018066bc7e:
  iVar18 = uVar12 + 1;
  piVar1 = (int *)((uStack_148 & 0xffffffffffff) + uVar8 * 0x10);
  *piVar1 = (uint)uStack_130;
  piVar1[1] = uStack_130._4_4_;
  piVar1[2] = (int)uStack_128;
  piVar1[3] = uStack_128._4_4_;
  uStack_128 = uStack_128 & 0xffffffffffff;
  uStack_f0 = 0x4050001807e7860;
  puStack_f8 = (undefined8 *)0x9;
  uVar12 = (uint)uStack_110;
  uStack_150._0_4_ = iVar18;
  if (uStack_110._4_4_ <= (uint)uStack_110) {
    if (uStack_110._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_110._4_4_ + 1 >> 1) + uStack_110._4_4_;
      if (uVar13 <= uStack_110._4_4_) goto code_r0x00018066bd35;
    }
    uVar8 = FUN_180697080(puVar16,uStack_108 & 0xffffffffffff,(ulonglong)uStack_110._4_4_ << 5,
                          (ulonglong)uVar13 << 5);
    uStack_108 = uStack_108 & 0xffff000000000000 | uVar8;
    uStack_110 = CONCAT44(uVar13,(uint)uStack_110);
    uVar12 = (uint)uStack_110;
  }
code_r0x00018066bd35:
  puVar9 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_108 & 0xffffffffffff));
  *puVar9 = puStack_f8;
  puVar9[1] = uStack_f0;
  piVar1 = (int *)((uStack_110 & 0xffffffff) * 0x20 + 0x10 + (uStack_108 & 0xffffffffffff));
  *piVar1 = (uint)uStack_150;
  piVar1[1] = uStack_150._4_4_;
  piVar1[2] = (int)uStack_148;
  piVar1[3] = uStack_148._4_4_;
  uStack_148 = uStack_148 & 0xffffffffffff;
  uStack_110 = CONCAT44(uStack_110._4_4_,(uint)uStack_110 + 1);
  uStack_f0 = 0x4050001807dd648;
  puStack_f8 = (undefined8 *)0x4;
  uVar12 = (uint)uStack_a8;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar17 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar17)))) {
    uVar8 = FUN_180697080(puVar16,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar17 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar8;
    uStack_a8 = CONCAT44(uVar17,(uint)uStack_a8);
    uVar12 = (uint)uStack_a8;
  }
  puVar16 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar16 = puStack_f8;
  puVar16[1] = uStack_f0;
  puVar16 = (undefined8 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar16 = uStack_110;
  puVar16[1] = uStack_108;
  uStack_108 = uStack_108 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_190 = 0;
  uStack_188 = 0;
  pcStack_180 = (char *)0x0;
  puStack_178 = (undefined1 *)0x0;
  lStack_170 = 0;
  uStack_168 = 0x100;
  puStack_f8 = &uStack_190;
  uStack_f0 = 0;
  uStack_e8 = 0;
  uStack_e0 = 0;
  uStack_d8 = 0;
  uStack_d0 = 0;
  uStack_c8 = 0x200;
  uStack_c0 = 0x144;
  uStack_bc = 0;
  cVar5 = FUN_18063b3c0(&uStack_a8,&puStack_f8);
  if (cVar5 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_e8);
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar11 = FUN_18057a310();
      puStack_1b0 = &UNK_1807e7378;
      uStack_1b8 = 0x2cc;
      FUN_18057a4b0(uVar11,4,&UNK_1807cc748,&UNK_1807e7870);
    }
  }
  else {
    free(uStack_e0);
    __3_YAXPEAX_Z(uStack_e8);
    if (lStack_170 - (longlong)puStack_178 < 1) {
      FUN_1805fbdb0(&uStack_190,1);
    }
    *puStack_178 = 0;
    uStack_e0 = 0xf;
    uStack_e8 = 0;
    puStack_f8 = (undefined8 *)((ulonglong)puStack_f8 & 0xffffffffffffff00);
    cVar5 = *pcStack_180;
    puVar16 = (undefined8 *)0x0;
    while (cVar5 != '\0') {
      puVar6 = (undefined8 *)((longlong)puVar6 + 1);
      puVar16 = puVar6;
      cVar5 = pcStack_180[(longlong)puVar6];
    }
    FUN_180577de0(&puStack_f8,pcStack_180,puVar16);
    FUN_1805814e0(uStack_160,&puStack_f8);
    if (0xf < uStack_e0) {
      __3_YAXPEAX_Z(puStack_f8);
    }
  }
  free(pcStack_180);
  __3_YAXPEAX_Z(uStack_188);
  FUN_1805fb620(&uStack_a8);
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1d8);
  return;
}

