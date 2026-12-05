
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180636100(undefined8 param_1,char *param_2,undefined8 param_3,undefined8 param_4,
                  undefined8 param_5)

{
  longlong *plVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined4 uVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined4 *puVar9;
  longlong *plVar10;
  longlong lVar11;
  ulonglong uVar12;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_238 [32];
  undefined1 *puStack_218;
  char *pcStack_210;
  undefined1 *puStack_208;
  int iStack_200;
  longlong *plStack_1f8;
  longlong lStack_1f0;
  undefined8 *puStack_1e8;
  undefined8 *puStack_1e0;
  undefined8 uStack_1d8;
  undefined8 uStack_1d0;
  undefined8 uStack_1c8;
  undefined8 auStack_1c0 [2];
  undefined8 uStack_1b0;
  ulonglong uStack_1a8;
  undefined4 auStack_1a0 [2];
  undefined8 auStack_198 [2];
  undefined8 uStack_188;
  ulonglong uStack_180;
  undefined1 uStack_178;
  undefined7 uStack_177;
  undefined8 uStack_168;
  ulonglong uStack_160;
  undefined1 uStack_158;
  undefined1 auStack_157 [255];
  ulonglong uStack_58;
  
  uStack_1c8 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_238;
  uStack_1d0 = param_5;
  if (param_2 == (char *)0x0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      pcStack_210 = "NULL == pszInParam";
      puStack_218 = (undefined1 *)CONCAT44(puStack_218._4_4_,0x1dc5);
      FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807e3288);
    }
    goto code_r0x00018063675e;
  }
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar7 = FUN_18057a310();
    puStack_218 = (undefined1 *)CONCAT44(puStack_218._4_4_,0x1dc7);
    pcStack_210 = param_2;
    FUN_18057a4b0(uVar7,2,&UNK_1807e31f0,&UNK_1807e3288);
  }
  puStack_1e8 = (undefined8 *)0x0;
  puStack_1e0 = (undefined8 *)0x0;
  lVar11 = 0;
  uStack_1d8 = 0;
  uStack_160 = 0xf;
  uStack_168 = 0;
  uStack_178 = 0;
  if (*param_2 != '\0') {
    lVar11 = -1;
    do {
      lVar11 = lVar11 + 1;
    } while (param_2[lVar11] != '\0');
  }
  FUN_180577de0(&uStack_178,param_2,lVar11);
  FUN_18058cf50(&uStack_178,&UNK_1807cc60c,&puStack_1e8);
  if (0xf < uStack_160) {
    __3_YAXPEAX_Z(CONCAT71(uStack_177,uStack_178));
  }
  puVar3 = puStack_1e0;
  puVar2 = puStack_1e8;
  uVar12 = (longlong)puStack_1e0 - (longlong)puStack_1e8 >> 5;
  if (uVar12 < 2) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      pcStack_210 = "vctStr.size() < 2";
      puStack_218 = (undefined1 *)CONCAT44(puStack_218._4_4_,0x1dce);
      FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807e3288);
    }
    puVar8 = puVar2;
    if (puVar2 != (undefined8 *)0x0) {
      for (; puVar8 != puVar3; puVar8 = puVar8 + 4) {
        if (0xf < (ulonglong)puVar8[3]) {
          __3_YAXPEAX_Z(*puVar8);
        }
        puVar8[3] = 0xf;
        puVar8[2] = 0;
        *(undefined1 *)puVar8 = 0;
      }
      __3_YAXPEAX_Z(puVar2);
    }
    goto code_r0x00018063675e;
  }
  puVar8 = puStack_1e8;
  if (0xf < (ulonglong)puStack_1e8[3]) {
    puVar8 = (undefined8 *)*puStack_1e8;
  }
  uVar5 = atoi(puVar8);
  plStack_1f8 = (longlong *)0x0;
  lStack_1f0 = 0;
  plStack_1f8 = (longlong *)FUN_180596c10(extraout_XMM0_Da,0,0);
  FUN_180636e60(param_1,uVar5,puVar2 + 4,&plStack_1f8);
  if (lStack_1f0 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      pcStack_210 = "Relation module list is empty.";
      puStack_218 = (undefined1 *)CONCAT44(puStack_218._4_4_,0x1dd5);
      FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807e3288);
    }
    plVar10 = (longlong *)*plStack_1f8;
    *plStack_1f8 = (longlong)plStack_1f8;
    plStack_1f8[1] = (longlong)plStack_1f8;
    lStack_1f0 = 0;
    if (plVar10 != plStack_1f8) {
      do {
        plVar1 = (longlong *)*plVar10;
        if (0xf < (ulonglong)plVar10[6]) {
          __3_YAXPEAX_Z(plVar10[3]);
        }
        plVar10[6] = 0xf;
        plVar10[5] = 0;
        *(undefined1 *)(plVar10 + 3) = 0;
        __3_YAXPEAX_Z(plVar10);
        plVar10 = plVar1;
      } while (plVar1 != plStack_1f8);
    }
    __3_YAXPEAX_Z();
    for (puVar8 = puVar2; puVar8 != puVar3; puVar8 = puVar8 + 4) {
      if (0xf < (ulonglong)puVar8[3]) {
        __3_YAXPEAX_Z(*puVar8);
      }
      puVar8[3] = 0xf;
      puVar8[2] = 0;
      *(undefined1 *)puVar8 = 0;
    }
    __3_YAXPEAX_Z(puVar2);
    goto code_r0x00018063675e;
  }
  puVar9 = (undefined4 *)(*plStack_1f8 + 0x10);
  uStack_180 = 0xf;
  uStack_188 = 0;
  auStack_198[0]._0_1_ = 0;
  if (puVar9 != auStack_1a0) {
    auStack_1a0[0] = *puVar9;
    puVar8 = (undefined8 *)(*plStack_1f8 + 0x18);
    if (auStack_198 != puVar8) {
      FUN_180577f30(auStack_198,puVar8,0,0xffffffffffffffff);
    }
  }
  uStack_158 = 0;
  func_0x000180746610(auStack_157,0,0xff);
  uStack_1a8 = 0xf;
  uStack_1b0 = 0;
  auStack_1c0[0]._0_1_ = 0;
  if (uVar12 < 3) {
    puVar8 = auStack_198;
code_r0x0001806364bf:
    FUN_180577f30(auStack_1c0,puVar8,0,0xffffffffffffffff);
    puStack_218 = (undefined1 *)CONCAT71(auStack_1c0[0]._1_7_,(undefined1)auStack_1c0[0]);
    if (uStack_1a8 < 0x10) goto code_r0x0001806364dc;
  }
  else {
    puVar8 = puVar2 + 8;
    if (auStack_1c0 != puVar8) goto code_r0x0001806364bf;
code_r0x0001806364dc:
    puStack_218 = (undefined1 *)auStack_1c0;
  }
  uVar5 = _snprintf(&uStack_158,0xff,&UNK_1807e3128,auStack_1a0[0]);
  if ((uRam0000000180976944 & 1) == 0) {
    uRam0000000180976944 = uRam0000000180976944 | 1;
    puRam0000000180976948 = &UNK_1807ecd40;
    uRam0000000180976950 = 0;
    uRam0000000180976958 = 0;
    uVar5 = FUN_180745c88(FUN_18075fac0);
  }
  puStack_218 = (undefined1 *)uStack_1d0;
  iVar6 = FUN_1806b17f0(uVar5,&uStack_158,param_3,param_4);
  if (iVar6 == 0) {
    if (0xf < uStack_1a8) {
      __3_YAXPEAX_Z(CONCAT71(auStack_1c0[0]._1_7_,(undefined1)auStack_1c0[0]));
    }
    uStack_1a8 = 0xf;
    uStack_1b0 = 0;
    auStack_1c0[0]._0_1_ = 0;
    if (0xf < uStack_180) {
      __3_YAXPEAX_Z(CONCAT71(auStack_198[0]._1_7_,(undefined1)auStack_198[0]));
    }
    uStack_180 = 0xf;
    uStack_188 = 0;
    auStack_198[0]._0_1_ = 0;
    plVar10 = (longlong *)*plStack_1f8;
    *plStack_1f8 = (longlong)plStack_1f8;
    plStack_1f8[1] = (longlong)plStack_1f8;
    lStack_1f0 = 0;
    if (plVar10 != plStack_1f8) {
      do {
        plVar1 = (longlong *)*plVar10;
        if (0xf < (ulonglong)plVar10[6]) {
          __3_YAXPEAX_Z(plVar10[3]);
        }
        plVar10[6] = 0xf;
        plVar10[5] = 0;
        *(undefined1 *)(plVar10 + 3) = 0;
        __3_YAXPEAX_Z(plVar10);
        plVar10 = plVar1;
      } while (plVar1 != plStack_1f8);
    }
    __3_YAXPEAX_Z();
    FUN_18059f930(&puStack_1e8);
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      puVar8 = auStack_1c0;
      if (0xf < uStack_1a8) {
        puVar8 = (undefined8 *)CONCAT71(auStack_1c0[0]._1_7_,(undefined1)auStack_1c0[0]);
      }
      uVar7 = FUN_18057a310();
      pcStack_210 = (char *)CONCAT44(pcStack_210._4_4_,auStack_1a0[0]);
      puStack_218 = (undefined1 *)CONCAT44(puStack_218._4_4_,0x1de6);
      puStack_208 = (undefined1 *)puVar8;
      iStack_200 = iVar6;
      FUN_18057a4b0(uVar7,4,&UNK_1807e3258,&UNK_1807e3288);
    }
    if (0xf < uStack_1a8) {
      __3_YAXPEAX_Z(CONCAT71(auStack_1c0[0]._1_7_,(undefined1)auStack_1c0[0]));
    }
    uStack_1a8 = 0xf;
    uStack_1b0 = 0;
    auStack_1c0[0]._0_1_ = 0;
    if (0xf < uStack_180) {
      __3_YAXPEAX_Z(CONCAT71(auStack_198[0]._1_7_,(undefined1)auStack_198[0]));
    }
    uStack_180 = 0xf;
    uStack_188 = 0;
    auStack_198[0]._0_1_ = 0;
    plVar10 = (longlong *)*plStack_1f8;
    *plStack_1f8 = (longlong)plStack_1f8;
    plStack_1f8[1] = (longlong)plStack_1f8;
    lStack_1f0 = 0;
    if (plVar10 != plStack_1f8) {
      do {
        plVar1 = (longlong *)*plVar10;
        if (0xf < (ulonglong)plVar10[6]) {
          __3_YAXPEAX_Z(plVar10[3]);
        }
        plVar10[6] = 0xf;
        plVar10[5] = 0;
        *(undefined1 *)(plVar10 + 3) = 0;
        __3_YAXPEAX_Z(plVar10);
        plVar10 = plVar1;
      } while (plVar1 != plStack_1f8);
    }
    __3_YAXPEAX_Z();
    for (puVar8 = puVar2; puVar8 != puVar3; puVar8 = puVar8 + 4) {
      if (0xf < (ulonglong)puVar8[3]) {
        __3_YAXPEAX_Z(*puVar8);
      }
      puVar8[3] = 0xf;
      puVar8[2] = 0;
      *(undefined1 *)puVar8 = 0;
    }
    __3_YAXPEAX_Z(puVar2);
  }
code_r0x00018063675e:
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_238);
  return;
}

