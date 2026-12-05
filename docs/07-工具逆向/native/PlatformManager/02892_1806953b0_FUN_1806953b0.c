
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806953b0(undefined8 param_1,undefined4 param_2,undefined4 param_3,int param_4,char param_5
                  ,undefined4 param_6,undefined8 **param_7)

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
  undefined4 uStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  char *pcStack_140;
  undefined1 *puStack_138;
  longlong lStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  undefined8 *puStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  ulonglong uStack_f0;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  undefined4 uStack_d0;
  undefined1 uStack_cc;
  undefined8 uStack_c8;
  ulonglong uStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined8 *puStack_98;
  undefined8 *puStack_90;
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
  puVar12 = (undefined8 *)0x0;
  uStack_a0 = 0;
  puStack_98 = (undefined8 *)0x0;
  puStack_90 = (undefined8 *)0x0;
  uStack_88 = 0;
  uStack_80 = 0;
  uStack_78 = 0;
  uStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0x400;
  uStack_58 = 0;
  uStack_50 = 0;
  uStack_158 = param_3;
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
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_118 = 0;
  uStack_110 = 0x3000000000000;
  puStack_168 = &UNK_1807d7650;
  uStack_160 = CONCAT44(uStack_160._4_4_,7);
  puStack_98 = puVar11;
  puStack_90 = puVar11;
  FUN_180697150(&uStack_118,&puStack_168,0xc40,puVar11);
  uStack_b0 = 0xc05000000000000;
  uStack_b8 = 0x1b;
  puVar6 = (undefined4 *)FUN_1805fdc00(puVar11,0x1c);
  uVar3 = _UNK_1807e9784;
  uVar2 = _UNK_1807e9780;
  uVar1 = _UNK_1807e977c;
  uStack_b0 = uStack_b0 & 0xffff000000000000 | (ulonglong)puVar6;
  *puVar6 = _UNK_1807e9778;
  puVar6[1] = uVar1;
  puVar6[2] = uVar2;
  puVar6[3] = uVar3;
  *(undefined8 *)(puVar6 + 4) = _UNK_1807e9788;
  *(undefined2 *)(puVar6 + 6) = _UNK_1807e9790;
  *(undefined1 *)((longlong)puVar6 + 0x1a) = UNK_1807e9792;
  *(undefined1 *)((longlong)puVar6 + 0x1b) = 0;
  uStack_160 = 0x4050001807e72b0;
  puStack_168 = (undefined *)0xb;
  uVar10 = 0x10;
  uVar9 = (uint)uStack_118;
  if (uStack_118._4_4_ <= (uint)uStack_118) {
    if (uStack_118._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_118._4_4_ + 1 >> 1) + uStack_118._4_4_;
      if (uVar13 <= uStack_118._4_4_) goto code_r0x0001806955cb;
    }
    uVar7 = FUN_180697080(puVar11,uStack_110 & 0xffffffffffff,(ulonglong)uStack_118._4_4_ << 5,
                          (ulonglong)uVar13 << 5);
    uStack_110 = uStack_110 & 0xffff000000000000 | uVar7;
    uStack_118 = CONCAT44(uVar13,(uint)uStack_118);
    uVar9 = (uint)uStack_118;
  }
code_r0x0001806955cb:
  puVar5 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_110 & 0xffffffffffff));
  *puVar5 = puStack_168;
  puVar5[1] = uStack_160;
  puVar6 = (undefined4 *)((uStack_118 & 0xffffffff) * 0x20 + 0x10 + (uStack_110 & 0xffffffffffff));
  *puVar6 = (undefined4)uStack_b8;
  puVar6[1] = uStack_b8._4_4_;
  puVar6[2] = (undefined4)uStack_b0;
  puVar6[3] = uStack_b0._4_4_;
  uStack_b0 = uStack_b0 & 0xffffffffffff;
  uStack_118 = CONCAT44(uStack_118._4_4_,(uint)uStack_118 + 1);
  puStack_168 = &UNK_1807e72c0;
  uStack_160 = CONCAT44(uStack_160._4_4_,7);
  puStack_108 = (undefined8 *)&UNK_1807e71c4;
  uStack_100._0_4_ = 4;
  FUN_180696d80(&uStack_118,&puStack_108,&puStack_168,puVar11);
  puStack_108 = (undefined8 *)&UNK_1807e7128;
  uStack_100 = CONCAT44(uStack_100._4_4_,9);
  FUN_180697150(&uStack_118,&puStack_108,param_6,puVar11);
  uStack_160 = 0x4050001807d7690;
  puStack_168 = (undefined *)0x4;
  uVar9 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar13 = 0x10;
    }
    else {
      uVar13 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar13 <= uStack_a8._4_4_) goto code_r0x00018069570f;
    }
    uVar7 = FUN_180697080(puVar11,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar13 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar7;
    uStack_a8 = CONCAT44(uVar13,(uint)uStack_a8);
    uVar9 = (uint)uStack_a8;
  }
code_r0x00018069570f:
  puVar5 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar5 = puStack_168;
  puVar5[1] = uStack_160;
  puVar6 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar6 = (uint)uStack_118;
  puVar6[1] = uStack_118._4_4_;
  puVar6[2] = (undefined4)uStack_110;
  puVar6[3] = uStack_110._4_4_;
  uStack_110 = uStack_110 & 0xffffffffffff;
  uStack_c8 = 0;
  uStack_c0 = 0x3000000000000;
  puVar5 = puVar12;
  if (param_5 != '\0') {
    if (param_4 == 0x19) {
      puVar5 = (undefined8 *)0x1;
    }
    else {
      if (param_4 != 0x1a) {
        uStack_a8._0_4_ = (uint)uStack_a8 + 1;
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar8 = FUN_18057a310();
          puStack_170 = (undefined *)CONCAT44(puStack_170._4_4_,param_4);
          uStack_178 = 0xff3;
          FUN_18057a4b0(uVar8,4,&UNK_1807e96c0,&UNK_1807e9798);
        }
        goto code_r0x000180695a96;
      }
      puVar5 = (undefined8 *)0x2;
    }
  }
  puStack_108 = (undefined8 *)&UNK_1807e7278;
  uStack_100._0_4_ = 0xb;
  uStack_a8._0_4_ = (uint)uStack_a8 + 1;
  FUN_180697150(&uStack_c8,&puStack_108,uStack_158,puVar11);
  puStack_108 = (undefined8 *)&UNK_1807e7288;
  uStack_100._0_4_ = 0xb;
  FUN_180697150(&uStack_c8,&puStack_108,param_2,puVar11);
  puStack_108 = (undefined8 *)&UNK_1807e96e8;
  uStack_100 = CONCAT44(uStack_100._4_4_,0xc);
  FUN_180697150(&uStack_c8,&puStack_108,puVar5,puVar11);
  uStack_160 = 0x4050001807dd648;
  puStack_168 = (undefined *)0x4;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar10 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar10)))) {
    uVar7 = FUN_180697080(puVar11,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar7;
    uStack_a8._4_4_ = uVar10;
  }
  puVar11 = (undefined8 *)((ulonglong)(uint)uStack_a8 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar11 = puStack_168;
  puVar11[1] = uStack_160;
  puVar11 = (undefined8 *)((ulonglong)(uint)uStack_a8 * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar11 = uStack_c8;
  puVar11[1] = uStack_c0;
  uStack_c0 = uStack_c0 & 0xffffffffffff;
  uStack_a8._0_4_ = (uint)uStack_a8 + 1;
  uStack_150 = 0;
  uStack_148 = 0;
  pcStack_140 = (char *)0x0;
  puStack_138 = (undefined1 *)0x0;
  lStack_130 = 0;
  uStack_128 = 0x100;
  puStack_108 = &uStack_150;
  uStack_100 = 0;
  uStack_f8 = 0;
  uStack_f0 = 0;
  uStack_e8 = 0;
  uStack_e0 = 0;
  uStack_d8 = 0x200;
  uStack_d0 = 0x144;
  uStack_cc = 0;
  cVar4 = FUN_18063b3c0(&uStack_a8,&puStack_108);
  if (cVar4 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_f8);
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_170 = &UNK_1807e7378;
      uStack_178 = 0xffe;
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e9798);
    }
  }
  else {
    free(uStack_f0);
    __3_YAXPEAX_Z(uStack_f8);
    if (lStack_130 - (longlong)puStack_138 < 1) {
      FUN_1805fbdb0(&uStack_150,1);
    }
    *puStack_138 = 0;
    uStack_f0 = 0xf;
    uStack_f8 = 0;
    puStack_108 = (undefined8 *)((ulonglong)puStack_108 & 0xffffffffffffff00);
    if (*pcStack_140 != '\0') {
      puVar12 = (undefined8 *)0xffffffffffffffff;
      do {
        puVar12 = (undefined8 *)((longlong)puVar12 + 1);
      } while (pcStack_140[(longlong)puVar12] != '\0');
    }
    FUN_180577de0(&puStack_108,pcStack_140,puVar12);
    if (param_7 != &puStack_108) {
      if ((undefined8 *)0xf < param_7[3]) {
        __3_YAXPEAX_Z(*param_7);
      }
      param_7[3] = (undefined8 *)0xf;
      param_7[2] = (undefined8 *)0x0;
      *(undefined1 *)param_7 = 0;
      FUN_180581c90(param_7,&puStack_108);
    }
    if (0xf < uStack_f0) {
      __3_YAXPEAX_Z(puStack_108);
    }
  }
  free(pcStack_140);
  __3_YAXPEAX_Z(uStack_148);
code_r0x000180695a96:
  FUN_1805fb620(&uStack_a8);
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_198);
  return;
}

