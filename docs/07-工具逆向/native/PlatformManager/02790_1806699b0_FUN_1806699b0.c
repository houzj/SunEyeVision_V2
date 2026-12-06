
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806699b0(undefined8 param_1,undefined4 param_2,undefined4 param_3,undefined *param_4,
                  undefined8 **param_5)

{
  undefined4 *puVar1;
  char cVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  uint uVar7;
  uint uVar8;
  ulonglong uVar9;
  undefined8 *puVar10;
  uint uVar11;
  undefined1 auStack_1a8 [32];
  undefined4 uStack_188;
  undefined *puStack_180;
  undefined *puStack_178;
  undefined8 uStack_170;
  undefined *puStack_168;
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
  undefined4 uStack_f0;
  uint uStack_ec;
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
  puStack_168 = (undefined *)CONCAT44(puStack_168._4_4_,param_3);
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
  puVar3 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar10 = (undefined8 *)0x0;
  if (puVar3 != (undefined8 *)0x0) {
    *puVar3 = 0;
    puVar3[1] = 0x10000;
    puVar3[2] = 0;
    puVar3[3] = 0;
    puVar3[4] = 0;
    puVar10 = puVar3;
  }
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_128 = 0;
  uStack_120 = 0x3000000000000;
  puStack_178 = &UNK_1807d7650;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_98 = puVar10;
  puStack_90 = puVar10;
  FUN_180697150(&uStack_128,&puStack_178,0xbbd,puVar10);
  uStack_f8 = _UNK_1807e7668;
  uStack_f0 = _UNK_1807e7670;
  uStack_ec = 0x1c050100;
  uStack_170 = 0x4050001807e72b0;
  puStack_178 = (undefined *)0xb;
  uVar11 = 0x10;
  uVar7 = (uint)uStack_128;
  if (uStack_128._4_4_ <= (uint)uStack_128) {
    if (uStack_128._4_4_ == 0) {
      uVar8 = 0x10;
    }
    else {
      uVar8 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
      if (uVar8 <= uStack_128._4_4_) goto code_r0x000180669b85;
    }
    uVar4 = FUN_180697080(puVar10,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar8 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar4;
    uStack_128 = CONCAT44(uVar8,(uint)uStack_128);
    uVar7 = (uint)uStack_128;
  }
code_r0x000180669b85:
  puVar3 = (undefined8 *)((ulonglong)uVar7 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar3 = puStack_178;
  puVar3[1] = uStack_170;
  puVar1 = (undefined4 *)((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
  *puVar1 = (undefined4)uStack_f8;
  puVar1[1] = uStack_f8._4_4_;
  puVar1[2] = uStack_f0;
  puVar1[3] = uStack_ec;
  uStack_ec = uStack_ec & 0xffff;
  uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
  puStack_178 = &UNK_1807e72c0;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_e8 = (undefined8 *)&UNK_1807e71c4;
  uStack_e0._0_4_ = 4;
  FUN_180696d80(&uStack_128,&puStack_e8,&puStack_178,puVar10);
  puStack_e8 = (undefined8 *)&UNK_1807e7128;
  uStack_e0 = CONCAT44(uStack_e0._4_4_,9);
  FUN_180697150(&uStack_128,&puStack_e8,param_2,puVar10);
  uStack_170 = 0x4050001807d7690;
  puStack_178 = (undefined *)0x4;
  uVar7 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar8 = 0x10;
    }
    else {
      uVar8 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar8 <= uStack_a8._4_4_) goto code_r0x000180669cb6;
    }
    uVar4 = FUN_180697080(puVar10,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar8 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar4;
    uStack_a8 = CONCAT44(uVar8,(uint)uStack_a8);
    uVar7 = (uint)uStack_a8;
  }
code_r0x000180669cb6:
  puVar3 = (undefined8 *)((ulonglong)uVar7 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar3 = puStack_178;
  puVar3[1] = uStack_170;
  puVar1 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = (uint)uStack_128;
  puVar1[1] = uStack_128._4_4_;
  puVar1[2] = (undefined4)uStack_120;
  puVar1[3] = uStack_120._4_4_;
  uStack_120 = uStack_120 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_118 = 0;
  uStack_110 = 0x3000000000000;
  puStack_e8 = (undefined8 *)&UNK_1807e70f8;
  uStack_e0 = CONCAT44(uStack_e0._4_4_,8);
  FUN_180697150(&uStack_118,&puStack_e8,(ulonglong)puStack_168 & 0xffffffff,puVar10);
  uStack_108 = 0;
  puVar3 = (undefined8 *)0xffffffffffffffff;
  uVar4 = 0xffffffffffffffff;
  do {
    uVar9 = uVar4;
    uVar4 = uVar9 + 1;
  } while (param_4[uVar4] != '\0');
  puStack_168 = &UNK_1807d45be;
  if (param_4 != (undefined *)0x0) {
    puStack_168 = param_4;
  }
  if ((uint)uVar4 < 0xe) {
    uStack_100 = CONCAT26(0x1c05,(uint6)(byte)(0xd - (char)uVar4) << 0x28);
    puVar5 = &uStack_108;
  }
  else {
    uStack_100 = 0xc05000000000000;
    uStack_108 = uVar4 & 0xffffffff;
    puVar5 = (undefined8 *)FUN_1805fdc00(puVar10,(int)uVar9 + 2);
    uStack_100 = uStack_100 & 0xffff000000000000 | (ulonglong)puVar5;
  }
  func_0x000180746604(puVar5,puStack_168,uVar4 & 0xffffffff);
  *(undefined1 *)((longlong)puVar5 + (uVar4 & 0xffffffff)) = 0;
  uStack_170 = 0x4050001807e7118;
  puStack_178 = (undefined *)0xb;
  uVar7 = (uint)uStack_118;
  if (uStack_118._4_4_ <= (uint)uStack_118) {
    if (uStack_118._4_4_ == 0) {
      uVar8 = 0x10;
    }
    else {
      uVar8 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_;
      if (uVar8 <= uStack_118._4_4_) goto code_r0x000180669e58;
    }
    uVar4 = FUN_180697080(puVar10,uStack_110 & 0xffffffffffff,(ulonglong)uStack_118._4_4_ << 5,
                          (ulonglong)uVar8 << 5);
    uStack_110 = uStack_110 & 0xffff000000000000 | uVar4;
    uStack_118 = CONCAT44(uVar8,(uint)uStack_118);
    uVar7 = (uint)uStack_118;
  }
code_r0x000180669e58:
  puVar5 = (undefined8 *)((ulonglong)uVar7 * 0x20 + (uStack_110 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar1 = (undefined4 *)((uStack_118 & 0xffffffff) * 0x20 + 0x10 + (uStack_110 & 0xffffffffffff));
  *puVar1 = (undefined4)uStack_108;
  puVar1[1] = uStack_108._4_4_;
  puVar1[2] = (undefined4)uStack_100;
  puVar1[3] = uStack_100._4_4_;
  uStack_100 = uStack_100 & 0xffffffffffff;
  uStack_118 = CONCAT44(uStack_118._4_4_,(uint)uStack_118 + 1);
  uStack_170 = 0x4050001807dd648;
  puStack_178 = (undefined *)0x4;
  uVar7 = (uint)uStack_a8;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar11 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar11)))) {
    uVar4 = FUN_180697080(puVar10,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar4;
    uStack_a8 = CONCAT44(uVar11,(uint)uStack_a8);
    uVar7 = (uint)uStack_a8;
  }
  puVar10 = (undefined8 *)((ulonglong)uVar7 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar10 = puStack_178;
  puVar10[1] = uStack_170;
  puVar10 = (undefined8 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar10 = uStack_118;
  puVar10[1] = uStack_110;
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
  cVar2 = FUN_18063b3c0(&uStack_a8,&puStack_e8);
  if (cVar2 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_d8);
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_180 = &UNK_1807e7378;
      uStack_188 = 0x275;
      FUN_18057a4b0(uVar6,4,&UNK_1807cc748,&UNK_1807e7678);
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
    cVar2 = *pcStack_150;
    puVar10 = (undefined8 *)0x0;
    while (cVar2 != '\0') {
      puVar3 = (undefined8 *)((longlong)puVar3 + 1);
      puVar10 = puVar3;
      cVar2 = pcStack_150[(longlong)puVar3];
    }
    FUN_180577de0(&puStack_e8,pcStack_150,puVar10);
    if (param_5 != &puStack_e8) {
      if ((undefined8 *)0xf < param_5[3]) {
        __3_YAXPEAX_Z(*param_5);
      }
      param_5[3] = (undefined8 *)0xf;
      param_5[2] = (undefined8 *)0x0;
      *(undefined1 *)param_5 = 0;
      FUN_180581c90(param_5,&puStack_e8);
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

