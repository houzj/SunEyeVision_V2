
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d2660(undefined8 *param_1,int param_2,undefined8 param_3,char *param_4)

{
  longlong *plVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 uVar5;
  int iVar6;
  undefined1 auStack_358 [32];
  undefined8 *puStack_338;
  undefined8 *puStack_330;
  undefined8 *puStack_328;
  undefined8 *puStack_320;
  undefined8 *puStack_318;
  undefined8 *puStack_310;
  longlong *plStack_308;
  undefined1 **ppuStack_300;
  undefined8 uStack_2f8;
  undefined1 uStack_2f0;
  undefined7 uStack_2ef;
  undefined8 uStack_2e0;
  ulonglong uStack_2d8;
  char acStack_2c8 [8];
  undefined1 auStack_2c0 [16];
  undefined1 uStack_2b0;
  undefined7 uStack_2af;
  undefined8 uStack_2a0;
  ulonglong uStack_298;
  undefined1 uStack_290;
  undefined7 uStack_28f;
  longlong lStack_280;
  ulonglong uStack_278;
  undefined8 *puStack_270;
  undefined8 *puStack_268;
  undefined8 uStack_260;
  undefined2 uStack_258;
  char cStack_256;
  undefined1 uStack_250;
  undefined7 uStack_24f;
  undefined8 uStack_240;
  ulonglong uStack_238;
  undefined1 *puStack_228;
  undefined4 uStack_220;
  ulonglong uStack_210;
  undefined8 uStack_1f8;
  undefined4 uStack_1f0;
  undefined8 uStack_1c8;
  undefined4 uStack_1c0;
  undefined8 uStack_198;
  undefined4 uStack_190;
  undefined8 uStack_168;
  undefined4 uStack_160;
  longlong lStack_138;
  undefined4 uStack_130;
  undefined8 uStack_108;
  undefined4 uStack_100;
  undefined1 *puStack_d8;
  undefined4 uStack_d0;
  undefined8 uStack_a8;
  undefined4 uStack_a0;
  undefined8 uStack_78;
  undefined4 uStack_70;
  ulonglong uStack_48;
  
  uStack_2f8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_358;
  uStack_2d8 = 0xf;
  iVar6 = 0;
  uStack_2e0 = 0;
  uStack_2f0 = 0;
  FUN_1806a81b0(&uStack_2f0,(longlong)(param_2 * 2),0x20);
  uStack_298 = 0xf;
  uStack_2a0 = 0;
  uStack_2b0 = 0;
  uStack_278 = 0xf;
  lStack_280 = 0;
  uStack_290 = 0;
  puStack_270 = (undefined8 *)0x0;
  puStack_268 = (undefined8 *)0x0;
  uStack_260 = 0;
  uStack_258 = *(undefined2 *)param_4;
  cStack_256 = param_4[2];
  uStack_238 = 0xf;
  uStack_240 = 0;
  uStack_250 = 0;
  FUN_180577f30(&uStack_250,&uStack_2f0,0,0xffffffffffffffff);
  if (*param_4 != '\0') {
    cVar4 = FUN_1806d6f40(param_1,auStack_2c0);
    acStack_2c8[0] = '\x01';
    if (cVar4 != '\0') goto code_r0x0001806d2748;
  }
  acStack_2c8[0] = '\0';
code_r0x0001806d2748:
  FUN_1806c9480(acStack_2c8,param_3);
  plVar1 = (longlong *)*param_1;
  lStack_138 = (longlong)plVar1;
  if (0xf < (ulonglong)plVar1[3]) {
    lStack_138 = *plVar1;
  }
  uStack_130 = (undefined4)plVar1[2];
  puStack_d8 = &uStack_2f0;
  if (0xf < uStack_2d8) {
    puStack_d8 = (undefined1 *)CONCAT71(uStack_2ef,uStack_2f0);
  }
  uStack_d0 = (undefined4)uStack_2e0;
  puStack_228 = (undefined1 *)0x0;
  uStack_220 = 0xffffffff;
  uStack_168 = 0;
  uStack_160 = 0xffffffff;
  uStack_78 = 0;
  uStack_70 = 0xffffffff;
  uStack_108 = 0;
  uStack_100 = 0xffffffff;
  uStack_1f8 = 0;
  uStack_1f0 = 0xffffffff;
  uStack_a8 = 0;
  uStack_a0 = 0xffffffff;
  uStack_1c8 = 0;
  uStack_1c0 = 0xffffffff;
  uStack_198 = 0;
  uStack_190 = 0xffffffff;
  ppuStack_300 = &puStack_228;
  plStack_308 = &uStack_168;
  puStack_310 = &uStack_78;
  puStack_318 = &uStack_108;
  puStack_320 = &uStack_1f8;
  puStack_328 = &uStack_a8;
  puStack_330 = &uStack_1c8;
  puStack_338 = &uStack_198;
  FUN_18072b800(param_3,&UNK_180765930,&puStack_d8,&lStack_138);
  FUN_1806d65e0(param_2 + 1,param_1[4],param_3);
  if (0 < *(int *)((longlong)param_1 + 0x2c)) {
    do {
      FUN_1806d2b30(param_1[6] + (longlong)iVar6 * 0x28,param_2 + 1,param_3,param_4);
      iVar6 = iVar6 + 1;
    } while (iVar6 < *(int *)((longlong)param_1 + 0x2c));
  }
  puStack_228 = &uStack_2f0;
  if (0xf < uStack_2d8) {
    puStack_228 = (undefined1 *)CONCAT71(uStack_2ef,uStack_2f0);
  }
  uStack_220 = (undefined4)uStack_2e0;
  puStack_d8 = (undefined1 *)0x0;
  uStack_d0 = 0xffffffff;
  lStack_138 = 0;
  uStack_130 = 0xffffffff;
  uStack_198 = 0;
  uStack_190 = 0xffffffff;
  uStack_1c8 = 0;
  uStack_1c0 = 0xffffffff;
  uStack_a8 = 0;
  uStack_a0 = 0xffffffff;
  uStack_1f8 = 0;
  uStack_1f0 = 0xffffffff;
  uStack_108 = 0;
  uStack_100 = 0xffffffff;
  uStack_78 = 0;
  uStack_70 = 0xffffffff;
  uStack_168 = 0;
  uStack_160 = 0xffffffff;
  ppuStack_300 = &puStack_d8;
  plStack_308 = &lStack_138;
  puStack_310 = &uStack_198;
  puStack_318 = &uStack_1c8;
  puStack_320 = &uStack_a8;
  puStack_328 = &uStack_1f8;
  puStack_330 = &uStack_108;
  puStack_338 = &uStack_78;
  FUN_18072b800(param_3,&UNK_1807658c0,&puStack_228,&uStack_168);
  if ((acStack_2c8[0] != '\0') && (lStack_280 != 0)) {
    uVar5 = FUN_1806d6330(acStack_2c8,&puStack_228,&uStack_290);
    FUN_180581d00(param_3,uVar5,0,0xffffffffffffffff);
    if (0xf < uStack_210) {
      func_0x000180745cac(puStack_228);
    }
  }
  if (0xf < uStack_238) {
    func_0x000180745cac(CONCAT71(uStack_24f,uStack_250));
  }
  puVar3 = puStack_268;
  uStack_238 = 0xf;
  uStack_240 = 0;
  uStack_250 = 0;
  puVar2 = puStack_270;
  if (puStack_270 != (undefined8 *)0x0) {
    for (; puVar2 != puVar3; puVar2 = puVar2 + 4) {
      if (0xf < (ulonglong)puVar2[3]) {
        func_0x000180745cac(*puVar2);
      }
      puVar2[3] = 0xf;
      puVar2[2] = 0;
      *(undefined1 *)puVar2 = 0;
    }
    func_0x000180745cac(puStack_270);
    puStack_270 = (undefined8 *)0x0;
    puStack_268 = (undefined8 *)0x0;
    uStack_260 = 0;
  }
  if (0xf < uStack_278) {
    func_0x000180745cac(CONCAT71(uStack_28f,uStack_290));
  }
  uStack_278 = 0xf;
  lStack_280 = 0;
  uStack_290 = 0;
  if (0xf < uStack_298) {
    func_0x000180745cac(CONCAT71(uStack_2af,uStack_2b0));
  }
  uStack_298 = 0xf;
  uStack_2a0 = 0;
  uStack_2b0 = 0;
  if (0xf < uStack_2d8) {
    func_0x000180745cac(CONCAT71(uStack_2ef,uStack_2f0));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_358);
  return;
}

