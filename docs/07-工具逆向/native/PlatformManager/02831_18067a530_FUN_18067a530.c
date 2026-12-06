
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18067a530(undefined8 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
                  undefined8 **param_5)

{
  undefined4 *puVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  char cVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  undefined8 uVar9;
  uint uVar10;
  longlong *plVar11;
  uint uVar12;
  uint uVar13;
  longlong lVar14;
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
  ulonglong uStack_a0;
  longlong *plStack_98;
  longlong *plStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined4 uStack_58;
  undefined8 uStack_50;
  ulonglong uStack_48;
  
  uStack_128 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_198;
  uStack_a8 = 0;
  plVar11 = (longlong *)0x0;
  uStack_a0 = 0;
  plStack_98 = (longlong *)0x0;
  plStack_90 = (longlong *)0x0;
  uStack_88 = 0;
  uStack_80 = 0;
  uStack_78 = 0;
  uStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0x400;
  uStack_58 = 0;
  uStack_50 = 0;
  plVar6 = (longlong *)__2_YAPEAX_K_Z(0x28);
  if (plVar6 != (longlong *)0x0) {
    *plVar6 = 0;
    plVar6[1] = 0x10000;
    plVar6[2] = 0;
    plVar6[3] = 0;
    plVar6[4] = 0;
    plVar11 = plVar6;
  }
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_120 = 0;
  uStack_118 = 0x3000000000000;
  puStack_168 = &UNK_1807d7650;
  uStack_160 = CONCAT44(uStack_160._4_4_,7);
  plStack_98 = plVar11;
  plStack_90 = plVar11;
  FUN_180697150(&uStack_120,&puStack_168,0xbe9,plVar11);
  uStack_108 = 0xc05000000000000;
  uStack_110 = 0x36;
  puVar7 = (undefined8 *)FUN_1805fdc00(plVar11,0x37);
  uVar9 = _UNK_1807e8310;
  uStack_108 = uStack_108 & 0xffff000000000000 | (ulonglong)puVar7;
  *puVar7 = _UNK_1807e8308;
  puVar7[1] = uVar9;
  uVar4 = _UNK_1807e8324;
  uVar3 = _UNK_1807e8320;
  uVar2 = _UNK_1807e831c;
  *(undefined4 *)(puVar7 + 2) = _UNK_1807e8318;
  *(undefined4 *)((longlong)puVar7 + 0x14) = uVar2;
  *(undefined4 *)(puVar7 + 3) = uVar3;
  *(undefined4 *)((longlong)puVar7 + 0x1c) = uVar4;
  uVar4 = _UNK_1807e8334;
  uVar3 = _UNK_1807e8330;
  uVar2 = _UNK_1807e832c;
  *(undefined4 *)(puVar7 + 4) = _UNK_1807e8328;
  *(undefined4 *)((longlong)puVar7 + 0x24) = uVar2;
  *(undefined4 *)(puVar7 + 5) = uVar3;
  *(undefined4 *)((longlong)puVar7 + 0x2c) = uVar4;
  *(undefined4 *)(puVar7 + 6) = _UNK_1807e8338;
  *(undefined2 *)((longlong)puVar7 + 0x34) = _UNK_1807e833c;
  *(undefined1 *)((longlong)puVar7 + 0x36) = 0;
  uStack_160 = 0x4050001807e72b0;
  puStack_168 = (undefined *)0xb;
  uVar13 = 0x10;
  uVar10 = (uint)uStack_120;
  if (uStack_120._4_4_ <= (uint)uStack_120) {
    if (uStack_120._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
      if (uVar12 <= uStack_120._4_4_) goto code_r0x00018067a751;
    }
    uVar8 = FUN_180697080(plVar11,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar8;
    uStack_120 = CONCAT44(uVar12,(uint)uStack_120);
    uVar10 = (uint)uStack_120;
  }
code_r0x00018067a751:
  puVar7 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar7 = puStack_168;
  puVar7[1] = uStack_160;
  puVar1 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff));
  *puVar1 = (undefined4)uStack_110;
  puVar1[1] = uStack_110._4_4_;
  puVar1[2] = (undefined4)uStack_108;
  puVar1[3] = uStack_108._4_4_;
  uStack_108 = uStack_108 & 0xffffffffffff;
  uStack_120 = CONCAT44(uStack_120._4_4_,(uint)uStack_120 + 1);
  puStack_168 = &UNK_1807e72c0;
  uStack_160 = CONCAT44(uStack_160._4_4_,7);
  puStack_f8 = (undefined8 *)&UNK_1807e71c4;
  uStack_f0._0_4_ = 4;
  FUN_180696d80(&uStack_120,&puStack_f8,&puStack_168,plVar11);
  puStack_f8 = (undefined8 *)&UNK_1807e7128;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,9);
  FUN_180697150(&uStack_120,&puStack_f8,param_4,plVar11);
  uStack_160 = 0x4050001807d7690;
  puStack_168 = (undefined *)0x4;
  uVar10 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar12 <= uStack_a8._4_4_) goto code_r0x00018067a887;
    }
    uVar8 = FUN_180697080(plVar11,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar8;
    uStack_a8 = CONCAT44(uVar12,(uint)uStack_a8);
    uVar10 = (uint)uStack_a8;
  }
code_r0x00018067a887:
  puVar7 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar7 = puStack_168;
  puVar7[1] = uStack_160;
  puVar1 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = (uint)uStack_120;
  puVar1[1] = uStack_120._4_4_;
  puVar1[2] = (undefined4)uStack_118;
  puVar1[3] = uStack_118._4_4_;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_b8 = 0;
  uStack_b0 = 0x3000000000000;
  puStack_f8 = (undefined8 *)&UNK_1807e7278;
  uStack_f0._0_4_ = 0xb;
  uStack_a8._0_4_ = (uint)uStack_a8 + 1;
  FUN_180697150(&uStack_b8,&puStack_f8,param_2,plVar11);
  puStack_f8 = (undefined8 *)&UNK_1807e7288;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,0xb);
  FUN_180697150(&uStack_b8,&puStack_f8,param_3,plVar11);
  uStack_160 = 0x4050001807dd648;
  puStack_168 = (undefined *)0x4;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar13 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar13)))) {
    uVar8 = FUN_180697080(plVar11,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar13 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar8;
    uStack_a8._4_4_ = uVar13;
  }
  puVar7 = (undefined8 *)((ulonglong)(uint)uStack_a8 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar7 = puStack_168;
  puVar7[1] = uStack_160;
  puVar7 = (undefined8 *)((ulonglong)(uint)uStack_a8 * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar7 = uStack_b8;
  puVar7[1] = uStack_b0;
  uStack_b0 = uStack_b0 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_158 = 0;
  uStack_150 = 0;
  pcStack_148 = (char *)0x0;
  puStack_140 = (undefined1 *)0x0;
  lStack_138 = 0;
  uStack_130 = 0x100;
  puStack_f8 = &uStack_158;
  uStack_f0 = 0;
  uStack_e8 = 0;
  uStack_e0 = 0;
  uStack_d8 = 0;
  uStack_d0 = 0;
  uStack_c8 = 0x200;
  uStack_c0 = 0x144;
  uStack_bc = 0;
  cVar5 = FUN_18063b3c0(&uStack_a8,&puStack_f8);
  if (cVar5 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_e8);
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_170 = &UNK_1807e7378;
      uStack_178 = 0x777;
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e8340);
    }
  }
  else {
    free(uStack_e0);
    __3_YAXPEAX_Z(uStack_e8);
    if (lStack_138 - (longlong)puStack_140 < 1) {
      FUN_1805fbdb0(&uStack_158,1);
    }
    *puStack_140 = 0;
    uStack_e0 = 0xf;
    uStack_e8 = 0;
    puStack_f8 = (undefined8 *)((ulonglong)puStack_f8 & 0xffffffffffffff00);
    if (*pcStack_148 == '\0') {
      lVar14 = 0;
    }
    else {
      lVar14 = -1;
      do {
        lVar14 = lVar14 + 1;
      } while (pcStack_148[lVar14] != '\0');
    }
    FUN_180577de0(&puStack_f8,pcStack_148,lVar14);
    if (param_5 != &puStack_f8) {
      if ((undefined8 *)0xf < param_5[3]) {
        __3_YAXPEAX_Z(*param_5);
      }
      param_5[3] = (undefined8 *)0xf;
      param_5[2] = (undefined8 *)0x0;
      *(undefined1 *)param_5 = 0;
      FUN_180581c90(param_5,&puStack_f8);
    }
    if (0xf < uStack_e0) {
      __3_YAXPEAX_Z(puStack_f8);
    }
  }
  free(pcStack_148);
  __3_YAXPEAX_Z(uStack_150);
  plVar11 = plStack_90;
  if (plStack_90 != (longlong *)0x0) {
    if (*plStack_90 == 0) {
code_r0x00018067aba2:
      lVar14 = *plVar11;
      if ((lVar14 != 0) && (lVar14 == plVar11[2])) {
        *(undefined8 *)(lVar14 + 8) = 0;
      }
    }
    else {
      do {
        if (*plVar11 == plVar11[2]) goto code_r0x00018067aba2;
        lVar14 = *(longlong *)(*plVar11 + 0x10);
        free(*plVar11);
        *plVar11 = lVar14;
      } while (lVar14 != 0);
    }
    __3_YAXPEAX_Z(plVar11[4]);
    __3_YAXPEAX_Z(plVar11);
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_198);
  return;
}

