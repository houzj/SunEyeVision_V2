
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18066f060(undefined8 param_1,undefined4 param_2,undefined *param_3,uint param_4,
                  undefined4 param_5,undefined8 **param_6)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined4 *puVar6;
  ulonglong uVar7;
  undefined8 uVar8;
  uint uVar9;
  uint uVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  uint uVar13;
  undefined1 auStack_198 [32];
  undefined4 uStack_178;
  undefined *puStack_170;
  undefined *puStack_168;
  undefined8 uStack_160;
  undefined *puStack_158;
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
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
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
  
  uStack_120 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_198;
  puStack_158 = (undefined *)CONCAT44(puStack_158._4_4_,param_2);
  uStack_98 = 0;
  puVar12 = (undefined8 *)0x0;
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
  puVar11 = puVar12;
  if (puVar5 != (undefined8 *)0x0) {
    *puVar5 = 0;
    puVar5[1] = 0x10000;
    puVar5[2] = 0;
    puVar5[3] = 0;
    puVar5[4] = 0;
    puVar11 = puVar5;
  }
  uStack_98 = 0;
  uStack_90 = 0x3000000000000;
  uStack_118 = 0;
  uStack_110 = 0x3000000000000;
  puStack_168 = &UNK_1807d7650;
  uStack_160 = CONCAT44(uStack_160._4_4_,7);
  puStack_88 = puVar11;
  puStack_80 = puVar11;
  FUN_180697150(&uStack_118,&puStack_168,0xc14,puVar11);
  uStack_e0 = 0xc05000000000000;
  uStack_e8 = 0x25;
  puVar6 = (undefined4 *)FUN_1805fdc00(puVar11,0x26);
  uVar3 = _UNK_1807e79d4;
  uVar2 = _UNK_1807e79d0;
  uVar1 = _UNK_1807e79cc;
  uStack_e0 = uStack_e0 & 0xffff000000000000 | (ulonglong)puVar6;
  *puVar6 = _UNK_1807e79c8;
  puVar6[1] = uVar1;
  puVar6[2] = uVar2;
  puVar6[3] = uVar3;
  uVar3 = _UNK_1807e79e4;
  uVar2 = _UNK_1807e79e0;
  uVar1 = _UNK_1807e79dc;
  puVar6[4] = _UNK_1807e79d8;
  puVar6[5] = uVar1;
  puVar6[6] = uVar2;
  puVar6[7] = uVar3;
  puVar6[8] = _UNK_1807e79e8;
  *(undefined1 *)(puVar6 + 9) = UNK_1807e79ec;
  *(undefined1 *)((longlong)puVar6 + 0x25) = 0;
  uStack_160 = 0x4050001807e72b0;
  puStack_168 = (undefined *)0xb;
  uVar13 = 0x10;
  uVar9 = (uint)uStack_118;
  if (uStack_118._4_4_ <= (uint)uStack_118) {
    if (uStack_118._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_;
      if (uVar10 <= uStack_118._4_4_) goto code_r0x00018066f276;
    }
    uVar7 = FUN_180697080(puVar11,uStack_110 & 0xffffffffffff,(ulonglong)uStack_118._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_110 = uStack_110 & 0xffff000000000000 | uVar7;
    uStack_118 = CONCAT44(uVar10,(uint)uStack_118);
    uVar9 = (uint)uStack_118;
  }
code_r0x00018066f276:
  puVar5 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_110 & 0xffffffffffff));
  *puVar5 = puStack_168;
  puVar5[1] = uStack_160;
  puVar6 = (undefined4 *)((uStack_118 & 0xffffffff) * 0x20 + 0x10 + (uStack_110 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_e8;
  puVar6[1] = uStack_e8._4_4_;
  puVar6[2] = (undefined4)uStack_e0;
  puVar6[3] = uStack_e0._4_4_;
  uStack_e0 = uStack_e0 & 0xffffffffffff;
  uStack_118 = CONCAT44(uStack_118._4_4_,(uint)uStack_118 + 1);
  puStack_168 = &UNK_1807e72c0;
  uStack_160 = CONCAT44(uStack_160._4_4_,7);
  puStack_d8 = (undefined8 *)&UNK_1807e71c4;
  uStack_d0._0_4_ = 4;
  FUN_180696d80(&uStack_118,&puStack_d8,&puStack_168,puVar11);
  puStack_d8 = (undefined8 *)&UNK_1807e7128;
  uStack_d0 = CONCAT44(uStack_d0._4_4_,9);
  FUN_180697150(&uStack_118,&puStack_d8,param_5,puVar11);
  uStack_160 = 0x4050001807d7690;
  puStack_168 = (undefined *)0x4;
  uVar9 = (uint)uStack_98;
  if (uStack_98._4_4_ <= (uint)uStack_98) {
    if (uStack_98._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_98._4_4_ + 1 >> 1) + uStack_98._4_4_;
      if (uVar10 <= uStack_98._4_4_) goto code_r0x00018066f3b5;
    }
    uVar7 = FUN_180697080(puVar11,uStack_90 & 0xffffffffffff,(ulonglong)uStack_98._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_90 = uStack_90 & 0xffff000000000000 | uVar7;
    uStack_98 = CONCAT44(uVar10,(uint)uStack_98);
    uVar9 = (uint)uStack_98;
  }
code_r0x00018066f3b5:
  puVar5 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_90 & 0xffffffffffff));
  *puVar5 = puStack_168;
  puVar5[1] = uStack_160;
  puVar6 = (undefined4 *)((uStack_98 & 0xffffffff) * 0x20 + 0x10 + (uStack_90 & 0xffffffffffff));
  *puVar6 = (uint)uStack_118;
  puVar6[1] = uStack_118._4_4_;
  puVar6[2] = (undefined4)uStack_110;
  puVar6[3] = uStack_110._4_4_;
  uStack_110 = uStack_110 & 0xffffffffffff;
  uStack_98 = CONCAT44(uStack_98._4_4_,(uint)uStack_98 + 1);
  uStack_108 = 0;
  uStack_100 = 0x3000000000000;
  puStack_d8 = (undefined8 *)&UNK_1807e70e8;
  uStack_d0 = CONCAT44(uStack_d0._4_4_,0xb);
  FUN_180697150(&uStack_108,&puStack_d8,(ulonglong)puStack_158 & 0xffffffff,puVar11);
  uStack_f8 = 0;
  puStack_158 = &UNK_1807d45be;
  if (param_3 != (undefined *)0x0) {
    puStack_158 = param_3;
  }
  if (param_4 < 0xe) {
    uStack_f0 = CONCAT26(0x1c05,(uint6)(byte)(0xd - (char)param_4) << 0x28);
    puVar5 = &uStack_f8;
  }
  else {
    uStack_f0 = 0xc05000000000000;
    uStack_f8 = (ulonglong)param_4;
    puVar5 = (undefined8 *)FUN_1805fdc00(puVar11,param_4 + 1);
    uStack_f0 = uStack_f0 & 0xffff000000000000 | (ulonglong)puVar5;
  }
  func_0x000180746604(puVar5,puStack_158);
  *(undefined1 *)((longlong)puVar5 + (ulonglong)param_4) = 0;
  uStack_160 = 0x4050001807e7998;
  puStack_168 = (undefined *)0xa;
  uVar9 = (uint)uStack_108;
  if (uStack_108._4_4_ <= (uint)uStack_108) {
    if (uStack_108._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_108._4_4_ + 1 >> 1) + uStack_108._4_4_;
      if (uVar10 <= uStack_108._4_4_) goto code_r0x00018066f549;
    }
    uVar7 = FUN_180697080(puVar11,uStack_100 & 0xffffffffffff,(ulonglong)uStack_108._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_100 = uStack_100 & 0xffff000000000000 | uVar7;
    uStack_108 = CONCAT44(uVar10,(uint)uStack_108);
    uVar9 = (uint)uStack_108;
  }
code_r0x00018066f549:
  puVar5 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_100 & 0xffffffffffff));
  *puVar5 = puStack_168;
  puVar5[1] = uStack_160;
  puVar6 = (undefined4 *)((uStack_108 & 0xffffffff) * 0x20 + 0x10 + (uStack_100 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_f8;
  puVar6[1] = uStack_f8._4_4_;
  puVar6[2] = (undefined4)uStack_f0;
  puVar6[3] = uStack_f0._4_4_;
  uStack_f0 = uStack_f0 & 0xffffffffffff;
  uStack_108 = CONCAT44(uStack_108._4_4_,(uint)uStack_108 + 1);
  uStack_160 = 0x4050001807dd648;
  puStack_168 = (undefined *)0x4;
  uVar9 = (uint)uStack_98;
  if ((uStack_98._4_4_ <= (uint)uStack_98) &&
     ((uStack_98._4_4_ == 0 ||
      (uVar13 = (uStack_98._4_4_ + 1 >> 1) + uStack_98._4_4_, uStack_98._4_4_ < uVar13)))) {
    uVar7 = FUN_180697080(puVar11,uStack_90 & 0xffffffffffff,(ulonglong)uStack_98._4_4_ << 5,
                          (ulonglong)uVar13 << 5);
    uStack_90 = uStack_90 & 0xffff000000000000 | uVar7;
    uStack_98 = CONCAT44(uVar13,(uint)uStack_98);
    uVar9 = (uint)uStack_98;
  }
  puVar11 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_90 & 0xffffffffffff));
  *puVar11 = puStack_168;
  puVar11[1] = uStack_160;
  puVar11 = (undefined8 *)((uStack_98 & 0xffffffff) * 0x20 + 0x10 + (uStack_90 & 0xffffffffffff));
  *puVar11 = uStack_108;
  puVar11[1] = uStack_100;
  uStack_100 = uStack_100 & 0xffffffffffff;
  uStack_98 = CONCAT44(uStack_98._4_4_,(uint)uStack_98 + 1);
  uStack_150 = 0;
  uStack_148 = 0;
  pcStack_140 = (char *)0x0;
  puStack_138 = (undefined1 *)0x0;
  lStack_130 = 0;
  uStack_128 = 0x100;
  puStack_d8 = &uStack_150;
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
      uVar8 = FUN_18057a310();
      puStack_170 = &UNK_1807e7378;
      uStack_178 = 0x3b5;
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e79f0);
    }
  }
  else {
    free(uStack_c0);
    __3_YAXPEAX_Z(uStack_c8);
    if (lStack_130 - (longlong)puStack_138 < 1) {
      FUN_1805fbdb0(&uStack_150,1);
    }
    *puStack_138 = 0;
    uStack_c0 = 0xf;
    uStack_c8 = 0;
    puStack_d8 = (undefined8 *)((ulonglong)puStack_d8 & 0xffffffffffffff00);
    if (*pcStack_140 != '\0') {
      puVar12 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar12 = (undefined8 *)((longlong)puVar12 + 1);
      } while (pcStack_140[(longlong)puVar12] != '\0');
    }
    FUN_180577de0(&puStack_d8,pcStack_140,puVar12);
    if (param_6 != &puStack_d8) {
      if ((undefined8 *)0xf < param_6[3]) {
        __3_YAXPEAX_Z(*param_6);
      }
      param_6[3] = (undefined8 *)0xf;
      param_6[2] = (undefined8 *)0x0;
      *(undefined1 *)param_6 = 0;
      FUN_180581c90(param_6,&puStack_d8);
    }
    if (0xf < uStack_c0) {
      __3_YAXPEAX_Z(puStack_d8);
    }
  }
  free(pcStack_140);
  __3_YAXPEAX_Z(uStack_148);
  FUN_1805fb620(&uStack_98);
  free(uStack_68);
  __3_YAXPEAX_Z(uStack_70);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_198);
  return;
}

