
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180680900(undefined8 param_1,int param_2,int param_3,undefined4 param_4,undefined8 param_5)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined4 *puVar6;
  ulonglong uVar7;
  undefined *puVar8;
  undefined8 uVar9;
  uint uVar10;
  char *pcVar11;
  uint uVar12;
  undefined8 *puVar13;
  longlong lVar14;
  undefined8 *puVar15;
  longlong lVar16;
  undefined *puVar17;
  uint uVar18;
  char *pcVar19;
  undefined1 auStack_1f8 [32];
  undefined4 uStack_1d8;
  undefined *puStack_1d0;
  undefined *puStack_1c8;
  undefined8 uStack_1c0;
  int iStack_1b8;
  undefined8 uStack_1b0;
  undefined8 uStack_1a8;
  char *pcStack_1a0;
  undefined1 *puStack_198;
  longlong lStack_190;
  undefined8 uStack_188;
  undefined8 uStack_180;
  undefined8 uStack_178;
  undefined8 uStack_170;
  ulonglong uStack_168;
  undefined8 uStack_160;
  undefined8 uStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined1 uStack_130;
  undefined7 uStack_12f;
  ulonglong uStack_120;
  ulonglong uStack_118;
  undefined1 uStack_110;
  undefined7 uStack_10f;
  ulonglong uStack_100;
  ulonglong uStack_f8;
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
  
  uStack_178 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1f8;
  uStack_180 = param_5;
  uStack_e8 = 0;
  puVar15 = (undefined8 *)0x0;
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
  iStack_1b8 = param_2;
  puVar5 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar13 = puVar15;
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
  uStack_150 = 0;
  uStack_148 = 0x3000000000000;
  puStack_1c8 = &UNK_1807d7650;
  uStack_1c0 = CONCAT44(uStack_1c0._4_4_,7);
  puStack_d8 = puVar13;
  puStack_d0 = puVar13;
  FUN_180697150(&uStack_150,&puStack_1c8,0xbee,puVar13);
  uStack_138 = 0xc05000000000000;
  uStack_140 = 0x1e;
  puVar6 = (undefined4 *)FUN_1805fdc00(puVar13,0x1f);
  uVar3 = _UNK_1807e877c;
  uVar2 = _UNK_1807e8778;
  uVar1 = _UNK_1807e8774;
  uStack_138 = uStack_138 & 0xffff000000000000 | (ulonglong)puVar6;
  *puVar6 = _UNK_1807e8770;
  puVar6[1] = uVar1;
  puVar6[2] = uVar2;
  puVar6[3] = uVar3;
  *(undefined8 *)(puVar6 + 4) = _UNK_1807e8780;
  puVar6[6] = _UNK_1807e8788;
  *(undefined2 *)(puVar6 + 7) = _UNK_1807e878c;
  *(undefined1 *)((longlong)puVar6 + 0x1e) = 0;
  uStack_1c0 = 0x4050001807e72b0;
  puStack_1c8 = (undefined *)0xb;
  uVar18 = 0x10;
  uVar10 = (uint)uStack_150;
  if (uStack_150._4_4_ <= (uint)uStack_150) {
    if (uStack_150._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_150._4_4_ + 1 >> 1) + uStack_150._4_4_;
      if (uVar12 <= uStack_150._4_4_) goto code_r0x000180680b18;
    }
    uVar7 = FUN_180697080(puVar13,uStack_148 & 0xffffffffffff,(ulonglong)uStack_150._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_148 = uStack_148 & 0xffff000000000000 | uVar7;
    uStack_150 = CONCAT44(uVar12,(uint)uStack_150);
    uVar10 = (uint)uStack_150;
  }
code_r0x000180680b18:
  puVar5 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_148 & 0xffffffffffff));
  *puVar5 = puStack_1c8;
  puVar5[1] = uStack_1c0;
  puVar6 = (undefined4 *)((uStack_150 & 0xffffffff) * 0x20 + 0x10 + (uStack_148 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_140;
  puVar6[1] = uStack_140._4_4_;
  puVar6[2] = (undefined4)uStack_138;
  puVar6[3] = uStack_138._4_4_;
  uStack_138 = uStack_138 & 0xffffffffffff;
  uStack_150 = CONCAT44(uStack_150._4_4_,(uint)uStack_150 + 1);
  puStack_1c8 = &UNK_1807e72c0;
  uStack_1c0 = CONCAT44(uStack_1c0._4_4_,7);
  puStack_88 = (undefined8 *)&UNK_1807e71c4;
  uStack_80._0_4_ = 4;
  FUN_180696d80(&uStack_150,&puStack_88,&puStack_1c8,puVar13);
  puStack_88 = (undefined8 *)&UNK_1807e7128;
  uStack_80 = CONCAT44(uStack_80._4_4_,9);
  FUN_180697150(&uStack_150,&puStack_88,param_4,puVar13);
  uStack_1c0 = 0x4050001807d7690;
  puStack_1c8 = (undefined *)0x4;
  uVar10 = (uint)uStack_e8;
  if (uStack_e8._4_4_ <= (uint)uStack_e8) {
    if (uStack_e8._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_e8._4_4_ + 1 >> 1) + uStack_e8._4_4_;
      if (uVar12 <= uStack_e8._4_4_) goto code_r0x000180680c40;
    }
    uVar7 = FUN_180697080(puVar13,uStack_e0 & 0xffffffffffff,(ulonglong)uStack_e8._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_e0 = uStack_e0 & 0xffff000000000000 | uVar7;
    uStack_e8 = CONCAT44(uVar12,(uint)uStack_e8);
    uVar10 = (uint)uStack_e8;
  }
code_r0x000180680c40:
  puVar5 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_e0 & 0xffffffffffff));
  *puVar5 = puStack_1c8;
  puVar5[1] = uStack_1c0;
  puVar6 = (undefined4 *)((uStack_e8 & 0xffffffff) * 0x20 + 0x10 + (uStack_e0 & 0xffffffffffff));
  *puVar6 = (uint)uStack_150;
  puVar6[1] = uStack_150._4_4_;
  puVar6[2] = (undefined4)uStack_148;
  puVar6[3] = uStack_148._4_4_;
  uStack_148 = uStack_148 & 0xffffffffffff;
  uStack_e8 = CONCAT44(uStack_e8._4_4_,(uint)uStack_e8 + 1);
  uStack_170 = 0;
  uStack_168 = 0x3000000000000;
  uStack_160 = 0;
  uStack_158 = 0x3000000000000;
  pcVar19 = "false";
  pcVar11 = "false";
  if (param_3 == 1) {
    pcVar11 = "true";
  }
  uStack_118 = 0xf;
  uStack_120 = 0;
  uStack_130 = 0;
  lVar14 = -1;
  if (*pcVar11 != '\0') {
    puVar15 = (undefined8 *)0xffffffffffffffff;
    do {
      puVar15 = (undefined8 *)((longlong)puVar15 + 1);
    } while (pcVar11[(longlong)puVar15] != '\0');
  }
  FUN_180577de0(&uStack_130,pcVar11,puVar15);
  uStack_160 = 0;
  puVar8 = &uStack_130;
  if (0xf < uStack_118) {
    puVar8 = (undefined *)CONCAT71(uStack_12f,uStack_130);
  }
  puStack_1c8 = &UNK_1807d45be;
  if (puVar8 != (undefined *)0x0) {
    puStack_1c8 = puVar8;
  }
  uVar7 = uStack_120 & 0xffffffff;
  if ((uint)uStack_120 < 0xe) {
    uStack_158._0_6_ = (uint6)(byte)(0xd - (char)uStack_120) << 0x28;
    uStack_158 = CONCAT26(0x1c05,(int6)uStack_158);
    puVar5 = &uStack_160;
  }
  else {
    uStack_158 = 0xc05000000000000;
    uStack_160 = uStack_120 & 0xffffffff;
    puVar5 = (undefined8 *)FUN_1805fdc00(puVar13,(uint)uStack_120 + 1);
    uStack_158 = uStack_158 & 0xffff000000000000 | (ulonglong)puVar5;
  }
  func_0x000180746604(puVar5,puStack_1c8);
  *(undefined1 *)((longlong)puVar5 + uVar7) = 0;
  uStack_1c0 = 0x4050001807e8790;
  puStack_1c8 = (undefined *)0xf;
  uVar10 = (uint)uStack_170;
  if (uStack_170._4_4_ <= (uint)uStack_170) {
    if (uStack_170._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_170._4_4_ + 1 >> 1) + uStack_170._4_4_;
      if (uVar12 <= uStack_170._4_4_) goto code_r0x000180680e1d;
    }
    uVar7 = FUN_180697080(puVar13,uStack_168 & 0xffffffffffff,(ulonglong)uStack_170._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_168 = uStack_168 & 0xffff000000000000 | uVar7;
    uStack_170 = CONCAT44(uVar12,(uint)uStack_170);
    uVar10 = (uint)uStack_170;
  }
code_r0x000180680e1d:
  puVar5 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_168 & 0xffffffffffff));
  *puVar5 = puStack_1c8;
  puVar5[1] = uStack_1c0;
  puVar6 = (undefined4 *)((uStack_170 & 0xffffffff) * 0x20 + 0x10 + (uStack_168 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_160;
  puVar6[1] = uStack_160._4_4_;
  puVar6[2] = (undefined4)uStack_158;
  puVar6[3] = uStack_158._4_4_;
  uStack_158 = uStack_158 & 0xffffffffffff;
  uStack_170 = CONCAT44(uStack_170._4_4_,(uint)uStack_170 + 1);
  if (iStack_1b8 == 1) {
    pcVar19 = "true";
  }
  uStack_f8 = 0xf;
  uStack_100 = 0;
  uStack_110 = 0;
  if (*pcVar19 != '\0') {
    lVar16 = -1;
    do {
      lVar16 = lVar16 + 1;
    } while (pcVar19[lVar16] != '\0');
  }
  FUN_180577de0(&uStack_110,pcVar19);
  uStack_160 = 0;
  puVar8 = &uStack_110;
  if (0xf < uStack_f8) {
    puVar8 = (undefined *)CONCAT71(uStack_10f,uStack_110);
  }
  puVar17 = &UNK_1807d45be;
  if (puVar8 != (undefined *)0x0) {
    puVar17 = puVar8;
  }
  uVar7 = uStack_100 & 0xffffffff;
  if ((uint)uStack_100 < 0xe) {
    uStack_158._0_6_ = (uint6)(byte)(0xd - (char)uStack_100) << 0x28;
    uStack_158 = CONCAT26(0x1c05,(int6)uStack_158);
    puVar5 = &uStack_160;
  }
  else {
    uStack_158 = 0xc05000000000000;
    uStack_160 = uStack_100 & 0xffffffff;
    puVar5 = (undefined8 *)FUN_1805fdc00(puVar13,(uint)uStack_100 + 1);
    uStack_158 = uStack_158 & 0xffff000000000000 | (ulonglong)puVar5;
  }
  func_0x000180746604(puVar5,puVar17,uVar7);
  *(undefined1 *)(uVar7 + (longlong)puVar5) = 0;
  uStack_1c0 = 0x4050001807e87a0;
  puStack_1c8 = (undefined *)0xc;
  uVar10 = (uint)uStack_170;
  if (uStack_170._4_4_ <= (uint)uStack_170) {
    if (uStack_170._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_170._4_4_ + 1 >> 1) + uStack_170._4_4_;
      if (uVar12 <= uStack_170._4_4_) goto code_r0x000180680fc1;
    }
    uVar7 = FUN_180697080(puVar13,uStack_168 & 0xffffffffffff,(ulonglong)uStack_170._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_168 = uStack_168 & 0xffff000000000000 | uVar7;
    uStack_170 = CONCAT44(uVar12,(uint)uStack_170);
    uVar10 = (uint)uStack_170;
  }
code_r0x000180680fc1:
  puVar5 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_168 & 0xffffffffffff));
  *puVar5 = puStack_1c8;
  puVar5[1] = uStack_1c0;
  puVar6 = (undefined4 *)((uStack_170 & 0xffffffff) * 0x20 + 0x10 + (uStack_168 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_160;
  puVar6[1] = uStack_160._4_4_;
  puVar6[2] = (undefined4)uStack_158;
  puVar6[3] = uStack_158._4_4_;
  uStack_158 = uStack_158 & 0xffffffffffff;
  uStack_170 = CONCAT44(uStack_170._4_4_,(uint)uStack_170 + 1);
  uStack_1c0 = 0x4050001807dd648;
  puStack_1c8 = (undefined *)0x4;
  uVar10 = (uint)uStack_e8;
  if ((uStack_e8._4_4_ <= (uint)uStack_e8) &&
     ((uStack_e8._4_4_ == 0 ||
      (uVar18 = (uStack_e8._4_4_ + 1 >> 1) + uStack_e8._4_4_, uStack_e8._4_4_ < uVar18)))) {
    uVar7 = FUN_180697080(puVar13,uStack_e0 & 0xffffffffffff,(ulonglong)uStack_e8._4_4_ << 5,
                          (ulonglong)uVar18 << 5);
    uStack_e0 = uStack_e0 & 0xffff000000000000 | uVar7;
    uStack_e8 = CONCAT44(uVar18,(uint)uStack_e8);
    uVar10 = (uint)uStack_e8;
  }
  puVar13 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_e0 & 0xffffffffffff));
  *puVar13 = puStack_1c8;
  puVar13[1] = uStack_1c0;
  puVar13 = (undefined8 *)((uStack_e8 & 0xffffffff) * 0x20 + 0x10 + (uStack_e0 & 0xffffffffffff));
  *puVar13 = uStack_170;
  puVar13[1] = uStack_168;
  uStack_168 = uStack_168 & 0xffffffffffff;
  uStack_e8 = CONCAT44(uStack_e8._4_4_,(uint)uStack_e8 + 1);
  uStack_1b0 = 0;
  uStack_1a8 = 0;
  pcStack_1a0 = (char *)0x0;
  puStack_198 = (undefined1 *)0x0;
  lStack_190 = 0;
  uStack_188 = 0x100;
  puStack_88 = &uStack_1b0;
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
      puStack_1d0 = &UNK_1807e7378;
      uStack_1d8 = 0xa1e;
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e87b0);
    }
  }
  else {
    free(uStack_70);
    __3_YAXPEAX_Z(uStack_78);
    if (lStack_190 - (longlong)puStack_198 < 1) {
      FUN_1805fbdb0(&uStack_1b0,1);
    }
    *puStack_198 = 0;
    uStack_70 = 0xf;
    uStack_78 = 0;
    puStack_88 = (undefined8 *)((ulonglong)puStack_88 & 0xffffffffffffff00);
    cVar4 = *pcStack_1a0;
    lVar16 = 0;
    while (cVar4 != '\0') {
      lVar14 = lVar14 + 1;
      lVar16 = lVar14;
      cVar4 = pcStack_1a0[lVar14];
    }
    FUN_180577de0(&puStack_88,pcStack_1a0,lVar16);
    FUN_1805814e0(uStack_180,&puStack_88);
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(puStack_88);
    }
  }
  free(pcStack_1a0);
  __3_YAXPEAX_Z(uStack_1a8);
  if (0xf < uStack_f8) {
    __3_YAXPEAX_Z(CONCAT71(uStack_10f,uStack_110));
  }
  uStack_f8 = 0xf;
  uStack_100 = 0;
  uStack_110 = 0;
  if (0xf < uStack_118) {
    __3_YAXPEAX_Z(CONCAT71(uStack_12f,uStack_130));
  }
  uStack_118 = 0xf;
  uStack_120 = 0;
  uStack_130 = 0;
  FUN_1805fb620(&uStack_e8);
  free(uStack_b8);
  __3_YAXPEAX_Z(uStack_c0);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1f8);
  return;
}

