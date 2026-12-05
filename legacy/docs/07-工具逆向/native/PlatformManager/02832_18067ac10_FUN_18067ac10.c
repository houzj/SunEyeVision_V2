
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18067ac10(undefined8 param_1,char *param_2,undefined4 param_3,undefined4 *param_4,
                  undefined8 param_5,undefined8 param_6)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined8 *puVar3;
  char cVar4;
  int iVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  undefined4 *puVar8;
  ulonglong uVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong *plVar13;
  uint uVar14;
  uint uVar15;
  longlong lVar16;
  undefined8 *puVar17;
  uint uVar18;
  undefined1 auStack_208 [32];
  undefined4 uStack_1e8;
  undefined *puStack_1e0;
  undefined *puStack_1d8;
  undefined8 uStack_1d0;
  undefined4 uStack_1c8;
  int iStack_1c4;
  int iStack_1c0;
  int iStack_1bc;
  uint uStack_1b8;
  undefined4 uStack_1b4;
  undefined4 uStack_1b0;
  undefined8 *puStack_1a8;
  undefined8 uStack_1a0;
  undefined8 *puStack_198;
  longlong lStack_190;
  undefined8 uStack_188;
  undefined8 uStack_180;
  undefined8 uStack_178;
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined8 uStack_160;
  undefined8 uStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  ulonglong uStack_108;
  undefined *puStack_100;
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  ulonglong uStack_e8;
  undefined *puStack_e0;
  undefined8 uStack_d8;
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_80;
  undefined8 uStack_78;
  ulonglong uStack_48;
  
  uStack_148 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_208;
  uStack_180 = param_5;
  uStack_1a0 = param_6;
  uStack_1b0 = param_3;
  if (param_2 == (char *)0x0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      uStack_1e8 = 0x77f;
      FUN_18057a4b0(uVar7,4,&UNK_1807dd578,&UNK_1807e8268);
    }
    goto code_r0x00018067b898;
  }
  puStack_198 = (undefined8 *)0x0;
  lStack_190 = 0;
  lVar16 = 0;
  uStack_188 = 0;
  uStack_e8 = 0xf;
  uStack_f0 = 0;
  puStack_100 = (undefined *)((ulonglong)puStack_100 & 0xffffffffffffff00);
  if (*param_2 != '\0') {
    lVar16 = -1;
    do {
      lVar16 = lVar16 + 1;
    } while (param_2[lVar16] != '\0');
  }
  FUN_180577de0(&puStack_100,param_2,lVar16);
  iVar5 = FUN_18058cf50(&puStack_100,&UNK_1807cd240,&puStack_198);
  if (0xf < uStack_e8) {
    __3_YAXPEAX_Z(puStack_100);
  }
  puVar3 = puStack_198;
  if ((iVar5 == 0) && (9 < (ulonglong)(lStack_190 - (longlong)puStack_198 >> 5))) {
    puVar10 = puStack_198;
    if (0xf < (ulonglong)puStack_198[3]) {
      puVar10 = (undefined8 *)*puStack_198;
    }
    uVar6 = atoi(puVar10);
    *param_4 = uVar6;
    plVar11 = puVar3 + 4;
    if (0xf < (ulonglong)puVar3[7]) {
      plVar11 = (longlong *)*plVar11;
    }
    uStack_1b4 = atoi(plVar11);
    plVar11 = puVar3 + 8;
    if (0xf < (ulonglong)puVar3[0xb]) {
      plVar11 = (longlong *)*plVar11;
    }
    atoi(plVar11);
    puVar10 = puVar3 + 0xc;
    plVar11 = puVar3 + 0x10;
    if (0xf < (ulonglong)puVar3[0x13]) {
      plVar11 = (longlong *)*plVar11;
    }
    puStack_1a8 = puVar10;
    iVar5 = atoi(plVar11);
    plVar11 = puVar3 + 0x14;
    plVar12 = puVar3 + 0x18;
    if (0xf < (ulonglong)puVar3[0x1b]) {
      plVar12 = (longlong *)*plVar12;
    }
    iStack_1c4 = iVar5;
    iStack_1bc = atoi(plVar12);
    plVar12 = puVar3 + 0x1c;
    if (0xf < (ulonglong)puVar3[0x1f]) {
      plVar12 = (longlong *)*plVar12;
    }
    uStack_1c8 = atoi(plVar12);
    plVar12 = puVar3 + 0x20;
    plVar13 = puVar3 + 0x24;
    if (0xf < (ulonglong)puVar3[0x27]) {
      plVar13 = (longlong *)*plVar13;
    }
    iStack_1c0 = atoi(plVar13);
    uStack_1b8 = (uint)(iVar5 == 990000);
    FUN_1805fb460(&uStack_a8);
    uStack_a8 = 0;
    uStack_a0 = 0x3000000000000;
    uStack_120 = 0;
    uStack_118 = 0x3000000000000;
    puStack_100 = &UNK_1807d7650;
    uStack_f8 = CONCAT44(uStack_f8._4_4_,7);
    FUN_180697150(&uStack_120,&puStack_100,0xbea,uStack_98);
    uStack_c8 = 0xc05000000000000;
    uStack_d0 = 0x19;
    puVar8 = (undefined4 *)FUN_1805fdc00(uStack_98,0x1a);
    uVar2 = _UNK_1807e829c;
    uVar1 = _UNK_1807e8298;
    uVar6 = _UNK_1807e8294;
    uStack_c8 = uStack_c8 & 0xffff000000000000 | (ulonglong)puVar8;
    *puVar8 = _UNK_1807e8290;
    puVar8[1] = uVar6;
    puVar8[2] = uVar1;
    puVar8[3] = uVar2;
    *(undefined8 *)(puVar8 + 4) = _UNK_1807e82a0;
    *(undefined1 *)(puVar8 + 6) = UNK_1807e82a8;
    *(undefined1 *)((longlong)puVar8 + 0x19) = 0;
    uStack_1d0 = 0x4050001807e72b0;
    puStack_1d8 = (undefined *)0xb;
    uVar18 = 0x10;
    uVar14 = (uint)uStack_120;
    if (uStack_120._4_4_ <= (uint)uStack_120) {
      if (uStack_120._4_4_ == 0) {
        uVar15 = 0x10;
      }
      else {
        uVar15 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
        if (uVar15 <= uStack_120._4_4_) goto code_r0x00018067af7e;
      }
      uVar9 = FUN_180697080(uStack_98,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                            (ulonglong)uVar15 << 5);
      uStack_118 = uStack_118 & 0xffff000000000000 | uVar9;
      uStack_120 = CONCAT44(uVar15,(uint)uStack_120);
      uVar14 = (uint)uStack_120;
    }
code_r0x00018067af7e:
    puVar17 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_118 & 0xffffffffffff));
    *puVar17 = puStack_1d8;
    puVar17[1] = uStack_1d0;
    puVar8 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff))
    ;
    *puVar8 = (undefined4)uStack_d0;
    puVar8[1] = uStack_d0._4_4_;
    puVar8[2] = (undefined4)uStack_c8;
    puVar8[3] = uStack_c8._4_4_;
    uStack_c8 = uStack_c8 & 0xffffffffffff;
    uStack_120 = CONCAT44(uStack_120._4_4_,(uint)uStack_120 + 1);
    puStack_100 = &UNK_1807e72c0;
    uStack_f8._0_4_ = 7;
    puStack_e0 = &UNK_1807e71c4;
    uStack_d8 = CONCAT44(uStack_d8._4_4_,4);
    FUN_180696d80(&uStack_120,&puStack_e0,&puStack_100,uStack_98);
    puStack_100 = &UNK_1807e7128;
    uStack_f8 = CONCAT44(uStack_f8._4_4_,9);
    FUN_180697150(&uStack_120,&puStack_100,uStack_1b0,uStack_98);
    uStack_1d0 = 0x4050001807d7690;
    puStack_1d8 = (undefined *)0x4;
    uVar14 = (uint)uStack_a8;
    if (uStack_a8._4_4_ <= (uint)uStack_a8) {
      if (uStack_a8._4_4_ == 0) {
        uVar15 = 0x10;
      }
      else {
        uVar15 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_;
        if (uVar15 <= uStack_a8._4_4_) goto code_r0x00018067b0ba;
      }
      uVar9 = FUN_180697080(uStack_98,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                            (ulonglong)uVar15 << 5);
      uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar9;
      uStack_a8 = CONCAT44(uVar15,(uint)uStack_a8);
      uVar14 = (uint)uStack_a8;
    }
code_r0x00018067b0ba:
    puVar17 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_a0 & 0xffffffffffff));
    *puVar17 = puStack_1d8;
    puVar17[1] = uStack_1d0;
    puVar8 = (undefined4 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
    *puVar8 = (uint)uStack_120;
    puVar8[1] = uStack_120._4_4_;
    puVar8[2] = (undefined4)uStack_118;
    puVar8[3] = uStack_118._4_4_;
    uStack_118 = uStack_118 & 0xffffffffffff;
    uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
    uStack_140 = 0;
    uStack_138 = 0x3000000000000;
    uStack_110 = 0;
    uStack_108 = 0x3000000000000;
    puStack_100 = &UNK_1807e70e8;
    uStack_f8._0_4_ = 0xb;
    FUN_180697150(&uStack_110,&puStack_100,*param_4,uStack_98);
    puStack_100 = &UNK_1807e82b0;
    uStack_f8 = CONCAT44(uStack_f8._4_4_,10);
    FUN_180697150(&uStack_110,&puStack_100,uStack_1b4,uStack_98);
    uStack_140 = 0;
    uVar9 = puVar3[0xe];
    if (0xf < (ulonglong)puVar3[0xf]) {
      puVar10 = (undefined8 *)*puVar10;
    }
    puVar17 = (undefined8 *)&UNK_1807d45be;
    if (puVar10 != (undefined8 *)0x0) {
      puVar17 = puVar10;
    }
    if ((uint)uVar9 < 0xe) {
      uStack_138 = CONCAT26(0x1c05,(uint6)(byte)(0xd - (char)uVar9) << 0x28);
      puVar10 = &uStack_140;
    }
    else {
      uStack_138 = 0xc05000000000000;
      uStack_140 = uVar9 & 0xffffffff;
      puVar10 = (undefined8 *)FUN_1805fdc00(uStack_98,(uint)uVar9 + 1);
      uStack_138 = uStack_138 & 0xffff000000000000 | (ulonglong)puVar10;
    }
    func_0x000180746604(puVar10,puVar17,uVar9 & 0xffffffff);
    *(undefined1 *)((uVar9 & 0xffffffff) + (longlong)puVar10) = 0;
    uStack_1d0 = 0x4050001807e82c0;
    puStack_1d8 = (undefined *)0xa;
    uVar14 = (uint)uStack_110;
    if ((uStack_110._4_4_ <= (uint)uStack_110) &&
       ((uStack_110._4_4_ == 0 ||
        (uVar18 = (uStack_110._4_4_ + 1 >> 1) + uStack_110._4_4_, uStack_110._4_4_ < uVar18)))) {
      uVar9 = FUN_180697080(uStack_98,uStack_108 & 0xffffffffffff,(ulonglong)uStack_110._4_4_ << 5,
                            (ulonglong)uVar18 << 5);
      uStack_108 = uStack_108 & 0xffff000000000000 | uVar9;
      uStack_110 = CONCAT44(uVar18,(uint)uStack_110);
      uVar14 = (uint)uStack_110;
    }
    puVar10 = (undefined8 *)((ulonglong)uVar14 * 0x20 + (uStack_108 & 0xffffffffffff));
    *puVar10 = puStack_1d8;
    puVar10[1] = uStack_1d0;
    puVar8 = (undefined4 *)((uStack_110 & 0xffffffff) * 0x20 + 0x10 + (uStack_108 & 0xffffffffffff))
    ;
    *puVar8 = (undefined4)uStack_140;
    puVar8[1] = uStack_140._4_4_;
    puVar8[2] = (undefined4)uStack_138;
    puVar8[3] = uStack_138._4_4_;
    uStack_138 = uStack_138 & 0xffffffffffff;
    uStack_110 = CONCAT44(uStack_110._4_4_,(uint)uStack_110 + 1);
    uStack_c0 = 0;
    uStack_b8 = 0x3000000000000;
    if ((char)uStack_1b8 == '\0') {
      if (iStack_1bc == 0) {
        uStack_130 = 0;
        uStack_128 = 0x3000000000000;
        puStack_e0 = &UNK_1807e7288;
        uStack_d8 = CONCAT44(uStack_d8._4_4_,0xb);
        FUN_180697150(&uStack_130,&puStack_e0,iStack_1c4,uStack_98);
        uStack_140 = 0;
        uStack_138 = 0x3000000000000;
        if (0xf < (ulonglong)puVar3[0x17]) {
          plVar11 = (longlong *)*plVar11;
        }
        FUN_180696f40(&uStack_140,plVar11,puVar3[0x16] & 0xffffffff,uStack_98);
        uStack_1d0 = 0x4050001807e83a0;
        puStack_1d8 = (undefined *)0xa;
        FUN_180696fb0(&uStack_130,&puStack_1d8,&uStack_140,uStack_98);
        puStack_100 = (undefined *)0x0;
        uStack_f8 = 0x3000000000000;
        if (iStack_1c0 == 0) {
          puStack_e0 = (undefined *)0x0;
          uStack_d8 = 0x3000000000000;
          puStack_1d8 = &UNK_1807e70f8;
          uStack_1d0 = CONCAT44(uStack_1d0._4_4_,8);
          FUN_180697150(&puStack_e0,&puStack_1d8,uStack_1c8,uStack_98);
          uStack_140 = 0;
          uStack_138 = 0x3000000000000;
          if (0xf < (ulonglong)puVar3[0x23]) {
            plVar12 = (longlong *)*plVar12;
          }
          FUN_180696f40(&uStack_140,plVar12,puVar3[0x22] & 0xffffffff,uStack_98);
          uStack_1d0 = 0x4050001807e83d0;
          puStack_1d8 = (undefined *)0x7;
          FUN_180696fb0(&puStack_e0,&puStack_1d8,&uStack_140,uStack_98);
          uStack_1d0 = 0x4050001807e8368;
          puStack_1d8 = (undefined *)0x8;
          FUN_180696fb0(&puStack_100,&puStack_1d8,&puStack_e0,uStack_98);
        }
        else {
          uStack_140 = 0;
          uStack_138 = 0x3000000000000;
          if (0xf < (ulonglong)puVar3[0x23]) {
            plVar12 = (longlong *)*plVar12;
          }
          FUN_180696f40(&uStack_140,plVar12,puVar3[0x22] & 0xffffffff,uStack_98);
          uStack_1d0 = 0x4050001807e83c0;
          puStack_1d8 = (undefined *)0x8;
          FUN_180696fb0(&puStack_100,&puStack_1d8,&uStack_140,uStack_98);
        }
        uStack_1d0 = 0x4050001807e7734;
        puStack_1d8 = (undefined *)0x5;
        FUN_180696fb0(&uStack_130,&puStack_1d8,&puStack_100,uStack_98);
        uStack_1d0 = 0x4050001807e8378;
        puStack_1d8 = (undefined *)0xd;
        FUN_180696fb0(&uStack_c0,&puStack_1d8,&uStack_130,uStack_98);
      }
      else {
        uStack_140 = 0;
        uStack_138 = 0x3000000000000;
        if (0xf < (ulonglong)puVar3[0x17]) {
          plVar11 = (longlong *)*plVar11;
        }
        FUN_180696f40(&uStack_140,plVar11,puVar3[0x16] & 0xffffffff,uStack_98);
        uStack_128 = 0x4050001807e8388;
        uStack_130 = 0xd;
        FUN_180696fb0(&uStack_c0,&uStack_130,&uStack_140,uStack_98);
      }
    }
    else {
      puStack_100 = (undefined *)0x0;
      uStack_f8 = 0x3000000000000;
      uStack_140 = 0;
      uStack_138 = 0x3000000000000;
      if (0xf < (ulonglong)puVar3[0x17]) {
        plVar11 = (longlong *)*plVar11;
      }
      FUN_180696f40(&uStack_140,plVar11,puVar3[0x16] & 0xffffffff,uStack_98);
      uStack_1d0 = 0x4050001807e83a0;
      puStack_1d8 = (undefined *)0xa;
      FUN_180696fb0(&puStack_100,&puStack_1d8,&uStack_140,uStack_98);
      uStack_1d0 = 0x4050001807e83b0;
      puStack_1d8 = (undefined *)0xb;
      FUN_180696fb0(&uStack_c0,&puStack_1d8,&puStack_100,uStack_98);
    }
    FUN_180577db0(uStack_180,puStack_1a8);
    uStack_128 = 0x4050001807e8398;
    uStack_130 = 6;
    FUN_180696fb0(&uStack_110,&uStack_130,&uStack_c0,uStack_98);
    uStack_128 = 0x4050001807dd648;
    uStack_130 = 4;
    FUN_180696fb0(&uStack_a8,&uStack_130,&uStack_110,uStack_98);
    uStack_178 = 0;
    uStack_170 = 0;
    uStack_168 = 0;
    uStack_160 = 0;
    uStack_158 = 0;
    uStack_150 = 0x100;
    iVar5 = FUN_18063b300(&uStack_a8,&uStack_178);
    if (iVar5 == 0) {
      uVar7 = FUN_180600da0(&uStack_178);
      uVar7 = FUN_180577d30(&puStack_100,uVar7);
      FUN_1805814e0(uStack_1a0,uVar7);
      FUN_180577d70(&puStack_100);
    }
    else {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar7 = FUN_18057a310();
        puStack_1e0 = &UNK_1807e7378;
        uStack_1e8 = 0x7e9;
        FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807e8268);
      }
    }
    free(uStack_168);
    __3_YAXPEAX_Z(uStack_170);
    FUN_1805fb620(&uStack_a8);
    free(uStack_78);
    __3_YAXPEAX_Z(uStack_80);
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      uStack_1e8 = 0x78a;
      FUN_18057a4b0(uVar7,4,&UNK_1807da0d0,&UNK_1807e8268);
    }
  }
  FUN_18059f930(&puStack_198);
code_r0x00018067b898:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_208);
  return;
}

