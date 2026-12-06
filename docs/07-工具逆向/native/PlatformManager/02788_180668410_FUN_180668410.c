
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180668410(undefined8 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
                  undefined8 *param_5,undefined8 **param_6)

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
  undefined *puStack_178;
  undefined8 uStack_170;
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
  undefined8 uStack_118;
  ulonglong uStack_110;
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
  uStack_a8 = 0;
  puVar13 = (undefined8 *)0x0;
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
  uStack_168 = param_4;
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
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_128 = 0;
  uStack_120 = 0x3000000000000;
  puStack_178 = &UNK_1807d7650;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_98 = puVar12;
  puStack_90 = puVar12;
  FUN_180697150(&uStack_128,&puStack_178,0xbcd,puVar12);
  uStack_f0 = 0xc05000000000000;
  uStack_f8 = 0x19;
  puVar6 = (undefined4 *)FUN_1805fdc00(puVar12,0x1a);
  uVar3 = _UNK_1807e764c;
  uVar2 = _UNK_1807e7648;
  uVar1 = _UNK_1807e7644;
  uStack_f0 = uStack_f0 & 0xffff000000000000 | (ulonglong)puVar6;
  *puVar6 = _UNK_1807e7640;
  puVar6[1] = uVar1;
  puVar6[2] = uVar2;
  puVar6[3] = uVar3;
  *(undefined8 *)(puVar6 + 4) = _UNK_1807e7650;
  *(undefined1 *)(puVar6 + 6) = UNK_1807e7658;
  *(undefined1 *)((longlong)puVar6 + 0x19) = 0;
  uStack_170 = 0x4050001807e72b0;
  puStack_178 = (undefined *)0xb;
  uVar14 = 0x10;
  uVar10 = (uint)uStack_128;
  if (uStack_128._4_4_ <= (uint)uStack_128) {
    if (uStack_128._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
      if (uVar11 <= uStack_128._4_4_) goto code_r0x00018066861c;
    }
    uVar7 = FUN_180697080(puVar12,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar7;
    uStack_128 = CONCAT44(uVar11,(uint)uStack_128);
    uVar10 = (uint)uStack_128;
  }
code_r0x00018066861c:
  puVar5 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar6 = (undefined4 *)((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_f8;
  puVar6[1] = uStack_f8._4_4_;
  puVar6[2] = (undefined4)uStack_f0;
  puVar6[3] = uStack_f0._4_4_;
  uStack_f0 = uStack_f0 & 0xffffffffffff;
  uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
  puStack_178 = &UNK_1807e72c0;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_e8 = (undefined8 *)&UNK_1807e71c4;
  uStack_e0._0_4_ = 4;
  FUN_180696d80(&uStack_128,&puStack_e8,&puStack_178,puVar12);
  puStack_e8 = (undefined8 *)&UNK_1807e7128;
  uStack_e0 = CONCAT44(uStack_e0._4_4_,9);
  FUN_180697150(&uStack_128,&puStack_e8,param_2,puVar12);
  uStack_170 = 0x4050001807d7690;
  puStack_178 = (undefined *)0x4;
  uVar10 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar11 <= uStack_a8._4_4_) goto code_r0x00018066874d;
    }
    uVar7 = FUN_180697080(puVar12,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar7;
    uStack_a8 = CONCAT44(uVar11,(uint)uStack_a8);
    uVar10 = (uint)uStack_a8;
  }
code_r0x00018066874d:
  puVar5 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar6 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar6 = (uint)uStack_128;
  puVar6[1] = uStack_128._4_4_;
  puVar6[2] = (undefined4)uStack_120;
  puVar6[3] = uStack_120._4_4_;
  uStack_120 = uStack_120 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_118 = 0;
  uStack_110 = 0x3000000000000;
  puStack_e8 = (undefined8 *)&UNK_1807e70e8;
  uStack_e0._0_4_ = 0xb;
  FUN_180697150(&uStack_118,&puStack_e8,param_3,puVar12);
  puStack_e8 = (undefined8 *)&UNK_1807e765c;
  uStack_e0 = CONCAT44(uStack_e0._4_4_,6);
  FUN_180697150(&uStack_118,&puStack_e8,uStack_168,puVar12);
  uStack_108 = 0;
  uVar7 = param_5[2];
  if (0xf < (ulonglong)param_5[3]) {
    param_5 = (undefined8 *)*param_5;
  }
  puVar5 = (undefined8 *)&UNK_1807d45be;
  if (param_5 != (undefined8 *)0x0) {
    puVar5 = param_5;
  }
  if ((uint)uVar7 < 0xe) {
    uStack_100 = CONCAT26(0x1c05,(uint6)(byte)(0xd - (char)uVar7) << 0x28);
    puVar8 = &uStack_108;
  }
  else {
    uStack_100 = 0xc05000000000000;
    uStack_108 = uVar7 & 0xffffffff;
    puVar8 = (undefined8 *)FUN_1805fdc00(puVar12,(uint)uVar7 + 1);
    uStack_100 = uStack_100 & 0xffff000000000000 | (ulonglong)puVar8;
  }
  func_0x000180746604(puVar8,puVar5);
  *(undefined1 *)((longlong)puVar8 + (uVar7 & 0xffffffff)) = 0;
  uStack_170 = 0x4050001807e71f8;
  puStack_178 = (undefined *)0xa;
  uVar10 = (uint)uStack_118;
  if (uStack_118._4_4_ <= (uint)uStack_118) {
    if (uStack_118._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_;
      if (uVar11 <= uStack_118._4_4_) goto code_r0x000180668912;
    }
    uVar7 = FUN_180697080(puVar12,uStack_110 & 0xffffffffffff,(ulonglong)uStack_118._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_110 = uStack_110 & 0xffff000000000000 | uVar7;
    uStack_118 = CONCAT44(uVar11,(uint)uStack_118);
    uVar10 = (uint)uStack_118;
  }
code_r0x000180668912:
  puVar5 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_110 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar6 = (undefined4 *)((uStack_118 & 0xffffffff) * 0x20 + 0x10 + (uStack_110 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_108;
  puVar6[1] = uStack_108._4_4_;
  puVar6[2] = (undefined4)uStack_100;
  puVar6[3] = uStack_100._4_4_;
  uStack_100 = uStack_100 & 0xffffffffffff;
  uStack_118 = CONCAT44(uStack_118._4_4_,(uint)uStack_118 + 1);
  uStack_170 = 0x4050001807dd648;
  puStack_178 = (undefined *)0x4;
  uVar10 = (uint)uStack_a8;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar14 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar14)))) {
    uVar7 = FUN_180697080(puVar12,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar14 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar7;
    uStack_a8 = CONCAT44(uVar14,(uint)uStack_a8);
    uVar10 = (uint)uStack_a8;
  }
  puVar12 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar12 = puStack_178;
  puVar12[1] = uStack_170;
  puVar12 = (undefined8 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar12 = uStack_118;
  puVar12[1] = uStack_110;
  uStack_110 = uStack_110 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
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
  cVar4 = FUN_18063b3c0(&uStack_a8,&puStack_e8);
  if (cVar4 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_d8);
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_180 = &UNK_1807e7378;
      uStack_188 = 0x227;
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e75b8);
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
    if (*pcStack_150 != '\0') {
      puVar13 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar13 = (undefined8 *)((longlong)puVar13 + 1);
      } while (pcStack_150[(longlong)puVar13] != '\0');
    }
    FUN_180577de0(&puStack_e8,pcStack_150,puVar13);
    if (param_6 != &puStack_e8) {
      if ((undefined8 *)0xf < param_6[3]) {
        __3_YAXPEAX_Z(*param_6);
      }
      param_6[3] = (undefined8 *)0xf;
      param_6[2] = (undefined8 *)0x0;
      *(undefined1 *)param_6 = 0;
      FUN_180581c90(param_6,&puStack_e8);
    }
    if (0xf < uStack_d0) {
      __3_YAXPEAX_Z(puStack_e8);
    }
  }
  free(pcStack_150);
  __3_YAXPEAX_Z(uStack_158);
  FUN_1805fb620(&uStack_a8);
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1a8);
  return;
}

