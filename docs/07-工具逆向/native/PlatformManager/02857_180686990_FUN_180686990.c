
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180686990(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined8 *param_4,
                  undefined8 *param_5,longlong *param_6,undefined4 param_7,undefined8 param_8)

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
  longlong *plVar13;
  undefined8 *puVar14;
  uint uVar15;
  undefined8 *puVar16;
  uint uVar17;
  undefined1 auStack_1d8 [32];
  undefined4 uStack_1b8;
  undefined *puStack_1b0;
  undefined *puStack_1a8;
  ulonglong uStack_1a0;
  longlong lStack_198;
  undefined8 uStack_190;
  char *pcStack_188;
  undefined1 *puStack_180;
  longlong lStack_178;
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined *puStack_160;
  undefined4 uStack_158;
  undefined *puStack_150;
  undefined4 uStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  ulonglong uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  ulonglong uStack_f0;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  ulonglong uStack_d0;
  undefined8 *puStack_c8;
  undefined8 *puStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined4 uStack_88;
  undefined8 uStack_80;
  longlong *plStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined4 uStack_40;
  undefined1 uStack_3c;
  ulonglong uStack_38;
  
  uStack_140 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_1d8;
  uStack_168 = param_8;
  uStack_d8 = 0;
  puVar16 = (undefined8 *)0x0;
  uStack_d0 = 0;
  puStack_c8 = (undefined8 *)0x0;
  puStack_c0 = (undefined8 *)0x0;
  uStack_b8 = 0;
  uStack_b0 = 0;
  uStack_a8 = 0;
  uStack_a0 = 0;
  uStack_98 = 0;
  uStack_90 = 0x400;
  uStack_88 = 0;
  uStack_80 = 0;
  puVar6 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar14 = puVar16;
  if (puVar6 != (undefined8 *)0x0) {
    *puVar6 = 0;
    puVar6[1] = 0x10000;
    puVar6[2] = 0;
    puVar6[3] = 0;
    puVar6[4] = 0;
    puVar14 = puVar6;
  }
  uStack_d8 = 0;
  uStack_d0 = 0x3000000000000;
  uStack_118 = 0;
  uStack_110 = 0x3000000000000;
  uStack_108 = &UNK_1807d7650;
  uStack_100 = CONCAT44(uStack_100._4_4_,7);
  puStack_c8 = puVar14;
  puStack_c0 = puVar14;
  FUN_180697150(&uStack_118,&uStack_108,0xc01,puVar14);
  uStack_e0 = 0xc05000000000000;
  uStack_e8 = 0x11;
  puVar7 = (undefined4 *)FUN_1805fdc00(puVar14,0x12);
  uVar3 = _UNK_1807e8b64;
  uVar2 = _UNK_1807e8b60;
  uVar1 = _UNK_1807e8b5c;
  uStack_e0 = uStack_e0 & 0xffff000000000000 | (ulonglong)puVar7;
  *puVar7 = _UNK_1807e8b58;
  puVar7[1] = uVar1;
  puVar7[2] = uVar2;
  puVar7[3] = uVar3;
  *(undefined1 *)(puVar7 + 4) = UNK_1807e8b68;
  *(undefined1 *)((longlong)puVar7 + 0x11) = 0;
  uStack_1a0 = 0x4050001807e72b0;
  puStack_1a8 = (undefined *)0xb;
  uVar17 = 0x10;
  uVar12 = (uint)uStack_118;
  if (uStack_118._4_4_ <= (uint)uStack_118) {
    if (uStack_118._4_4_ == 0) {
      uVar15 = 0x10;
    }
    else {
      uVar15 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_;
      if (uVar15 <= uStack_118._4_4_) goto code_r0x000180686b9a;
    }
    uVar8 = FUN_180697080(puVar14,uStack_110 & 0xffffffffffff,(ulonglong)uStack_118._4_4_ << 5,
                          (ulonglong)uVar15 << 5);
    uStack_110 = uStack_110 & 0xffff000000000000 | uVar8;
    uStack_118 = CONCAT44(uVar15,(uint)uStack_118);
    uVar12 = (uint)uStack_118;
  }
code_r0x000180686b9a:
  puVar6 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_110 & 0xffffffffffff));
  *puVar6 = puStack_1a8;
  puVar6[1] = uStack_1a0;
  puVar7 = (undefined4 *)((uStack_118 & 0xffffffff) * 0x20 + 0x10 + (uStack_110 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_e8;
  puVar7[1] = uStack_e8._4_4_;
  puVar7[2] = (undefined4)uStack_e0;
  puVar7[3] = uStack_e0._4_4_;
  uStack_e0 = uStack_e0 & 0xffffffffffff;
  uStack_118 = CONCAT44(uStack_118._4_4_,(uint)uStack_118 + 1);
  uStack_108 = &UNK_1807e72c0;
  uStack_100._0_4_ = 7;
  puStack_1a8 = &UNK_1807e71c4;
  uStack_1a0 = CONCAT44(uStack_1a0._4_4_,4);
  FUN_180696d80(&uStack_118,&puStack_1a8,&uStack_108,puVar14);
  uStack_108 = &UNK_1807e7128;
  uStack_100 = CONCAT44(uStack_100._4_4_,9);
  FUN_180697150(&uStack_118,&uStack_108,param_7,puVar14);
  uStack_1a0 = 0x4050001807d7690;
  puStack_1a8 = (undefined *)0x4;
  uVar12 = (uint)uStack_d8;
  if (uStack_d8._4_4_ <= (uint)uStack_d8) {
    if (uStack_d8._4_4_ == 0) {
      uVar15 = 0x10;
    }
    else {
      uVar15 = (uStack_d8._4_4_ + 1 >> 1) + uStack_d8._4_4_;
      if (uVar15 <= uStack_d8._4_4_) goto code_r0x000180686cd7;
    }
    uVar8 = FUN_180697080(puVar14,uStack_d0 & 0xffffffffffff,(ulonglong)uStack_d8._4_4_ << 5,
                          (ulonglong)uVar15 << 5);
    uStack_d0 = uStack_d0 & 0xffff000000000000 | uVar8;
    uStack_d8 = CONCAT44(uVar15,(uint)uStack_d8);
    uVar12 = (uint)uStack_d8;
  }
code_r0x000180686cd7:
  puVar6 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_d0 & 0xffffffffffff));
  *puVar6 = puStack_1a8;
  puVar6[1] = uStack_1a0;
  puVar7 = (undefined4 *)((uStack_d8 & 0xffffffff) * 0x20 + 0x10 + (uStack_d0 & 0xffffffffffff));
  *puVar7 = (uint)uStack_118;
  puVar7[1] = uStack_118._4_4_;
  puVar7[2] = (undefined4)uStack_110;
  puVar7[3] = uStack_110._4_4_;
  uStack_110 = uStack_110 & 0xffffffffffff;
  uStack_d8 = CONCAT44(uStack_d8._4_4_,(uint)uStack_d8 + 1);
  uStack_138 = 0;
  uStack_130 = 0x3000000000000;
  uStack_128 = 0;
  uStack_120 = 0x3000000000000;
  uStack_108 = &UNK_1807e70f8;
  uStack_100 = CONCAT44(uStack_100._4_4_,8);
  FUN_180697150(&uStack_138,&uStack_108,param_2,puVar14);
  uVar8 = param_3[2];
  if (0xf < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  puVar6 = (undefined8 *)&UNK_1807d45be;
  if (param_3 != (undefined8 *)0x0) {
    puVar6 = param_3;
  }
  uVar12 = (uint)uVar8;
  if (uVar12 < 0xe) {
    uStack_120._0_6_ = CONCAT15('\r' - (char)uVar8,(undefined5)uStack_120);
    uStack_120 = CONCAT26(0x1c05,(undefined6)uStack_120);
    puVar9 = &uStack_128;
  }
  else {
    uStack_120 = CONCAT26(0xc05,(undefined6)uStack_120);
    uStack_128 = CONCAT44(uStack_128._4_4_,uVar12);
    puVar9 = (undefined8 *)FUN_1805fdc00(puVar14,uVar12 + 1);
    uStack_120 = uStack_120 & 0xffff000000000000 | (ulonglong)puVar9;
  }
  func_0x000180746604(puVar9,puVar6,uVar8 & 0xffffffff);
  *(undefined1 *)((uVar8 & 0xffffffff) + (longlong)puVar9) = 0;
  uStack_1a0 = 0x4050001807e7bf0;
  puStack_1a8 = (undefined *)0x15;
  uVar12 = (uint)uStack_138;
  if (uStack_138._4_4_ <= (uint)uStack_138) {
    if (uStack_138._4_4_ == 0) {
      uVar15 = 0x10;
    }
    else {
      uVar15 = (uStack_138._4_4_ + 1 >> 1) + uStack_138._4_4_;
      if (uVar15 <= uStack_138._4_4_) goto code_r0x000180686e6d;
    }
    uVar8 = FUN_180697080(puVar14,uStack_130 & 0xffffffffffff,(ulonglong)uStack_138._4_4_ << 5,
                          (ulonglong)uVar15 << 5);
    uStack_130 = uStack_130 & 0xffff000000000000 | uVar8;
    uStack_138 = CONCAT44(uVar15,(uint)uStack_138);
    uVar12 = (uint)uStack_138;
  }
code_r0x000180686e6d:
  puVar6 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_130 & 0xffffffffffff));
  *puVar6 = puStack_1a8;
  puVar6[1] = uStack_1a0;
  puVar7 = (undefined4 *)((uStack_138 & 0xffffffff) * 0x20 + 0x10 + (uStack_130 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_128;
  puVar7[1] = uStack_128._4_4_;
  puVar7[2] = (undefined4)uStack_120;
  puVar7[3] = uStack_120._4_4_;
  uVar8 = param_4[2];
  if (0xf < (ulonglong)param_4[3]) {
    param_4 = (undefined8 *)*param_4;
  }
  puVar6 = (undefined8 *)&UNK_1807d45be;
  if (param_4 != (undefined8 *)0x0) {
    puVar6 = param_4;
  }
  uVar12 = (uint)uVar8;
  if (uVar12 < 0xe) {
    uStack_120._0_6_ = CONCAT15('\r' - (char)uVar8,(undefined5)uStack_120);
    uStack_120 = CONCAT26(0x1c05,(undefined6)uStack_120);
    puVar9 = &uStack_128;
    uStack_138._0_4_ = (uint)uStack_138 + 1;
  }
  else {
    uStack_120 = CONCAT26(0xc05,(undefined6)uStack_120);
    uStack_128 = CONCAT44(uStack_128._4_4_,uVar12);
    uStack_138._0_4_ = (uint)uStack_138 + 1;
    puVar9 = (undefined8 *)FUN_1805fdc00(puVar14,uVar12 + 1);
    uStack_120 = uStack_120 & 0xffff000000000000 | (ulonglong)puVar9;
  }
  func_0x000180746604(puVar9,puVar6,uVar8 & 0xffffffff);
  *(undefined1 *)((longlong)puVar9 + (uVar8 & 0xffffffff)) = 0;
  uStack_1a0 = 0x4050001807e8b70;
  puStack_1a8 = (undefined *)0xc;
  if (uStack_138._4_4_ <= (uint)uStack_138) {
    if (uStack_138._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_138._4_4_ + 1 >> 1) + uStack_138._4_4_;
      if (uVar12 <= uStack_138._4_4_) goto code_r0x000180686fbd;
    }
    uVar8 = FUN_180697080(puVar14,uStack_130 & 0xffffffffffff,(ulonglong)uStack_138._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_130 = uStack_130 & 0xffff000000000000 | uVar8;
    uStack_138._4_4_ = uVar12;
  }
code_r0x000180686fbd:
  puVar6 = (undefined8 *)((ulonglong)(uint)uStack_138 * 0x20 + (uStack_130 & 0xffffffffffff));
  *puVar6 = puStack_1a8;
  puVar6[1] = uStack_1a0;
  puVar7 = (undefined4 *)((ulonglong)(uint)uStack_138 * 0x20 + 0x10 + (uStack_130 & 0xffffffffffff))
  ;
  *puVar7 = (undefined4)uStack_128;
  puVar7[1] = uStack_128._4_4_;
  puVar7[2] = (undefined4)uStack_120;
  puVar7[3] = uStack_120._4_4_;
  uStack_138._0_4_ = (uint)uStack_138 + 1;
  uVar8 = param_5[2];
  if (0xf < (ulonglong)param_5[3]) {
    param_5 = (undefined8 *)*param_5;
  }
  puVar6 = (undefined8 *)&UNK_1807d45be;
  if (param_5 != (undefined8 *)0x0) {
    puVar6 = param_5;
  }
  uVar12 = (uint)uVar8;
  if (uVar12 < 0xe) {
    uStack_120._0_6_ = CONCAT15('\r' - (char)uVar8,(undefined5)uStack_120);
    uStack_120 = CONCAT26(0x1c05,(undefined6)uStack_120);
    puVar9 = &uStack_128;
  }
  else {
    uStack_120 = CONCAT26(0xc05,(undefined6)uStack_120);
    uStack_128 = CONCAT44(uStack_128._4_4_,uVar12);
    puVar9 = (undefined8 *)FUN_1805fdc00(puVar14,uVar12 + 1);
    uStack_120 = uStack_120 & 0xffff000000000000 | (ulonglong)puVar9;
  }
  func_0x000180746604(puVar9,puVar6);
  *(undefined1 *)((longlong)puVar9 + (uVar8 & 0xffffffff)) = 0;
  uStack_1a0 = 0x4050001807e8ca0;
  puStack_1a8 = (undefined *)0x7;
  if (uStack_138._4_4_ <= (uint)uStack_138) {
    if (uStack_138._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_138._4_4_ + 1 >> 1) + uStack_138._4_4_;
      if (uVar12 <= uStack_138._4_4_) goto code_r0x000180687107;
    }
    uVar8 = FUN_180697080(puVar14,uStack_130 & 0xffffffffffff,(ulonglong)uStack_138._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_130 = uStack_130 & 0xffff000000000000 | uVar8;
    uStack_138._4_4_ = uVar12;
  }
code_r0x000180687107:
  puVar6 = (undefined8 *)((ulonglong)(uint)uStack_138 * 0x20 + (uStack_130 & 0xffffffffffff));
  *puVar6 = puStack_1a8;
  puVar6[1] = uStack_1a0;
  puVar7 = (undefined4 *)((ulonglong)(uint)uStack_138 * 0x20 + 0x10 + (uStack_130 & 0xffffffffffff))
  ;
  *puVar7 = (undefined4)uStack_128;
  puVar7[1] = uStack_128._4_4_;
  puVar7[2] = (undefined4)uStack_120;
  puVar7[3] = uStack_120._4_4_;
  uStack_120 = uStack_120 & 0xffffffffffff;
  uStack_138._0_4_ = (uint)uStack_138 + 1;
  uStack_108 = (undefined *)0x0;
  uStack_100 = 0x4000000000000;
  plVar13 = *(longlong **)*param_6;
  if (plVar13 != (longlong *)*param_6) {
    do {
      uStack_f8 = 0;
      uStack_f0 = 0x3000000000000;
      puStack_160 = &UNK_1807e70f8;
      uStack_158 = 8;
      FUN_180697150(&uStack_f8,&puStack_160,(int)plVar13[5],puVar14);
      puStack_150 = &UNK_1807e8ca8;
      uStack_148 = 0xb;
      FUN_180697150(&uStack_f8,&puStack_150,(int)plVar13[4],puVar14);
      plVar11 = plVar13 + 6;
      if (0xf < (ulonglong)plVar13[9]) {
        plVar11 = (longlong *)*plVar11;
      }
      plStack_78 = (longlong *)&UNK_1807d45be;
      if (plVar11 != (longlong *)0x0) {
        plStack_78 = plVar11;
      }
      uStack_70 = CONCAT44(uStack_70._4_4_,(int)plVar13[8]);
      FUN_1805fdb70(&uStack_128,&plStack_78,puVar14);
      uStack_1a0 = 0x4050001807e8cb8;
      puStack_1a8 = (undefined *)0xd;
      uVar12 = (uint)uStack_f8;
      if (uStack_f8._4_4_ <= (uint)uStack_f8) {
        if (uStack_f8._4_4_ == 0) {
          uVar15 = 0x10;
        }
        else {
          uVar15 = (uStack_f8._4_4_ + 1 >> 1) + uStack_f8._4_4_;
          if (uVar15 <= uStack_f8._4_4_) goto code_r0x0001806872a0;
        }
        uVar8 = FUN_180697080(puVar14,uStack_f0 & 0xffffffffffff,(ulonglong)uStack_f8._4_4_ << 5,
                              (ulonglong)uVar15 << 5);
        uStack_f0 = uStack_f0 & 0xffff000000000000 | uVar8;
        uStack_f8 = CONCAT44(uVar15,(uint)uStack_f8);
        uVar12 = (uint)uStack_f8;
      }
code_r0x0001806872a0:
      puVar6 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_f0 & 0xffffffffffff));
      *puVar6 = puStack_1a8;
      puVar6[1] = uStack_1a0;
      uStack_1a0 = uStack_1a0 & 0xffffffffffff;
      puVar7 = (undefined4 *)((uStack_f8 & 0xffffffff) * 0x20 + 0x10 + (uStack_f0 & 0xffffffffffff))
      ;
      *puVar7 = (undefined4)uStack_128;
      puVar7[1] = uStack_128._4_4_;
      puVar7[2] = (undefined4)uStack_120;
      puVar7[3] = uStack_120._4_4_;
      uStack_120 = uStack_120 & 0xffffffffffff;
      uStack_f8 = CONCAT44(uStack_f8._4_4_,(uint)uStack_f8 + 1);
      FUN_180696e90(&uStack_108,&uStack_f8);
      if (*(char *)((longlong)plVar13 + 0x19) == '\0') {
        plVar11 = (longlong *)plVar13[2];
        if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
          cVar5 = *(char *)(*plVar11 + 0x19);
          plVar13 = plVar11;
          plVar11 = (longlong *)*plVar11;
          while (cVar5 == '\0') {
            cVar5 = *(char *)(*plVar11 + 0x19);
            plVar13 = plVar11;
            plVar11 = (longlong *)*plVar11;
          }
        }
        else {
          cVar5 = *(char *)(plVar13[1] + 0x19);
          plVar4 = (longlong *)plVar13[1];
          plVar11 = plVar13;
          while ((plVar13 = plVar4, cVar5 == '\0' && (plVar11 == (longlong *)plVar13[2]))) {
            cVar5 = *(char *)(plVar13[1] + 0x19);
            plVar4 = (longlong *)plVar13[1];
            plVar11 = plVar13;
          }
        }
      }
    } while (plVar13 != (longlong *)*param_6);
  }
  uStack_1a0 = 0x4050001807e8cc8;
  puStack_1a8 = (undefined *)0xd;
  if (uStack_138._4_4_ <= (uint)uStack_138) {
    if (uStack_138._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_138._4_4_ + 1 >> 1) + uStack_138._4_4_;
      if (uVar12 <= uStack_138._4_4_) goto code_r0x0001806873c4;
    }
    uVar8 = FUN_180697080(puVar14,uStack_130 & 0xffffffffffff,(ulonglong)uStack_138._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_130 = uStack_130 & 0xffff000000000000 | uVar8;
    uStack_138._4_4_ = uVar12;
  }
code_r0x0001806873c4:
  puVar6 = (undefined8 *)((ulonglong)(uint)uStack_138 * 0x20 + (uStack_130 & 0xffffffffffff));
  *puVar6 = puStack_1a8;
  puVar6[1] = uStack_1a0;
  puVar7 = (undefined4 *)((ulonglong)(uint)uStack_138 * 0x20 + 0x10 + (uStack_130 & 0xffffffffffff))
  ;
  *puVar7 = (undefined4)uStack_108;
  puVar7[1] = uStack_108._4_4_;
  puVar7[2] = (undefined4)uStack_100;
  puVar7[3] = uStack_100._4_4_;
  uStack_100 = uStack_100 & 0xffffffffffff;
  uStack_138 = CONCAT44(uStack_138._4_4_,(uint)uStack_138 + 1);
  uStack_1a0 = 0x4050001807dd648;
  puStack_1a8 = (undefined *)0x4;
  uVar12 = (uint)uStack_d8;
  if ((uStack_d8._4_4_ <= (uint)uStack_d8) &&
     ((uStack_d8._4_4_ == 0 ||
      (uVar17 = (uStack_d8._4_4_ + 1 >> 1) + uStack_d8._4_4_, uStack_d8._4_4_ < uVar17)))) {
    uVar8 = FUN_180697080(puVar14,uStack_d0 & 0xffffffffffff,(ulonglong)uStack_d8._4_4_ << 5,
                          (ulonglong)uVar17 << 5);
    uStack_d0 = uStack_d0 & 0xffff000000000000 | uVar8;
    uStack_d8 = CONCAT44(uVar17,(uint)uStack_d8);
    uVar12 = (uint)uStack_d8;
  }
  puVar14 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_d0 & 0xffffffffffff));
  *puVar14 = puStack_1a8;
  puVar14[1] = uStack_1a0;
  puVar14 = (undefined8 *)((uStack_d8 & 0xffffffff) * 0x20 + 0x10 + (uStack_d0 & 0xffffffffffff));
  *puVar14 = uStack_138;
  puVar14[1] = uStack_130;
  uStack_130 = uStack_130 & 0xffffffffffff;
  uStack_d8 = CONCAT44(uStack_d8._4_4_,(uint)uStack_d8 + 1);
  lStack_198 = 0;
  uStack_190 = 0;
  pcStack_188 = (char *)0x0;
  puStack_180 = (undefined1 *)0x0;
  lStack_178 = 0;
  uStack_170 = 0x100;
  plStack_78 = &lStack_198;
  uStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0;
  uStack_50 = 0;
  uStack_48 = 0x200;
  uStack_40 = 0x144;
  uStack_3c = 0;
  cVar5 = FUN_18063b3c0(&uStack_d8,&plStack_78);
  if (cVar5 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_68);
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar10 = FUN_18057a310();
      puStack_1b0 = &UNK_1807e7378;
      uStack_1b8 = 0xb73;
      FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807e8c10);
    }
  }
  else {
    free(uStack_60);
    __3_YAXPEAX_Z(uStack_68);
    if (lStack_178 - (longlong)puStack_180 < 1) {
      FUN_1805fbdb0(&lStack_198,1);
    }
    *puStack_180 = 0;
    uStack_60 = 0xf;
    uStack_68 = 0;
    plStack_78 = (longlong *)((ulonglong)plStack_78 & 0xffffffffffffff00);
    if (*pcStack_188 != '\0') {
      puVar16 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar16 = (undefined8 *)((longlong)puVar16 + 1);
      } while (pcStack_188[(longlong)puVar16] != '\0');
    }
    FUN_180577de0(&plStack_78,pcStack_188,puVar16);
    FUN_1805814e0(uStack_168,&plStack_78);
    if (0xf < uStack_60) {
      __3_YAXPEAX_Z(plStack_78);
    }
  }
  free(pcStack_188);
  __3_YAXPEAX_Z(uStack_190);
  FUN_1805fb620(&uStack_d8);
  free(uStack_a8);
  __3_YAXPEAX_Z(uStack_b0);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_1d8);
  return;
}

