
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18067c7c0(undefined8 param_1,undefined *param_2,undefined4 param_3,undefined4 *param_4,
                  undefined8 param_5)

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
  undefined1 auStack_198 [32];
  undefined4 uStack_178;
  undefined *puStack_170;
  undefined *puStack_168;
  undefined8 uStack_160;
  undefined4 auStack_158 [2];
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
  undefined8 uStack_100;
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
  
  uStack_120 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_198;
  if (param_2 == (undefined *)0x0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      uStack_178 = 0x844;
      FUN_18057a4b0(uVar7,4,&UNK_1807dd578,&UNK_1807e8558);
    }
    goto code_r0x00018067ce2b;
  }
  lVar13 = 0;
  auStack_158[0] = 0;
  iVar6 = sscanf(param_2,&UNK_1807cc7a0,auStack_158);
  if (iVar6 != 2) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      uStack_178 = 0x850;
      puStack_170 = param_2;
      FUN_18057a4b0(uVar7,4,&UNK_1807e8580,&UNK_1807e8558);
    }
    goto code_r0x00018067ce2b;
  }
  FUN_1805fb460(&uStack_a8);
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_118 = 0;
  uStack_110 = 0x3000000000000;
  puStack_168 = &UNK_1807d7650;
  uStack_160 = CONCAT44(uStack_160._4_4_,7);
  FUN_180697150(&uStack_118,&puStack_168,0xbed,uStack_98);
  uStack_100 = 0xc05000000000000;
  uStack_108 = 0x20;
  puVar8 = (undefined4 *)FUN_1805fdc00(uStack_98,0x21);
  uVar4 = _UNK_1807e85ac;
  uVar3 = _UNK_1807e85a8;
  uVar2 = _UNK_1807e85a4;
  uStack_100 = uStack_100 & 0xffff000000000000 | (ulonglong)puVar8;
  *puVar8 = _UNK_1807e85a0;
  puVar8[1] = uVar2;
  puVar8[2] = uVar3;
  puVar8[3] = uVar4;
  uVar4 = _UNK_1807e85bc;
  uVar3 = _UNK_1807e85b8;
  uVar2 = _UNK_1807e85b4;
  puVar8[4] = _UNK_1807e85b0;
  puVar8[5] = uVar2;
  puVar8[6] = uVar3;
  puVar8[7] = uVar4;
  *(undefined1 *)(puVar8 + 8) = 0;
  uStack_160 = 0x4050001807e72b0;
  puStack_168 = (undefined *)0xb;
  uVar11 = 0x10;
  uVar10 = (uint)uStack_118;
  if (uStack_118._4_4_ <= (uint)uStack_118) {
    if (uStack_118._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_;
      if (uVar12 <= uStack_118._4_4_) goto code_r0x00018067ca00;
    }
    uVar9 = FUN_180697080(uStack_98,uStack_110 & 0xffffffffffff,(ulonglong)uStack_118._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_110 = uStack_110 & 0xffff000000000000 | uVar9;
    uStack_118 = CONCAT44(uVar12,(uint)uStack_118);
    uVar10 = (uint)uStack_118;
  }
code_r0x00018067ca00:
  puVar1 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_110 & 0xffffffffffff));
  *puVar1 = puStack_168;
  puVar1[1] = uStack_160;
  puVar8 = (undefined4 *)((uStack_118 & 0xffffffff) * 0x20 + 0x10 + (uStack_110 & 0xffffffffffff));
  *puVar8 = (undefined4)uStack_108;
  puVar8[1] = uStack_108._4_4_;
  puVar8[2] = (undefined4)uStack_100;
  puVar8[3] = uStack_100._4_4_;
  uStack_100 = uStack_100 & 0xffffffffffff;
  uStack_118 = CONCAT44(uStack_118._4_4_,(uint)uStack_118 + 1);
  puStack_168 = &UNK_1807e72c0;
  uStack_160 = CONCAT44(uStack_160._4_4_,7);
  puStack_f8 = (undefined8 *)&UNK_1807e71c4;
  uStack_f0._0_4_ = 4;
  FUN_180696d80(&uStack_118,&puStack_f8,&puStack_168,uStack_98);
  puStack_f8 = (undefined8 *)&UNK_1807e7128;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,9);
  FUN_180697150(&uStack_118,&puStack_f8,param_3,uStack_98);
  uStack_160 = 0x4050001807d7690;
  puStack_168 = (undefined *)0x4;
  uVar10 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar12 <= uStack_a8._4_4_) goto code_r0x00018067cb31;
    }
    uVar9 = FUN_180697080(uStack_98,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar9;
    uStack_a8 = CONCAT44(uVar12,(uint)uStack_a8);
    uVar10 = (uint)uStack_a8;
  }
code_r0x00018067cb31:
  puVar1 = (undefined8 *)((ulonglong)uVar10 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = puStack_168;
  puVar1[1] = uStack_160;
  puVar8 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar8 = (uint)uStack_118;
  puVar8[1] = uStack_118._4_4_;
  puVar8[2] = (undefined4)uStack_110;
  puVar8[3] = uStack_110._4_4_;
  uStack_110 = uStack_110 & 0xffffffffffff;
  uStack_b8 = 0;
  uStack_b0 = 0x3000000000000;
  puStack_f8 = (undefined8 *)&UNK_1807e70e8;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,0xb);
  uStack_a8._0_4_ = (uint)uStack_a8 + 1;
  FUN_180697150(&uStack_b8,&puStack_f8,*param_4,uStack_98);
  uStack_160 = 0x4050001807dd648;
  puStack_168 = (undefined *)0x4;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar11 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar11)))) {
    uVar9 = FUN_180697080(uStack_98,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar9;
    uStack_a8._4_4_ = uVar11;
  }
  puVar1 = (undefined8 *)((ulonglong)(uint)uStack_a8 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = puStack_168;
  puVar1[1] = uStack_160;
  puVar1 = (undefined8 *)((ulonglong)(uint)uStack_a8 * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = uStack_b8;
  puVar1[1] = uStack_b0;
  uStack_b0 = uStack_b0 & 0xffffffffffff;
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
  cVar5 = FUN_18063b3c0(&uStack_a8,&puStack_f8);
  if (cVar5 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_e8);
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_170 = &UNK_1807e7378;
      uStack_178 = 0x85f;
      FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807e8558);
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
      lVar13 = -1;
      do {
        lVar13 = lVar13 + 1;
      } while (pcStack_140[lVar13] != '\0');
    }
    FUN_180577de0(&puStack_f8,pcStack_140,lVar13);
    FUN_1805814e0(param_5,&puStack_f8);
    if (0xf < uStack_e0) {
      __3_YAXPEAX_Z(puStack_f8);
    }
  }
  free(pcStack_140);
  __3_YAXPEAX_Z(uStack_148);
  if (plStack_90 != (longlong *)0x0) {
    if (*plStack_90 == 0) {
code_r0x00018067cdf0:
      lVar13 = *plStack_90;
      if ((lVar13 != 0) && (lVar13 == plStack_90[2])) {
        *(undefined8 *)(lVar13 + 8) = 0;
      }
    }
    else {
      do {
        if (*plStack_90 == plStack_90[2]) goto code_r0x00018067cdf0;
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
code_r0x00018067ce2b:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_198);
  return;
}

