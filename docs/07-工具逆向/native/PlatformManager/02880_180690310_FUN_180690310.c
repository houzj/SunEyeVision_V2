
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180690310(undefined8 param_1,longlong *param_2,undefined4 param_3,undefined8 **param_4)

{
  uint *puVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  char cVar5;
  ushort uVar6;
  undefined8 *puVar7;
  undefined4 *puVar8;
  ulonglong uVar9;
  uint uVar10;
  longlong *plVar11;
  uint uVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  uint uVar15;
  undefined1 auStack_1a8 [32];
  undefined4 uStack_188;
  undefined *puStack_180;
  undefined8 uStack_178;
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined8 uStack_160;
  char *pcStack_158;
  undefined1 *puStack_150;
  longlong lStack_148;
  undefined8 uStack_140;
  undefined8 **ppuStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  ulonglong uStack_110;
  uint uStack_108;
  uint uStack_104;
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
  ppuStack_138 = param_4;
  puVar7 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar14 = puVar13;
  if (puVar7 != (undefined8 *)0x0) {
    *puVar7 = 0;
    puVar7[1] = 0x10000;
    puVar7[2] = 0;
    puVar7[3] = 0;
    puVar7[4] = 0;
    puVar14 = puVar7;
  }
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_128 = 0;
  uStack_120 = 0x3000000000000;
  uStack_178 = &UNK_1807d7650;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_98 = puVar14;
  puStack_90 = puVar14;
  FUN_180697150(&uStack_128,&uStack_178,0xc1d,puVar14);
  uStack_f0 = 0xc05000000000000;
  uStack_f8 = 0x1d;
  puVar8 = (undefined4 *)FUN_1805fdc00(puVar14,0x1e);
  uVar4 = _UNK_1807e93bc;
  uVar3 = _UNK_1807e93b8;
  uVar2 = _UNK_1807e93b4;
  uStack_f0 = uStack_f0 & 0xffff000000000000 | (ulonglong)puVar8;
  *puVar8 = _UNK_1807e93b0;
  puVar8[1] = uVar2;
  puVar8[2] = uVar3;
  puVar8[3] = uVar4;
  *(undefined8 *)(puVar8 + 4) = _UNK_1807e93c0;
  puVar8[6] = _UNK_1807e93c8;
  *(undefined1 *)(puVar8 + 7) = UNK_1807e93cc;
  *(undefined1 *)((longlong)puVar8 + 0x1d) = 0;
  uStack_170 = 0x4050001807e72b0;
  uStack_178 = (undefined *)0xb;
  uVar15 = 0x10;
  uVar12 = (uint)uStack_128;
  if (uStack_128._4_4_ <= (uint)uStack_128) {
    if (uStack_128._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
      if (uVar10 <= uStack_128._4_4_) goto code_r0x000180690521;
    }
    uVar9 = FUN_180697080(puVar14,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar9;
    uStack_128 = CONCAT44(uVar10,(uint)uStack_128);
    uVar12 = (uint)uStack_128;
  }
code_r0x000180690521:
  puVar7 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar7 = uStack_178;
  puVar7[1] = uStack_170;
  puVar8 = (undefined4 *)((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
  *puVar8 = (undefined4)uStack_f8;
  puVar8[1] = uStack_f8._4_4_;
  puVar8[2] = (undefined4)uStack_f0;
  puVar8[3] = uStack_f0._4_4_;
  uStack_f0 = uStack_f0 & 0xffffffffffff;
  uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
  uStack_178 = &UNK_1807e72c0;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_e8 = (undefined8 *)&UNK_1807e71c4;
  uStack_e0._0_4_ = 4;
  FUN_180696d80(&uStack_128,&puStack_e8,&uStack_178,puVar14);
  puStack_e8 = (undefined8 *)&UNK_1807e7128;
  uStack_e0 = CONCAT44(uStack_e0._4_4_,9);
  FUN_180697150(&uStack_128,&puStack_e8,param_3,puVar14);
  uStack_170 = 0x4050001807d7690;
  uStack_178 = (undefined *)0x4;
  uVar12 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar10 <= uStack_a8._4_4_) goto code_r0x000180690663;
    }
    uVar9 = FUN_180697080(puVar14,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar9;
    uStack_a8 = CONCAT44(uVar10,(uint)uStack_a8);
    uVar12 = (uint)uStack_a8;
  }
code_r0x000180690663:
  puVar7 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar7 = uStack_178;
  puVar7[1] = uStack_170;
  puVar8 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar8 = (uint)uStack_128;
  puVar8[1] = uStack_128._4_4_;
  puVar8[2] = (undefined4)uStack_120;
  puVar8[3] = uStack_120._4_4_;
  uStack_120 = uStack_120 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_118 = 0;
  uStack_110 = 0x3000000000000;
  puStack_e8 = (undefined8 *)&UNK_1807e93d0;
  uStack_e0 = CONCAT44(uStack_e0._4_4_,0xb);
  FUN_180697290(&uStack_118,&puStack_e8,param_2[1],puVar14);
  uStack_108 = 0;
  uStack_104 = 0;
  uStack_100 = 0x4000000000000;
  plVar11 = *(longlong **)*param_2;
  if (plVar11 != (longlong *)*param_2) {
    do {
      uStack_178 = (undefined *)(longlong)(int)plVar11[2];
      uVar6 = 0xb6;
      if (-1 < (int)plVar11[2]) {
        uVar6 = 0x1f6;
      }
      uStack_170 = (ulonglong)uVar6 << 0x30;
      if (uStack_104 <= uStack_108) {
        if (uStack_104 == 0) {
          uVar12 = 0x10;
        }
        else {
          uVar12 = (uStack_104 + 1 >> 1) + uStack_104;
          if (uVar12 <= uStack_104) goto code_r0x000180690798;
        }
        uVar9 = FUN_180697080(puVar14,uStack_100 & 0xffffffffffff,(ulonglong)uStack_104 << 4,
                              (ulonglong)uVar12 << 4);
        uStack_100 = uStack_100 & 0xffff000000000000 | uVar9;
        uStack_104 = uVar12;
      }
code_r0x000180690798:
      uVar9 = (ulonglong)uStack_108;
      uStack_108 = uStack_108 + 1;
      puVar8 = (undefined4 *)((uStack_100 & 0xffffffffffff) + uVar9 * 0x10);
      *puVar8 = (undefined4)uStack_178;
      puVar8[1] = uStack_178._4_4_;
      puVar8[2] = (undefined4)uStack_170;
      puVar8[3] = uStack_170._4_4_;
      plVar11 = (longlong *)*plVar11;
      param_4 = ppuStack_138;
    } while (plVar11 != (longlong *)*param_2);
  }
  uStack_170 = 0x4050001807e93e0;
  uStack_178 = (undefined *)0xf;
  uVar12 = (uint)uStack_118;
  if (uStack_118._4_4_ <= (uint)uStack_118) {
    if (uStack_118._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_;
      if (uVar10 <= uStack_118._4_4_) goto code_r0x00018069085e;
    }
    uVar9 = FUN_180697080(puVar14,uStack_110 & 0xffffffffffff,(ulonglong)uStack_118._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_110 = uStack_110 & 0xffff000000000000 | uVar9;
    uStack_118 = CONCAT44(uVar10,(uint)uStack_118);
    uVar12 = (uint)uStack_118;
  }
code_r0x00018069085e:
  puVar7 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_110 & 0xffffffffffff));
  *puVar7 = uStack_178;
  puVar7[1] = uStack_170;
  puVar1 = (uint *)((uStack_118 & 0xffffffff) * 0x20 + 0x10 + (uStack_110 & 0xffffffffffff));
  *puVar1 = uStack_108;
  puVar1[1] = uStack_104;
  puVar1[2] = (uint)uStack_100;
  puVar1[3] = uStack_100._4_4_;
  uStack_100 = uStack_100 & 0xffffffffffff;
  uStack_118 = CONCAT44(uStack_118._4_4_,(uint)uStack_118 + 1);
  uStack_170 = 0x4050001807dd648;
  uStack_178 = (undefined *)0x4;
  uVar12 = (uint)uStack_a8;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar15 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar15)))) {
    uVar9 = FUN_180697080(puVar14,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar15 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar9;
    uStack_a8 = CONCAT44(uVar15,(uint)uStack_a8);
    uVar12 = (uint)uStack_a8;
  }
  puVar14 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar14 = uStack_178;
  puVar14[1] = uStack_170;
  puVar14 = (undefined8 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar14 = uStack_118;
  puVar14[1] = uStack_110;
  uStack_110 = uStack_110 & 0xffffffffffff;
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
  cVar5 = FUN_18063b3c0(&uStack_a8,&puStack_e8);
  if (cVar5 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_d8);
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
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
      puStack_180 = &UNK_1807e7378;
      uStack_188 = 0xeac;
      FUN_18057a4b0(0x180879360,4,&UNK_1807cc748,&UNK_1807e9308);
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
    if (*pcStack_158 != '\0') {
      puVar13 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar13 = (undefined8 *)((longlong)puVar13 + 1);
      } while (pcStack_158[(longlong)puVar13] != '\0');
    }
    FUN_180577de0(&puStack_e8,pcStack_158,puVar13);
    if (param_4 != &puStack_e8) {
      if ((undefined8 *)0xf < param_4[3]) {
        __3_YAXPEAX_Z(*param_4);
      }
      param_4[3] = (undefined8 *)0xf;
      param_4[2] = (undefined8 *)0x0;
      *(undefined1 *)param_4 = 0;
      FUN_180581c90(param_4,&puStack_e8);
    }
    if (0xf < uStack_d0) {
      __3_YAXPEAX_Z(puStack_e8);
    }
  }
  free(pcStack_158);
  __3_YAXPEAX_Z(uStack_160);
  if (puStack_90 != (undefined8 *)0x0) {
    FUN_1805fb6a0();
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1a8);
  return;
}

