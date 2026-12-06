
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d0950(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  undefined8 uVar6;
  int iVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  uint uVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
  longlong lVar13;
  undefined1 auStack_308 [32];
  undefined8 *puStack_2e8;
  undefined8 *puStack_2e0;
  undefined8 *puStack_2d8;
  undefined8 *puStack_2d0;
  undefined8 *puStack_2c8;
  undefined8 *puStack_2c0;
  undefined8 *puStack_2b8;
  undefined8 *puStack_2b0;
  longlong lStack_2a8;
  ulonglong uStack_2a0;
  undefined8 *puStack_298;
  ulonglong uStack_290;
  longlong lStack_288;
  longlong lStack_280;
  longlong lStack_278;
  undefined8 uStack_270;
  undefined1 uStack_268;
  undefined7 uStack_267;
  undefined8 uStack_258;
  ulonglong uStack_250;
  undefined1 uStack_248;
  undefined7 uStack_247;
  undefined8 uStack_238;
  ulonglong uStack_230;
  undefined8 auStack_228 [3];
  ulonglong uStack_210;
  undefined8 uStack_208;
  undefined4 uStack_200;
  undefined8 uStack_1d8;
  undefined4 uStack_1d0;
  undefined8 uStack_1a8;
  undefined4 uStack_1a0;
  undefined8 uStack_178;
  undefined4 uStack_170;
  undefined8 uStack_148;
  undefined4 uStack_140;
  undefined8 uStack_118;
  undefined4 uStack_110;
  undefined8 uStack_e8;
  undefined4 uStack_e0;
  longlong lStack_b8;
  undefined4 uStack_b0;
  undefined8 uStack_88;
  undefined4 uStack_80;
  longlong lStack_58;
  undefined4 uStack_50;
  ulonglong uStack_28;
  
  uStack_270 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_308;
  uVar9 = 0;
  uStack_2a0 = uStack_2a0 & 0xffffffff00000000;
  lStack_288 = param_1;
  lStack_280 = param_3;
  lStack_278 = param_2;
  if (*(longlong *)(param_2 + 0x20) == 0) {
    uVar4 = FUN_180718aa0();
    *(undefined8 *)(param_2 + 0x20) = uVar4;
  }
  if (0 < *(int *)(param_2 + 0x48)) {
    lStack_2a8 = 0;
    uVar8 = uVar9;
    do {
      FUN_1806d0950(lStack_288,(longlong)(int)uVar8 * 0xa8 + *(longlong *)(param_2 + 0x50),
                    *(undefined8 *)(*(longlong *)(lStack_280 + 0x60) + 8 + lStack_2a8));
      uVar10 = (int)uVar8 + 1;
      uVar8 = (ulonglong)uVar10;
      lStack_2a8 = lStack_2a8 + 8;
    } while ((int)uVar10 < *(int *)(param_2 + 0x48));
  }
  uStack_2a0 = uStack_2a0 & 0xffffffff00000000;
  if (0 < *(int *)(param_2 + 0x58)) {
    lStack_2a8 = 0;
    do {
      puVar11 = (undefined8 *)(*(longlong *)(param_2 + 0x60) + lStack_2a8);
      puStack_298 = puVar11;
      if (puVar11[4] == 0) {
        uVar4 = FUN_1807189e0();
        puVar11[4] = uVar4;
      }
      puVar3 = puStack_298;
      uStack_290 = uStack_290 & 0xffffffff00000000;
      uVar8 = uVar9;
      uVar12 = uVar9;
      if (0 < *(int *)((longlong)puVar11 + 0x2c)) {
        do {
          iVar7 = (int)uVar8;
          puStack_298 = (undefined8 *)(puVar3[6] + uVar12);
          if (puStack_298[4] == 0) {
            uVar4 = FUN_180718a10();
            puStack_298[4] = uVar4;
            iVar7 = (int)uStack_290;
          }
          uVar10 = iVar7 + 1;
          uStack_290 = CONCAT44(uStack_290._4_4_,uVar10);
          uVar8 = (ulonglong)uVar10;
          param_2 = lStack_278;
          uVar12 = uVar12 + 0x28;
        } while ((int)uVar10 < *(int *)((longlong)puVar3 + 0x2c));
      }
      iVar7 = (int)uStack_2a0 + 1;
      uStack_2a0 = CONCAT44(uStack_2a0._4_4_,iVar7);
      lStack_2a8 = lStack_2a8 + 0x38;
    } while (iVar7 < *(int *)(param_2 + 0x58));
  }
  if (0 < *(int *)(param_2 + 0x2c)) {
    lStack_2a8 = 0;
    uVar8 = uVar9;
    do {
      FUN_1806cfa70(lStack_288,(longlong)(int)uVar8 * 0x90 + *(longlong *)(param_2 + 0x30),
                    *(undefined8 *)(*(longlong *)(lStack_280 + 0x30) + 8 + lStack_2a8));
      uVar10 = (int)uVar8 + 1;
      uVar8 = (ulonglong)uVar10;
      lStack_2a8 = lStack_2a8 + 8;
    } while ((int)uVar10 < *(int *)(param_2 + 0x2c));
  }
  if (0 < *(int *)(param_2 + 0x78)) {
    lStack_2a8 = 0;
    uVar8 = uVar9;
    do {
      FUN_1806cfa70(lStack_288,(longlong)(int)uVar8 * 0x90 + *(longlong *)(param_2 + 0x80),
                    *(undefined8 *)(*(longlong *)(lStack_280 + 0x48) + 8 + lStack_2a8));
      uVar10 = (int)uVar8 + 1;
      uVar8 = (ulonglong)uVar10;
      lStack_2a8 = lStack_2a8 + 8;
    } while ((int)uVar10 < *(int *)(param_2 + 0x78));
  }
  uStack_290 = uStack_290 & 0xffffffff00000000;
  if (0 < *(int *)(param_2 + 0x2c)) {
    lStack_2a8 = 0;
    uStack_2a0 = 0xfffffffffffffff8;
    do {
      iVar7 = (int)uVar9;
      lVar13 = *(longlong *)(param_2 + 0x30);
      puStack_298 = *(undefined8 **)(lVar13 + 0x58 + lStack_2a8);
      if (puStack_298 != (undefined8 *)0x0) {
        if ((0 < *(int *)((longlong)puStack_298 + 0x1c)) &&
           (*(undefined8 **)(lVar13 + -0x38 + lStack_2a8) != puStack_298)) {
          plVar2 = (longlong *)*puStack_298;
          lStack_b8 = (longlong)plVar2;
          if (0xf < (ulonglong)plVar2[3]) {
            lStack_b8 = *plVar2;
          }
          uStack_b0 = (undefined4)plVar2[2];
          plVar2 = *(longlong **)(lVar13 + -0x90 + lStack_2a8);
          lStack_58 = (longlong)plVar2;
          if (0xf < (ulonglong)plVar2[3]) {
            lStack_58 = *plVar2;
          }
          uStack_50 = (undefined4)plVar2[2];
          uStack_88 = 0;
          uStack_80 = 0xffffffff;
          uStack_1a8 = 0;
          uStack_1a0 = 0xffffffff;
          uStack_e8 = 0;
          uStack_e0 = 0xffffffff;
          uStack_148 = 0;
          uStack_140 = 0xffffffff;
          uStack_208 = 0;
          uStack_200 = 0xffffffff;
          uStack_1d8 = 0;
          uStack_1d0 = 0xffffffff;
          uStack_178 = 0;
          uStack_170 = 0xffffffff;
          uStack_118 = 0;
          uStack_110 = 0xffffffff;
          puStack_2b0 = &uStack_88;
          puStack_2b8 = &uStack_1a8;
          puStack_2c0 = &uStack_e8;
          puStack_2c8 = &uStack_148;
          puStack_2d8 = &uStack_1d8;
          puStack_2e0 = &uStack_178;
          puStack_2e8 = &uStack_118;
          puStack_2d0 = &uStack_208;
          puVar5 = (undefined1 *)FUN_18072b750(auStack_228,&UNK_1807663d0,&lStack_58,&lStack_b8);
          uVar4 = FUN_180583670(&uStack_248,*(undefined8 *)(param_2 + 8),&UNK_1807cfcb0);
          uVar4 = FUN_1806c0350(&uStack_268,uVar4,
                                *(undefined8 *)(*(longlong *)(param_2 + 0x30) + -0x90 + lStack_2a8))
          ;
          puStack_2e8 = (undefined8 *)puVar5;
          FUN_1806c8710(lStack_288,uVar4,
                        *(undefined8 *)(*(longlong *)(lStack_280 + 0x30) + 8 + uStack_2a0),9);
          if (0xf < uStack_250) {
            func_0x000180745cac(CONCAT71(uStack_267,uStack_268));
          }
          uStack_250 = 0xf;
          uStack_258 = 0;
          uStack_268 = 0;
          if (0xf < uStack_230) {
            func_0x000180745cac(CONCAT71(uStack_247,uStack_248));
          }
          uStack_230 = 0xf;
          uStack_238 = 0;
          uStack_248 = 0;
          if (0xf < uStack_210) {
            func_0x000180745cac(auStack_228[0]);
          }
          iVar7 = (int)uStack_290;
        }
        piVar1 = (int *)(*(longlong *)(param_2 + 0x40) + 0x1c +
                        (longlong)
                        (int)(((longlong)puStack_298 - *(longlong *)(puStack_298[2] + 0x40)) / 0x30)
                        * 0x30);
        *piVar1 = *piVar1 + 1;
      }
      uVar10 = iVar7 + 1;
      uVar9 = (ulonglong)uVar10;
      uStack_290 = CONCAT44(uStack_290._4_4_,uVar10);
      uStack_2a0 = uStack_2a0 + 8;
      lStack_2a8 = lStack_2a8 + 0x90;
    } while ((int)uVar10 < *(int *)(param_2 + 0x2c));
  }
  uStack_2a0 = uStack_2a0 & 0xffffffff00000000;
  if (0 < *(int *)(param_2 + 0x38)) {
    lStack_2a8 = 0;
    uStack_290 = 0;
    do {
      puVar11 = (undefined8 *)(*(longlong *)(param_2 + 0x40) + uStack_290);
      puStack_298 = puVar11;
      if (*(int *)((longlong)puVar11 + 0x1c) == 0) {
        uVar4 = FUN_180583670(auStack_228,*(undefined8 *)(param_2 + 8),&UNK_1807cfcb0);
        uVar6 = FUN_1806c0350(&uStack_248,uVar4,*puVar11);
        uVar4 = *(undefined8 *)(*(longlong *)(lStack_280 + 0xa8) + 8 + lStack_2a8);
        uStack_250 = 0xf;
        uStack_258 = 0;
        uStack_268 = 0;
        FUN_180577de0(&uStack_268,&UNK_180766458,0x23);
        puStack_2e8 = (undefined8 *)&uStack_268;
        FUN_1806c8710(lStack_288,uVar6,uVar4,0);
        if (0xf < uStack_250) {
          func_0x000180745cac(CONCAT71(uStack_267,uStack_268));
        }
        if (0xf < uStack_230) {
          func_0x000180745cac(CONCAT71(uStack_247,uStack_248));
        }
        uStack_230 = 0xf;
        uStack_238 = 0;
        uStack_248 = 0;
        if (0xf < uStack_210) {
          func_0x000180745cac(auStack_228[0]);
        }
      }
      puVar11 = puStack_298;
      uVar4 = FUN_1806ca010(*(undefined8 *)(lStack_288 + 8),
                            *(int *)((longlong)puStack_298 + 0x1c) * 8);
      puVar11[4] = uVar4;
      *(undefined4 *)((longlong)puVar11 + 0x1c) = 0;
      if (puVar11[5] == 0) {
        uVar4 = FUN_180718b00();
        puVar11[5] = uVar4;
      }
      iVar7 = (int)uStack_2a0 + 1;
      uStack_2a0 = CONCAT44(uStack_2a0._4_4_,iVar7);
      uStack_290 = uStack_290 + 0x30;
      lStack_2a8 = lStack_2a8 + 8;
    } while (iVar7 < *(int *)(param_2 + 0x38));
  }
  uVar8 = 0;
  uVar9 = uVar8;
  if (0 < *(int *)(param_2 + 0x2c)) {
    do {
      lVar13 = *(longlong *)(*(longlong *)(param_2 + 0x30) + 0x58 + uVar9);
      if (lVar13 != 0) {
        lVar13 = (longlong)
                 (int)((lVar13 - *(longlong *)(*(longlong *)(lVar13 + 0x10) + 0x40)) / 0x30) * 0x30
                 + *(longlong *)(param_2 + 0x40);
        *(undefined4 *)(*(longlong *)(param_2 + 0x30) + 0x48 + uVar9) =
             *(undefined4 *)(lVar13 + 0x1c);
        *(longlong *)(*(longlong *)(lVar13 + 0x20) + (longlong)*(int *)(lVar13 + 0x1c) * 8) =
             (longlong)(int)uVar8 * 0x90 + *(longlong *)(param_2 + 0x30);
        *(int *)(lVar13 + 0x1c) = *(int *)(lVar13 + 0x1c) + 1;
      }
      uVar10 = (int)uVar8 + 1;
      uVar8 = (ulonglong)uVar10;
      uVar9 = uVar9 + 0x90;
    } while ((int)uVar10 < *(int *)(param_2 + 0x2c));
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_308);
  return;
}

