
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180691570(undefined8 param_1,undefined8 param_2,undefined *param_3,undefined4 param_4,
                  undefined8 **param_5)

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
  undefined1 auStack_198 [32];
  undefined4 uStack_178;
  undefined *puStack_170;
  undefined *puStack_168;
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
  undefined8 uStack_110;
  ulonglong uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  undefined8 uStack_e8;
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
  
  uStack_128 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_198;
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
  uStack_120 = 0;
  uStack_118 = 0x3000000000000;
  puStack_168 = &UNK_1807d7650;
  uStack_160 = CONCAT44(uStack_160._4_4_,7);
  puStack_88 = puVar13;
  puStack_80 = puVar13;
  FUN_180697150(&uStack_120,&puStack_168,0xc24,puVar13);
  uStack_e8 = 0xc05000000000000;
  uStack_f0 = 0x15;
  puVar6 = (undefined4 *)FUN_1805fdc00(puVar13,0x16);
  uVar3 = _UNK_1807e9474;
  uVar2 = _UNK_1807e9470;
  uVar1 = _UNK_1807e946c;
  uStack_e8 = uStack_e8 & 0xffff000000000000 | (ulonglong)puVar6;
  *puVar6 = _UNK_1807e9468;
  puVar6[1] = uVar1;
  puVar6[2] = uVar2;
  puVar6[3] = uVar3;
  puVar6[4] = _UNK_1807e9478;
  *(undefined1 *)(puVar6 + 5) = UNK_1807e947c;
  *(undefined1 *)((longlong)puVar6 + 0x15) = 0;
  uStack_160 = 0x4050001807e72b0;
  puStack_168 = (undefined *)0xb;
  uVar14 = 0x10;
  uVar10 = (uint)uStack_120;
  if (uStack_120._4_4_ <= (uint)uStack_120) {
    if (uStack_120._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
      if (uVar11 <= uStack_120._4_4_) goto code_r0x00018069177d;
    }
    uVar7 = FUN_180697080(puVar13,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar7;
    uStack_120 = CONCAT44(uVar11,(uint)uStack_120);
    uVar10 = (uint)uStack_120;
  }
code_r0x00018069177d:
  puVar5 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar5 = puStack_168;
  puVar5[1] = uStack_160;
  puVar6 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_f0;
  puVar6[1] = uStack_f0._4_4_;
  puVar6[2] = (undefined4)uStack_e8;
  puVar6[3] = uStack_e8._4_4_;
  uStack_e8 = uStack_e8 & 0xffffffffffff;
  uStack_120 = CONCAT44(uStack_120._4_4_,(uint)uStack_120 + 1);
  puStack_168 = &UNK_1807e72c0;
  uStack_160 = CONCAT44(uStack_160._4_4_,7);
  puStack_d8 = (undefined8 *)&UNK_1807e71c4;
  uStack_d0._0_4_ = 4;
  FUN_180696d80(&uStack_120,&puStack_d8,&puStack_168,puVar13);
  puStack_d8 = (undefined8 *)&UNK_1807e7128;
  uStack_d0 = CONCAT44(uStack_d0._4_4_,9);
  FUN_180697150(&uStack_120,&puStack_d8,param_4,puVar13);
  uStack_160 = 0x4050001807d7690;
  puStack_168 = (undefined *)0x4;
  uVar10 = (uint)uStack_98;
  if (uStack_98._4_4_ <= (uint)uStack_98) {
    if (uStack_98._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_98._4_4_ + 1 >> 1) + uStack_98._4_4_;
      if (uVar11 <= uStack_98._4_4_) goto code_r0x0001806918b2;
    }
    uVar7 = FUN_180697080(puVar13,uStack_90 & 0xffffffffffff,(ulonglong)uStack_98._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_90 = uStack_90 & 0xffff000000000000 | uVar7;
    uStack_98 = CONCAT44(uVar11,(uint)uStack_98);
    uVar10 = (uint)uStack_98;
  }
code_r0x0001806918b2:
  puVar5 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_90 & 0xffffffffffff));
  *puVar5 = puStack_168;
  puVar5[1] = uStack_160;
  puVar6 = (undefined4 *)((uStack_98 & 0xffffffff) * 0x20 + 0x10 + (uStack_90 & 0xffffffffffff));
  *puVar6 = (uint)uStack_120;
  puVar6[1] = uStack_120._4_4_;
  puVar6[2] = (undefined4)uStack_118;
  puVar6[3] = uStack_118._4_4_;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_98 = CONCAT44(uStack_98._4_4_,(uint)uStack_98 + 1);
  uStack_110 = 0;
  uStack_108 = 0x3000000000000;
  puStack_d8 = (undefined8 *)&UNK_1807e9480;
  uStack_d0 = CONCAT44(uStack_d0._4_4_,0x13);
  FUN_180697150(&uStack_110,&puStack_d8,0xc22,puVar13);
  uStack_100 = 0;
  puVar5 = (undefined8 *)0xffffffffffffffff;
  uVar7 = 0xffffffffffffffff;
  do {
    uVar12 = uVar7;
    uVar7 = uVar12 + 1;
  } while (param_3[uVar7] != '\0');
  puStack_168 = &UNK_1807d45be;
  if (param_3 != (undefined *)0x0) {
    puStack_168 = param_3;
  }
  if ((uint)uVar7 < 0xe) {
    uStack_f8 = CONCAT26(0x1c05,(uint6)(byte)(0xd - (char)uVar7) << 0x28);
    puVar8 = &uStack_100;
  }
  else {
    uStack_f8 = 0xc05000000000000;
    uStack_100 = uVar7 & 0xffffffff;
    puVar8 = (undefined8 *)FUN_1805fdc00(puVar13,(int)uVar12 + 2);
    uStack_f8 = uStack_f8 & 0xffff000000000000 | (ulonglong)puVar8;
  }
  func_0x000180746604(puVar8,puStack_168,uVar7 & 0xffffffff);
  *(undefined1 *)((longlong)puVar8 + (uVar7 & 0xffffffff)) = 0;
  uStack_160 = 0x4050001807dd7d0;
  puStack_168 = (undefined *)0x10;
  uVar10 = (uint)uStack_110;
  if (uStack_110._4_4_ <= (uint)uStack_110) {
    if (uStack_110._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_110._4_4_ + 1 >> 1) + uStack_110._4_4_;
      if (uVar11 <= uStack_110._4_4_) goto code_r0x000180691a53;
    }
    uVar7 = FUN_180697080(puVar13,uStack_108 & 0xffffffffffff,(ulonglong)uStack_110._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_108 = uStack_108 & 0xffff000000000000 | uVar7;
    uStack_110 = CONCAT44(uVar11,(uint)uStack_110);
    uVar10 = (uint)uStack_110;
  }
code_r0x000180691a53:
  puVar8 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_108 & 0xffffffffffff));
  *puVar8 = puStack_168;
  puVar8[1] = uStack_160;
  puVar6 = (undefined4 *)((uStack_110 & 0xffffffff) * 0x20 + 0x10 + (uStack_108 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_100;
  puVar6[1] = uStack_100._4_4_;
  puVar6[2] = (undefined4)uStack_f8;
  puVar6[3] = uStack_f8._4_4_;
  uStack_f8 = uStack_f8 & 0xffffffffffff;
  uStack_110 = CONCAT44(uStack_110._4_4_,(uint)uStack_110 + 1);
  uStack_160 = 0x4050001807dd648;
  puStack_168 = (undefined *)0x4;
  uVar10 = (uint)uStack_98;
  if ((uStack_98._4_4_ <= (uint)uStack_98) &&
     ((uStack_98._4_4_ == 0 ||
      (uVar14 = (uStack_98._4_4_ + 1 >> 1) + uStack_98._4_4_, uStack_98._4_4_ < uVar14)))) {
    uVar7 = FUN_180697080(puVar13,uStack_90 & 0xffffffffffff,(ulonglong)uStack_98._4_4_ << 5,
                          (ulonglong)uVar14 << 5);
    uStack_90 = uStack_90 & 0xffff000000000000 | uVar7;
    uStack_98 = CONCAT44(uVar14,(uint)uStack_98);
    uVar10 = (uint)uStack_98;
  }
  puVar13 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_90 & 0xffffffffffff));
  *puVar13 = puStack_168;
  puVar13[1] = uStack_160;
  puVar13 = (undefined8 *)((uStack_98 & 0xffffffff) * 0x20 + 0x10 + (uStack_90 & 0xffffffffffff));
  *puVar13 = uStack_110;
  puVar13[1] = uStack_108;
  uStack_108 = uStack_108 & 0xffffffffffff;
  uStack_98 = CONCAT44(uStack_98._4_4_,(uint)uStack_98 + 1);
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
      puStack_170 = &UNK_1807e7378;
      uStack_178 = 0xedb;
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e9498);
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
    cVar4 = *pcStack_148;
    puVar13 = (undefined8 *)0x0;
    while (cVar4 != '\0') {
      puVar5 = (undefined8 *)((longlong)puVar5 + 1);
      puVar13 = puVar5;
      cVar4 = pcStack_148[(longlong)puVar5];
    }
    FUN_180577de0(&puStack_d8,pcStack_148,puVar13);
    if (param_5 != &puStack_d8) {
      if ((undefined8 *)0xf < param_5[3]) {
        __3_YAXPEAX_Z(*param_5);
      }
      param_5[3] = (undefined8 *)0xf;
      param_5[2] = (undefined8 *)0x0;
      *(undefined1 *)param_5 = 0;
      FUN_180581c90(param_5,&puStack_d8);
    }
    if (0xf < uStack_c0) {
      __3_YAXPEAX_Z(puStack_d8);
    }
  }
  free(pcStack_148);
  __3_YAXPEAX_Z(uStack_150);
  FUN_1805fb620(&uStack_98);
  free(uStack_68);
  __3_YAXPEAX_Z(uStack_70);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_198);
  return;
}

