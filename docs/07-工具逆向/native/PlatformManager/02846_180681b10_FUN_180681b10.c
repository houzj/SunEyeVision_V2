
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180681b10(undefined8 param_1,undefined8 *param_2,undefined4 param_3,undefined8 **param_4)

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
  undefined8 uStack_168;
  undefined8 uStack_160;
  char *pcStack_158;
  undefined1 *puStack_150;
  longlong lStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  ulonglong uStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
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
  
  uStack_138 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  uStack_e8 = 0;
  puVar13 = (undefined8 *)0x0;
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
  uStack_e8 = 0;
  uStack_e0 = 0x3000000000000;
  uStack_130 = 0;
  uStack_128 = 0x3000000000000;
  puStack_178 = &UNK_1807d7650;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_d8 = puVar12;
  puStack_d0 = puVar12;
  FUN_180697150(&uStack_130,&puStack_178,0xbfa,puVar12);
  uStack_f8 = 0xc05000000000000;
  uStack_100 = 0x23;
  puVar6 = (undefined4 *)FUN_1805fdc00(puVar12,0x24);
  uVar3 = _UNK_1807e8844;
  uVar2 = _UNK_1807e8840;
  uVar1 = _UNK_1807e883c;
  uStack_f8 = uStack_f8 & 0xffff000000000000 | (ulonglong)puVar6;
  *puVar6 = _UNK_1807e8838;
  puVar6[1] = uVar1;
  puVar6[2] = uVar2;
  puVar6[3] = uVar3;
  uVar3 = _UNK_1807e8854;
  uVar2 = _UNK_1807e8850;
  uVar1 = _UNK_1807e884c;
  puVar6[4] = _UNK_1807e8848;
  puVar6[5] = uVar1;
  puVar6[6] = uVar2;
  puVar6[7] = uVar3;
  *(undefined2 *)(puVar6 + 8) = _UNK_1807e8858;
  *(undefined1 *)((longlong)puVar6 + 0x22) = UNK_1807e885a;
  *(undefined1 *)((longlong)puVar6 + 0x23) = 0;
  uStack_170 = 0x4050001807e72b0;
  puStack_178 = (undefined *)0xb;
  uVar14 = 0x10;
  uVar10 = (uint)uStack_130;
  if (uStack_130._4_4_ <= (uint)uStack_130) {
    if (uStack_130._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_130._4_4_ + 1 >> 1) + uStack_130._4_4_;
      if (uVar11 <= uStack_130._4_4_) goto code_r0x000180681d22;
    }
    uVar7 = FUN_180697080(puVar12,uStack_128 & 0xffffffffffff,(ulonglong)uStack_130._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_128 = uStack_128 & 0xffff000000000000 | uVar7;
    uStack_130 = CONCAT44(uVar11,(uint)uStack_130);
    uVar10 = (uint)uStack_130;
  }
code_r0x000180681d22:
  puVar5 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_128 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar6 = (undefined4 *)((uStack_130 & 0xffffffff) * 0x20 + 0x10 + (uStack_128 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_100;
  puVar6[1] = uStack_100._4_4_;
  puVar6[2] = (undefined4)uStack_f8;
  puVar6[3] = uStack_f8._4_4_;
  uStack_f8 = uStack_f8 & 0xffffffffffff;
  uStack_130 = CONCAT44(uStack_130._4_4_,(uint)uStack_130 + 1);
  puStack_178 = &UNK_1807e72c0;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_88 = (undefined8 *)&UNK_1807e71c4;
  uStack_80._0_4_ = 4;
  FUN_180696d80(&uStack_130,&puStack_88,&puStack_178,puVar12);
  puStack_88 = (undefined8 *)&UNK_1807e7128;
  uStack_80 = CONCAT44(uStack_80._4_4_,9);
  FUN_180697150(&uStack_130,&puStack_88,param_3,puVar12);
  uStack_170 = 0x4050001807d7690;
  puStack_178 = (undefined *)0x4;
  uVar10 = (uint)uStack_e8;
  if (uStack_e8._4_4_ <= (uint)uStack_e8) {
    if (uStack_e8._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_e8._4_4_ + 1 >> 1) + uStack_e8._4_4_;
      if (uVar11 <= uStack_e8._4_4_) goto code_r0x000180681e57;
    }
    uVar7 = FUN_180697080(puVar12,uStack_e0 & 0xffffffffffff,(ulonglong)uStack_e8._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_e0 = uStack_e0 & 0xffff000000000000 | uVar7;
    uStack_e8 = CONCAT44(uVar11,(uint)uStack_e8);
    uVar10 = (uint)uStack_e8;
  }
code_r0x000180681e57:
  puVar5 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_e0 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar6 = (undefined4 *)((uStack_e8 & 0xffffffff) * 0x20 + 0x10 + (uStack_e0 & 0xffffffffffff));
  *puVar6 = (uint)uStack_130;
  puVar6[1] = uStack_130._4_4_;
  puVar6[2] = (undefined4)uStack_128;
  puVar6[3] = uStack_128._4_4_;
  uStack_128 = uStack_128 & 0xffffffffffff;
  uStack_e8 = CONCAT44(uStack_e8._4_4_,(uint)uStack_e8 + 1);
  uStack_120 = 0;
  uStack_118 = 0x3000000000000;
  uStack_110 = 0;
  uVar7 = param_2[2];
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  puVar5 = (undefined8 *)&UNK_1807d45be;
  if (param_2 != (undefined8 *)0x0) {
    puVar5 = param_2;
  }
  if ((uint)uVar7 < 0xe) {
    uStack_108 = CONCAT26(0x1c05,(uint6)(byte)(0xd - (char)uVar7) << 0x28);
    puVar8 = &uStack_110;
  }
  else {
    uStack_108 = 0xc05000000000000;
    uStack_110 = uVar7 & 0xffffffff;
    puVar8 = (undefined8 *)FUN_1805fdc00(puVar12,(uint)uVar7 + 1);
    uStack_108 = uStack_108 & 0xffff000000000000 | (ulonglong)puVar8;
  }
  func_0x000180746604(puVar8,puVar5);
  *(undefined1 *)((longlong)puVar8 + (uVar7 & 0xffffffff)) = 0;
  uStack_170 = 0x4050001807e7c08;
  puStack_178 = (undefined *)0x18;
  uVar10 = (uint)uStack_120;
  if (uStack_120._4_4_ <= (uint)uStack_120) {
    if (uStack_120._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
      if (uVar11 <= uStack_120._4_4_) goto code_r0x000180681fcc;
    }
    uVar7 = FUN_180697080(puVar12,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar7;
    uStack_120 = CONCAT44(uVar11,(uint)uStack_120);
    uVar10 = (uint)uStack_120;
  }
code_r0x000180681fcc:
  puVar5 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar6 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_110;
  puVar6[1] = uStack_110._4_4_;
  puVar6[2] = (undefined4)uStack_108;
  puVar6[3] = uStack_108._4_4_;
  uStack_108 = uStack_108 & 0xffffffffffff;
  uStack_120 = CONCAT44(uStack_120._4_4_,(uint)uStack_120 + 1);
  uStack_170 = 0x4050001807dd648;
  puStack_178 = (undefined *)0x4;
  uVar10 = (uint)uStack_e8;
  if ((uStack_e8._4_4_ <= (uint)uStack_e8) &&
     ((uStack_e8._4_4_ == 0 ||
      (uVar14 = (uStack_e8._4_4_ + 1 >> 1) + uStack_e8._4_4_, uStack_e8._4_4_ < uVar14)))) {
    uVar7 = FUN_180697080(puVar12,uStack_e0 & 0xffffffffffff,(ulonglong)uStack_e8._4_4_ << 5,
                          (ulonglong)uVar14 << 5);
    uStack_e0 = uStack_e0 & 0xffff000000000000 | uVar7;
    uStack_e8 = CONCAT44(uVar14,(uint)uStack_e8);
    uVar10 = (uint)uStack_e8;
  }
  puVar12 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_e0 & 0xffffffffffff));
  *puVar12 = puStack_178;
  puVar12[1] = uStack_170;
  puVar12 = (undefined8 *)((uStack_e8 & 0xffffffff) * 0x20 + 0x10 + (uStack_e0 & 0xffffffffffff));
  *puVar12 = uStack_120;
  puVar12[1] = uStack_118;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_e8 = CONCAT44(uStack_e8._4_4_,(uint)uStack_e8 + 1);
  uStack_168 = 0;
  uStack_160 = 0;
  pcStack_158 = (char *)0x0;
  puStack_150 = (undefined1 *)0x0;
  lStack_148 = 0;
  uStack_140 = 0x100;
  puStack_88 = &uStack_168;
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
      puStack_180 = &UNK_1807e7378;
      uStack_188 = 0xa5d;
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e8860);
    }
  }
  else {
    free(uStack_70);
    __3_YAXPEAX_Z(uStack_78);
    if (lStack_148 - (longlong)puStack_150 < 1) {
      FUN_1805fbdb0(&uStack_168,1);
    }
    *puStack_150 = 0;
    uStack_70 = 0xf;
    uStack_78 = 0;
    puStack_88 = (undefined8 *)((ulonglong)puStack_88 & 0xffffffffffffff00);
    if (*pcStack_158 != '\0') {
      puVar13 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar13 = (undefined8 *)((longlong)puVar13 + 1);
      } while (pcStack_158[(longlong)puVar13] != '\0');
    }
    FUN_180577de0(&puStack_88,pcStack_158,puVar13);
    if (param_4 != &puStack_88) {
      if ((undefined8 *)0xf < param_4[3]) {
        __3_YAXPEAX_Z(*param_4);
      }
      param_4[3] = (undefined8 *)0xf;
      param_4[2] = (undefined8 *)0x0;
      *(undefined1 *)param_4 = 0;
      FUN_180581c90(param_4,&puStack_88);
    }
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(puStack_88);
    }
  }
  free(pcStack_158);
  __3_YAXPEAX_Z(uStack_160);
  FUN_1805fb620(&uStack_e8);
  free(uStack_b8);
  __3_YAXPEAX_Z(uStack_c0);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1a8);
  return;
}

