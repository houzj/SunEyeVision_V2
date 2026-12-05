
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806822a0(undefined8 param_1,undefined4 param_2,undefined8 **param_3)

{
  undefined8 *puVar1;
  undefined4 *puVar2;
  longlong lVar3;
  char cVar4;
  longlong *plVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  uint uVar8;
  longlong *plVar9;
  uint uVar10;
  longlong *plVar11;
  uint uVar12;
  undefined1 auStack_188 [32];
  undefined4 uStack_168;
  undefined *puStack_160;
  undefined *puStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined8 uStack_140;
  char *pcStack_138;
  undefined1 *puStack_130;
  longlong lStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  ulonglong uStack_108;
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
  
  uStack_118 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_188;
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
  plVar5 = (longlong *)__2_YAPEAX_K_Z(0x28);
  plVar9 = plVar11;
  if (plVar5 != (longlong *)0x0) {
    *plVar5 = 0;
    plVar5[1] = 0x10000;
    plVar5[2] = 0;
    plVar5[3] = 0;
    plVar5[4] = 0;
    plVar9 = plVar5;
  }
  uStack_a8 = 0;
  uStack_a0 = 0x3000000000000;
  uStack_110 = 0;
  uStack_108 = 0x3000000000000;
  puStack_158 = &UNK_1807d7650;
  uStack_150 = CONCAT44(uStack_150._4_4_,7);
  plStack_98 = plVar9;
  plStack_90 = plVar9;
  FUN_180697150(&uStack_110,&puStack_158,0xbfb,plVar9);
  uStack_100 = _UNK_1807e8890;
  uStack_f8._0_6_ = (uint6)CONCAT14(UNK_1807e889c,_UNK_1807e8898);
  uStack_f8 = CONCAT26(0x1c05,(uint6)uStack_f8);
  uStack_150 = 0x4050001807e72b0;
  puStack_158 = (undefined *)0xb;
  uVar10 = 0x10;
  uVar8 = (uint)uStack_110;
  if (uStack_110._4_4_ <= (uint)uStack_110) {
    if (uStack_110._4_4_ == 0) {
      uVar12 = 0x10;
    }
    else {
      uVar12 = (uStack_110._4_4_ + 1 >> 1) + uStack_110._4_4_;
      if (uVar12 <= uStack_110._4_4_) goto code_r0x00018068248b;
    }
    uVar6 = FUN_180697080(plVar9,uStack_108 & 0xffffffffffff,(ulonglong)uStack_110._4_4_ << 5,
                          (ulonglong)uVar12 << 5);
    uStack_108 = uStack_108 & 0xffff000000000000 | uVar6;
    uStack_110 = CONCAT44(uVar12,(uint)uStack_110);
    uVar8 = (uint)uStack_110;
  }
code_r0x00018068248b:
  puVar1 = (undefined8 *)((ulonglong)uVar8 * 0x20 + (uStack_108 & 0xffffffffffff));
  *puVar1 = puStack_158;
  puVar1[1] = uStack_150;
  puVar2 = (undefined4 *)((uStack_110 & 0xffffffff) * 0x20 + 0x10 + (uStack_108 & 0xffffffffffff));
  *puVar2 = (undefined4)uStack_100;
  puVar2[1] = uStack_100._4_4_;
  puVar2[2] = (undefined4)uStack_f8;
  puVar2[3] = uStack_f8._4_4_;
  uStack_f8 = uStack_f8 & 0xffffffffffff;
  uStack_110 = CONCAT44(uStack_110._4_4_,(uint)uStack_110 + 1);
  puStack_158 = &UNK_1807e72c0;
  uStack_150 = CONCAT44(uStack_150._4_4_,7);
  puStack_e8 = (undefined8 *)&UNK_1807e71c4;
  uStack_e0._0_4_ = 4;
  FUN_180696d80(&uStack_110,&puStack_e8,&puStack_158,plVar9);
  puStack_e8 = (undefined8 *)&UNK_1807e7128;
  uStack_e0 = CONCAT44(uStack_e0._4_4_,9);
  FUN_180697150(&uStack_110,&puStack_e8,param_2,plVar9);
  uStack_150 = 0x4050001807d7690;
  puStack_158 = (undefined *)0x4;
  uVar8 = (uint)uStack_a8;
  if ((uStack_a8._4_4_ <= (uint)uStack_a8) &&
     ((uStack_a8._4_4_ == 0 ||
      (uVar10 = (uStack_a8._4_4_ + 1 >> 1) + uStack_a8._4_4_, uStack_a8._4_4_ < uVar10)))) {
    uVar6 = FUN_180697080(plVar9,uStack_a0 & 0xffffffffffff,(ulonglong)uStack_a8._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_a0 = uStack_a0 & 0xffff000000000000 | uVar6;
    uStack_a8 = CONCAT44(uVar10,(uint)uStack_a8);
    uVar8 = (uint)uStack_a8;
  }
  puVar1 = (undefined8 *)((ulonglong)uVar8 * 0x20 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = puStack_158;
  puVar1[1] = uStack_150;
  puVar1 = (undefined8 *)((uStack_a8 & 0xffffffff) * 0x20 + 0x10 + (uStack_a0 & 0xffffffffffff));
  *puVar1 = uStack_110;
  puVar1[1] = uStack_108;
  uStack_108 = uStack_108 & 0xffffffffffff;
  uStack_a8 = CONCAT44(uStack_a8._4_4_,(uint)uStack_a8 + 1);
  uStack_148 = 0;
  uStack_140 = 0;
  pcStack_138 = (char *)0x0;
  puStack_130 = (undefined1 *)0x0;
  lStack_128 = 0;
  uStack_120 = 0x100;
  puStack_e8 = &uStack_148;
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
      uVar7 = FUN_18057a310();
      puStack_160 = &UNK_1807e7378;
      uStack_168 = 0xa68;
      FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807e88a0);
    }
  }
  else {
    free(uStack_d0);
    __3_YAXPEAX_Z(uStack_d8);
    if (lStack_128 - (longlong)puStack_130 < 1) {
      FUN_1805fbdb0(&uStack_148,1);
    }
    *puStack_130 = 0;
    uStack_d0 = 0xf;
    uStack_d8 = 0;
    puStack_e8 = (undefined8 *)((ulonglong)puStack_e8 & 0xffffffffffffff00);
    if (*pcStack_138 != '\0') {
      plVar11 = (longlong *)0xffffffffffffffff;
      do {
        plVar11 = (longlong *)((longlong)plVar11 + 1);
      } while (pcStack_138[(longlong)plVar11] != '\0');
    }
    FUN_180577de0(&puStack_e8,pcStack_138,plVar11);
    if (param_3 != &puStack_e8) {
      if ((undefined8 *)0xf < param_3[3]) {
        __3_YAXPEAX_Z(*param_3);
      }
      param_3[3] = (undefined8 *)0xf;
      param_3[2] = (undefined8 *)0x0;
      *(undefined1 *)param_3 = 0;
      FUN_180581c90(param_3,&puStack_e8);
    }
    if (0xf < uStack_d0) {
      __3_YAXPEAX_Z(puStack_e8);
    }
  }
  free(pcStack_138);
  __3_YAXPEAX_Z(uStack_140);
  plVar9 = plStack_90;
  if (plStack_90 != (longlong *)0x0) {
    if (*plStack_90 == 0) {
code_r0x0001806827a1:
      lVar3 = *plVar9;
      if ((lVar3 != 0) && (lVar3 == plVar9[2])) {
        *(undefined8 *)(lVar3 + 8) = 0;
      }
    }
    else {
      do {
        if (*plVar9 == plVar9[2]) goto code_r0x0001806827a1;
        lVar3 = *(longlong *)(*plVar9 + 0x10);
        free(*plVar9);
        *plVar9 = lVar3;
      } while (lVar3 != 0);
    }
    __3_YAXPEAX_Z(plVar9[4]);
    __3_YAXPEAX_Z(plVar9);
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_188);
  return;
}

