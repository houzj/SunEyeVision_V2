
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18068e2e0(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined8 *param_4,
                  undefined8 *param_5,longlong *param_6,longlong *param_7,undefined4 param_8,
                  undefined8 param_9)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 *puVar6;
  undefined4 *puVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  undefined8 uVar10;
  longlong *plVar11;
  uint uVar12;
  uint uVar13;
  longlong *plVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  undefined1 auStack_1e8 [32];
  undefined4 uStack_1c8;
  undefined *puStack_1c0;
  undefined8 uStack_1b8;
  ulonglong uStack_1b0;
  undefined8 uStack_1a8;
  longlong *plStack_1a0;
  undefined4 uStack_198;
  longlong lStack_190;
  undefined8 uStack_188;
  char *pcStack_180;
  undefined1 *puStack_178;
  longlong lStack_170;
  undefined8 uStack_168;
  undefined *puStack_160;
  undefined4 uStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  ulonglong uStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  ulonglong uStack_120;
  undefined *puStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  longlong *plStack_d8;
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
  
  uStack_150 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_1e8;
  uStack_1a8 = param_9;
  uStack_98 = 0;
  puVar16 = (undefined8 *)0x0;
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
  puVar6 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar15 = puVar16;
  if (puVar6 != (undefined8 *)0x0) {
    *puVar6 = 0;
    puVar6[1] = 0x10000;
    puVar6[2] = 0;
    puVar6[3] = 0;
    puVar6[4] = 0;
    puVar15 = puVar6;
  }
  uStack_98 = 0;
  uStack_90 = 0x3000000000000;
  uStack_108 = 0;
  uStack_100 = 0x3000000000000;
  puStack_118 = &UNK_1807d7650;
  uStack_110 = CONCAT44(uStack_110._4_4_,7);
  puStack_88 = puVar15;
  puStack_80 = puVar15;
  FUN_180697150(&uStack_108,&puStack_118,0xc17,puVar15);
  uStack_e0 = 0xc05000000000000;
  uStack_e8 = 0x15;
  puVar7 = (undefined4 *)FUN_1805fdc00(puVar15,0x16);
  uVar3 = _UNK_1807e91bc;
  uVar2 = _UNK_1807e91b8;
  uVar1 = _UNK_1807e91b4;
  uStack_e0 = uStack_e0 & 0xffff000000000000 | (ulonglong)puVar7;
  *puVar7 = _UNK_1807e91b0;
  puVar7[1] = uVar1;
  puVar7[2] = uVar2;
  puVar7[3] = uVar3;
  puVar7[4] = _UNK_1807e91c0;
  *(undefined1 *)(puVar7 + 5) = UNK_1807e91c4;
  *(undefined1 *)((longlong)puVar7 + 0x15) = 0;
  uStack_1b0 = 0x4050001807e72b0;
  uStack_1b8 = 0xb;
  uVar13 = (uint)uStack_108;
  if (uStack_108._4_4_ <= (uint)uStack_108) {
    if (uStack_108._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_108._4_4_ + 1 >> 1) + uStack_108._4_4_;
      if (uVar12 <= uStack_108._4_4_) goto code_r0x00018068e4fc;
    }
    uVar8 = FUN_180697080(puVar15,uStack_100 & 0xffffffffffff,(ulonglong)uStack_108._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_100 = uStack_100 & 0xffff000000000000 | uVar8;
    uStack_108 = CONCAT44(uVar12,(uint)uStack_108);
    uVar13 = (uint)uStack_108;
  }
code_r0x00018068e4fc:
  puVar6 = (undefined8 *)((ulonglong)uVar13 * 0x20 + (uStack_100 & 0xffffffffffff));
  *puVar6 = uStack_1b8;
  puVar6[1] = uStack_1b0;
  puVar7 = (undefined4 *)((uStack_108 & 0xffffffff) * 0x20 + 0x10 + (uStack_100 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_e8;
  puVar7[1] = uStack_e8._4_4_;
  puVar7[2] = (undefined4)uStack_e0;
  puVar7[3] = uStack_e0._4_4_;
  uStack_e0 = uStack_e0 & 0xffffffffffff;
  uStack_108 = CONCAT44(uStack_108._4_4_,(uint)uStack_108 + 1);
  puStack_118 = &UNK_1807e72c0;
  uStack_110._0_4_ = 7;
  uStack_f8 = &UNK_1807e71c4;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,4);
  FUN_180696d80(&uStack_108,&uStack_f8,&puStack_118,puVar15);
  puStack_118 = &UNK_1807e7128;
  uStack_110 = CONCAT44(uStack_110._4_4_,9);
  FUN_180697150(&uStack_108,&puStack_118,param_8,puVar15);
  uStack_1b0 = 0x4050001807d7690;
  uStack_1b8 = 4;
  uVar13 = (uint)uStack_98;
  if (uStack_98._4_4_ <= (uint)uStack_98) {
    if (uStack_98._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_98._4_4_ + 1 >> 1) + uStack_98._4_4_;
      if (uVar12 <= uStack_98._4_4_) goto code_r0x00018068e636;
    }
    uVar8 = FUN_180697080(puVar15,uStack_90 & 0xffffffffffff,(ulonglong)uStack_98._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_90 = uStack_90 & 0xffff000000000000 | uVar8;
    uStack_98 = CONCAT44(uVar12,(uint)uStack_98);
    uVar13 = (uint)uStack_98;
  }
code_r0x00018068e636:
  puVar6 = (undefined8 *)((ulonglong)uVar13 * 0x20 + (uStack_90 & 0xffffffffffff));
  *puVar6 = uStack_1b8;
  puVar6[1] = uStack_1b0;
  puVar7 = (undefined4 *)((uStack_98 & 0xffffffff) * 0x20 + 0x10 + (uStack_90 & 0xffffffffffff));
  *puVar7 = (uint)uStack_108;
  puVar7[1] = uStack_108._4_4_;
  puVar7[2] = (undefined4)uStack_100;
  puVar7[3] = uStack_100._4_4_;
  uStack_100 = uStack_100 & 0xffffffffffff;
  uStack_98 = CONCAT44(uStack_98._4_4_,(uint)uStack_98 + 1);
  uStack_148 = 0;
  uStack_140 = 0x3000000000000;
  uStack_138 = 0;
  uStack_130 = 0x3000000000000;
  puStack_118 = &UNK_1807e70e8;
  uStack_110 = CONCAT44(uStack_110._4_4_,0xb);
  FUN_180697150(&uStack_148,&puStack_118,param_2,puVar15);
  uVar8 = param_3[2];
  if (0xf < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  puVar6 = (undefined8 *)&UNK_1807d45be;
  if (param_3 != (undefined8 *)0x0) {
    puVar6 = param_3;
  }
  uVar13 = (uint)uVar8;
  if (uVar13 < 0xe) {
    uStack_130._0_6_ = CONCAT15('\r' - (char)uVar8,(undefined5)uStack_130);
    uStack_130 = CONCAT26(0x1c05,(undefined6)uStack_130);
    puVar9 = &uStack_138;
  }
  else {
    uStack_130 = CONCAT26(0xc05,(undefined6)uStack_130);
    uStack_138 = CONCAT44(uStack_138._4_4_,uVar13);
    puVar9 = (undefined8 *)FUN_1805fdc00(puVar15,uVar13 + 1);
    uStack_130 = uStack_130 & 0xffff000000000000 | (ulonglong)puVar9;
  }
  func_0x000180746604(puVar9,puVar6,uVar8 & 0xffffffff);
  *(undefined1 *)((uVar8 & 0xffffffff) + (longlong)puVar9) = 0;
  uStack_1b0 = 0x4050001807e7bf0;
  uStack_1b8 = 0x15;
  uVar13 = (uint)uStack_148;
  if (uStack_148._4_4_ <= (uint)uStack_148) {
    if (uStack_148._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_148._4_4_ + 1 >> 1) + uStack_148._4_4_;
      if (uVar12 <= uStack_148._4_4_) goto code_r0x00018068e7cc;
    }
    uVar8 = FUN_180697080(puVar15,uStack_140 & 0xffffffffffff,(ulonglong)uStack_148._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_140 = uStack_140 & 0xffff000000000000 | uVar8;
    uStack_148 = CONCAT44(uVar12,(uint)uStack_148);
    uVar13 = (uint)uStack_148;
  }
code_r0x00018068e7cc:
  puVar6 = (undefined8 *)((ulonglong)uVar13 * 0x20 + (uStack_140 & 0xffffffffffff));
  *puVar6 = uStack_1b8;
  puVar6[1] = uStack_1b0;
  puVar7 = (undefined4 *)((uStack_148 & 0xffffffff) * 0x20 + 0x10 + (uStack_140 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_138;
  puVar7[1] = uStack_138._4_4_;
  puVar7[2] = (undefined4)uStack_130;
  puVar7[3] = uStack_130._4_4_;
  uVar8 = param_4[2];
  if (0xf < (ulonglong)param_4[3]) {
    param_4 = (undefined8 *)*param_4;
  }
  puVar6 = (undefined8 *)&UNK_1807d45be;
  if (param_4 != (undefined8 *)0x0) {
    puVar6 = param_4;
  }
  uVar13 = (uint)uVar8;
  if (uVar13 < 0xe) {
    uStack_130._0_6_ = CONCAT15('\r' - (char)uVar8,(undefined5)uStack_130);
    uStack_130 = CONCAT26(0x1c05,(undefined6)uStack_130);
    puVar9 = &uStack_138;
    uStack_148._0_4_ = (uint)uStack_148 + 1;
  }
  else {
    uStack_130 = CONCAT26(0xc05,(undefined6)uStack_130);
    uStack_138 = CONCAT44(uStack_138._4_4_,uVar13);
    uStack_148._0_4_ = (uint)uStack_148 + 1;
    puVar9 = (undefined8 *)FUN_1805fdc00(puVar15,uVar13 + 1);
    uStack_130 = uStack_130 & 0xffff000000000000 | (ulonglong)puVar9;
  }
  func_0x000180746604(puVar9,puVar6,uVar8 & 0xffffffff);
  *(undefined1 *)((uVar8 & 0xffffffff) + (longlong)puVar9) = 0;
  uStack_1b0 = 0x4050001807e91c8;
  uStack_1b8 = 0x10;
  if (uStack_148._4_4_ <= (uint)uStack_148) {
    if (uStack_148._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_148._4_4_ + 1 >> 1) + uStack_148._4_4_;
      if (uVar13 <= uStack_148._4_4_) goto code_r0x00018068e919;
    }
    uVar8 = FUN_180697080(puVar15,uStack_140 & 0xffffffffffff,(ulonglong)uStack_148._4_4_ << 5,
                          (ulonglong)uVar13 << 5);
    uStack_140 = uStack_140 & 0xffff000000000000 | uVar8;
    uStack_148._4_4_ = uVar13;
  }
code_r0x00018068e919:
  puVar6 = (undefined8 *)((ulonglong)(uint)uStack_148 * 0x20 + (uStack_140 & 0xffffffffffff));
  *puVar6 = uStack_1b8;
  puVar6[1] = uStack_1b0;
  puVar7 = (undefined4 *)((ulonglong)(uint)uStack_148 * 0x20 + 0x10 + (uStack_140 & 0xffffffffffff))
  ;
  *puVar7 = (undefined4)uStack_138;
  puVar7[1] = uStack_138._4_4_;
  puVar7[2] = (undefined4)uStack_130;
  puVar7[3] = uStack_130._4_4_;
  uStack_148._0_4_ = (uint)uStack_148 + 1;
  uVar8 = param_5[2];
  if (0xf < (ulonglong)param_5[3]) {
    param_5 = (undefined8 *)*param_5;
  }
  puVar6 = (undefined8 *)&UNK_1807d45be;
  if (param_5 != (undefined8 *)0x0) {
    puVar6 = param_5;
  }
  uVar13 = (uint)uVar8;
  if (uVar13 < 0xe) {
    uStack_130._0_6_ = CONCAT15('\r' - (char)uVar8,(undefined5)uStack_130);
    uStack_130 = CONCAT26(0x1c05,(undefined6)uStack_130);
    puVar9 = &uStack_138;
  }
  else {
    uStack_130 = CONCAT26(0xc05,(undefined6)uStack_130);
    uStack_138 = CONCAT44(uStack_138._4_4_,uVar13);
    puVar9 = (undefined8 *)FUN_1805fdc00(puVar15,uVar13 + 1);
    uStack_130 = uStack_130 & 0xffff000000000000 | (ulonglong)puVar9;
  }
  func_0x000180746604(puVar9,puVar6,uVar8 & 0xffffffff);
  *(undefined1 *)((longlong)puVar9 + (uVar8 & 0xffffffff)) = 0;
  uStack_1b0 = 0x4050001807e8ca0;
  uStack_1b8 = 7;
  if (uStack_148._4_4_ <= (uint)uStack_148) {
    if (uStack_148._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_148._4_4_ + 1 >> 1) + uStack_148._4_4_;
      if (uVar13 <= uStack_148._4_4_) goto code_r0x00018068ea63;
    }
    uVar8 = FUN_180697080(puVar15,uStack_140 & 0xffffffffffff,(ulonglong)uStack_148._4_4_ << 5,
                          (ulonglong)uVar13 << 5);
    uStack_140 = uStack_140 & 0xffff000000000000 | uVar8;
    uStack_148._4_4_ = uVar13;
  }
code_r0x00018068ea63:
  puVar6 = (undefined8 *)((ulonglong)(uint)uStack_148 * 0x20 + (uStack_140 & 0xffffffffffff));
  *puVar6 = uStack_1b8;
  puVar6[1] = uStack_1b0;
  puVar7 = (undefined4 *)((ulonglong)(uint)uStack_148 * 0x20 + 0x10 + (uStack_140 & 0xffffffffffff))
  ;
  *puVar7 = (undefined4)uStack_138;
  puVar7[1] = uStack_138._4_4_;
  puVar7[2] = (undefined4)uStack_130;
  puVar7[3] = uStack_130._4_4_;
  uStack_130 = uStack_130 & 0xffffffffffff;
  uStack_148._0_4_ = (uint)uStack_148 + 1;
  uStack_f8 = (undefined *)0x0;
  uStack_f0 = 0x4000000000000;
  plVar14 = *(longlong **)*param_6;
  if (plVar14 != (longlong *)*param_6) {
    do {
      uStack_128 = 0;
      uStack_120 = 0x3000000000000;
      puStack_118 = &UNK_1807e70f8;
      uStack_110 = CONCAT44(uStack_110._4_4_,8);
      FUN_180697150(&uStack_128,&puStack_118,*(undefined4 *)((longlong)plVar14 + 0x24),puVar15);
      plVar11 = plVar14 + 5;
      if (0xf < (ulonglong)plVar14[8]) {
        plVar11 = (longlong *)*plVar11;
      }
      plStack_1a0 = (longlong *)&UNK_1807d45be;
      if (plVar11 != (longlong *)0x0) {
        plStack_1a0 = plVar11;
      }
      uStack_198 = (undefined4)plVar14[7];
      FUN_1805fdb70(&uStack_138,&plStack_1a0,puVar15);
      uStack_1b0 = 0x4050001807e7108;
      uStack_1b8 = 10;
      uVar13 = (uint)uStack_128;
      if (uStack_128._4_4_ <= (uint)uStack_128) {
        if (uStack_128._4_4_ == 0) {
          uVar12 = 0x10;
        }
        else {
          uVar12 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
          if (uVar12 <= uStack_128._4_4_) goto code_r0x00018068ebdd;
        }
        uVar8 = FUN_180697080(puVar15,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                              (ulonglong)uVar12 << 5);
        uStack_120 = uStack_120 & 0xffff000000000000 | uVar8;
        uStack_128 = CONCAT44(uVar12,(uint)uStack_128);
        uVar13 = (uint)uStack_128;
      }
code_r0x00018068ebdd:
      puVar6 = (undefined8 *)((ulonglong)uVar13 * 0x20 + (uStack_120 & 0xffffffffffff));
      *puVar6 = uStack_1b8;
      puVar6[1] = uStack_1b0;
      uStack_1b0 = uStack_1b0 & 0xffffffffffff;
      puVar7 = (undefined4 *)
               ((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
      *puVar7 = (undefined4)uStack_138;
      puVar7[1] = uStack_138._4_4_;
      puVar7[2] = (undefined4)uStack_130;
      puVar7[3] = uStack_130._4_4_;
      uStack_130 = uStack_130 & 0xffffffffffff;
      uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
      FUN_180696e90(&uStack_f8,&uStack_128,puVar15);
      plVar14 = (longlong *)*plVar14;
      param_9 = uStack_1a8;
    } while (plVar14 != (longlong *)*param_6);
  }
  if ((int)uStack_f8 == 0) goto code_r0x00018068ecf4;
  uStack_1b0 = 0x4050001807e9020;
  uStack_1b8 = 0xc;
  if (uStack_148._4_4_ <= (uint)uStack_148) {
    if (uStack_148._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_148._4_4_ + 1 >> 1) + uStack_148._4_4_;
      if (uVar13 <= uStack_148._4_4_) goto code_r0x00018068ecca;
    }
    uVar8 = FUN_180697080(puVar15,uStack_140 & 0xffffffffffff,(ulonglong)uStack_148._4_4_ << 5,
                          (ulonglong)uVar13 << 5);
    uStack_140 = uStack_140 & 0xffff000000000000 | uVar8;
    uStack_148._4_4_ = uVar13;
  }
code_r0x00018068ecca:
  puVar6 = (undefined8 *)((ulonglong)(uint)uStack_148 * 0x20 + (uStack_140 & 0xffffffffffff));
  *puVar6 = uStack_1b8;
  puVar6[1] = uStack_1b0;
  puVar7 = (undefined4 *)((ulonglong)(uint)uStack_148 * 0x20 + 0x10 + (uStack_140 & 0xffffffffffff))
  ;
  *puVar7 = (int)uStack_f8;
  puVar7[1] = uStack_f8._4_4_;
  puVar7[2] = (undefined4)uStack_f0;
  puVar7[3] = uStack_f0._4_4_;
  uStack_f0 = uStack_f0 & 0xffffffffffff;
  uStack_148._0_4_ = (uint)uStack_148 + 1;
code_r0x00018068ecf4:
  puStack_118 = (undefined *)0x0;
  uStack_110 = 0x4000000000000;
  plVar14 = *(longlong **)*param_7;
  if (plVar14 != (longlong *)*param_7) {
    do {
      uStack_128 = 0;
      uStack_120 = 0x3000000000000;
      plStack_1a0 = (longlong *)&UNK_1807e70f8;
      uStack_198 = 8;
      FUN_180697150(&uStack_128,&plStack_1a0,(int)plVar14[5],puVar15);
      puStack_160 = &UNK_1807e8ca8;
      uStack_158 = 0xb;
      FUN_180697150(&uStack_128,&puStack_160,(int)plVar14[4],puVar15);
      plVar11 = plVar14 + 6;
      if (0xf < (ulonglong)plVar14[9]) {
        plVar11 = (longlong *)*plVar11;
      }
      plStack_d8 = (longlong *)&UNK_1807d45be;
      if (plVar11 != (longlong *)0x0) {
        plStack_d8 = plVar11;
      }
      uStack_d0 = CONCAT44(uStack_d0._4_4_,(int)plVar14[8]);
      FUN_1805fdb70(&uStack_138,&plStack_d8,puVar15);
      uStack_1b0 = 0x4050001807e8cb8;
      uStack_1b8 = 0xd;
      uVar13 = (uint)uStack_128;
      if (uStack_128._4_4_ <= (uint)uStack_128) {
        if (uStack_128._4_4_ == 0) {
          uVar12 = 0x10;
        }
        else {
          uVar12 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
          if (uVar12 <= uStack_128._4_4_) goto code_r0x00018068ee4c;
        }
        uVar8 = FUN_180697080(puVar15,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                              (ulonglong)uVar12 << 5);
        uStack_120 = uStack_120 & 0xffff000000000000 | uVar8;
        uStack_128 = CONCAT44(uVar12,(uint)uStack_128);
        uVar13 = (uint)uStack_128;
      }
code_r0x00018068ee4c:
      puVar6 = (undefined8 *)((ulonglong)uVar13 * 0x20 + (uStack_120 & 0xffffffffffff));
      *puVar6 = uStack_1b8;
      puVar6[1] = uStack_1b0;
      uStack_1b0 = uStack_1b0 & 0xffffffffffff;
      puVar7 = (undefined4 *)
               ((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
      *puVar7 = (undefined4)uStack_138;
      puVar7[1] = uStack_138._4_4_;
      puVar7[2] = (undefined4)uStack_130;
      puVar7[3] = uStack_130._4_4_;
      uStack_130 = uStack_130 & 0xffffffffffff;
      uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
      FUN_180696e90(&puStack_118,&uStack_128,puVar15);
      if (*(char *)((longlong)plVar14 + 0x19) == '\0') {
        plVar11 = (longlong *)plVar14[2];
        if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
          cVar5 = *(char *)(*plVar11 + 0x19);
          plVar14 = plVar11;
          plVar11 = (longlong *)*plVar11;
          while (cVar5 == '\0') {
            cVar5 = *(char *)(*plVar11 + 0x19);
            plVar14 = plVar11;
            plVar11 = (longlong *)*plVar11;
          }
        }
        else {
          cVar5 = *(char *)(plVar14[1] + 0x19);
          plVar4 = (longlong *)plVar14[1];
          plVar11 = plVar14;
          while ((plVar14 = plVar4, cVar5 == '\0' && (plVar11 == (longlong *)plVar14[2]))) {
            cVar5 = *(char *)(plVar14[1] + 0x19);
            plVar4 = (longlong *)plVar14[1];
            plVar11 = plVar14;
          }
        }
      }
      param_9 = uStack_1a8;
    } while (plVar14 != (longlong *)*param_7);
  }
  uStack_1b0 = 0x4050001807e8cc8;
  uStack_1b8 = 0xd;
  FUN_180696fb0(&uStack_148,&uStack_1b8,&puStack_118,puVar15);
  uStack_1b0 = 0x4050001807dd648;
  uStack_1b8 = 4;
  FUN_180696fb0(&uStack_98,&uStack_1b8,&uStack_148,puVar15);
  lStack_190 = 0;
  uStack_188 = 0;
  pcStack_180 = (char *)0x0;
  puStack_178 = (undefined1 *)0x0;
  lStack_170 = 0;
  uStack_168 = 0x100;
  plStack_d8 = &lStack_190;
  uStack_d0 = 0;
  uStack_c8 = 0;
  uStack_c0 = 0;
  uStack_b8 = 0;
  uStack_b0 = 0;
  uStack_a8 = 0x200;
  uStack_a0 = 0x144;
  uStack_9c = 0;
  cVar5 = FUN_18063b3c0(&uStack_98,&plStack_d8);
  if (cVar5 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_c8);
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar10 = FUN_18057a310();
      puStack_1c0 = &UNK_1807e7378;
      uStack_1c8 = 0xe0d;
      FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807e91e0);
    }
  }
  else {
    free(uStack_c0);
    __3_YAXPEAX_Z(uStack_c8);
    if (lStack_170 - (longlong)puStack_178 < 1) {
      FUN_1805fbdb0(&lStack_190,1);
    }
    *puStack_178 = 0;
    uStack_c0 = 0xf;
    uStack_c8 = 0;
    plStack_d8 = (longlong *)((ulonglong)plStack_d8 & 0xffffffffffffff00);
    if (*pcStack_180 != '\0') {
      puVar16 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar16 = (undefined8 *)((longlong)puVar16 + 1);
      } while (pcStack_180[(longlong)puVar16] != '\0');
    }
    FUN_180577de0(&plStack_d8,pcStack_180,puVar16);
    FUN_1805814e0(param_9,&plStack_d8);
    if (0xf < uStack_c0) {
      __3_YAXPEAX_Z(plStack_d8);
    }
  }
  free(pcStack_180);
  __3_YAXPEAX_Z(uStack_188);
  FUN_1805fb620(&uStack_98);
  free(uStack_68);
  __3_YAXPEAX_Z(uStack_70);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_1e8);
  return;
}

