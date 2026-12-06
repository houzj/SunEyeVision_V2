
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180688ae0(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined8 *param_4,
                  undefined4 param_5,undefined4 param_6,undefined8 param_7)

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
  ulonglong uVar12;
  undefined8 *puVar13;
  uint uVar14;
  undefined1 auStack_1a8 [32];
  undefined4 uStack_188;
  undefined *puStack_180;
  undefined4 uStack_178;
  undefined8 *puStack_170;
  undefined4 uStack_168;
  undefined8 uStack_160;
  undefined8 uStack_158;
  char *pcStack_150;
  undefined1 *puStack_148;
  longlong lStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  ulonglong uStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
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
  undefined8 uStack_a0;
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
  
  uStack_128 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  uStack_130 = param_7;
  uStack_98 = 0;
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
  uStack_178 = param_2;
  puVar5 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar13 = (undefined8 *)0x0;
  if (puVar5 != (undefined8 *)0x0) {
    *puVar5 = 0;
    puVar5[1] = 0x10000;
    puVar5[2] = 0;
    puVar5[3] = 0;
    puVar5[4] = 0;
    puVar13 = puVar5;
  }
  uStack_98 = 0;
  uStack_90 = 0x3000000000000;
  uStack_100 = 0;
  uStack_f8 = 0x3000000000000;
  puStack_e8 = (undefined8 *)&UNK_1807d7650;
  uStack_e0 = CONCAT44(uStack_e0._4_4_,7);
  puStack_88 = puVar13;
  puStack_80 = puVar13;
  FUN_180697150(&uStack_100,&puStack_e8,0xc0f,puVar13);
  uStack_a0 = 0xc05000000000000;
  uStack_a8 = 0x1c;
  puVar6 = (undefined4 *)FUN_1805fdc00(puVar13,0x1d);
  uVar3 = _UNK_1807e8d14;
  uVar2 = _UNK_1807e8d10;
  uVar1 = _UNK_1807e8d0c;
  uStack_a0 = uStack_a0 & 0xffff000000000000 | (ulonglong)puVar6;
  *puVar6 = _UNK_1807e8d08;
  puVar6[1] = uVar1;
  puVar6[2] = uVar2;
  puVar6[3] = uVar3;
  *(undefined8 *)(puVar6 + 4) = _UNK_1807e8d18;
  puVar6[6] = _UNK_1807e8d20;
  *(undefined1 *)(puVar6 + 7) = 0;
  uStack_e0 = 0x4050001807e72b0;
  puStack_e8 = (undefined8 *)0xb;
  uVar14 = 0x10;
  uVar11 = (uint)uStack_100;
  if (uStack_100._4_4_ <= (uint)uStack_100) {
    if (uStack_100._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_100._4_4_ + 1 >> 1) + uStack_100._4_4_;
      if (uVar10 <= uStack_100._4_4_) goto code_r0x000180688cdf;
    }
    uVar7 = FUN_180697080(puVar13,uStack_f8 & 0xffffffffffff,(ulonglong)uStack_100._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_f8 = uStack_f8 & 0xffff000000000000 | uVar7;
    uStack_100 = CONCAT44(uVar10,(uint)uStack_100);
    uVar11 = (uint)uStack_100;
  }
code_r0x000180688cdf:
  puVar5 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_f8 & 0xffffffffffff));
  *puVar5 = puStack_e8;
  puVar5[1] = uStack_e0;
  puVar6 = (undefined4 *)((uStack_100 & 0xffffffff) * 0x20 + 0x10 + (uStack_f8 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_a8;
  puVar6[1] = uStack_a8._4_4_;
  puVar6[2] = (undefined4)uStack_a0;
  puVar6[3] = uStack_a0._4_4_;
  uStack_a0 = uStack_a0 & 0xffffffffffff;
  uStack_100 = CONCAT44(uStack_100._4_4_,(uint)uStack_100 + 1);
  puStack_e8 = (undefined8 *)&UNK_1807e72c0;
  uStack_e0._0_4_ = 7;
  puStack_170 = (undefined8 *)&UNK_1807e71c4;
  uStack_168 = 4;
  FUN_180696d80(&uStack_100,&puStack_170,&puStack_e8,puVar13);
  puStack_e8 = (undefined8 *)&UNK_1807e7128;
  uStack_e0 = CONCAT44(uStack_e0._4_4_,9);
  FUN_180697150(&uStack_100,&puStack_e8,param_6,puVar13);
  uStack_e0 = 0x4050001807d7690;
  puStack_e8 = (undefined8 *)0x4;
  uVar11 = (uint)uStack_98;
  if (uStack_98._4_4_ <= (uint)uStack_98) {
    if (uStack_98._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_98._4_4_ + 1 >> 1) + uStack_98._4_4_;
      if (uVar10 <= uStack_98._4_4_) goto code_r0x000180688e03;
    }
    uVar7 = FUN_180697080(puVar13,uStack_90 & 0xffffffffffff,(ulonglong)uStack_98._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_90 = uStack_90 & 0xffff000000000000 | uVar7;
    uStack_98 = CONCAT44(uVar10,(uint)uStack_98);
    uVar11 = (uint)uStack_98;
  }
code_r0x000180688e03:
  puVar5 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_90 & 0xffffffffffff));
  *puVar5 = puStack_e8;
  puVar5[1] = uStack_e0;
  puVar6 = (undefined4 *)((uStack_98 & 0xffffffff) * 0x20 + 0x10 + (uStack_90 & 0xffffffffffff));
  *puVar6 = (uint)uStack_100;
  puVar6[1] = uStack_100._4_4_;
  puVar6[2] = (undefined4)uStack_f8;
  puVar6[3] = uStack_f8._4_4_;
  uStack_f8 = uStack_f8 & 0xffffffffffff;
  uStack_98 = CONCAT44(uStack_98._4_4_,(uint)uStack_98 + 1);
  uStack_120 = 0;
  uStack_118 = 0x3000000000000;
  uStack_110 = 0;
  puVar5 = (undefined8 *)0xffffffffffffffff;
  uVar7 = 0xffffffffffffffff;
  do {
    uVar12 = uVar7;
    uVar7 = uVar12 + 1;
  } while (*(char *)((longlong)param_3 + uVar7) != '\0');
  puStack_e8 = (undefined8 *)&UNK_1807d45be;
  if (param_3 != (undefined8 *)0x0) {
    puStack_e8 = param_3;
  }
  if ((uint)uVar7 < 0xe) {
    uStack_108._0_6_ = (uint6)(byte)(0xd - (char)uVar7) << 0x28;
    uStack_108 = CONCAT26(0x1c05,(int6)uStack_108);
    puStack_170 = &uStack_110;
  }
  else {
    uStack_108 = 0xc05000000000000;
    uStack_110 = uVar7 & 0xffffffff;
    puStack_170 = (undefined8 *)FUN_1805fdc00(puVar13,(int)uVar12 + 2);
    uStack_108 = uStack_108 & 0xffff000000000000 | (ulonglong)puStack_170;
  }
  func_0x000180746604(puStack_170,puStack_e8,uVar7 & 0xffffffff);
  *(undefined1 *)((uVar7 & 0xffffffff) + (longlong)puStack_170) = 0;
  puStack_e8 = (undefined8 *)&UNK_1807e70f8;
  uStack_e0 = CONCAT44(uStack_e0._4_4_,8);
  FUN_180697150(&uStack_120,&puStack_e8,uStack_178,puVar13);
  uStack_e0 = 0x4050001807e773c;
  puStack_e8 = (undefined8 *)0x4;
  uVar11 = (uint)uStack_120;
  if (uStack_120._4_4_ <= (uint)uStack_120) {
    if (uStack_120._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
      if (uVar10 <= uStack_120._4_4_) goto code_r0x000180688fb9;
    }
    uVar7 = FUN_180697080(puVar13,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar7;
    uStack_120 = CONCAT44(uVar10,(uint)uStack_120);
    uVar11 = (uint)uStack_120;
  }
code_r0x000180688fb9:
  puVar8 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar8 = puStack_e8;
  puVar8[1] = uStack_e0;
  puVar6 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_110;
  puVar6[1] = uStack_110._4_4_;
  puVar6[2] = (undefined4)uStack_108;
  puVar6[3] = uStack_108._4_4_;
  uVar7 = 0xffffffffffffffff;
  do {
    uVar12 = uVar7;
    uVar7 = uVar12 + 1;
  } while (*(char *)((longlong)param_4 + uVar7) != '\0');
  puStack_e8 = (undefined8 *)&UNK_1807d45be;
  if (param_4 != (undefined8 *)0x0) {
    puStack_e8 = param_4;
  }
  if ((uint)uVar7 < 0xe) {
    uStack_108._0_6_ = CONCAT15('\r' - (char)uVar7,(undefined5)uStack_108);
    uStack_108 = CONCAT26(0x1c05,(int6)uStack_108);
    puVar8 = &uStack_110;
    uStack_120._0_4_ = (uint)uStack_120 + 1;
  }
  else {
    uStack_108 = CONCAT26(0xc05,(int6)uStack_108);
    uStack_110 = CONCAT44(uStack_110._4_4_,(uint)uVar7);
    uStack_120._0_4_ = (uint)uStack_120 + 1;
    puVar8 = (undefined8 *)FUN_1805fdc00(puVar13,(int)uVar12 + 2);
    uStack_108 = uStack_108 & 0xffff000000000000 | (ulonglong)puVar8;
  }
  func_0x000180746604(puVar8,puStack_e8,uVar7 & 0xffffffff);
  *(undefined1 *)((uVar7 & 0xffffffff) + (longlong)puVar8) = 0;
  uStack_e0 = 0x4050001807e8d28;
  puStack_e8 = (undefined8 *)0xb;
  if (uStack_120._4_4_ <= (uint)uStack_120) {
    if (uStack_120._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
      if (uVar11 <= uStack_120._4_4_) goto code_r0x00018068910d;
    }
    uVar7 = FUN_180697080(puVar13,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar7;
    uStack_120._4_4_ = uVar11;
  }
code_r0x00018068910d:
  puVar8 = (undefined8 *)((ulonglong)(uint)uStack_120 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar8 = puStack_e8;
  puVar8[1] = uStack_e0;
  puVar6 = (undefined4 *)((ulonglong)(uint)uStack_120 * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff))
  ;
  *puVar6 = (undefined4)uStack_110;
  puVar6[1] = uStack_110._4_4_;
  puVar6[2] = (undefined4)uStack_108;
  puVar6[3] = uStack_108._4_4_;
  uStack_108 = uStack_108 & 0xffffffffffff;
  uStack_120 = CONCAT44(uStack_120._4_4_,(uint)uStack_120 + 1);
  puStack_e8 = (undefined8 *)&UNK_1807e8d38;
  uStack_e0 = CONCAT44(uStack_e0._4_4_,7);
  FUN_180697150(&uStack_120,&puStack_e8,param_5,puVar13);
  uStack_e0 = 0x4050001807dd648;
  puStack_e8 = (undefined8 *)0x4;
  uVar11 = (uint)uStack_98;
  if ((uStack_98._4_4_ <= (uint)uStack_98) &&
     ((uStack_98._4_4_ == 0 ||
      (uVar14 = (uStack_98._4_4_ + 1 >> 1) + uStack_98._4_4_, uStack_98._4_4_ < uVar14)))) {
    uVar7 = FUN_180697080(puVar13,uStack_90 & 0xffffffffffff,(ulonglong)uStack_98._4_4_ << 5,
                          (ulonglong)uVar14 << 5);
    uStack_90 = uStack_90 & 0xffff000000000000 | uVar7;
    uStack_98 = CONCAT44(uVar14,(uint)uStack_98);
    uVar11 = (uint)uStack_98;
  }
  puVar13 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_90 & 0xffffffffffff));
  *puVar13 = puStack_e8;
  puVar13[1] = uStack_e0;
  puVar13 = (undefined8 *)((uStack_98 & 0xffffffff) * 0x20 + 0x10 + (uStack_90 & 0xffffffffffff));
  *puVar13 = uStack_120;
  puVar13[1] = uStack_118;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_98 = CONCAT44(uStack_98._4_4_,(uint)uStack_98 + 1);
  uStack_160 = 0;
  uStack_158 = 0;
  pcStack_150 = (char *)0x0;
  puStack_148 = (undefined1 *)0x0;
  lStack_140 = 0;
  uStack_138 = 0x100;
  puStack_e8 = &uStack_160;
  uStack_e0 = 0;
  uStack_d8 = 0;
  uStack_d0 = 0;
  uStack_c8 = 0;
  uStack_c0 = 0;
  uStack_b8 = 0x200;
  uStack_b0 = 0x144;
  uStack_ac = 0;
  cVar4 = FUN_18063b3c0(&uStack_98,&puStack_e8);
  if (cVar4 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_d8);
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_180 = &UNK_1807e7378;
      uStack_188 = 0xc08;
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e8e28);
    }
  }
  else {
    free(uStack_d0);
    __3_YAXPEAX_Z(uStack_d8);
    if (lStack_140 - (longlong)puStack_148 < 1) {
      FUN_1805fbdb0(&uStack_160,1);
    }
    *puStack_148 = 0;
    uStack_d0 = 0xf;
    uStack_d8 = 0;
    puStack_e8 = (undefined8 *)((ulonglong)puStack_e8 & 0xffffffffffffff00);
    cVar4 = *pcStack_150;
    puVar13 = (undefined8 *)0x0;
    while (cVar4 != '\0') {
      puVar5 = (undefined8 *)((longlong)puVar5 + 1);
      puVar13 = puVar5;
      cVar4 = pcStack_150[(longlong)puVar5];
    }
    FUN_180577de0(&puStack_e8,pcStack_150,puVar13);
    FUN_1805814e0(uStack_130,&puStack_e8);
    if (0xf < uStack_d0) {
      __3_YAXPEAX_Z(puStack_e8);
    }
  }
  free(pcStack_150);
  __3_YAXPEAX_Z(uStack_158);
  FUN_1805fb620(&uStack_98);
  free(uStack_68);
  __3_YAXPEAX_Z(uStack_70);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_1a8);
  return;
}

