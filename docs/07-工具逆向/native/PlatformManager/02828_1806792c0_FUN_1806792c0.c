
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806792c0(undefined8 param_1,undefined4 param_2,char param_3,char param_4,
                  undefined4 param_5,undefined8 **param_6)

{
  undefined8 *puVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  char cVar5;
  longlong *plVar6;
  undefined4 *puVar7;
  ulonglong uVar8;
  undefined8 uVar9;
  uint uVar10;
  longlong *plVar11;
  uint uVar12;
  uint uVar13;
  longlong lVar14;
  undefined1 auStack_188 [32];
  undefined4 uStack_168;
  undefined *puStack_160;
  undefined *puStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined8 uStack_140;
  char *pcStack_138;
  undefined1 *puStack_130;
  longlong lStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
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
  ulonglong uStack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  ulonglong uStack_90;
  longlong *plStack_88;
  longlong *plStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined4 uStack_48;
  undefined8 uStack_40;
  ulonglong uStack_38;
  
  uStack_118 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_188;
  uStack_98 = 0;
  plVar11 = (longlong *)0x0;
  uStack_90 = 0;
  plStack_88 = (longlong *)0x0;
  plStack_80 = (longlong *)0x0;
  uStack_78 = 0;
  uStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0;
  uStack_50 = 0x400;
  uStack_48 = 0;
  uStack_40 = 0;
  plVar6 = (longlong *)__2_YAPEAX_K_Z(0x28);
  if (plVar6 != (longlong *)0x0) {
    *plVar6 = 0;
    plVar6[1] = 0x10000;
    plVar6[2] = 0;
    plVar6[3] = 0;
    plVar6[4] = 0;
    plVar11 = plVar6;
  }
  uStack_98 = 0;
  uStack_90 = 0x3000000000000;
  uStack_110 = 0;
  uStack_108 = 0x3000000000000;
  puStack_158 = &UNK_1807d7650;
  uStack_150 = CONCAT44(uStack_150._4_4_,7);
  plStack_88 = plVar11;
  plStack_80 = plVar11;
  FUN_180697150(&uStack_110,&puStack_158,0xbe7,plVar11);
  uStack_a0 = 0xc05000000000000;
  uVar13 = 0x10;
  uVar12 = 0x10;
  uStack_a8 = 0x10;
  puVar7 = (undefined4 *)FUN_1805fdc00(plVar11,0x11);
  uVar4 = _UNK_1807e8164;
  uVar3 = _UNK_1807e8160;
  uVar2 = _UNK_1807e815c;
  uStack_a0 = uStack_a0 & 0xffff000000000000 | (ulonglong)puVar7;
  *puVar7 = _UNK_1807e8158;
  puVar7[1] = uVar2;
  puVar7[2] = uVar3;
  puVar7[3] = uVar4;
  *(undefined1 *)(puVar7 + 4) = 0;
  uStack_150 = 0x4050001807e72b0;
  puStack_158 = (undefined *)0xb;
  uVar10 = (uint)uStack_110;
  if ((uStack_110._4_4_ <= (uint)uStack_110) &&
     ((uStack_110._4_4_ == 0 ||
      (uVar12 = (uStack_110._4_4_ + 1 >> 1) + uStack_110._4_4_, uStack_110._4_4_ < uVar12)))) {
    uVar8 = FUN_180697080(plVar11,uStack_108 & 0xffffffffffff,(ulonglong)uStack_110._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_108 = uStack_108 & 0xffff000000000000 | uVar8;
    uStack_110 = CONCAT44(uVar12,(uint)uStack_110);
    uVar10 = (uint)uStack_110;
  }
  puVar1 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_108 & 0xffffffffffff));
  *puVar1 = puStack_158;
  puVar1[1] = uStack_150;
  puVar7 = (undefined4 *)((uStack_110 & 0xffffffff) * 0x20 + 0x10 + (uStack_108 & 0xffffffffffff));
  *puVar7 = (undefined4)uStack_a8;
  puVar7[1] = uStack_a8._4_4_;
  puVar7[2] = (undefined4)uStack_a0;
  puVar7[3] = uStack_a0._4_4_;
  uStack_a0 = uStack_a0 & 0xffffffffffff;
  uStack_110 = CONCAT44(uStack_110._4_4_,(uint)uStack_110 + 1);
  puStack_158 = &UNK_1807e72c0;
  uStack_150 = CONCAT44(uStack_150._4_4_,7);
  puStack_f8 = (undefined8 *)&UNK_1807e71c4;
  uStack_f0._0_4_ = 4;
  FUN_180696d80(&uStack_110,&puStack_f8,&puStack_158,plVar11);
  puStack_f8 = (undefined8 *)&UNK_1807e7128;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,9);
  FUN_180697150(&uStack_110,&puStack_f8,param_5,plVar11);
  uStack_150 = 0x4050001807d7690;
  puStack_158 = (undefined *)0x4;
  uVar10 = (uint)uStack_98;
  if (uStack_98._4_4_ <= (uint)uStack_98) {
    if (uStack_98._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_98._4_4_ + 1 >> 1) + uStack_98._4_4_;
      if (uVar12 <= uStack_98._4_4_) goto code_r0x0001806795f8;
    }
    uVar8 = FUN_180697080(plVar11,uStack_90 & 0xffffffffffff,(ulonglong)uStack_98._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_90 = uStack_90 & 0xffff000000000000 | uVar8;
    uStack_98 = CONCAT44(uVar12,(uint)uStack_98);
    uVar10 = (uint)uStack_98;
  }
code_r0x0001806795f8:
  puVar1 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_90 & 0xffffffffffff));
  *puVar1 = puStack_158;
  puVar1[1] = uStack_150;
  puVar7 = (undefined4 *)((uStack_98 & 0xffffffff) * 0x20 + 0x10 + (uStack_90 & 0xffffffffffff));
  *puVar7 = (uint)uStack_110;
  puVar7[1] = uStack_110._4_4_;
  puVar7[2] = (undefined4)uStack_108;
  puVar7[3] = uStack_108._4_4_;
  uStack_108 = uStack_108 & 0xffffffffffff;
  uStack_b8 = 0;
  uStack_b0 = 0x3000000000000;
  puStack_f8 = (undefined8 *)&UNK_1807e70f8;
  uStack_f0._0_4_ = 8;
  uStack_98._0_4_ = (uint)uStack_98 + 1;
  FUN_180697150(&uStack_b8,&puStack_f8,param_2,plVar11);
  uStack_150._0_4_ = 6;
  puStack_158 = &UNK_1807e76c8;
  if (param_3 == '\0') {
    puStack_f8 = (undefined8 *)&UNK_1807c90a0;
    uStack_f0._0_4_ = 5;
  }
  else {
    puStack_f8 = (undefined8 *)&UNK_1807c90a8;
    uStack_f0._0_4_ = 4;
  }
  FUN_180696d80(&uStack_b8,&puStack_158,&puStack_f8,plVar11);
  uStack_150 = CONCAT44(uStack_150._4_4_,9);
  puStack_158 = &UNK_1807e76d0;
  if (param_4 == '\0') {
    puStack_f8 = (undefined8 *)&UNK_1807c90a0;
    uStack_f0 = CONCAT44(uStack_f0._4_4_,5);
  }
  else {
    puStack_f8 = (undefined8 *)&UNK_1807c90a8;
    uStack_f0 = CONCAT44(uStack_f0._4_4_,4);
  }
  FUN_180696d80(&uStack_b8,&puStack_158,&puStack_f8,plVar11);
  uStack_150 = 0x4050001807dd648;
  puStack_158 = (undefined *)0x4;
  if ((uStack_98._4_4_ <= (uint)uStack_98) &&
     ((uStack_98._4_4_ == 0 ||
      (uVar13 = (uStack_98._4_4_ + 1 >> 1) + uStack_98._4_4_, uStack_98._4_4_ < uVar13)))) {
    uVar8 = FUN_180697080(plVar11,uStack_90 & 0xffffffffffff,(ulonglong)uStack_98._4_4_ << 5,
                          (ulonglong)uVar13 << 5);
    uStack_90 = uStack_90 & 0xffff000000000000 | uVar8;
    uStack_98._4_4_ = uVar13;
  }
  puVar1 = (undefined8 *)((ulonglong)(uint)uStack_98 * 0x20 + (uStack_90 & 0xffffffffffff));
  *puVar1 = puStack_158;
  puVar1[1] = uStack_150;
  puVar1 = (undefined8 *)((ulonglong)(uint)uStack_98 * 0x20 + 0x10 + (uStack_90 & 0xffffffffffff));
  *puVar1 = uStack_b8;
  puVar1[1] = uStack_b0;
  lVar14 = 0;
  uStack_b0 = uStack_b0 & 0xffffffffffff;
  uStack_98 = CONCAT44(uStack_98._4_4_,(uint)uStack_98 + 1);
  uStack_148 = 0;
  uStack_140 = 0;
  pcStack_138 = (char *)0x0;
  puStack_130 = (undefined1 *)0x0;
  lStack_128 = 0;
  uStack_120 = 0x100;
  puStack_f8 = &uStack_148;
  uStack_f0 = 0;
  uStack_e8 = 0;
  uStack_e0 = 0;
  uStack_d8 = 0;
  uStack_d0 = 0;
  uStack_c8 = 0x200;
  uStack_c0 = 0x144;
  uStack_bc = 0;
  cVar5 = FUN_18063b3c0(&uStack_98,&puStack_f8);
  if (cVar5 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_e8);
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_160 = &UNK_1807e7378;
      uStack_168 = 0x725;
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e8170);
    }
  }
  else {
    free(uStack_e0);
    __3_YAXPEAX_Z(uStack_e8);
    if (lStack_128 - (longlong)puStack_130 < 1) {
      FUN_1805fbdb0(&uStack_148,1);
    }
    *puStack_130 = 0;
    uStack_e0 = 0xf;
    uStack_e8 = 0;
    puStack_f8 = (undefined8 *)((ulonglong)puStack_f8 & 0xffffffffffffff00);
    if (*pcStack_138 != '\0') {
      lVar14 = -1;
      do {
        lVar14 = lVar14 + 1;
      } while (pcStack_138[lVar14] != '\0');
    }
    FUN_180577de0(&puStack_f8,pcStack_138,lVar14);
    if (param_6 != &puStack_f8) {
      if ((undefined8 *)0xf < param_6[3]) {
        __3_YAXPEAX_Z(*param_6);
      }
      param_6[3] = (undefined8 *)0xf;
      param_6[2] = (undefined8 *)0x0;
      *(undefined1 *)param_6 = 0;
      FUN_180581c90(param_6,&puStack_f8);
    }
    if (0xf < uStack_e0) {
      __3_YAXPEAX_Z(puStack_f8);
    }
  }
  free(pcStack_138);
  __3_YAXPEAX_Z(uStack_140);
  plVar11 = plStack_80;
  if (plStack_80 != (longlong *)0x0) {
    if (*plStack_80 == 0) {
code_r0x000180679993:
      lVar14 = *plVar11;
      if ((lVar14 != 0) && (lVar14 == plVar11[2])) {
        *(undefined8 *)(lVar14 + 8) = 0;
      }
    }
    else {
      do {
        if (*plVar11 == plVar11[2]) goto code_r0x000180679993;
        lVar14 = *(longlong *)(*plVar11 + 0x10);
        free(*plVar11);
        *plVar11 = lVar14;
      } while (lVar14 != 0);
    }
    __3_YAXPEAX_Z(plVar11[4]);
    __3_YAXPEAX_Z(plVar11);
  }
  free(uStack_68);
  __3_YAXPEAX_Z(uStack_70);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_188);
  return;
}

