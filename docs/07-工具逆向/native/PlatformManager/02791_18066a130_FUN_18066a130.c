
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18066a130(undefined8 param_1,undefined4 param_2,undefined4 param_3,undefined8 **param_4)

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
  uint uVar11;
  longlong *plVar12;
  undefined1 auStack_198 [32];
  undefined4 uStack_178;
  undefined *puStack_170;
  undefined *puStack_168;
  undefined8 uStack_160;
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
  undefined4 uStack_108;
  uint uStack_104;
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
  longlong *plStack_a8;
  longlong *plStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined4 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_128 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_198;
  uStack_b8 = 0;
  plVar12 = (longlong *)0x0;
  uStack_b0 = 0;
  plStack_a8 = (longlong *)0x0;
  plStack_a0 = (longlong *)0x0;
  uStack_98 = 0;
  uStack_90 = 0;
  uStack_88 = 0;
  uStack_80 = 0;
  uStack_78 = 0;
  uStack_70 = 0x400;
  uStack_68 = 0;
  uStack_60 = 0;
  plVar5 = (longlong *)__2_YAPEAX_K_Z(0x28);
  plVar9 = plVar12;
  if (plVar5 != (longlong *)0x0) {
    *plVar5 = 0;
    plVar5[1] = 0x10000;
    plVar5[2] = 0;
    plVar5[3] = 0;
    plVar5[4] = 0;
    plVar9 = plVar5;
  }
  uStack_b8 = 0;
  uStack_b0 = 0x3000000000000;
  uStack_120 = 0;
  uStack_118 = 0x3000000000000;
  puStack_168 = &UNK_1807d7650;
  uStack_160 = CONCAT44(uStack_160._4_4_,7);
  plStack_a8 = plVar9;
  plStack_a0 = plVar9;
  FUN_180697150(&uStack_120,&puStack_168,0xbbe,plVar9);
  uStack_110 = _UNK_1807e7698;
  uStack_108 = _UNK_1807e76a0;
  uStack_104 = 0x1c050100;
  uStack_160 = 0x4050001807e72b0;
  puStack_168 = (undefined *)0xb;
  uVar11 = 0x10;
  uVar8 = (uint)uStack_120;
  if (uStack_120._4_4_ <= (uint)uStack_120) {
    if (uStack_120._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_120._4_4_ + 1 >> 1) + uStack_120._4_4_;
      if (uVar10 <= uStack_120._4_4_) goto code_r0x00018066a304;
    }
    uVar6 = FUN_180697080(plVar9,uStack_118 & 0xffffffffffff,(ulonglong)uStack_120._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_118 = uStack_118 & 0xffff000000000000 | uVar6;
    uStack_120 = CONCAT44(uVar10,(uint)uStack_120);
    uVar8 = (uint)uStack_120;
  }
code_r0x00018066a304:
  puVar1 = (undefined8 *)((ulonglong)uVar8 * 0x20 + (uStack_118 & 0xffffffffffff));
  *puVar1 = puStack_168;
  puVar1[1] = uStack_160;
  puVar2 = (undefined4 *)((uStack_120 & 0xffffffff) * 0x20 + 0x10 + (uStack_118 & 0xffffffffffff));
  *puVar2 = (undefined4)uStack_110;
  puVar2[1] = uStack_110._4_4_;
  puVar2[2] = uStack_108;
  puVar2[3] = uStack_104;
  uStack_104 = uStack_104 & 0xffff;
  uStack_120 = CONCAT44(uStack_120._4_4_,(uint)uStack_120 + 1);
  puStack_168 = &UNK_1807e72c0;
  uStack_160 = CONCAT44(uStack_160._4_4_,7);
  puStack_f8 = (undefined8 *)&UNK_1807e71c4;
  uStack_f0._0_4_ = 4;
  FUN_180696d80(&uStack_120,&puStack_f8,&puStack_168,plVar9);
  puStack_f8 = (undefined8 *)&UNK_1807e7128;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,9);
  FUN_180697150(&uStack_120,&puStack_f8,param_3,plVar9);
  uStack_160 = 0x4050001807d7690;
  puStack_168 = (undefined *)0x4;
  uVar8 = (uint)uStack_b8;
  if (uStack_b8._4_4_ <= (uint)uStack_b8) {
    if (uStack_b8._4_4_ == 0) {
      uVar10 = 0x10;
    }
    else {
      uVar10 = (uStack_b8._4_4_ + 1 >> 1) + uStack_b8._4_4_;
      if (uVar10 <= uStack_b8._4_4_) goto code_r0x00018066a439;
    }
    uVar6 = FUN_180697080(plVar9,uStack_b0 & 0xffffffffffff,(ulonglong)uStack_b8._4_4_ << 5,
                          (ulonglong)uVar10 << 5);
    uStack_b0 = uStack_b0 & 0xffff000000000000 | uVar6;
    uStack_b8 = CONCAT44(uVar10,(uint)uStack_b8);
    uVar8 = (uint)uStack_b8;
  }
code_r0x00018066a439:
  puVar1 = (undefined8 *)((ulonglong)uVar8 * 0x20 + (uStack_b0 & 0xffffffffffff));
  *puVar1 = puStack_168;
  puVar1[1] = uStack_160;
  puVar2 = (undefined4 *)((uStack_b8 & 0xffffffff) * 0x20 + 0x10 + (uStack_b0 & 0xffffffffffff));
  *puVar2 = (uint)uStack_120;
  puVar2[1] = uStack_120._4_4_;
  puVar2[2] = (undefined4)uStack_118;
  puVar2[3] = uStack_118._4_4_;
  uStack_118 = uStack_118 & 0xffffffffffff;
  uStack_58 = 0;
  uStack_50 = 0x3000000000000;
  puStack_f8 = (undefined8 *)&UNK_1807e70f8;
  uStack_f0 = CONCAT44(uStack_f0._4_4_,8);
  uStack_b8._0_4_ = (uint)uStack_b8 + 1;
  FUN_180697150(&uStack_58,&puStack_f8,param_2,plVar9);
  uStack_160 = 0x4050001807dd648;
  puStack_168 = (undefined *)0x4;
  if ((uStack_b8._4_4_ <= (uint)uStack_b8) &&
     ((uStack_b8._4_4_ == 0 ||
      (uVar11 = (uStack_b8._4_4_ + 1 >> 1) + uStack_b8._4_4_, uStack_b8._4_4_ < uVar11)))) {
    uVar6 = FUN_180697080(plVar9,uStack_b0 & 0xffffffffffff,(ulonglong)uStack_b8._4_4_ << 5,
                          (ulonglong)uVar11 << 5);
    uStack_b0 = uStack_b0 & 0xffff000000000000 | uVar6;
    uStack_b8._4_4_ = uVar11;
  }
  puVar1 = (undefined8 *)((ulonglong)(uint)uStack_b8 * 0x20 + (uStack_b0 & 0xffffffffffff));
  *puVar1 = puStack_168;
  puVar1[1] = uStack_160;
  puVar1 = (undefined8 *)((ulonglong)(uint)uStack_b8 * 0x20 + 0x10 + (uStack_b0 & 0xffffffffffff));
  *puVar1 = uStack_58;
  puVar1[1] = uStack_50;
  uStack_50 = uStack_50 & 0xffffffffffff;
  uStack_b8 = CONCAT44(uStack_b8._4_4_,(uint)uStack_b8 + 1);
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
  cVar4 = FUN_18063b3c0(&uStack_b8,&puStack_f8);
  if (cVar4 == '\0') {
    free();
    __3_YAXPEAX_Z(uStack_e8);
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_170 = &UNK_1807e7378;
      uStack_178 = 0x286;
      FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807e76a8);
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
      plVar12 = (longlong *)0xffffffffffffffff;
      do {
        plVar12 = (longlong *)((longlong)plVar12 + 1);
      } while (pcStack_148[(longlong)plVar12] != '\0');
    }
    FUN_180577de0(&puStack_f8,pcStack_148,plVar12);
    if (param_4 != &puStack_f8) {
      if ((undefined8 *)0xf < param_4[3]) {
        __3_YAXPEAX_Z(*param_4);
      }
      param_4[3] = (undefined8 *)0xf;
      param_4[2] = (undefined8 *)0x0;
      *(undefined1 *)param_4 = 0;
      FUN_180581c90(param_4,&puStack_f8);
    }
    if (0xf < uStack_e0) {
      __3_YAXPEAX_Z(puStack_f8);
    }
  }
  free(pcStack_148);
  __3_YAXPEAX_Z(uStack_150);
  plVar9 = plStack_a0;
  if (plStack_a0 != (longlong *)0x0) {
    if (*plStack_a0 == 0) {
code_r0x00018066a722:
      lVar3 = *plVar9;
      if ((lVar3 != 0) && (lVar3 == plVar9[2])) {
        *(undefined8 *)(lVar3 + 8) = 0;
      }
    }
    else {
      do {
        if (*plVar9 == plVar9[2]) goto code_r0x00018066a722;
        lVar3 = *(longlong *)(*plVar9 + 0x10);
        free(*plVar9);
        *plVar9 = lVar3;
      } while (lVar3 != 0);
    }
    __3_YAXPEAX_Z(plVar9[4]);
    __3_YAXPEAX_Z(plVar9);
  }
  free(uStack_88);
  __3_YAXPEAX_Z(uStack_90);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_198);
  return;
}

