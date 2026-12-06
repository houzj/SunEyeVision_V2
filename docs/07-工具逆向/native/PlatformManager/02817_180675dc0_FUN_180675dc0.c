
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180675dc0(undefined8 param_1,undefined4 param_2,int param_3,undefined8 *param_4,
                  undefined4 param_5,undefined8 **param_6)

{
  undefined8 *puVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  char cVar4;
  undefined4 uVar5;
  int iVar6;
  int iVar7;
  longlong *plVar8;
  undefined4 *puVar9;
  ulonglong uVar10;
  undefined8 uVar11;
  uint uVar12;
  longlong *plVar13;
  uint uVar14;
  longlong lVar15;
  int iVar16;
  uint uVar17;
  undefined1 auStack_198 [32];
  undefined4 uStack_178;
  undefined *puStack_170;
  undefined *puStack_168;
  undefined8 uStack_160;
  undefined8 uStack_150;
  undefined8 uStack_148;
  char *pcStack_140;
  undefined1 *puStack_138;
  longlong lStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  ulonglong uStack_100;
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
  
  uStack_120 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_198;
  uStack_a8 = 0;
  plVar13 = (longlong *)0x0;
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
  plVar8 = (longlong *)__2_YAPEAX_K_Z(0x28);
  if (plVar8 != (longlong *)0x0) {
    *plVar8 = 0;
    plVar8[1] = 0x10000;
    plVar8[2] = 0;
    plVar8[3] = 0;
    plVar8[4] = 0;
    plVar13 = plVar8;
  }
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_118 = 0;
  uStack_110 = 0x3000000000000;
  puStack_168 = &UNK_1807d7650;
  uStack_160 = CONCAT44(uStack_160._4_4_,7);
  plStack_98 = plVar13;
  plStack_90 = plVar13;
  FUN_180697150(&uStack_118,&puStack_168,0xbdd,plVar13);
  uStack_b0 = 0xc05000000000000;
  uStack_b8 = 0x19;
  puVar9 = (undefined4 *)FUN_1805fdc00(plVar13,0x1a);
  uVar3 = _UNK_1807e7de4;
  uVar2 = _UNK_1807e7de0;
  uVar5 = _UNK_1807e7ddc;
  uStack_b0 = uStack_b0 & 0xffff000000000000 | (ulonglong)puVar9;
  *puVar9 = _UNK_1807e7dd8;
  puVar9[1] = uVar5;
  puVar9[2] = uVar2;
  puVar9[3] = uVar3;
  *(undefined8 *)(puVar9 + 4) = _UNK_1807e7de8;
  *(undefined1 *)(puVar9 + 6) = UNK_1807e7df0;
  *(undefined1 *)((longlong)puVar9 + 0x19) = 0;
  uStack_160 = 0x4050001807e72b0;
  puStack_168 = (undefined *)0xb;
  uVar14 = 0x10;
  uVar12 = (uint)uStack_118;
  if (uStack_118._4_4_ <= (uint)uStack_118) {
    if (uStack_118._4_4_ == 0) {
      uVar17 = 0x10;
    }
    else {
      uVar17 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_;
      if (uVar17 <= uStack_118._4_4_) goto code_r0x000180675fcb;
    }
    uVar10 = FUN_180697080(plVar13,uStack_110 & 0xffffffffffff,(ulonglong)uStack_118._4_4_ << 5,
                           (ulonglong)uVar17 << 5);
    uStack_110 = uStack_110 & 0xffff000000000000 | uVar10;
    uStack_118 = CONCAT44(uVar17,(uint)uStack_118);
    uVar12 = (uint)uStack_118;
  }
code_r0x000180675fcb:
  puVar1 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_110 & 0xffffffffffff));
  *puVar1 = puStack_168;
  puVar1[1] = uStack_160;
  puVar9 = (undefined4 *)((uStack_118 & 0xffffffff) * 0x20 + 0x10 + (uStack_110 & 0xffffffffffff));
  *puVar9 = (undefined4)uStack_b8;
  puVar9[1] = uStack_b8._4_4_;
  puVar9[2] = (undefined4)uStack_b0;
  puVar9[3] = uStack_b0._4_4_;
  uStack_b0 = uStack_b0 & 0xffffffffffff;
  uStack_118 = CONCAT44(uStack_118._4_4_,(uint)uStack_118 + 1);
  puStack_168 = &UNK_1807e72c0;
  uStack_160 = CONCAT44(uStack_160._4_4_,7);
  puStack_f8 = (undefined8 *)&UNK_1807e71c4;
  uStack_f0._0_4_ = 4;
  FUN_180696d80(&uStack_118,&puStack_f8,&puStack_168,plVar13);
  puStack_f8 = (undefined8 *)&UNK_1807e7128;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,9);
  FUN_180697150(&uStack_118,&puStack_f8,param_5,plVar13);
  uStack_160 = 0x4050001807d7690;
  puStack_168 = (undefined *)0x4;
  uVar12 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar17 = 0x10;
    }
    else {
      uVar17 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar17 <= uStack_a8._4_4_) goto code_r0x000180676111;
    }
    uVar10 = FUN_180697080(plVar13,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                           (ulonglong)uVar17 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar10;
    uStack_a8 = CONCAT44(uVar17,(uint)uStack_a8);
    uVar12 = (uint)uStack_a8;
  }
code_r0x000180676111:
  puVar1 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = puStack_168;
  puVar1[1] = uStack_160;
  puVar9 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar9 = (uint)uStack_118;
  puVar9[1] = uStack_118._4_4_;
  puVar9[2] = (undefined4)uStack_110;
  puVar9[3] = uStack_110._4_4_;
  uStack_110 = uStack_110 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_108 = 0;
  uStack_100 = 0x3000000000000;
  puStack_f8 = (undefined8 *)&UNK_1807e70e8;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,0xb);
  FUN_180697150(&uStack_108,&puStack_f8,param_2,plVar13);
  iVar7 = 0;
  uVar5 = 0;
  iVar16 = 0;
  if (param_3 == 1) {
    if (0xf < (ulonglong)param_4[3]) {
      param_4 = (undefined8 *)*param_4;
    }
    uVar5 = atoi(param_4);
    iVar6 = iVar7;
    iVar7 = iVar16;
  }
  else if (param_3 == 4) {
    if (0xf < (ulonglong)param_4[3]) {
      param_4 = (undefined8 *)*param_4;
    }
    iVar6 = atoi(param_4);
    iVar7 = 0;
    uVar5 = 0;
  }
  else {
    iVar6 = iVar16;
    if (param_3 == 8) {
      if (0xf < (ulonglong)param_4[3]) {
        param_4 = (undefined8 *)*param_4;
      }
      iVar7 = atoi(param_4);
    }
  }
  puStack_f8 = (undefined8 *)&UNK_1807e73d0;
  uStack_f0._0_4_ = 8;
  FUN_180697150(&uStack_108,&puStack_f8,uVar5,plVar13);
  uStack_160 = CONCAT44(uStack_160._4_4_,10);
  if (iVar6 == 1) {
    puStack_f8 = (undefined8 *)&UNK_1807c90a8;
    uStack_f0._0_4_ = 4;
  }
  else {
    puStack_f8 = (undefined8 *)&UNK_1807c90a0;
    uStack_f0._0_4_ = 5;
  }
  puStack_168 = &UNK_1807e73f0;
  FUN_180696d80(&uStack_108,&puStack_168,&puStack_f8,plVar13);
  puStack_f8 = (undefined8 *)&UNK_1807e7400;
  uStack_f0._0_4_ = 8;
  FUN_180697150(&uStack_108,&puStack_f8,iVar7,plVar13);
  puStack_f8 = (undefined8 *)&UNK_1807e7f50;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,7);
  FUN_180697150(&uStack_108,&puStack_f8,param_3,plVar13);
  uStack_160 = 0x4050001807dd648;
  puStack_168 = (undefined *)0x4;
  uVar12 = (uint)uStack_a8;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar14 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar14)))) {
    uVar10 = FUN_180697080(plVar13,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                           (ulonglong)uVar14 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar10;
    uStack_a8 = CONCAT44(uVar14,(uint)uStack_a8);
    uVar12 = (uint)uStack_a8;
  }
  puVar1 = (undefined8 *)((ulonglong)uVar12 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = puStack_168;
  puVar1[1] = uStack_160;
  puVar1 = (undefined8 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = uStack_108;
  puVar1[1] = uStack_100;
  lVar15 = 0;
  uStack_100 = uStack_100 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_150 = 0;
  uStack_148 = 0;
  pcStack_140 = (char *)0x0;
  puStack_138 = (undefined1 *)0x0;
  lStack_130 = 0;
  uStack_128 = 0x100;
  puStack_f8 = &uStack_150;
  uStack_f0 = 0;
  uStack_e8 = 0;
  uStack_e0 = 0;
  uStack_d8 = 0;
  uStack_d0 = 0;
  uStack_c8 = 0x200;
  uStack_c0 = 0x144;
  uStack_bc = 0;
  cVar4 = FUN_18063b3c0(&uStack_a8,&puStack_f8);
  if (cVar4 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_e8);
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar11 = FUN_18057a310();
      puStack_170 = &UNK_1807e7378;
      uStack_178 = 0x5c6;
      FUN_18057a4b0(uVar11,4,&UNK_1807cc748,&UNK_1807e7e50);
    }
  }
  else {
    free(uStack_e0);
    __3_YAXPEAX_Z(uStack_e8);
    if (lStack_130 - (longlong)puStack_138 < 1) {
      FUN_1805fbdb0(&uStack_150,1);
    }
    *puStack_138 = 0;
    uStack_e0 = 0xf;
    uStack_e8 = 0;
    puStack_f8 = (undefined8 *)((ulonglong)puStack_f8 & 0xffffffffffffff00);
    if (*pcStack_140 != '\0') {
      lVar15 = -1;
      do {
        lVar15 = lVar15 + 1;
      } while (pcStack_140[lVar15] != '\0');
    }
    FUN_180577de0(&puStack_f8,pcStack_140,lVar15);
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
  free(pcStack_140);
  __3_YAXPEAX_Z(uStack_148);
  plVar13 = plStack_90;
  if (plStack_90 != (longlong *)0x0) {
    if (*plStack_90 == 0) {
code_r0x000180676536:
      lVar15 = *plVar13;
      if ((lVar15 != 0) && (lVar15 == plVar13[2])) {
        *(undefined8 *)(lVar15 + 8) = 0;
      }
    }
    else {
      do {
        if (*plVar13 == plVar13[2]) goto code_r0x000180676536;
        lVar15 = *(longlong *)(*plVar13 + 0x10);
        free(*plVar13);
        *plVar13 = lVar15;
      } while (lVar15 != 0);
    }
    __3_YAXPEAX_Z(plVar13[4]);
    __3_YAXPEAX_Z(plVar13);
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_198);
  return;
}

