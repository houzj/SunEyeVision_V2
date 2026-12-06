
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180670f30(undefined8 param_1,longlong param_2,undefined8 *param_3,undefined8 *param_4,
                  undefined8 *param_5,undefined4 param_6,undefined8 param_7)

{
  longlong *plVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  char cVar5;
  undefined8 *puVar6;
  undefined4 *puVar7;
  ulonglong uVar8;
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
  undefined8 *puStack_178;
  undefined8 uStack_170;
  longlong lStack_168;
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
  lStack_168 = param_2;
  puVar6 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar14 = (undefined8 *)0x0;
  if (puVar6 != (undefined8 *)0x0) {
    *puVar6 = 0;
    puVar6[1] = 0x10000;
    puVar6[2] = 0;
    puVar6[3] = 0;
    puVar6[4] = 0;
    puVar14 = puVar6;
  }
  uStack_98 = 0;
  uStack_90 = 0x3000000000000;
  uStack_100 = 0;
  uStack_f8 = 0x3000000000000;
  puStack_178 = (undefined8 *)&UNK_1807d7650;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_88 = puVar14;
  puStack_80 = puVar14;
  FUN_180697150(&uStack_100,&puStack_178,0xbf8,puVar14);
  uStack_e8 = 0xc05000000000000;
  uStack_f0 = 0x1d;
  puVar7 = (undefined4 *)FUN_1805fdc00(puVar14,0x1e);
  uVar4 = _UNK_1807e7bcc;
  uVar3 = _UNK_1807e7bc8;
  uVar2 = _UNK_1807e7bc4;
  uStack_e8 = uStack_e8 & 0xffff000000000000 | (ulonglong)puVar7;
  *puVar7 = _UNK_1807e7bc0;
  puVar7[1] = uVar2;
  puVar7[2] = uVar3;
  puVar7[3] = uVar4;
  *(undefined8 *)(puVar7 + 4) = _UNK_1807e7bd0;
  puVar7[6] = _UNK_1807e7bd8;
  *(undefined1 *)(puVar7 + 7) = UNK_1807e7bdc;
  *(undefined1 *)((longlong)puVar7 + 0x1d) = 0;
  uStack_170 = 0x4050001807e72b0;
  puStack_178 = (undefined8 *)0xb;
  uVar15 = 0x10;
  uVar12 = (uint)uStack_100;
  if (uStack_100._4_4_ <= (uint)uStack_100) {
    if (uStack_100._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_100._4_4_ + 1 >> 1) + uStack_100._4_4_;
      if (uVar11 <= uStack_100._4_4_) goto code_r0x000180671143;
    }
    uVar8 = FUN_180697080(puVar14,uStack_f8 & 0xffffffffffff,(ulonglong)uStack_100._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_f8 = uStack_f8 & 0xffff000000000000 | uVar8;
    uStack_100 = CONCAT44(uVar11,(uint)uStack_100);
    uVar12 = (uint)uStack_100;
  }
code_r0x000180671143:
  puVar6 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_f8 & 0xffffffffffff));
  *puVar6 = puStack_178;
  puVar6[1] = uStack_170;
  puVar7 = (undefined4 *)((uStack_100 & 0xffffffff) * 0x20 + 0x10 + (uStack_f8 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_f0;
  puVar7[1] = uStack_f0._4_4_;
  puVar7[2] = (undefined4)uStack_e8;
  puVar7[3] = uStack_e8._4_4_;
  uStack_e8 = uStack_e8 & 0xffffffffffff;
  uStack_100 = CONCAT44(uStack_100._4_4_,(uint)uStack_100 + 1);
  puStack_178 = (undefined8 *)&UNK_1807e72c0;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_d8 = (undefined8 *)&UNK_1807e71c4;
  uStack_d0._0_4_ = 4;
  FUN_180696d80(&uStack_100,&puStack_d8,&puStack_178,puVar14);
  puStack_d8 = (undefined8 *)&UNK_1807e7128;
  uStack_d0 = CONCAT44(uStack_d0._4_4_,9);
  FUN_180697150(&uStack_100,&puStack_d8,param_6,puVar14);
  uStack_170 = 0x4050001807d7690;
  puStack_178 = (undefined8 *)0x4;
  uVar12 = (uint)uStack_98;
  if (uStack_98._4_4_ <= (uint)uStack_98) {
    if (uStack_98._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_98._4_4_ + 1 >> 1) + uStack_98._4_4_;
      if (uVar11 <= uStack_98._4_4_) goto code_r0x00018067126e;
    }
    uVar8 = FUN_180697080(puVar14,uStack_90 & 0xffffffffffff,(ulonglong)uStack_98._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_90 = uStack_90 & 0xffff000000000000 | uVar8;
    uStack_98 = CONCAT44(uVar11,(uint)uStack_98);
    uVar12 = (uint)uStack_98;
  }
code_r0x00018067126e:
  puVar6 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_90 & 0xffffffffffff));
  *puVar6 = puStack_178;
  puVar6[1] = uStack_170;
  puVar7 = (undefined4 *)((uStack_98 & 0xffffffff) * 0x20 + 0x10 + (uStack_90 & 0xffffffffffff));
  *puVar7 = (uint)uStack_100;
  puVar7[1] = uStack_100._4_4_;
  puVar7[2] = (undefined4)uStack_f8;
  puVar7[3] = uStack_f8._4_4_;
  uStack_f8 = uStack_f8 & 0xffffffffffff;
  uStack_98 = CONCAT44(uStack_98._4_4_,(uint)uStack_98 + 1);
  uStack_120 = 0;
  uStack_118 = 0x3000000000000;
  uStack_110 = 0;
  uVar8 = param_3[2];
  if (0xf < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  puStack_178 = (undefined8 *)&UNK_1807d45be;
  if (param_3 != (undefined8 *)0x0) {
    puStack_178 = param_3;
  }
  if ((uint)uVar8 < 0xe) {
    uStack_108._0_6_ = (uint6)(byte)(0xd - (char)uVar8) << 0x28;
    uStack_108 = CONCAT26(0x1c05,(int6)uStack_108);
    puVar6 = &uStack_110;
  }
  else {
    uStack_108 = 0xc05000000000000;
    uStack_110 = uVar8 & 0xffffffff;
    puVar6 = (undefined8 *)FUN_1805fdc00(puVar14,(uint)uVar8 + 1);
    uStack_108 = uStack_108 & 0xffff000000000000 | (ulonglong)puVar6;
  }
  func_0x000180746604(puVar6,puStack_178,uVar8 & 0xffffffff);
  *(undefined1 *)((longlong)puVar6 + (uVar8 & 0xffffffff)) = 0;
  uStack_170 = 0x4050001807e7be0;
  puStack_178 = (undefined8 *)0xc;
  uVar12 = (uint)uStack_120;
  if (uStack_120._4_4_ <= (uint)uStack_120) {
    if (uStack_120._4_4_ == 0) {
      uVar11 = 0x10;
    }
    else {
      uVar11 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
      if (uVar11 <= uStack_120._4_4_) goto code_r0x0001806713e7;
    }
    uVar8 = FUN_180697080(puVar14,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar8;
    uStack_120 = CONCAT44(uVar11,(uint)uStack_120);
    uVar12 = (uint)uStack_120;
  }
code_r0x0001806713e7:
  puVar6 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar6 = puStack_178;
  puVar6[1] = uStack_170;
  puVar7 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_110;
  puVar7[1] = uStack_110._4_4_;
  puVar7[2] = (undefined4)uStack_108;
  puVar7[3] = uStack_108._4_4_;
  uVar8 = param_4[2];
  if (0xf < (ulonglong)param_4[3]) {
    param_4 = (undefined8 *)*param_4;
  }
  puStack_178 = (undefined8 *)&UNK_1807d45be;
  if (param_4 != (undefined8 *)0x0) {
    puStack_178 = param_4;
  }
  uVar12 = (uint)uVar8;
  if (uVar12 < 0xe) {
    uStack_108._0_6_ = CONCAT15('\r' - (char)uVar8,(undefined5)uStack_108);
    uStack_108 = CONCAT26(0x1c05,(int6)uStack_108);
    puVar6 = &uStack_110;
    uStack_120._0_4_ = (uint)uStack_120 + 1;
  }
  else {
    uStack_108 = CONCAT26(0xc05,(int6)uStack_108);
    uStack_110 = CONCAT44(uStack_110._4_4_,uVar12);
    uStack_120._0_4_ = (uint)uStack_120 + 1;
    puVar6 = (undefined8 *)FUN_1805fdc00(puVar14,uVar12 + 1);
    uStack_108 = uStack_108 & 0xffff000000000000 | (ulonglong)puVar6;
  }
  func_0x000180746604(puVar6,puStack_178,uVar8 & 0xffffffff);
  *(undefined1 *)((uVar8 & 0xffffffff) + (longlong)puVar6) = 0;
  uStack_170 = 0x4050001807e7bf0;
  puStack_178 = (undefined8 *)0x15;
  if (uStack_120._4_4_ <= (uint)uStack_120) {
    if (uStack_120._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
      if (uVar12 <= uStack_120._4_4_) goto code_r0x00018067153c;
    }
    uVar8 = FUN_180697080(puVar14,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar8;
    uStack_120._4_4_ = uVar12;
  }
code_r0x00018067153c:
  puVar6 = (undefined8 *)((ulonglong)(uint)uStack_120 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar6 = puStack_178;
  puVar6[1] = uStack_170;
  puVar7 = (undefined4 *)((ulonglong)(uint)uStack_120 * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff))
  ;
  *puVar7 = (undefined4)uStack_110;
  puVar7[1] = uStack_110._4_4_;
  puVar7[2] = (undefined4)uStack_108;
  puVar7[3] = uStack_108._4_4_;
  uStack_120._0_4_ = (uint)uStack_120 + 1;
  puVar6 = (undefined8 *)0xffffffffffffffff;
  if (lStack_168 != 0) {
    uVar8 = 0xffffffffffffffff;
    do {
      uVar13 = uVar8;
      uVar8 = uVar13 + 1;
    } while (*(char *)(lStack_168 + uVar8) != '\0');
    if ((uint)uVar8 < 0xe) {
      uStack_108._0_6_ = CONCAT15('\r' - (char)uVar8,(undefined5)uStack_108);
      uStack_108 = CONCAT26(0x1c05,(int6)uStack_108);
      puVar9 = &uStack_110;
    }
    else {
      uStack_108 = CONCAT26(0xc05,(int6)uStack_108);
      uStack_110 = CONCAT44(uStack_110._4_4_,(uint)uVar8);
      puVar9 = (undefined8 *)FUN_1805fdc00(puVar14,(int)uVar13 + 2);
      uStack_108 = uStack_108 & 0xffff000000000000 | (ulonglong)puVar9;
    }
    func_0x000180746604(puVar9,lStack_168,uVar8 & 0xffffffff);
    *(undefined1 *)((uVar8 & 0xffffffff) + (longlong)puVar9) = 0;
    uStack_170 = 0x4050001807e7c08;
    puStack_178 = (undefined8 *)0x18;
    if ((uStack_120._4_4_ <= (uint)uStack_120) &&
       ((uStack_120._4_4_ == 0 ||
        (uVar15 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_, uStack_120._4_4_ < uVar15)))) {
      uVar8 = FUN_180697080(puVar14,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                            (ulonglong)uVar15 << 5);
      uStack_118 = uStack_118 & 0xffff000000000000 | uVar8;
      uStack_120._4_4_ = uVar15;
    }
    puVar9 = (undefined8 *)((ulonglong)(uint)uStack_120 * 0x20 + (uStack_118 & 0xffffffffffff));
    *puVar9 = puStack_178;
    puVar9[1] = uStack_170;
    puVar7 = (undefined4 *)
             ((ulonglong)(uint)uStack_120 * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff));
    *puVar7 = (undefined4)uStack_110;
    puVar7[1] = uStack_110._4_4_;
    puVar7[2] = (undefined4)uStack_108;
    puVar7[3] = uStack_108._4_4_;
    uStack_120._0_4_ = (uint)uStack_120 + 1;
  }
  uStack_108 = uStack_108 & 0xffffffffffff;
  plVar1 = param_5 + 2;
  if (*plVar1 != 0) {
    if (0xf < (ulonglong)param_5[3]) {
      param_5 = (undefined8 *)*param_5;
    }
    puStack_d8 = (undefined8 *)&UNK_1807d45be;
    if (param_5 != (undefined8 *)0x0) {
      puStack_d8 = param_5;
    }
    uStack_d0 = CONCAT44(uStack_d0._4_4_,(int)*plVar1);
    FUN_1805fdb70(&uStack_110,&puStack_d8,puVar14);
    uStack_170 = 0x4050001807e7b60;
    puStack_178 = (undefined8 *)0xf;
    FUN_180696fb0(&uStack_120,&puStack_178,&uStack_110,puVar14);
  }
  uStack_170 = 0x4050001807dd648;
  puStack_178 = (undefined8 *)0x4;
  FUN_180696fb0(&uStack_98,&puStack_178,&uStack_120,puVar14);
  uStack_160 = 0;
  uStack_158 = 0;
  pcStack_150 = (char *)0x0;
  puStack_148 = (undefined1 *)0x0;
  lStack_140 = 0;
  uStack_138 = 0x100;
  puStack_d8 = &uStack_160;
  uStack_d0 = 0;
  uStack_c8 = 0;
  uStack_c0 = 0;
  uStack_b8 = 0;
  uStack_b0 = 0;
  uStack_a8 = 0x200;
  uStack_a0 = 0x144;
  uStack_9c = 0;
  cVar5 = FUN_18063b3c0(&uStack_98,&puStack_d8);
  if (cVar5 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_c8);
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar10 = FUN_18057a310();
      puStack_180 = &UNK_1807e7378;
      uStack_188 = 0x42c;
      FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807e7b70);
    }
  }
  else {
    free(uStack_c0);
    __3_YAXPEAX_Z(uStack_c8);
    if (lStack_140 - (longlong)puStack_148 < 1) {
      FUN_1805fbdb0(&uStack_160,1);
    }
    *puStack_148 = 0;
    uStack_c0 = 0xf;
    uStack_c8 = 0;
    puStack_d8 = (undefined8 *)((ulonglong)puStack_d8 & 0xffffffffffffff00);
    cVar5 = *pcStack_150;
    puVar14 = (undefined8 *)0x0;
    while (cVar5 != '\0') {
      puVar6 = (undefined8 *)((longlong)puVar6 + 1);
      puVar14 = puVar6;
      cVar5 = pcStack_150[(longlong)puVar6];
    }
    FUN_180577de0(&puStack_d8,pcStack_150,puVar14);
    FUN_1805814e0(uStack_130,&puStack_d8);
    if (0xf < uStack_c0) {
      __3_YAXPEAX_Z(puStack_d8);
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

