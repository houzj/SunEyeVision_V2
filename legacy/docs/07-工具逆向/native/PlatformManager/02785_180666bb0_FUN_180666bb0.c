
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180666bb0(undefined8 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
                  undefined *param_5,undefined *param_6,undefined8 *param_7,char param_8,
                  undefined4 param_9,undefined4 param_10,undefined8 param_11)

{
  undefined4 *puVar1;
  char cVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  uint uVar8;
  uint uVar9;
  ulonglong uVar10;
  undefined8 *puVar11;
  undefined *puVar12;
  undefined1 auStack_1a8 [32];
  undefined4 uStack_188;
  undefined *puStack_180;
  undefined *puStack_178;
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
  ulonglong uStack_120;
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
  
  uStack_130 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  uStack_138 = param_11;
  uStack_a8 = 0;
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
  puVar3 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
  puVar11 = (undefined8 *)0x0;
  if (puVar3 != (undefined8 *)0x0) {
    *puVar3 = 0;
    puVar3[1] = 0x10000;
    puVar3[2] = 0;
    puVar3[3] = 0;
    puVar3[4] = 0;
    puVar11 = puVar3;
  }
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_108 = 0;
  uStack_100 = 0x3000000000000;
  puStack_f8 = (undefined8 *)&UNK_1807d7650;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,7);
  puStack_98 = puVar11;
  puStack_90 = puVar11;
  FUN_180697150(&uStack_108,&puStack_f8,0xc20,puVar11);
  uStack_b8 = _UNK_1807e7468;
  uStack_b0._0_6_ = (uint6)CONCAT14(UNK_1807e7474,_UNK_1807e7470);
  uStack_b0 = CONCAT26(0x1c05,(uint6)uStack_b0);
  uStack_170 = 0x4050001807e72b0;
  puStack_178 = (undefined *)0xb;
  uVar9 = (uint)uStack_108;
  if (uStack_108._4_4_ <= (uint)uStack_108) {
    if (uStack_108._4_4_ == 0) {
      uVar8 = 0x10;
    }
    else {
      uVar8 = (uStack_108._4_4_ + 1 >> 1) + uStack_108._4_4_;
      if (uVar8 <= uStack_108._4_4_) goto code_r0x000180666d8c;
    }
    uVar4 = FUN_180697080(puVar11,uStack_100 & 0xffffffffffff,(ulonglong)uStack_108._4_4_ << 5,
                          (ulonglong)uVar8 << 5);
    uStack_100 = uStack_100 & 0xffff000000000000 | uVar4;
    uStack_108 = CONCAT44(uVar8,(uint)uStack_108);
    uVar9 = (uint)uStack_108;
  }
code_r0x000180666d8c:
  puVar3 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_100 & 0xffffffffffff));
  *puVar3 = puStack_178;
  puVar3[1] = uStack_170;
  puVar1 = (undefined4 *)((uStack_108 & 0xffffffff) * 0x20 + 0x10 + (uStack_100 & 0xffffffffffff));
  *puVar1 = (undefined4)uStack_b8;
  puVar1[1] = uStack_b8._4_4_;
  puVar1[2] = (undefined4)uStack_b0;
  puVar1[3] = uStack_b0._4_4_;
  uStack_b0 = uStack_b0 & 0xffffffffffff;
  uStack_108 = CONCAT44(uStack_108._4_4_,(uint)uStack_108 + 1);
  puStack_f8 = (undefined8 *)&UNK_1807e72c0;
  uStack_f0._0_4_ = 7;
  puStack_178 = &UNK_1807e71c4;
  uStack_170 = CONCAT44(uStack_170._4_4_,4);
  FUN_180696d80(&uStack_108,&puStack_178,&puStack_f8,puVar11);
  puStack_f8 = (undefined8 *)&UNK_1807e7128;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,9);
  FUN_180697150(&uStack_108,&puStack_f8,param_2,puVar11);
  uStack_170 = 0x4050001807d7690;
  puStack_178 = (undefined *)0x4;
  uVar9 = (uint)uStack_a8;
  if (uStack_a8._4_4_ <= (uint)uStack_a8) {
    if (uStack_a8._4_4_ == 0) {
      uVar8 = 0x10;
    }
    else {
      uVar8 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
      if (uVar8 <= uStack_a8._4_4_) goto code_r0x000180666eb4;
    }
    uVar4 = FUN_180697080(puVar11,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar8 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar4;
    uStack_a8 = CONCAT44(uVar8,(uint)uStack_a8);
    uVar9 = (uint)uStack_a8;
  }
code_r0x000180666eb4:
  puVar3 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar3 = puStack_178;
  puVar3[1] = uStack_170;
  puVar1 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = (uint)uStack_108;
  puVar1[1] = uStack_108._4_4_;
  puVar1[2] = (undefined4)uStack_100;
  puVar1[3] = uStack_100._4_4_;
  uStack_100 = uStack_100 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_128 = 0;
  uStack_120 = 0x3000000000000;
  puStack_f8 = (undefined8 *)&UNK_1807e70e8;
  uStack_f0._0_4_ = 0xb;
  FUN_180697150(&uStack_128,&puStack_f8,param_3,puVar11);
  puStack_f8 = (undefined8 *)&UNK_1807e70f8;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,8);
  FUN_180697150(&uStack_128,&puStack_f8,param_4,puVar11);
  uStack_118 = 0;
  puVar3 = (undefined8 *)0xffffffffffffffff;
  uVar4 = 0xffffffffffffffff;
  do {
    uVar10 = uVar4;
    uVar4 = uVar10 + 1;
  } while (param_5[uVar4] != '\0');
  puVar12 = &UNK_1807d45be;
  if (param_5 != (undefined *)0x0) {
    puVar12 = param_5;
  }
  if ((uint)uVar4 < 0xe) {
    uStack_110._0_6_ = (uint6)(byte)(0xd - (char)uVar4) << 0x28;
    uStack_110 = CONCAT26(0x1c05,(int6)uStack_110);
    puVar5 = &uStack_118;
  }
  else {
    uStack_110 = 0xc05000000000000;
    uStack_118 = uVar4 & 0xffffffff;
    puVar5 = (undefined8 *)FUN_1805fdc00(puVar11,(int)uVar10 + 2);
    uStack_110 = uStack_110 & 0xffff000000000000 | (ulonglong)puVar5;
  }
  func_0x000180746604(puVar5,puVar12,uVar4 & 0xffffffff);
  *(undefined1 *)((longlong)puVar5 + (uVar4 & 0xffffffff)) = 0;
  uStack_170 = 0x4050001807e7108;
  puStack_178 = (undefined *)0xa;
  uVar9 = (uint)uStack_128;
  if (uStack_128._4_4_ <= (uint)uStack_128) {
    if (uStack_128._4_4_ == 0) {
      uVar8 = 0x10;
    }
    else {
      uVar8 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
      if (uVar8 <= uStack_128._4_4_) goto code_r0x00018066707e;
    }
    uVar4 = FUN_180697080(puVar11,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar8 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar4;
    uStack_128 = CONCAT44(uVar8,(uint)uStack_128);
    uVar9 = (uint)uStack_128;
  }
code_r0x00018066707e:
  puVar5 = (undefined8 *)((ulonglong)uVar9 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar1 = (undefined4 *)((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
  *puVar1 = (undefined4)uStack_118;
  puVar1[1] = uStack_118._4_4_;
  puVar1[2] = (undefined4)uStack_110;
  puVar1[3] = uStack_110._4_4_;
  uVar4 = 0xffffffffffffffff;
  do {
    uVar10 = uVar4;
    uVar4 = uVar10 + 1;
  } while (param_6[uVar4] != '\0');
  puVar12 = &UNK_1807d45be;
  if (param_6 != (undefined *)0x0) {
    puVar12 = param_6;
  }
  if ((uint)uVar4 < 0xe) {
    uStack_110._0_6_ = CONCAT15('\r' - (char)uVar4,(undefined5)uStack_110);
    uStack_110 = CONCAT26(0x1c05,(int6)uStack_110);
    puVar5 = &uStack_118;
    uStack_128._0_4_ = (uint)uStack_128 + 1;
  }
  else {
    uStack_110 = CONCAT26(0xc05,(int6)uStack_110);
    uStack_118 = CONCAT44(uStack_118._4_4_,(uint)uVar4);
    uStack_128._0_4_ = (uint)uStack_128 + 1;
    puVar5 = (undefined8 *)FUN_1805fdc00(puVar11,(int)uVar10 + 2);
    uStack_110 = uStack_110 & 0xffff000000000000 | (ulonglong)puVar5;
  }
  func_0x000180746604(puVar5,puVar12,uVar4 & 0xffffffff);
  *(undefined1 *)((uVar4 & 0xffffffff) + (longlong)puVar5) = 0;
  uStack_170 = 0x4050001807e7118;
  puStack_178 = (undefined *)0xb;
  if (uStack_128._4_4_ <= (uint)uStack_128) {
    if (uStack_128._4_4_ == 0) {
      uVar9 = 0x10;
    }
    else {
      uVar9 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
      if (uVar9 <= uStack_128._4_4_) goto code_r0x0001806671cf;
    }
    uVar4 = FUN_180697080(puVar11,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar9 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar4;
    uStack_128._4_4_ = uVar9;
  }
code_r0x0001806671cf:
  puVar5 = (undefined8 *)((ulonglong)(uint)uStack_128 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar1 = (undefined4 *)((ulonglong)(uint)uStack_128 * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff))
  ;
  *puVar1 = (undefined4)uStack_118;
  puVar1[1] = uStack_118._4_4_;
  puVar1[2] = (undefined4)uStack_110;
  puVar1[3] = uStack_110._4_4_;
  uStack_128._0_4_ = (uint)uStack_128 + 1;
  uVar4 = param_7[2];
  if (0xf < (ulonglong)param_7[3]) {
    param_7 = (undefined8 *)*param_7;
  }
  puVar5 = (undefined8 *)&UNK_1807d45be;
  if (param_7 != (undefined8 *)0x0) {
    puVar5 = param_7;
  }
  uVar9 = (uint)uVar4;
  if (uVar9 < 0xe) {
    uStack_110._0_6_ = CONCAT15('\r' - (char)uVar4,(undefined5)uStack_110);
    uStack_110 = CONCAT26(0x1c05,(int6)uStack_110);
    puVar6 = &uStack_118;
  }
  else {
    uStack_110 = CONCAT26(0xc05,(int6)uStack_110);
    uStack_118 = CONCAT44(uStack_118._4_4_,uVar9);
    puVar6 = (undefined8 *)FUN_1805fdc00(puVar11,uVar9 + 1);
    uStack_110 = uStack_110 & 0xffff000000000000 | (ulonglong)puVar6;
  }
  func_0x000180746604(puVar6,puVar5,uVar4 & 0xffffffff);
  *(undefined1 *)((uVar4 & 0xffffffff) + (longlong)puVar6) = 0;
  uStack_170 = 0x4050001807e71f8;
  puStack_178 = (undefined *)0xa;
  if (uStack_128._4_4_ <= (uint)uStack_128) {
    if (uStack_128._4_4_ == 0) {
      uVar9 = 0x10;
    }
    else {
      uVar9 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
      if (uVar9 <= uStack_128._4_4_) goto code_r0x000180667323;
    }
    uVar4 = FUN_180697080(puVar11,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar9 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar4;
    uStack_128._4_4_ = uVar9;
  }
code_r0x000180667323:
  puVar5 = (undefined8 *)((ulonglong)(uint)uStack_128 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar5 = puStack_178;
  puVar5[1] = uStack_170;
  puVar1 = (undefined4 *)((ulonglong)(uint)uStack_128 * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff))
  ;
  *puVar1 = (undefined4)uStack_118;
  puVar1[1] = uStack_118._4_4_;
  puVar1[2] = (undefined4)uStack_110;
  puVar1[3] = uStack_110._4_4_;
  uStack_110 = uStack_110 & 0xffffffffffff;
  uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
  puStack_f8 = (undefined8 *)&UNK_1807e7578;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,0xf);
  FUN_180697150(&uStack_128,&puStack_f8,param_8 == '\x01',puVar11);
  if (param_8 == '\x01') {
    puStack_f8 = (undefined8 *)0x0;
    uStack_f0 = 0x3000000000000;
    puStack_178 = &UNK_1807e7588;
    uStack_170._0_4_ = 0x10;
    FUN_180697150(&puStack_f8,&puStack_178,param_9,puVar11);
    puStack_178 = &UNK_1807e75a0;
    uStack_170 = CONCAT44(uStack_170._4_4_,0xe);
    FUN_180697150(&puStack_f8,&puStack_178,param_10,puVar11);
    uStack_170 = 0x4050001807e75b0;
    puStack_178 = (undefined *)0x6;
    FUN_180696fb0(&uStack_128,&puStack_178,&puStack_f8,puVar11);
  }
  uStack_170 = 0x4050001807dd648;
  puStack_178 = (undefined *)0x4;
  FUN_180696fb0(&uStack_a8,&puStack_178,&uStack_128,puVar11);
  uStack_168 = 0;
  uStack_160 = 0;
  pcStack_158 = (char *)0x0;
  puStack_150 = (undefined1 *)0x0;
  lStack_148 = 0;
  uStack_140 = 0x100;
  puStack_f8 = &uStack_168;
  uStack_f0 = 0;
  uStack_e8 = 0;
  uStack_e0 = 0;
  uStack_d8 = 0;
  uStack_d0 = 0;
  uStack_c8 = 0x200;
  uStack_c0 = 0x144;
  uStack_bc = 0;
  cVar2 = FUN_18063b3c0(&uStack_a8,&puStack_f8);
  if (cVar2 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_e8);
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_180 = &UNK_1807e7378;
      uStack_188 = 0x1d4;
      FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807e74e8);
    }
  }
  else {
    free(uStack_e0);
    __3_YAXPEAX_Z(uStack_e8);
    if (lStack_148 - (longlong)puStack_150 < 1) {
      FUN_1805fbdb0(&uStack_168,1);
    }
    *puStack_150 = 0;
    uStack_e0 = 0xf;
    uStack_e8 = 0;
    puStack_f8 = (undefined8 *)((ulonglong)puStack_f8 & 0xffffffffffffff00);
    cVar2 = *pcStack_158;
    puVar11 = (undefined8 *)0x0;
    while (cVar2 != '\0') {
      puVar3 = (undefined8 *)((longlong)puVar3 + 1);
      puVar11 = puVar3;
      cVar2 = pcStack_158[(longlong)puVar3];
    }
    FUN_180577de0(&puStack_f8,pcStack_158,puVar11);
    FUN_1805814e0(uStack_138,&puStack_f8);
    if (0xf < uStack_e0) {
      __3_YAXPEAX_Z(puStack_f8);
    }
  }
  free(pcStack_158);
  __3_YAXPEAX_Z(uStack_160);
  FUN_1805fb620(&uStack_a8);
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1a8);
  return;
}

