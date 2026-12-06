
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180671960(undefined8 param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
                  undefined8 *param_5,undefined8 *param_6,undefined4 param_7,undefined8 param_8)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined4 *puVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  uint uVar10;
  uint uVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  uint uVar14;
  undefined1 auStack_1a8 [32];
  undefined4 uStack_188;
  undefined *puStack_180;
  undefined8 *puStack_178;
  undefined8 uStack_170;
  undefined8 *puStack_168;
  undefined8 uStack_160;
  undefined8 uStack_158;
  undefined8 uStack_150;
  char *pcStack_148;
  undefined1 *puStack_140;
  longlong lStack_138;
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
  undefined8 uStack_e0;
  undefined8 *puStack_d8;
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  ulonglong uStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  undefined4 uStack_a0;
  undefined1 uStack_9c;
  undefined8 uStack_98;
  ulonglong uStack_90;
  undefined8 *puStack_88;
  undefined8 *puStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined4 uStack_48;
  undefined8 uStack_40;
  ulonglong uStack_38;
  
  uStack_120 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  uStack_128 = param_8;
  uStack_98 = 0;
  puVar13 = (undefined8 *)0x0;
  uStack_90 = 0;
  puStack_88 = (undefined8 *)0x0;
  puStack_80 = (undefined8 *)0x0;
  uStack_78 = 0;
  uStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0;
  uStack_50 = 0x400;
  uStack_48 = 0;
  uStack_40 = 0;
  puStack_168 = param_4;
  puVar5 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar12 = puVar13;
  if (puVar5 != (undefined8 *)0x0) {
    *puVar5 = 0;
    puVar5[1] = 0x10000;
    puVar5[2] = 0;
    puVar5[3] = 0;
    puVar5[4] = 0;
    puVar12 = puVar5;
  }
  uStack_98 = 0;
  uStack_90 = 0x3000000000000;
  uStack_f8 = 0;
  uStack_f0 = 0x3000000000000;
  puStack_178 = (undefined8 *)&UNK_1807d7650;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_88 = puVar12;
  puStack_80 = puVar12;
  FUN_180697150(&uStack_f8,&puStack_178,0xbcc,puVar12);
  uStack_e0 = 0xc05000000000000;
  uStack_e8 = 0x1d;
  puVar6 = (undefined4 *)FUN_1805fdc00(puVar12,0x1e);
  uVar3 = _UNK_1807e7b9c;
  uVar2 = _UNK_1807e7b98;
  uVar1 = _UNK_1807e7b94;
  uStack_e0 = uStack_e0 & 0xffff000000000000 | (ulonglong)puVar6;
  *puVar6 = _UNK_1807e7b90;
  puVar6[1] = uVar1;
  puVar6[2] = uVar2;
  puVar6[3] = uVar3;
  *(undefined8 *)(puVar6 + 4) = _UNK_1807e7ba0;
  puVar6[6] = _UNK_1807e7ba8;
  *(undefined1 *)(puVar6 + 7) = UNK_1807e7bac;
  *(undefined1 *)((longlong)puVar6 + 0x1d) = 0;
  uStack_170 = 0x4050001807e72b0;
  puStack_178 = (undefined8 *)0xb;
  uVar14 = 0x10;
  uVar11 = (uint)uStack_f8;
  if (uStack_f8._4_4_ <= (uint)uStack_f8) {
    if (uStack_f8._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_f8._4_4_ + 1 >> 1) + uStack_f8._4_4_;
      if (uVar10 <= uStack_f8._4_4_) goto code_r0x000180671b72;
    }
    uVar7 = FUN_180697080(puVar12,uStack_f0 & 0xffffffffffff,(ulonglong)uStack_f8._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_f0 = uStack_f0 & 0xffff000000000000 | uVar7;
    uStack_f8 = CONCAT44(uVar10,(uint)uStack_f8);
    uVar11 = (uint)uStack_f8;
  }
code_r0x000180671b72:
  puVar5 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_f0 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar6 = (undefined4 *)((uStack_f8 & 0xffffffff) * 0x20 + 0x10 + (uStack_f0 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_e8;
  puVar6[1] = uStack_e8._4_4_;
  puVar6[2] = (undefined4)uStack_e0;
  puVar6[3] = uStack_e0._4_4_;
  uStack_e0 = uStack_e0 & 0xffffffffffff;
  uStack_f8 = CONCAT44(uStack_f8._4_4_,(uint)uStack_f8 + 1);
  puStack_178 = (undefined8 *)&UNK_1807e72c0;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_d8 = (undefined8 *)&UNK_1807e71c4;
  uStack_d0._0_4_ = 4;
  FUN_180696d80(&uStack_f8,&puStack_d8,&puStack_178,puVar12);
  puStack_d8 = (undefined8 *)&UNK_1807e7128;
  uStack_d0 = CONCAT44(uStack_d0._4_4_,9);
  FUN_180697150(&uStack_f8,&puStack_d8,param_7,puVar12);
  uStack_170 = 0x4050001807d7690;
  puStack_178 = (undefined8 *)0x4;
  uVar11 = (uint)uStack_98;
  if (uStack_98._4_4_ <= (uint)uStack_98) {
    if (uStack_98._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_98._4_4_ + 1 >> 1) + uStack_98._4_4_;
      if (uVar10 <= uStack_98._4_4_) goto code_r0x000180671c9d;
    }
    uVar7 = FUN_180697080(puVar12,uStack_90 & 0xffffffffffff,(ulonglong)uStack_98._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_90 = uStack_90 & 0xffff000000000000 | uVar7;
    uStack_98 = CONCAT44(uVar10,(uint)uStack_98);
    uVar11 = (uint)uStack_98;
  }
code_r0x000180671c9d:
  puVar5 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_90 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar6 = (undefined4 *)((uStack_98 & 0xffffffff) * 0x20 + 0x10 + (uStack_90 & 0xffffffffffff));
  *puVar6 = (uint)uStack_f8;
  puVar6[1] = uStack_f8._4_4_;
  puVar6[2] = (undefined4)uStack_f0;
  puVar6[3] = uStack_f0._4_4_;
  uStack_f0 = uStack_f0 & 0xffffffffffff;
  uStack_98 = CONCAT44(uStack_98._4_4_,(uint)uStack_98 + 1);
  uStack_118 = 0;
  uStack_110 = 0x3000000000000;
  uStack_108 = 0;
  uVar7 = param_2[2];
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  puStack_178 = (undefined8 *)&UNK_1807d45be;
  if (param_2 != (undefined8 *)0x0) {
    puStack_178 = param_2;
  }
  if ((uint)uVar7 < 0xe) {
    uStack_100._0_6_ = (uint6)(byte)(0xd - (char)uVar7) << 0x28;
    uStack_100 = CONCAT26(0x1c05,(int6)uStack_100);
    puVar5 = &uStack_108;
  }
  else {
    uStack_100 = 0xc05000000000000;
    uStack_108 = uVar7 & 0xffffffff;
    puVar5 = (undefined8 *)FUN_1805fdc00(puVar12,(uint)uVar7 + 1);
    uStack_100 = uStack_100 & 0xffff000000000000 | (ulonglong)puVar5;
  }
  func_0x000180746604(puVar5,puStack_178,uVar7 & 0xffffffff);
  *(undefined1 *)((uVar7 & 0xffffffff) + (longlong)puVar5) = 0;
  uStack_170 = 0x4050001807e7be0;
  puStack_178 = (undefined8 *)0xc;
  uVar11 = (uint)uStack_118;
  if (uStack_118._4_4_ <= (uint)uStack_118) {
    if (uStack_118._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_;
      if (uVar10 <= uStack_118._4_4_) goto code_r0x000180671e17;
    }
    uVar7 = FUN_180697080(puVar12,uStack_110 & 0xffffffffffff,(ulonglong)uStack_118._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_110 = uStack_110 & 0xffff000000000000 | uVar7;
    uStack_118 = CONCAT44(uVar10,(uint)uStack_118);
    uVar11 = (uint)uStack_118;
  }
code_r0x000180671e17:
  puVar5 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_110 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar6 = (undefined4 *)((uStack_118 & 0xffffffff) * 0x20 + 0x10 + (uStack_110 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_108;
  puVar6[1] = uStack_108._4_4_;
  puVar6[2] = (undefined4)uStack_100;
  puVar6[3] = uStack_100._4_4_;
  uVar7 = param_3[2];
  if (0xf < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  puVar5 = (undefined8 *)&UNK_1807d45be;
  if (param_3 != (undefined8 *)0x0) {
    puVar5 = param_3;
  }
  uVar11 = (uint)uVar7;
  if (uVar11 < 0xe) {
    uStack_100._0_6_ = CONCAT15('\r' - (char)uVar7,(undefined5)uStack_100);
    uStack_100 = CONCAT26(0x1c05,(int6)uStack_100);
    puVar8 = &uStack_108;
    uStack_118._0_4_ = (uint)uStack_118 + 1;
  }
  else {
    uStack_100 = CONCAT26(0xc05,(int6)uStack_100);
    uStack_108 = CONCAT44(uStack_108._4_4_,uVar11);
    uStack_118._0_4_ = (uint)uStack_118 + 1;
    puVar8 = (undefined8 *)FUN_1805fdc00(puVar12,uVar11 + 1);
    uStack_100 = uStack_100 & 0xffff000000000000 | (ulonglong)puVar8;
  }
  func_0x000180746604(puVar8,puVar5,uVar7 & 0xffffffff);
  *(undefined1 *)((uVar7 & 0xffffffff) + (longlong)puVar8) = 0;
  uStack_170 = 0x4050001807e7bf0;
  puStack_178 = (undefined8 *)0x15;
  if (uStack_118._4_4_ <= (uint)uStack_118) {
    if (uStack_118._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_;
      if (uVar11 <= uStack_118._4_4_) goto code_r0x000180671f66;
    }
    uVar7 = FUN_180697080(puVar12,uStack_110 & 0xffffffffffff,(ulonglong)uStack_118._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_110 = uStack_110 & 0xffff000000000000 | uVar7;
    uStack_118._4_4_ = uVar11;
  }
code_r0x000180671f66:
  puVar5 = (undefined8 *)((ulonglong)(uint)uStack_118 * 0x20 + (uStack_110 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar6 = (undefined4 *)((ulonglong)(uint)uStack_118 * 0x20 + 0x10 + (uStack_110 & 0xffffffffffff))
  ;
  *puVar6 = (undefined4)uStack_108;
  puVar6[1] = uStack_108._4_4_;
  puVar6[2] = (undefined4)uStack_100;
  puVar6[3] = uStack_100._4_4_;
  uStack_118._0_4_ = (uint)uStack_118 + 1;
  uVar7 = puStack_168[2];
  puVar5 = puStack_168;
  if (0xf < (ulonglong)puStack_168[3]) {
    puVar5 = (undefined8 *)*puStack_168;
  }
  puVar8 = (undefined8 *)&UNK_1807d45be;
  if (puVar5 != (undefined8 *)0x0) {
    puVar8 = puVar5;
  }
  uVar11 = (uint)uVar7;
  if (uVar11 < 0xe) {
    uStack_100._0_6_ = CONCAT15('\r' - (char)uVar7,(undefined5)uStack_100);
    uStack_100 = CONCAT26(0x1c05,(int6)uStack_100);
    puVar5 = &uStack_108;
  }
  else {
    uStack_100 = CONCAT26(0xc05,(int6)uStack_100);
    uStack_108 = CONCAT44(uStack_108._4_4_,uVar11);
    puVar5 = (undefined8 *)FUN_1805fdc00(puVar12,uVar11 + 1);
    uStack_100 = uStack_100 & 0xffff000000000000 | (ulonglong)puVar5;
  }
  func_0x000180746604(puVar5,puVar8,uVar7 & 0xffffffff);
  *(undefined1 *)((longlong)puVar5 + (uVar7 & 0xffffffff)) = 0;
  uStack_160 = 0x4050001807e7bb0;
  puStack_168 = (undefined8 *)0xf;
  if ((uStack_118._4_4_ <= (uint)uStack_118) &&
     ((uStack_118._4_4_ == 0 ||
      (uVar14 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_, uStack_118._4_4_ < uVar14)))) {
    uVar7 = FUN_180697080(puVar12,uStack_110 & 0xffffffffffff,(ulonglong)uStack_118._4_4_ << 5,
                          (ulonglong)uVar14 << 5);
    uStack_110 = uStack_110 & 0xffff000000000000 | uVar7;
    uStack_118._4_4_ = uVar14;
  }
  puVar5 = (undefined8 *)((ulonglong)(uint)uStack_118 * 0x20 + (uStack_110 & 0xffffffffffff));
  *puVar5 = puStack_168;
  puVar5[1] = uStack_160;
  puVar6 = (undefined4 *)((ulonglong)(uint)uStack_118 * 0x20 + 0x10 + (uStack_110 & 0xffffffffffff))
  ;
  *puVar6 = (undefined4)uStack_108;
  puVar6[1] = uStack_108._4_4_;
  puVar6[2] = (undefined4)uStack_100;
  puVar6[3] = uStack_100._4_4_;
  uStack_100 = uStack_100 & 0xffffffffffff;
  uStack_118 = CONCAT44(uStack_118._4_4_,(uint)uStack_118 + 1);
  puVar5 = param_5 + 2;
  if (0xf < (ulonglong)param_5[3]) {
    param_5 = (undefined8 *)*param_5;
  }
  puStack_d8 = (undefined8 *)&UNK_1807d45be;
  if (param_5 != (undefined8 *)0x0) {
    puStack_d8 = param_5;
  }
  uStack_d0._0_4_ = (int)*puVar5;
  FUN_1805fdb70(&uStack_108,&puStack_d8,puVar12);
  uStack_160 = 0x4050001807e7c58;
  puStack_168 = (undefined8 *)0xb;
  FUN_180696fb0(&uStack_118,&puStack_168,&uStack_108,puVar12);
  puVar5 = param_6 + 2;
  if (0xf < (ulonglong)param_6[3]) {
    param_6 = (undefined8 *)*param_6;
  }
  puStack_d8 = (undefined8 *)&UNK_1807d45be;
  if (param_6 != (undefined8 *)0x0) {
    puStack_d8 = param_6;
  }
  uStack_d0 = CONCAT44(uStack_d0._4_4_,(int)*puVar5);
  FUN_1805fdb70(&uStack_108,&puStack_d8,puVar12);
  uStack_160 = 0x4050001807e7c68;
  puStack_168 = (undefined8 *)0xb;
  FUN_180696fb0(&uStack_118,&puStack_168,&uStack_108,puVar12);
  uStack_160 = 0x4050001807dd648;
  puStack_168 = (undefined8 *)0x4;
  FUN_180696fb0(&uStack_98,&puStack_168,&uStack_118,puVar12);
  uStack_158 = 0;
  uStack_150 = 0;
  pcStack_148 = (char *)0x0;
  puStack_140 = (undefined1 *)0x0;
  lStack_138 = 0;
  uStack_130 = 0x100;
  puStack_d8 = &uStack_158;
  uStack_d0 = 0;
  uStack_c8 = 0;
  uStack_c0 = 0;
  uStack_b8 = 0;
  uStack_b0 = 0;
  uStack_a8 = 0x200;
  uStack_a0 = 0x144;
  uStack_9c = 0;
  cVar4 = FUN_18063b3c0(&uStack_98,&puStack_d8);
  if (cVar4 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_c8);
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_180 = &UNK_1807e7378;
      uStack_188 = 0x448;
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e7c78);
    }
  }
  else {
    free(uStack_c0);
    __3_YAXPEAX_Z(uStack_c8);
    if (lStack_138 - (longlong)puStack_140 < 1) {
      FUN_1805fbdb0(&uStack_158,1);
    }
    *puStack_140 = 0;
    uStack_c0 = 0xf;
    uStack_c8 = 0;
    puStack_d8 = (undefined8 *)((ulonglong)puStack_d8 & 0xffffffffffffff00);
    if (*pcStack_148 != '\0') {
      puVar13 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar13 = (undefined8 *)((longlong)puVar13 + 1);
      } while (pcStack_148[(longlong)puVar13] != '\0');
    }
    FUN_180577de0(&puStack_d8,pcStack_148,puVar13);
    FUN_1805814e0(uStack_128,&puStack_d8);
    if (0xf < uStack_c0) {
      __3_YAXPEAX_Z(puStack_d8);
    }
  }
  free(pcStack_148);
  __3_YAXPEAX_Z(uStack_150);
  FUN_1805fb620(&uStack_98);
  free(uStack_68);
  __3_YAXPEAX_Z(uStack_70);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_1a8);
  return;
}

