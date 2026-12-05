
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18067bfa0(undefined8 param_1,undefined *param_2,undefined4 param_3,undefined4 *param_4,
                  undefined8 param_5,undefined8 param_6)

{
  longlong lVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined4 *puVar8;
  ulonglong uVar9;
  undefined8 *puVar10;
  uint uVar11;
  uint uVar12;
  ulonglong uVar13;
  longlong lVar14;
  longlong lVar15;
  longlong lVar16;
  uint uVar17;
  undefined1 auStack_238 [32];
  char *pcStack_218;
  undefined *puStack_210;
  undefined *puStack_208;
  undefined8 uStack_200;
  undefined4 auStack_1f8 [2];
  undefined8 uStack_1f0;
  undefined8 uStack_1e8;
  char *pcStack_1e0;
  undefined1 *puStack_1d8;
  longlong lStack_1d0;
  undefined8 uStack_1c8;
  undefined8 uStack_1c0;
  undefined8 uStack_1b8;
  undefined8 uStack_1b0;
  undefined8 uStack_1a8;
  undefined8 uStack_1a0;
  undefined8 uStack_198;
  undefined8 uStack_190;
  undefined8 uStack_188;
  undefined8 uStack_180;
  undefined8 uStack_178;
  undefined8 *puStack_168;
  undefined8 uStack_160;
  undefined8 uStack_158;
  ulonglong uStack_150;
  undefined8 uStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined4 uStack_130;
  undefined1 uStack_12c;
  undefined8 uStack_128;
  ulonglong uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  char acStack_c8 [128];
  ulonglong uStack_48;
  
  uStack_1b8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_238;
  uStack_1c0 = param_6;
  if (param_2 == (undefined *)0x0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      pcStack_218 = (char *)CONCAT44(pcStack_218._4_4_,0x819);
      FUN_18057a4b0(uVar7,4,&UNK_1807dd578,&UNK_1807e83d8);
    }
    goto code_r0x00018067c78b;
  }
  auStack_1f8[0] = 0;
  acStack_c8[0] = '\0';
  func_0x000180746610(acStack_c8 + 1,0,0x7f);
  pcStack_218 = acStack_c8;
  iVar6 = sscanf(param_2,&UNK_1807e8400,auStack_1f8,param_4);
  if (iVar6 != 3) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      pcStack_218 = (char *)CONCAT44(pcStack_218._4_4_,0x826);
      puStack_210 = param_2;
      FUN_18057a4b0(uVar7,4,&UNK_1807e8410,&UNK_1807e83d8);
    }
    goto code_r0x00018067c78b;
  }
  FUN_1805fb460(&uStack_128);
  uStack_128 = 0;
  uStack_120 = 0x3000000000000;
  uStack_1b0 = 0;
  uStack_1a8 = 0x3000000000000;
  puStack_208 = &UNK_1807d7650;
  uStack_200 = CONCAT44(uStack_200._4_4_,7);
  FUN_180697150(&uStack_1b0,&puStack_208,0xbec,uStack_118);
  uStack_178 = 0xc05000000000000;
  uStack_180 = 0x19;
  puVar8 = (undefined4 *)FUN_1805fdc00(uStack_118,0x1a);
  uVar4 = _UNK_1807e843c;
  uVar3 = _UNK_1807e8438;
  uVar2 = _UNK_1807e8434;
  uStack_178 = uStack_178 & 0xffff000000000000 | (ulonglong)puVar8;
  *puVar8 = _UNK_1807e8430;
  puVar8[1] = uVar2;
  puVar8[2] = uVar3;
  puVar8[3] = uVar4;
  *(undefined8 *)(puVar8 + 4) = _UNK_1807e8440;
  *(undefined1 *)(puVar8 + 6) = UNK_1807e8448;
  *(undefined1 *)((longlong)puVar8 + 0x19) = 0;
  uStack_200 = 0x4050001807e72b0;
  puStack_208 = (undefined *)0xb;
  uVar17 = 0x10;
  uVar11 = (uint)uStack_1b0;
  if (uStack_1b0._4_4_ <= (uint)uStack_1b0) {
    if (uStack_1b0._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_1b0._4_4_ + 1 >> 1) + uStack_1b0._4_4_;
      if (uVar12 <= uStack_1b0._4_4_) goto code_r0x00018067c21a;
    }
    uVar9 = FUN_180697080(uStack_118,uStack_1a8 & 0xffffffffffff,(ulonglong)uStack_1b0._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_1a8 = uStack_1a8 & 0xffff000000000000 | uVar9;
    uStack_1b0 = CONCAT44(uVar12,(uint)uStack_1b0);
    uVar11 = (uint)uStack_1b0;
  }
code_r0x00018067c21a:
  puVar10 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_1a8 & 0xffffffffffff));
  *puVar10 = puStack_208;
  puVar10[1] = uStack_200;
  puVar8 = (undefined4 *)((uStack_1b0 & 0xffffffff) * 0x20 + 0x10 + (uStack_1a8 & 0xffffffffffff));
  *puVar8 = (undefined4)uStack_180;
  puVar8[1] = uStack_180._4_4_;
  puVar8[2] = (undefined4)uStack_178;
  puVar8[3] = uStack_178._4_4_;
  uStack_178 = uStack_178 & 0xffffffffffff;
  uStack_1b0 = CONCAT44(uStack_1b0._4_4_,(uint)uStack_1b0 + 1);
  puStack_208 = &UNK_1807e72c0;
  uStack_200 = CONCAT44(uStack_200._4_4_,7);
  puStack_168 = (undefined8 *)&UNK_1807e71c4;
  uStack_160._0_4_ = 4;
  FUN_180696d80(&uStack_1b0,&puStack_168,&puStack_208,uStack_118);
  puStack_168 = (undefined8 *)&UNK_1807e7128;
  uStack_160 = CONCAT44(uStack_160._4_4_,9);
  FUN_180697150(&uStack_1b0,&puStack_168,param_3,uStack_118);
  uStack_200 = 0x4050001807d7690;
  puStack_208 = (undefined *)0x4;
  uVar11 = (uint)uStack_128;
  if (uStack_128._4_4_ <= (uint)uStack_128) {
    if (uStack_128._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_;
      if (uVar12 <= uStack_128._4_4_) goto code_r0x00018067c34b;
    }
    uVar9 = FUN_180697080(uStack_118,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar9;
    uStack_128 = CONCAT44(uVar12,(uint)uStack_128);
    uVar11 = (uint)uStack_128;
  }
code_r0x00018067c34b:
  puVar10 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar10 = puStack_208;
  puVar10[1] = uStack_200;
  puVar8 = (undefined4 *)((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
  *puVar8 = (uint)uStack_1b0;
  puVar8[1] = uStack_1b0._4_4_;
  puVar8[2] = (undefined4)uStack_1a8;
  puVar8[3] = uStack_1a8._4_4_;
  uStack_1a8 = uStack_1a8 & 0xffffffffffff;
  uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
  uStack_1a0 = 0;
  uStack_198 = 0x3000000000000;
  uStack_190 = 0;
  uStack_188 = 0x3000000000000;
  puStack_168 = (undefined8 *)&UNK_1807e70e8;
  uStack_160 = CONCAT44(uStack_160._4_4_,0xb);
  FUN_180697150(&uStack_1a0,&puStack_168,*param_4,uStack_118);
  uStack_190 = 0;
  lVar14 = -1;
  uVar9 = 0xffffffffffffffff;
  do {
    uVar13 = uVar9;
    uVar9 = uVar13 + 1;
  } while (acStack_c8[uVar13 + 1] != '\0');
  if ((uint)uVar9 < 0xe) {
    uStack_188 = CONCAT26(0x1c05,(uint6)(byte)(0xd - (char)uVar9) << 0x28);
    puVar10 = &uStack_190;
  }
  else {
    uStack_188 = 0xc05000000000000;
    uStack_190 = uVar9 & 0xffffffff;
    puVar10 = (undefined8 *)FUN_1805fdc00(uStack_118,(int)uVar13 + 2);
    uStack_188 = uStack_188 & 0xffff000000000000 | (ulonglong)puVar10;
  }
  func_0x000180746604(puVar10,acStack_c8,uVar9 & 0xffffffff);
  *(undefined1 *)((longlong)puVar10 + (uVar9 & 0xffffffff)) = 0;
  uStack_200 = 0x4050001807e82c0;
  puStack_208 = (undefined *)0xa;
  uVar11 = (uint)uStack_1a0;
  if (uStack_1a0._4_4_ <= (uint)uStack_1a0) {
    if (uStack_1a0._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_1a0._4_4_ + 1 >> 1) + uStack_1a0._4_4_;
      if (uVar12 <= uStack_1a0._4_4_) goto code_r0x00018067c4e4;
    }
    uVar9 = FUN_180697080(uStack_118,uStack_198 & 0xffffffffffff,(ulonglong)uStack_1a0._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_198 = uStack_198 & 0xffff000000000000 | uVar9;
    uStack_1a0 = CONCAT44(uVar12,(uint)uStack_1a0);
    uVar11 = (uint)uStack_1a0;
  }
code_r0x00018067c4e4:
  puVar10 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_198 & 0xffffffffffff));
  *puVar10 = puStack_208;
  puVar10[1] = uStack_200;
  puVar8 = (undefined4 *)((uStack_1a0 & 0xffffffff) * 0x20 + 0x10 + (uStack_198 & 0xffffffffffff));
  *puVar8 = (undefined4)uStack_190;
  puVar8[1] = uStack_190._4_4_;
  puVar8[2] = (undefined4)uStack_188;
  puVar8[3] = uStack_188._4_4_;
  uStack_188 = uStack_188 & 0xffffffffffff;
  uStack_1a0 = CONCAT44(uStack_1a0._4_4_,(uint)uStack_1a0 + 1);
  uStack_200 = 0x4050001807dd648;
  puStack_208 = (undefined *)0x4;
  uVar11 = (uint)uStack_128;
  if ((uStack_128._4_4_ <= (uint)uStack_128) &&
     ((uStack_128._4_4_ == 0 ||
      (uVar17 = (uStack_128._4_4_ + 1 >> 1) + uStack_128._4_4_, uStack_128._4_4_ < uVar17)))) {
    uVar9 = FUN_180697080(uStack_118,uStack_120 & 0xffffffffffff,(ulonglong)uStack_128._4_4_ << 5,
                          (ulonglong)uVar17 << 5);
    uStack_120 = uStack_120 & 0xffff000000000000 | uVar9;
    uStack_128 = CONCAT44(uVar17,(uint)uStack_128);
    uVar11 = (uint)uStack_128;
  }
  puVar10 = (undefined8 *)((ulonglong)uVar11 * 0x20 + (uStack_120 & 0xffffffffffff));
  *puVar10 = puStack_208;
  puVar10[1] = uStack_200;
  puVar8 = (undefined4 *)((uStack_128 & 0xffffffff) * 0x20 + 0x10 + (uStack_120 & 0xffffffffffff));
  *puVar8 = (uint)uStack_1a0;
  puVar8[1] = uStack_1a0._4_4_;
  puVar8[2] = (undefined4)uStack_198;
  puVar8[3] = uStack_198._4_4_;
  uStack_198 = uStack_198 & 0xffffffffffff;
  uStack_128 = CONCAT44(uStack_128._4_4_,(uint)uStack_128 + 1);
  lVar16 = 0;
  if (acStack_c8[0] != '\0') {
    lVar15 = -1;
    do {
      lVar1 = lVar15 + 1;
      lVar16 = lVar15 + 1;
      lVar15 = lVar15 + 1;
    } while (acStack_c8[lVar1] != '\0');
  }
  FUN_180577de0(param_5,acStack_c8,lVar16);
  uStack_1f0 = 0;
  uStack_1e8 = 0;
  pcStack_1e0 = (char *)0x0;
  puStack_1d8 = (undefined1 *)0x0;
  lStack_1d0 = 0;
  uStack_1c8 = 0x100;
  puStack_168 = &uStack_1f0;
  uStack_160 = 0;
  uStack_158 = 0;
  uStack_150 = 0;
  uStack_148 = 0;
  uStack_140 = 0;
  uStack_138 = 0x200;
  uStack_130 = 0x144;
  uStack_12c = 0;
  cVar5 = FUN_18063b3c0(&uStack_128,&puStack_168);
  if (cVar5 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_158);
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_210 = &UNK_1807e7378;
      pcStack_218 = (char *)CONCAT44(pcStack_218._4_4_,0x83b);
      FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807e83d8);
    }
  }
  else {
    free(uStack_150);
    __3_YAXPEAX_Z(uStack_158);
    if (lStack_1d0 - (longlong)puStack_1d8 < 1) {
      FUN_1805fbdb0(&uStack_1f0,1);
    }
    *puStack_1d8 = 0;
    uStack_150 = 0xf;
    uStack_158 = 0;
    puStack_168 = (undefined8 *)((ulonglong)puStack_168 & 0xffffffffffffff00);
    cVar5 = *pcStack_1e0;
    lVar16 = 0;
    while (cVar5 != '\0') {
      lVar14 = lVar14 + 1;
      lVar16 = lVar14;
      cVar5 = pcStack_1e0[lVar14];
    }
    FUN_180577de0(&puStack_168,pcStack_1e0,lVar16);
    FUN_1805814e0(uStack_1c0,&puStack_168);
    if (0xf < uStack_150) {
      __3_YAXPEAX_Z(puStack_168);
    }
  }
  free(pcStack_1e0);
  __3_YAXPEAX_Z(uStack_1e8);
  FUN_1805fb620(&uStack_128);
  free(uStack_f8);
  __3_YAXPEAX_Z(uStack_100);
code_r0x00018067c78b:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_238);
  return;
}

