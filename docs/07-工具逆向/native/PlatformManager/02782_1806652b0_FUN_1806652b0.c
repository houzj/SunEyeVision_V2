
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806652b0(undefined8 param_1,undefined4 param_2,undefined4 param_3,undefined *param_4,
                  int param_5,int param_6,undefined8 **param_7)

{
  ulonglong *puVar1;
  undefined4 *puVar2;
  char cVar3;
  uint uVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  undefined8 *puVar7;
  undefined8 uVar8;
  uint uVar9;
  uint uVar10;
  ulonglong uVar11;
  undefined8 *puVar12;
  undefined1 auStack_1a8 [32];
  undefined4 uStack_188;
  undefined *puStack_180;
  undefined *puStack_178;
  ulonglong uStack_170;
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
  
  uStack_138 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  puStack_178 = (undefined *)CONCAT44(puStack_178._4_4_,param_3);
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
  puVar12 = (undefined8 *)0x0;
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
  uStack_110 = 0;
  uStack_108 = 0x3000000000000;
  uStack_130 = &UNK_1807d7650;
  uStack_128 = CONCAT44(uStack_128._4_4_,7);
  puStack_98 = puVar12;
  puStack_90 = puVar12;
  FUN_180697150(&uStack_110,&uStack_130,0xbba,puVar12);
  uStack_b0 = 0xc05000000000000;
  uStack_b8 = 0xf;
  uVar4 = 0x10;
  uVar10 = 0x10;
  puVar5 = (undefined8 *)FUN_1805fdc00(puVar12,0x10);
  uStack_b0 = uStack_b0 & 0xffff000000000000 | (ulonglong)puVar5;
  *puVar5 = _UNK_1807e74a0;
  *(undefined4 *)(puVar5 + 1) = _UNK_1807e74a8;
  *(undefined2 *)((longlong)puVar5 + 0xc) = _UNK_1807e74ac;
  *(undefined1 *)((longlong)puVar5 + 0xe) = UNK_1807e74ae;
  *(undefined1 *)((longlong)puVar5 + 0xf) = 0;
  uStack_128 = 0x4050001807e72b0;
  uStack_130 = (undefined *)0xb;
  uVar9 = (uint)uStack_110;
  if ((uStack_110._4_4_ <= (uint)uStack_110) &&
     ((uStack_110._4_4_ == 0 ||
      (uVar10 = (uStack_110._4_4_ + 1 >> 1) + uStack_110._4_4_, uStack_110._4_4_ < uVar10)))) {
    uVar6 = FUN_180697080(puVar12,uStack_108 & 0xffffffffffff,(ulonglong)uStack_110._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_108 = uStack_108 & 0xffff000000000000 | uVar6;
    uStack_110 = CONCAT44(uVar10,(uint)uStack_110);
    uVar9 = (uint)uStack_110;
  }
  puVar5 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_108 & 0xffffffffffff));
  *puVar5 = uStack_130;
  puVar5[1] = uStack_128;
  puVar2 = (undefined4 *)((uStack_110 & 0xffffffff) * 0x20 + 0x10 + (uStack_108 & 0xffffffffffff));
  *puVar2 = (undefined4)uStack_b8;
  puVar2[1] = uStack_b8._4_4_;
  puVar2[2] = (undefined4)uStack_b0;
  puVar2[3] = uStack_b0._4_4_;
  uStack_b0 = uStack_b0 & 0xffffffffffff;
  uStack_110 = CONCAT44(uStack_110._4_4_,(uint)uStack_110 + 1);
  uStack_130 = &UNK_1807e72c0;
  uStack_128 = CONCAT44(uStack_128._4_4_,7);
  puStack_f8 = (undefined8 *)&UNK_1807e71c4;
  uStack_f0._0_4_ = 4;
  FUN_180696d80(&uStack_110,&puStack_f8,&uStack_130,puVar12);
  puStack_f8 = (undefined8 *)&UNK_1807e7128;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,9);
  FUN_180697150(&uStack_110,&puStack_f8,param_2,puVar12);
  uStack_128 = 0x4050001807d7690;
  uStack_130 = (undefined *)0x4;
  uVar9 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar10 <= uStack_a8._4_4_) goto code_r0x0001806655e9;
    }
    uVar6 = FUN_180697080(puVar12,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar6;
    uStack_a8 = CONCAT44(uVar10,(uint)uStack_a8);
    uVar9 = (uint)uStack_a8;
  }
code_r0x0001806655e9:
  puVar5 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar5 = uStack_130;
  puVar5[1] = uStack_128;
  puVar2 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar2 = (uint)uStack_110;
  puVar2[1] = uStack_110._4_4_;
  puVar2[2] = (undefined4)uStack_108;
  puVar2[3] = uStack_108._4_4_;
  uStack_108 = uStack_108 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_120 = 0;
  uStack_118 = 0x3000000000000;
  puStack_f8 = (undefined8 *)&UNK_1807e70e8;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,0xb);
  FUN_180697150(&uStack_120,&puStack_f8,(ulonglong)puStack_178 & 0xffffffff,puVar12);
  puVar5 = (undefined8 *)0xffffffffffffffff;
  if (param_5 < 1) goto code_r0x0001806657d4;
  uStack_130 = (undefined *)0x0;
  uVar6 = 0xffffffffffffffff;
  do {
    uVar11 = uVar6;
    uVar6 = uVar11 + 1;
  } while (param_4[uVar6] != '\0');
  puStack_178 = &UNK_1807d45be;
  if (param_4 != (undefined *)0x0) {
    puStack_178 = param_4;
  }
  if ((uint)uVar6 < 0xe) {
    uStack_128 = CONCAT26(0x1c05,(uint6)(byte)(0xd - (char)uVar6) << 0x28);
    puVar7 = &uStack_130;
  }
  else {
    uStack_128 = 0xc05000000000000;
    uStack_130 = (undefined *)(uVar6 & 0xffffffff);
    puVar7 = (undefined8 *)FUN_1805fdc00(puVar12,(int)uVar11 + 2);
    uStack_128 = uStack_128 & 0xffff000000000000 | (ulonglong)puVar7;
  }
  func_0x000180746604(puVar7,puStack_178,uVar6 & 0xffffffff);
  *(undefined1 *)((longlong)puVar7 + (uVar6 & 0xffffffff)) = 0;
  uStack_170 = 0x4050001807e72f0;
  puStack_178 = (undefined *)0xd;
  uVar9 = (uint)uStack_120;
  if (uStack_120._4_4_ <= (uint)uStack_120) {
    if (uStack_120._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
      if (uVar10 <= uStack_120._4_4_) goto code_r0x000180665798;
    }
    uVar6 = FUN_180697080(puVar12,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar6;
    uStack_120 = CONCAT44(uVar10,(uint)uStack_120);
    uVar9 = (uint)uStack_120;
  }
code_r0x000180665798:
  puVar1 = (ulonglong *)((ulonglong)uVar9 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar1 = (ulonglong)puStack_178;
  puVar1[1] = uStack_170;
  puVar2 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff));
  *puVar2 = (undefined4)uStack_130;
  puVar2[1] = uStack_130._4_4_;
  puVar2[2] = (undefined4)uStack_128;
  puVar2[3] = uStack_128._4_4_;
  uStack_120 = CONCAT44(uStack_120._4_4_,(uint)uStack_120 + 1);
code_r0x0001806657d4:
  uStack_128 = CONCAT44(uStack_128._4_4_,0xe);
  if (param_6 == 0) {
    puStack_f8 = (undefined8 *)&UNK_1807c90a0;
    uStack_f0 = CONCAT44(uStack_f0._4_4_,5);
  }
  else {
    puStack_f8 = (undefined8 *)&UNK_1807c90a8;
    uStack_f0 = CONCAT44(uStack_f0._4_4_,4);
  }
  uStack_130 = &UNK_1807e7300;
  FUN_180696d80(&uStack_120,&uStack_130,&puStack_f8,puVar12);
  uStack_128 = 0x4050001807dd648;
  uStack_130 = (undefined *)0x4;
  uVar9 = (uint)uStack_a8;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar4 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar4)))) {
    uVar6 = FUN_180697080(puVar12,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar4 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar6;
    uStack_a8 = CONCAT44(uVar4,(uint)uStack_a8);
    uVar9 = (uint)uStack_a8;
  }
  puVar12 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar12 = uStack_130;
  puVar12[1] = uStack_128;
  puVar1 = (ulonglong *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = uStack_120;
  puVar1[1] = uStack_118;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_168 = 0;
  uStack_160 = 0;
  pcStack_158 = (char *)0x0;
  puStack_150 = (undefined1 *)0x0;
  lStack_148 = 0;
  uStack_140 = 0x100;
  puStack_f8 = &uStack_168;
  uStack_f0 = 0;
  uStack_e8 = 0;
  uStack_e0 = 0;
  uStack_d8 = 0;
  uStack_d0 = 0;
  uStack_c8 = 0x200;
  uStack_c0 = 0x144;
  uStack_bc = 0;
  cVar3 = FUN_18063b3c0(&uStack_a8,&puStack_f8);
  if (cVar3 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_e8);
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_180 = &UNK_1807e7378;
      uStack_188 = 0x175;
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e74b0);
    }
  }
  else {
    free(uStack_e0);
    __3_YAXPEAX_Z(uStack_e8);
    if (lStack_148 - (longlong)puStack_150 < 1) {
      FUN_1805fbdb0(&uStack_168,1);
    }
    *puStack_150 = 0;
    uStack_e0 = 0xf;
    uStack_e8 = 0;
    puStack_f8 = (undefined8 *)((ulonglong)puStack_f8 & 0xffffffffffffff00);
    cVar3 = *pcStack_158;
    puVar12 = (undefined8 *)0x0;
    while (cVar3 != '\0') {
      puVar5 = (undefined8 *)((longlong)puVar5 + 1);
      puVar12 = puVar5;
      cVar3 = pcStack_158[(longlong)puVar5];
    }
    FUN_180577de0(&puStack_f8,pcStack_158,puVar12);
    if (param_7 != &puStack_f8) {
      if ((undefined8 *)0xf < param_7[3]) {
        __3_YAXPEAX_Z(*param_7);
      }
      param_7[3] = (undefined8 *)0xf;
      param_7[2] = (undefined8 *)0x0;
      *(undefined1 *)param_7 = 0;
      FUN_180581c90(param_7,&puStack_f8);
    }
    if (0xf < uStack_e0) {
      __3_YAXPEAX_Z(puStack_f8);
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

