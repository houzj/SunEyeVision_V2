
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18067b8d0(undefined8 param_1,undefined *param_2,undefined4 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined4 *puVar8;
  ulonglong uVar9;
  uint uVar10;
  uint uVar11;
  uint uVar12;
  longlong lVar13;
  undefined1 auStack_1a8 [32];
  undefined4 *puStack_188;
  undefined *puStack_180;
  undefined *puStack_178;
  undefined8 uStack_170;
  undefined4 uStack_168;
  undefined4 uStack_164;
  undefined4 auStack_160 [2];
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
  undefined8 uStack_98;
  longlong *plStack_90;
  undefined8 uStack_80;
  undefined8 uStack_78;
  ulonglong uStack_48;
  
  uStack_128 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  if (param_2 == (undefined *)0x0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_188 = (undefined4 *)CONCAT44(puStack_188._4_4_,0x7f2);
      FUN_18057a4b0(uVar7,4,&UNK_1807dd578,&UNK_1807e8450);
    }
    goto code_r0x00018067bf6b;
  }
  lVar13 = 0;
  auStack_160[0] = 0;
  uStack_164 = 0;
  uStack_168 = 0;
  puStack_188 = &uStack_168;
  iVar6 = sscanf(param_2,&UNK_1807e8478,auStack_160,&uStack_164);
  if (iVar6 != 3) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_188 = (undefined4 *)CONCAT44(puStack_188._4_4_,0x800);
      puStack_180 = param_2;
      FUN_18057a4b0(uVar7,4,&UNK_1807e8488,&UNK_1807e8450);
    }
    goto code_r0x00018067bf6b;
  }
  FUN_1805fb460(&uStack_a8);
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_120 = 0;
  uStack_118 = 0x3000000000000;
  puStack_178 = &UNK_1807d7650;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  FUN_180697150(&uStack_120,&puStack_178,0xbeb,uStack_98);
  uStack_108 = 0xc05000000000000;
  uStack_110 = 0x19;
  puVar8 = (undefined4 *)FUN_1805fdc00(uStack_98,0x1a);
  uVar4 = _UNK_1807e84bc;
  uVar3 = _UNK_1807e84b8;
  uVar2 = _UNK_1807e84b4;
  uStack_108 = uStack_108 & 0xffff000000000000 | (ulonglong)puVar8;
  *puVar8 = _UNK_1807e84b0;
  puVar8[1] = uVar2;
  puVar8[2] = uVar3;
  puVar8[3] = uVar4;
  *(undefined8 *)(puVar8 + 4) = _UNK_1807e84c0;
  *(undefined1 *)(puVar8 + 6) = UNK_1807e84c8;
  *(undefined1 *)((longlong)puVar8 + 0x19) = 0;
  uStack_170 = 0x4050001807e72b0;
  puStack_178 = (undefined *)0xb;
  uVar11 = 0x10;
  uVar10 = (uint)uStack_120;
  if (uStack_120._4_4_ <= (uint)uStack_120) {
    if (uStack_120._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
      if (uVar12 <= uStack_120._4_4_) goto code_r0x00018067bb2f;
    }
    uVar9 = FUN_180697080(uStack_98,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar9;
    uStack_120 = CONCAT44(uVar12,(uint)uStack_120);
    uVar10 = (uint)uStack_120;
  }
code_r0x00018067bb2f:
  puVar1 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar1 = puStack_178;
  puVar1[1] = uStack_170;
  puVar8 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff));
  *puVar8 = (undefined4)uStack_110;
  puVar8[1] = uStack_110._4_4_;
  puVar8[2] = (undefined4)uStack_108;
  puVar8[3] = uStack_108._4_4_;
  uStack_108 = uStack_108 & 0xffffffffffff;
  uStack_120 = CONCAT44(uStack_120._4_4_,(uint)uStack_120 + 1);
  puStack_178 = &UNK_1807e72c0;
  uStack_170 = CONCAT44(uStack_170._4_4_,7);
  puStack_f8 = (undefined8 *)&UNK_1807e71c4;
  uStack_f0._0_4_ = 4;
  FUN_180696d80(&uStack_120,&puStack_f8,&puStack_178,uStack_98);
  puStack_f8 = (undefined8 *)&UNK_1807e7128;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,9);
  FUN_180697150(&uStack_120,&puStack_f8,param_3,uStack_98);
  uStack_170 = 0x4050001807d7690;
  puStack_178 = (undefined *)0x4;
  uVar10 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar12 <= uStack_a8._4_4_) goto code_r0x00018067bc4c;
    }
    uVar9 = FUN_180697080(uStack_98,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar9;
    uStack_a8 = CONCAT44(uVar12,(uint)uStack_a8);
    uVar10 = (uint)uStack_a8;
  }
code_r0x00018067bc4c:
  puVar1 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = puStack_178;
  puVar1[1] = uStack_170;
  puVar8 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar8 = (uint)uStack_120;
  puVar8[1] = uStack_120._4_4_;
  puVar8[2] = (undefined4)uStack_118;
  puVar8[3] = uStack_118._4_4_;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_b8 = 0;
  uStack_b0 = 0x3000000000000;
  puStack_f8 = (undefined8 *)&UNK_1807e70e8;
  uStack_f0._0_4_ = 0xb;
  uStack_a8._0_4_ = (uint)uStack_a8 + 1;
  FUN_1806973f0(&uStack_b8,&puStack_f8,uStack_164,uStack_98);
  puStack_f8 = (undefined8 *)&UNK_1807e7734;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,5);
  FUN_1806973f0(&uStack_b8,&puStack_f8,uStack_168,uStack_98);
  uStack_170 = 0x4050001807dd648;
  puStack_178 = (undefined *)0x4;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar11 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar11)))) {
    uVar9 = FUN_180697080(uStack_98,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar9;
    uStack_a8._4_4_ = uVar11;
  }
  puVar1 = (undefined8 *)((ulonglong)(uint)uStack_a8 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = puStack_178;
  puVar1[1] = uStack_170;
  puVar1 = (undefined8 *)((ulonglong)(uint)uStack_a8 * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = uStack_b8;
  puVar1[1] = uStack_b0;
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
      uVar7 = FUN_18057a310();
      puStack_180 = &UNK_1807e7378;
      puStack_188 = (undefined4 *)CONCAT44(puStack_188._4_4_,0x811);
      FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807e8450);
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
    if (*pcStack_148 != '\0') {
      lVar13 = -1;
      do {
        lVar13 = lVar13 + 1;
      } while (pcStack_148[lVar13] != '\0');
    }
    FUN_180577de0(&puStack_f8,pcStack_148,lVar13);
    FUN_1805814e0(param_4,&puStack_f8);
    if (0xf < uStack_e0) {
      __3_YAXPEAX_Z(puStack_f8);
    }
  }
  free(pcStack_148);
  __3_YAXPEAX_Z(uStack_150);
  if (plStack_90 != (longlong *)0x0) {
    if (*plStack_90 == 0) {
code_r0x00018067bf30:
      lVar13 = *plStack_90;
      if ((lVar13 != 0) && (lVar13 == plStack_90[2])) {
        *(undefined8 *)(lVar13 + 8) = 0;
      }
    }
    else {
      do {
        if (*plStack_90 == plStack_90[2]) goto code_r0x00018067bf30;
        lVar13 = *(longlong *)(*plStack_90 + 0x10);
        free(*plStack_90);
        *plStack_90 = lVar13;
      } while (lVar13 != 0);
    }
    __3_YAXPEAX_Z(plStack_90[4]);
    __3_YAXPEAX_Z(plStack_90);
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
code_r0x00018067bf6b:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1a8);
  return;
}

