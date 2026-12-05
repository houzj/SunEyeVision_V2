
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d2b30(undefined8 *param_1,int param_2,undefined8 param_3,char *param_4)

{
  longlong *plVar1;
  char cVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined1 auStack_368 [32];
  undefined1 **ppuStack_348;
  undefined8 *puStack_340;
  undefined8 *puStack_338;
  undefined8 *puStack_330;
  undefined8 *puStack_328;
  undefined8 *puStack_320;
  undefined1 **ppuStack_318;
  undefined1 **ppuStack_310;
  undefined8 uStack_308;
  undefined1 uStack_300;
  undefined7 uStack_2ff;
  undefined8 uStack_2f0;
  ulonglong uStack_2e8;
  undefined1 uStack_2e0;
  undefined7 uStack_2df;
  undefined8 uStack_2d0;
  ulonglong uStack_2c8;
  char acStack_2b8 [8];
  undefined1 auStack_2b0 [16];
  undefined1 uStack_2a0;
  undefined7 uStack_29f;
  undefined8 uStack_290;
  ulonglong uStack_288;
  undefined1 uStack_280;
  undefined7 uStack_27f;
  longlong lStack_270;
  ulonglong uStack_268;
  undefined8 uStack_260;
  undefined8 uStack_258;
  undefined8 uStack_250;
  undefined2 uStack_248;
  char cStack_246;
  undefined1 uStack_240;
  undefined7 uStack_23f;
  undefined8 uStack_230;
  ulonglong uStack_228;
  undefined1 *puStack_218;
  undefined4 uStack_210;
  undefined1 auStack_20c [12];
  ulonglong uStack_200;
  undefined8 uStack_1e8;
  undefined4 uStack_1e0;
  undefined8 uStack_1b8;
  undefined4 uStack_1b0;
  undefined8 uStack_188;
  undefined4 uStack_180;
  undefined8 uStack_158;
  undefined4 uStack_150;
  undefined1 *puStack_128;
  undefined4 uStack_120;
  undefined1 *puStack_f8;
  undefined4 uStack_f0;
  undefined1 *puStack_c8;
  undefined4 uStack_c0;
  undefined8 uStack_98;
  undefined4 uStack_90;
  undefined1 *puStack_68;
  undefined4 uStack_60;
  ulonglong uStack_38;
  
  uStack_308 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_368;
  uStack_2c8 = 0xf;
  uStack_2d0 = 0;
  uStack_2e0 = 0;
  FUN_1806a81b0(&uStack_2e0,(longlong)(param_2 * 2),0x20);
  uStack_288 = 0xf;
  uStack_290 = 0;
  uStack_2a0 = 0;
  uStack_268 = 0xf;
  lStack_270 = 0;
  uStack_280 = 0;
  uStack_260 = 0;
  uStack_258 = 0;
  uStack_250 = 0;
  uStack_248 = *(undefined2 *)param_4;
  cStack_246 = param_4[2];
  uStack_228 = 0xf;
  uStack_230 = 0;
  uStack_240 = 0;
  FUN_180577f30(&uStack_240,&uStack_2e0,0,0xffffffffffffffff);
  if (*param_4 != '\0') {
    cVar2 = FUN_1806d6fb0(param_1,auStack_2b0);
    acStack_2b8[0] = '\x01';
    if (cVar2 != '\0') goto code_r0x0001806d2c17;
  }
  acStack_2b8[0] = '\0';
code_r0x0001806d2c17:
  FUN_1806c9480(acStack_2b8,param_3);
  puStack_218 = (undefined1 *)func_0x000180700ef0(*(undefined4 *)(param_1 + 2),auStack_20c);
  lVar4 = -1;
  do {
    lVar4 = lVar4 + 1;
  } while (puStack_218[lVar4] != '\0');
  uStack_210 = (undefined4)lVar4;
  plVar1 = (longlong *)*param_1;
  puStack_128 = (undefined1 *)plVar1;
  if (0xf < (ulonglong)plVar1[3]) {
    puStack_128 = (undefined1 *)*plVar1;
  }
  uStack_120 = (undefined4)plVar1[2];
  puStack_c8 = &uStack_2e0;
  if (0xf < uStack_2c8) {
    puStack_c8 = (undefined1 *)CONCAT71(uStack_2df,uStack_2e0);
  }
  uStack_c0 = (undefined4)uStack_2d0;
  puStack_f8 = (undefined1 *)0x0;
  uStack_f0 = 0xffffffff;
  puStack_68 = (undefined1 *)0x0;
  uStack_60 = 0xffffffff;
  uStack_1e8 = 0;
  uStack_1e0 = 0xffffffff;
  uStack_158 = 0;
  uStack_150 = 0xffffffff;
  uStack_98 = 0;
  uStack_90 = 0xffffffff;
  uStack_1b8 = 0;
  uStack_1b0 = 0xffffffff;
  uStack_188 = 0;
  uStack_180 = 0xffffffff;
  ppuStack_310 = &puStack_f8;
  ppuStack_318 = &puStack_68;
  puStack_320 = &uStack_1e8;
  puStack_328 = &uStack_158;
  puStack_330 = &uStack_98;
  puStack_338 = &uStack_1b8;
  puStack_340 = &uStack_188;
  ppuStack_348 = &puStack_218;
  FUN_18072b800(param_3,&UNK_180765940,&puStack_c8,&puStack_128);
  uStack_2e8 = 0xf;
  uStack_2f0 = 0;
  uStack_300 = 0;
  cVar2 = FUN_1806d6240(param_2,param_1[4],&uStack_300);
  if (cVar2 != '\0') {
    puStack_218 = &uStack_300;
    if (0xf < uStack_2e8) {
      puStack_218 = (undefined1 *)CONCAT71(uStack_2ff,uStack_300);
    }
    uStack_210 = (undefined4)uStack_2f0;
    puStack_c8 = (undefined1 *)0x0;
    uStack_c0 = 0xffffffff;
    puStack_128 = (undefined1 *)0x0;
    uStack_120 = 0xffffffff;
    uStack_188 = 0;
    uStack_180 = 0xffffffff;
    uStack_1b8 = 0;
    uStack_1b0 = 0xffffffff;
    uStack_98 = 0;
    uStack_90 = 0xffffffff;
    uStack_158 = 0;
    uStack_150 = 0xffffffff;
    uStack_1e8 = 0;
    uStack_1e0 = 0xffffffff;
    puStack_68 = (undefined1 *)0x0;
    uStack_60 = 0xffffffff;
    puStack_f8 = (undefined1 *)0x0;
    uStack_f0 = 0xffffffff;
    ppuStack_310 = &puStack_c8;
    ppuStack_318 = &puStack_128;
    puStack_320 = &uStack_188;
    puStack_328 = &uStack_1b8;
    puStack_330 = &uStack_98;
    puStack_338 = &uStack_158;
    puStack_340 = &uStack_1e8;
    ppuStack_348 = &puStack_68;
    FUN_18072b800(param_3,&UNK_18076594c,&puStack_218,&puStack_f8);
  }
  FUN_180581e20(param_3,&UNK_1807658b4,2);
  if ((acStack_2b8[0] != '\0') && (lStack_270 != 0)) {
    uVar3 = FUN_1806d6330(acStack_2b8,&puStack_218,&uStack_280);
    FUN_180581d00(param_3,uVar3,0,0xffffffffffffffff);
    if (0xf < uStack_200) {
      func_0x000180745cac(puStack_218);
    }
  }
  if (0xf < uStack_2e8) {
    func_0x000180745cac(CONCAT71(uStack_2ff,uStack_300));
  }
  uStack_2e8 = 0xf;
  uStack_2f0 = 0;
  uStack_300 = 0;
  if (0xf < uStack_228) {
    func_0x000180745cac(CONCAT71(uStack_23f,uStack_240));
  }
  uStack_228 = 0xf;
  uStack_230 = 0;
  uStack_240 = 0;
  FUN_18059f930(&uStack_260);
  if (0xf < uStack_268) {
    func_0x000180745cac(CONCAT71(uStack_27f,uStack_280));
  }
  uStack_268 = 0xf;
  lStack_270 = 0;
  uStack_280 = 0;
  if (0xf < uStack_288) {
    func_0x000180745cac(CONCAT71(uStack_29f,uStack_2a0));
  }
  uStack_288 = 0xf;
  uStack_290 = 0;
  uStack_2a0 = 0;
  if (0xf < uStack_2c8) {
    func_0x000180745cac(CONCAT71(uStack_2df,uStack_2e0));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_368);
  return;
}

