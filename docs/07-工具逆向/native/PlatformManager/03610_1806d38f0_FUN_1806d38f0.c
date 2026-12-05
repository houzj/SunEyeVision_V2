
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d38f0(undefined8 *param_1,int param_2,undefined8 param_3,char *param_4)

{
  longlong *plVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 uVar5;
  uint uVar6;
  ulonglong uVar8;
  undefined1 auStack_368 [32];
  char *pcStack_348;
  undefined8 *puStack_340;
  undefined8 *puStack_338;
  undefined8 *puStack_330;
  undefined8 *puStack_328;
  undefined8 *puStack_320;
  longlong *plStack_318;
  undefined1 **ppuStack_310;
  undefined8 uStack_308;
  undefined1 uStack_300;
  undefined7 uStack_2ff;
  undefined8 uStack_2f0;
  ulonglong uStack_2e8;
  char acStack_2d8 [8];
  undefined1 auStack_2d0 [16];
  undefined1 uStack_2c0;
  undefined7 uStack_2bf;
  undefined8 uStack_2b0;
  ulonglong uStack_2a8;
  undefined1 uStack_2a0;
  undefined7 uStack_29f;
  longlong lStack_290;
  ulonglong uStack_288;
  undefined8 *puStack_280;
  undefined8 *puStack_278;
  undefined8 uStack_270;
  undefined2 uStack_268;
  char cStack_266;
  undefined1 uStack_260;
  undefined7 uStack_25f;
  undefined8 uStack_250;
  ulonglong uStack_248;
  undefined1 *puStack_238;
  undefined4 uStack_230;
  ulonglong uStack_220;
  undefined8 uStack_208;
  undefined4 uStack_200;
  undefined8 uStack_1d8;
  undefined4 uStack_1d0;
  undefined8 uStack_1a8;
  undefined4 uStack_1a0;
  longlong lStack_178;
  undefined4 uStack_170;
  longlong lStack_148;
  undefined4 uStack_140;
  undefined8 uStack_118;
  undefined4 uStack_110;
  undefined1 *puStack_e8;
  undefined4 uStack_e0;
  undefined8 uStack_b8;
  undefined4 uStack_b0;
  undefined8 uStack_88;
  undefined4 uStack_80;
  ulonglong uStack_58;
  ulonglong uVar7;
  
  uStack_308 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_368;
  uStack_2e8 = 0xf;
  uVar7 = 0;
  uStack_2f0 = 0;
  uStack_300 = 0;
  FUN_1806a81b0(&uStack_300,(longlong)(param_2 * 2),0x20);
  uStack_2a8 = 0xf;
  uStack_2b0 = 0;
  uStack_2c0 = 0;
  uStack_288 = 0xf;
  lStack_290 = 0;
  uStack_2a0 = 0;
  puStack_280 = (undefined8 *)0x0;
  puStack_278 = (undefined8 *)0x0;
  uStack_270 = 0;
  uStack_268 = *(undefined2 *)param_4;
  cStack_266 = param_4[2];
  uStack_248 = 0xf;
  uStack_250 = 0;
  uStack_260 = 0;
  FUN_180577f30(&uStack_260,&uStack_300,0,0xffffffffffffffff);
  if (*param_4 != '\0') {
    cVar4 = FUN_1806d7330(param_1,auStack_2d0);
    acStack_2d8[0] = '\x01';
    if (cVar4 != '\0') goto code_r0x0001806d39dd;
  }
  acStack_2d8[0] = '\0';
code_r0x0001806d39dd:
  FUN_1806c9480(acStack_2d8,param_3);
  plVar1 = (longlong *)*param_1;
  lStack_148 = (longlong)plVar1;
  if (0xf < (ulonglong)plVar1[3]) {
    lStack_148 = *plVar1;
  }
  uStack_140 = (undefined4)plVar1[2];
  puStack_e8 = &uStack_300;
  if (0xf < uStack_2e8) {
    puStack_e8 = (undefined1 *)CONCAT71(uStack_2ff,uStack_300);
  }
  uStack_e0 = (undefined4)uStack_2f0;
  puStack_238 = (undefined1 *)0x0;
  uStack_230 = 0xffffffff;
  lStack_178 = 0;
  uStack_170 = 0xffffffff;
  uStack_88 = 0;
  uStack_80 = 0xffffffff;
  uStack_118 = 0;
  uStack_110 = 0xffffffff;
  uStack_208 = 0;
  uStack_200 = 0xffffffff;
  uStack_b8 = 0;
  uStack_b0 = 0xffffffff;
  uStack_1d8 = 0;
  uStack_1d0 = 0xffffffff;
  uStack_1a8 = 0;
  uStack_1a0 = 0xffffffff;
  ppuStack_310 = &puStack_238;
  plStack_318 = &lStack_178;
  puStack_320 = &uStack_88;
  puStack_328 = &uStack_118;
  puStack_330 = &uStack_208;
  puStack_338 = &uStack_b8;
  puStack_340 = &uStack_1d8;
  pcStack_348 = (char *)&uStack_1a8;
  FUN_18072b800(param_3,&UNK_180765918,&puStack_e8,&lStack_148);
  FUN_1806d65e0(param_2 + 1,param_1[5],param_3);
  if (param_4[2] == '\0') {
    uVar8 = uVar7;
    if (0 < *(int *)((longlong)param_1 + 0x1c)) {
      do {
        pcStack_348 = param_4;
        FUN_1806d2ff0(*(undefined8 *)(uVar8 + param_1[4]),param_2 + 1,1,param_3);
        uVar6 = (int)uVar7 + 1;
        uVar7 = (ulonglong)uVar6;
        uVar8 = uVar8 + 8;
      } while ((int)uVar6 < *(int *)((longlong)param_1 + 0x1c));
    }
    puStack_238 = &uStack_300;
    if (0xf < uStack_2e8) {
      puStack_238 = (undefined1 *)CONCAT71(uStack_2ff,uStack_300);
    }
    uStack_230 = (undefined4)uStack_2f0;
    puStack_e8 = (undefined1 *)0x0;
    uStack_e0 = 0xffffffff;
    lStack_148 = 0;
    uStack_140 = 0xffffffff;
    uStack_1a8 = 0;
    uStack_1a0 = 0xffffffff;
    uStack_1d8 = 0;
    uStack_1d0 = 0xffffffff;
    uStack_b8 = 0;
    uStack_b0 = 0xffffffff;
    uStack_208 = 0;
    uStack_200 = 0xffffffff;
    uStack_118 = 0;
    uStack_110 = 0xffffffff;
    uStack_88 = 0;
    uStack_80 = 0xffffffff;
    lStack_178 = 0;
    uStack_170 = 0xffffffff;
    ppuStack_310 = &puStack_e8;
    plStack_318 = &lStack_148;
    puStack_320 = &uStack_1a8;
    puStack_328 = &uStack_1d8;
    puStack_330 = &uStack_b8;
    puStack_338 = &uStack_208;
    puStack_340 = &uStack_118;
    pcStack_348 = (char *)&uStack_88;
    FUN_18072b800(param_3,&UNK_1807658c0,&puStack_238,&lStack_178);
  }
  else {
    FUN_180581e20(param_3,&UNK_180765928,7);
  }
  if ((acStack_2d8[0] != '\0') && (lStack_290 != 0)) {
    uVar5 = FUN_1806d6330(acStack_2d8,&puStack_238,&uStack_2a0);
    FUN_180581d00(param_3,uVar5,0,0xffffffffffffffff);
    if (0xf < uStack_220) {
      func_0x000180745cac(puStack_238);
    }
  }
  if (0xf < uStack_248) {
    func_0x000180745cac(CONCAT71(uStack_25f,uStack_260));
  }
  puVar3 = puStack_278;
  uStack_248 = 0xf;
  uStack_250 = 0;
  uStack_260 = 0;
  puVar2 = puStack_280;
  if (puStack_280 != (undefined8 *)0x0) {
    for (; puVar2 != puVar3; puVar2 = puVar2 + 4) {
      if (0xf < (ulonglong)puVar2[3]) {
        func_0x000180745cac(*puVar2);
      }
      puVar2[3] = 0xf;
      puVar2[2] = 0;
      *(undefined1 *)puVar2 = 0;
    }
    func_0x000180745cac(puStack_280);
    puStack_280 = (undefined8 *)0x0;
    puStack_278 = (undefined8 *)0x0;
    uStack_270 = 0;
  }
  if (0xf < uStack_288) {
    func_0x000180745cac(CONCAT71(uStack_29f,uStack_2a0));
  }
  uStack_288 = 0xf;
  lStack_290 = 0;
  uStack_2a0 = 0;
  if (0xf < uStack_2a8) {
    func_0x000180745cac(CONCAT71(uStack_2bf,uStack_2c0));
  }
  uStack_2a8 = 0xf;
  uStack_2b0 = 0;
  uStack_2c0 = 0;
  if (0xf < uStack_2e8) {
    func_0x000180745cac(CONCAT71(uStack_2ff,uStack_300));
  }
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_368);
  return;
}

