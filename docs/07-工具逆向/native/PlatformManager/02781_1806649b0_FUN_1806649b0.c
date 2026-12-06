
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806649b0(undefined8 param_1,undefined4 param_2,undefined4 param_3,longlong param_4,
                  undefined8 *param_5,undefined8 param_6)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined4 *puVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 uVar10;
  uint uVar11;
  uint uVar12;
  ulonglong uVar13;
  undefined8 *puVar14;
  uint uVar15;
  undefined1 auStack_1a8 [32];
  undefined4 uStack_188;
  undefined *puStack_180;
  undefined *puStack_178;
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined8 uStack_160;
  char *pcStack_158;
  undefined1 *puStack_150;
  longlong lStack_148;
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
  undefined8 *puStack_e8;
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  ulonglong uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined8 uStack_b8;
  undefined4 uStack_b0;
  undefined1 uStack_ac;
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
  
  uStack_130 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  uStack_138 = param_6;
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
  puVar5 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar14 = (undefined8 *)0x0;
  if (puVar5 != (undefined8 *)0x0) {
    *puVar5 = 0;
    puVar5[1] = 0x10000;
    puVar5[2] = 0;
    puVar5[3] = 0;
    puVar5[4] = 0;
    puVar14 = puVar5;
  }
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_108 = 0;
  uStack_100 = 0x3000000000000;
  puStack_178 = &UNK_1807d7650;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_98 = puVar14;
  puStack_90 = puVar14;
  FUN_180697150(&uStack_108,&puStack_178,0xbb9,puVar14);
  uStack_f0 = 0xc05000000000000;
  uStack_f8 = 0x14;
  puVar6 = (undefined4 *)FUN_1805fdc00(puVar14,0x15);
  uVar3 = _UNK_1807e73c4;
  uVar2 = _UNK_1807e73c0;
  uVar1 = _UNK_1807e73bc;
  uStack_f0 = uStack_f0 & 0xffff000000000000 | (ulonglong)puVar6;
  *puVar6 = _UNK_1807e73b8;
  puVar6[1] = uVar1;
  puVar6[2] = uVar2;
  puVar6[3] = uVar3;
  puVar6[4] = _UNK_1807e73c8;
  *(undefined1 *)(puVar6 + 5) = 0;
  uStack_170 = 0x4050001807e72b0;
  puStack_178 = (undefined *)0xb;
  uVar15 = 0x10;
  uVar11 = (uint)uStack_108;
  if (uStack_108._4_4_ <= (uint)uStack_108) {
    if (uStack_108._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_108._4_4_ + 1 >> 1) + uStack_108._4_4_;
      if (uVar12 <= uStack_108._4_4_) goto code_r0x000180664bb0;
    }
    uVar7 = FUN_180697080(puVar14,uStack_100 & 0xffffffffffff,(ulonglong)uStack_108._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_100 = uStack_100 & 0xffff000000000000 | uVar7;
    uStack_108 = CONCAT44(uVar12,(uint)uStack_108);
    uVar11 = (uint)uStack_108;
  }
code_r0x000180664bb0:
  puVar5 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_100 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar6 = (undefined4 *)((uStack_108 & 0xffffffff) * 0x20 + 0x10 + (uStack_100 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_f8;
  puVar6[1] = uStack_f8._4_4_;
  puVar6[2] = (undefined4)uStack_f0;
  puVar6[3] = uStack_f0._4_4_;
  uStack_f0 = uStack_f0 & 0xffffffffffff;
  uStack_108 = CONCAT44(uStack_108._4_4_,(uint)uStack_108 + 1);
  puStack_178 = &UNK_1807e72c0;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_e8 = (undefined8 *)&UNK_1807e71c4;
  uStack_e0._0_4_ = 4;
  FUN_180696d80(&uStack_108,&puStack_e8,&puStack_178,puVar14);
  puStack_e8 = (undefined8 *)&UNK_1807e7128;
  uStack_e0 = CONCAT44(uStack_e0._4_4_,9);
  FUN_180697150(&uStack_108,&puStack_e8,param_2,puVar14);
  uStack_170 = 0x4050001807d7690;
  puStack_178 = (undefined *)0x4;
  uVar11 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar12 <= uStack_a8._4_4_) goto code_r0x000180664ce1;
    }
    uVar7 = FUN_180697080(puVar14,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar7;
    uStack_a8 = CONCAT44(uVar12,(uint)uStack_a8);
    uVar11 = (uint)uStack_a8;
  }
code_r0x000180664ce1:
  puVar5 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar6 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar6 = (uint)uStack_108;
  puVar6[1] = uStack_108._4_4_;
  puVar6[2] = (undefined4)uStack_100;
  puVar6[3] = uStack_100._4_4_;
  uStack_100 = uStack_100 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_128 = 0;
  uStack_120 = 0x3000000000000;
  puStack_e8 = (undefined8 *)&UNK_1807e70e8;
  uStack_e0._0_4_ = 0xb;
  FUN_180697150(&uStack_128,&puStack_e8,param_3,puVar14);
  uStack_118 = 0;
  uStack_110 = 0x3000000000000;
  puVar5 = (undefined8 *)0xffffffffffffffff;
  if (param_4 == 0) {
    puStack_e8 = (undefined8 *)&UNK_1807c90ad;
    uStack_e0._0_4_ = 0;
    puStack_178 = &UNK_1807e72f0;
    uStack_170 = CONCAT44(uStack_170._4_4_,0xd);
    FUN_180696d80(&uStack_128,&puStack_178,&puStack_e8,puVar14);
  }
  else {
    uVar7 = 0xffffffffffffffff;
    do {
      uVar13 = uVar7;
      uVar7 = uVar13 + 1;
    } while (*(char *)(param_4 + uVar7) != '\0');
    if ((uint)uVar7 < 0xe) {
      uStack_110._0_6_ = (uint6)(byte)(0xd - (char)uVar7) << 0x28;
      uStack_110 = CONCAT26(0x1c05,(int6)uStack_110);
      puVar8 = &uStack_118;
    }
    else {
      uStack_110 = 0xc05000000000000;
      uStack_118 = uVar7 & 0xffffffff;
      puVar8 = (undefined8 *)FUN_1805fdc00(puVar14,(int)uVar13 + 2);
      uStack_110 = uStack_110 & 0xffff000000000000 | (ulonglong)puVar8;
    }
    func_0x000180746604(puVar8,param_4,uVar7 & 0xffffffff);
    *(undefined1 *)((uVar7 & 0xffffffff) + (longlong)puVar8) = 0;
    uStack_170 = 0x4050001807e72f0;
    puStack_178 = (undefined *)0xd;
    uVar11 = (uint)uStack_128;
    if (uStack_128._4_4_ <= (uint)uStack_128) {
      if (uStack_128._4_4_ == 0) {
        uVar12 = 0x10;
      }
      else {
        uVar12 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
        if (uVar12 <= uStack_128._4_4_) goto code_r0x000180664e78;
      }
      uVar7 = FUN_180697080(puVar14,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                            (ulonglong)uVar12 << 5);
      uStack_120 = uStack_120 & 0xffff000000000000 | uVar7;
      uStack_128 = CONCAT44(uVar12,(uint)uStack_128);
      uVar11 = (uint)uStack_128;
    }
code_r0x000180664e78:
    puVar8 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_120 & 0xffffffffffff));
    *puVar8 = puStack_178;
    puVar8[1] = uStack_170;
    puVar6 = (undefined4 *)((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff))
    ;
    *puVar6 = (undefined4)uStack_118;
    puVar6[1] = uStack_118._4_4_;
    puVar6[2] = (undefined4)uStack_110;
    puVar6[3] = uStack_110._4_4_;
    uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
  }
  uVar7 = param_5[2];
  if (0xf < (ulonglong)param_5[3]) {
    param_5 = (undefined8 *)*param_5;
  }
  puVar8 = (undefined8 *)&UNK_1807d45be;
  if (param_5 != (undefined8 *)0x0) {
    puVar8 = param_5;
  }
  uVar11 = (uint)uVar7;
  if (uVar11 < 0xe) {
    uStack_110._0_6_ = CONCAT15('\r' - (char)uVar7,(undefined5)uStack_110);
    uStack_110 = CONCAT26(0x1c05,(int6)uStack_110);
    puVar9 = &uStack_118;
  }
  else {
    uStack_110 = CONCAT26(0xc05,(int6)uStack_110);
    uStack_118 = CONCAT44(uStack_118._4_4_,uVar11);
    puVar9 = (undefined8 *)FUN_1805fdc00(puVar14,uVar11 + 1);
    uStack_110 = uStack_110 & 0xffff000000000000 | (ulonglong)puVar9;
  }
  func_0x000180746604(puVar9,puVar8,uVar7 & 0xffffffff);
  *(undefined1 *)((uVar7 & 0xffffffff) + (longlong)puVar9) = 0;
  uStack_170 = 0x4050001807e73e0;
  puStack_178 = (undefined *)0xd;
  uVar11 = (uint)uStack_128;
  if (uStack_128._4_4_ <= (uint)uStack_128) {
    if (uStack_128._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
      if (uVar12 <= uStack_128._4_4_) goto code_r0x000180665008;
    }
    uVar7 = FUN_180697080(puVar14,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar7;
    uStack_128 = CONCAT44(uVar12,(uint)uStack_128);
    uVar11 = (uint)uStack_128;
  }
code_r0x000180665008:
  puVar8 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar8 = puStack_178;
  puVar8[1] = uStack_170;
  puVar6 = (undefined4 *)((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_118;
  puVar6[1] = uStack_118._4_4_;
  puVar6[2] = (undefined4)uStack_110;
  puVar6[3] = uStack_110._4_4_;
  uStack_110 = uStack_110 & 0xffffffffffff;
  uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
  uStack_170 = 0x4050001807dd648;
  puStack_178 = (undefined *)0x4;
  uVar11 = (uint)uStack_a8;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar15 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar15)))) {
    uVar7 = FUN_180697080(puVar14,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar15 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar7;
    uStack_a8 = CONCAT44(uVar15,(uint)uStack_a8);
    uVar11 = (uint)uStack_a8;
  }
  puVar14 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar14 = puStack_178;
  puVar14[1] = uStack_170;
  puVar14 = (undefined8 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar14 = uStack_128;
  puVar14[1] = uStack_120;
  uStack_120 = uStack_120 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_168 = 0;
  uStack_160 = 0;
  pcStack_158 = (char *)0x0;
  puStack_150 = (undefined1 *)0x0;
  lStack_148 = 0;
  uStack_140 = 0x100;
  puStack_e8 = &uStack_168;
  uStack_e0 = 0;
  uStack_d8 = 0;
  uStack_d0 = 0;
  uStack_c8 = 0;
  uStack_c0 = 0;
  uStack_b8 = 0x200;
  uStack_b0 = 0x144;
  uStack_ac = 0;
  cVar4 = FUN_18063b3c0(&uStack_a8,&puStack_e8);
  if (cVar4 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_d8);
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar10 = FUN_18057a310();
      puStack_180 = &UNK_1807e7378;
      uStack_188 = 0x152;
      FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807e7478);
    }
  }
  else {
    free(uStack_d0);
    __3_YAXPEAX_Z(uStack_d8);
    if (lStack_148 - (longlong)puStack_150 < 1) {
      FUN_1805fbdb0(&uStack_168,1);
    }
    *puStack_150 = 0;
    uStack_d0 = 0xf;
    uStack_d8 = 0;
    puStack_e8 = (undefined8 *)((ulonglong)puStack_e8 & 0xffffffffffffff00);
    cVar4 = *pcStack_158;
    puVar14 = (undefined8 *)0x0;
    while (cVar4 != '\0') {
      puVar5 = (undefined8 *)((longlong)puVar5 + 1);
      puVar14 = puVar5;
      cVar4 = pcStack_158[(longlong)puVar5];
    }
    FUN_180577de0(&puStack_e8,pcStack_158,puVar14);
    FUN_1805814e0(uStack_138,&puStack_e8);
    if (0xf < uStack_d0) {
      __3_YAXPEAX_Z(puStack_e8);
    }
  }
  free(pcStack_158);
  __3_YAXPEAX_Z(uStack_160);
  FUN_1805fb620(&uStack_a8);
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1a8);
  return;
}

