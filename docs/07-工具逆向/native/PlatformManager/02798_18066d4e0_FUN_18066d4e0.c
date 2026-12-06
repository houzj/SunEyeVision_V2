
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18066d4e0(undefined8 param_1,undefined4 param_2,undefined4 param_3,longlong param_4,
                  undefined8 **param_5)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  char cVar4;
  undefined8 uVar5;
  undefined4 *puVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  uint uVar9;
  uint uVar10;
  ulonglong uVar11;
  uint uVar12;
  longlong lVar13;
  undefined1 auStack_1b8 [32];
  undefined4 uStack_198;
  undefined *puStack_190;
  undefined *puStack_188;
  undefined8 uStack_180;
  undefined4 uStack_178;
  undefined8 uStack_170;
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
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined8 *puStack_e8;
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  ulonglong uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined8 uStack_b8;
  undefined4 uStack_b0;
  undefined1 uStack_ac;
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_80;
  undefined8 uStack_78;
  ulonglong uStack_48;
  
  uStack_138 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1b8;
  uStack_178 = param_3;
  if (param_4 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_198 = 0x338;
      FUN_18057a4b0(uVar5,4,&UNK_1807e7978,&UNK_1807e7950);
    }
    goto code_r0x00018066dc27;
  }
  FUN_1805fb460(&uStack_a8);
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_170 = uStack_98;
  uStack_130 = 0;
  uStack_128 = 0x3000000000000;
  puStack_188 = &UNK_1807d7650;
  uStack_180 = CONCAT44(uStack_180._4_4_,7);
  FUN_180697150(&uStack_130,&puStack_188,0xbd3,uStack_98);
  uStack_f8 = 0xc05000000000000;
  uStack_100 = 0x15;
  puVar6 = (undefined4 *)FUN_1805fdc00(uStack_98,0x16);
  uVar3 = _UNK_1807e78bc;
  uVar2 = _UNK_1807e78b8;
  uVar1 = _UNK_1807e78b4;
  uStack_f8 = uStack_f8 & 0xffff000000000000 | (ulonglong)puVar6;
  *puVar6 = _UNK_1807e78b0;
  puVar6[1] = uVar1;
  puVar6[2] = uVar2;
  puVar6[3] = uVar3;
  puVar6[4] = _UNK_1807e78c0;
  *(undefined1 *)(puVar6 + 5) = UNK_1807e78c4;
  *(undefined1 *)((longlong)puVar6 + 0x15) = 0;
  uStack_180 = 0x4050001807e72b0;
  puStack_188 = (undefined *)0xb;
  uVar12 = 0x10;
  uVar9 = (uint)uStack_130;
  if (uStack_130._4_4_ <= (uint)uStack_130) {
    if (uStack_130._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_130._4_4_ + 1 >> 1) + uStack_130._4_4_;
      if (uVar10 <= uStack_130._4_4_) goto code_r0x00018066d6c1;
    }
    uVar7 = FUN_180697080(uStack_98,uStack_128 & 0xffffffffffff,(ulonglong)uStack_130._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_128 = uStack_128 & 0xffff000000000000 | uVar7;
    uStack_130 = CONCAT44(uVar10,(uint)uStack_130);
    uVar9 = (uint)uStack_130;
  }
code_r0x00018066d6c1:
  puVar8 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_128 & 0xffffffffffff));
  *puVar8 = puStack_188;
  puVar8[1] = uStack_180;
  puVar6 = (undefined4 *)((uStack_130 & 0xffffffff) * 0x20 + 0x10 + (uStack_128 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_100;
  puVar6[1] = uStack_100._4_4_;
  puVar6[2] = (undefined4)uStack_f8;
  puVar6[3] = uStack_f8._4_4_;
  uStack_f8 = uStack_f8 & 0xffffffffffff;
  uStack_130 = CONCAT44(uStack_130._4_4_,(uint)uStack_130 + 1);
  puStack_188 = &UNK_1807e72c0;
  uStack_180 = CONCAT44(uStack_180._4_4_,7);
  puStack_e8 = (undefined8 *)&UNK_1807e71c4;
  uStack_e0._0_4_ = 4;
  FUN_180696d80(&uStack_130,&puStack_e8,&puStack_188,uStack_98);
  puStack_e8 = (undefined8 *)&UNK_1807e7128;
  uStack_e0 = CONCAT44(uStack_e0._4_4_,9);
  FUN_180697150(&uStack_130,&puStack_e8,param_2,uStack_98);
  uStack_180 = 0x4050001807d7690;
  puStack_188 = (undefined *)0x4;
  uVar9 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar10 <= uStack_a8._4_4_) goto code_r0x00018066d7f5;
    }
    uVar7 = FUN_180697080(uStack_98,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar7;
    uStack_a8 = CONCAT44(uVar10,(uint)uStack_a8);
    uVar9 = (uint)uStack_a8;
  }
code_r0x00018066d7f5:
  puVar8 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar8 = puStack_188;
  puVar8[1] = uStack_180;
  puVar6 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar6 = (uint)uStack_130;
  puVar6[1] = uStack_130._4_4_;
  puVar6[2] = (undefined4)uStack_128;
  puVar6[3] = uStack_128._4_4_;
  uStack_128 = uStack_128 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_120 = 0;
  uStack_118 = 0x3000000000000;
  puStack_e8 = (undefined8 *)&UNK_1807e70f8;
  uStack_e0 = CONCAT44(uStack_e0._4_4_,8);
  FUN_180697150(&uStack_120,&puStack_e8,uStack_178,uStack_98);
  uStack_110 = 0;
  lVar13 = -1;
  uVar7 = 0xffffffffffffffff;
  do {
    uVar11 = uVar7;
    uVar7 = uVar11 + 1;
  } while (*(char *)(param_4 + uVar7) != '\0');
  if ((uint)uVar7 < 0xe) {
    uStack_108 = CONCAT26(0x1c05,(uint6)(byte)(0xd - (char)uVar7) << 0x28);
    puVar8 = &uStack_110;
  }
  else {
    uStack_108 = 0xc05000000000000;
    uStack_110 = uVar7 & 0xffffffff;
    puVar8 = (undefined8 *)FUN_1805fdc00(uStack_98,(int)uVar11 + 2);
    uStack_108 = uStack_108 & 0xffff000000000000 | (ulonglong)puVar8;
  }
  func_0x000180746604(puVar8,param_4,uVar7 & 0xffffffff);
  uVar5 = uStack_170;
  *(undefined1 *)((longlong)puVar8 + (uVar7 & 0xffffffff)) = 0;
  uStack_180 = 0x4050001807e773c;
  puStack_188 = (undefined *)0x4;
  uVar9 = (uint)uStack_120;
  if (uStack_120._4_4_ <= (uint)uStack_120) {
    if (uStack_120._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
      if (uVar10 <= uStack_120._4_4_) goto code_r0x00018066d98b;
    }
    uVar7 = FUN_180697080(uStack_170,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar7;
    uStack_120 = CONCAT44(uVar10,(uint)uStack_120);
    uVar9 = (uint)uStack_120;
  }
code_r0x00018066d98b:
  puVar8 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar8 = puStack_188;
  puVar8[1] = uStack_180;
  puVar6 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_110;
  puVar6[1] = uStack_110._4_4_;
  puVar6[2] = (undefined4)uStack_108;
  puVar6[3] = uStack_108._4_4_;
  uStack_108 = uStack_108 & 0xffffffffffff;
  uStack_120 = CONCAT44(uStack_120._4_4_,(uint)uStack_120 + 1);
  uStack_180 = 0x4050001807dd648;
  puStack_188 = (undefined *)0x4;
  uVar9 = (uint)uStack_a8;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar12 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar12)))) {
    uVar7 = FUN_180697080(uVar5,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar7;
    uStack_a8 = CONCAT44(uVar12,(uint)uStack_a8);
    uVar9 = (uint)uStack_a8;
  }
  puVar8 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar8 = puStack_188;
  puVar8[1] = uStack_180;
  puVar8 = (undefined8 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar8 = uStack_120;
  puVar8[1] = uStack_118;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_168 = 0;
  uStack_160 = 0;
  pcStack_158 = (char *)0x0;
  puStack_150 = (undefined1 *)0x0;
  lStack_148 = 0;
  uStack_140 = 0x100;
  puStack_e8 = &uStack_168;
  uStack_e0 = 0;
  uStack_d8 = 0;
  uStack_d0 = 0;
  uStack_c8 = 0;
  uStack_c0 = 0;
  uStack_b8 = 0x200;
  uStack_b0 = 0x144;
  uStack_ac = 0;
  cVar4 = FUN_18063b3c0(&uStack_a8,&puStack_e8);
  if (cVar4 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_d8);
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar5 = FUN_18057a310();
      puStack_190 = &UNK_1807e7378;
      uStack_198 = 0x34b;
      FUN_18057a4b0(uVar5,4,&UNK_1807cc748,&UNK_1807e7950);
    }
  }
  else {
    free(uStack_d0);
    __3_YAXPEAX_Z(uStack_d8);
    if (lStack_148 - (longlong)puStack_150 < 1) {
      FUN_1805fbdb0(&uStack_168,1);
    }
    *puStack_150 = 0;
    uStack_d0 = 0xf;
    uStack_d8 = 0;
    puStack_e8 = (undefined8 *)((ulonglong)puStack_e8 & 0xffffffffffffff00);
    if (*pcStack_158 == '\0') {
      lVar13 = 0;
    }
    else {
      do {
        lVar13 = lVar13 + 1;
      } while (pcStack_158[lVar13] != '\0');
    }
    FUN_180577de0(&puStack_e8,pcStack_158,lVar13);
    if (param_5 != &puStack_e8) {
      if ((undefined8 *)0xf < param_5[3]) {
        __3_YAXPEAX_Z(*param_5);
      }
      param_5[3] = (undefined8 *)0xf;
      param_5[2] = (undefined8 *)0x0;
      *(undefined1 *)param_5 = 0;
      FUN_180581c90(param_5,&puStack_e8);
    }
    if (0xf < uStack_d0) {
      __3_YAXPEAX_Z(puStack_e8);
    }
  }
  free(pcStack_158);
  __3_YAXPEAX_Z(uStack_160);
  FUN_1805fb620(&uStack_a8);
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
code_r0x00018066dc27:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1b8);
  return;
}

