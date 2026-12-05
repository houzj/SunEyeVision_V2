
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d2ff0(undefined8 *param_1,int param_2,int param_3,undefined8 param_4,char *param_5)

{
  bool bVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined1 *puVar4;
  longlong lVar5;
  undefined1 *puVar6;
  char *pcVar7;
  undefined *puVar8;
  longlong lVar9;
  undefined8 uVar10;
  undefined1 auStack_3e8 [32];
  undefined8 **ppuStack_3c8;
  undefined8 **ppuStack_3c0;
  undefined8 **ppuStack_3b8;
  undefined8 **ppuStack_3b0;
  undefined8 **ppuStack_3a8;
  undefined8 **ppuStack_3a0;
  undefined8 **ppuStack_398;
  undefined8 **ppuStack_390;
  undefined8 uStack_388;
  undefined1 uStack_380;
  undefined7 uStack_37f;
  undefined8 uStack_370;
  ulonglong uStack_368;
  undefined8 auStack_360 [2];
  longlong lStack_350;
  ulonglong uStack_348;
  undefined1 uStack_340;
  undefined7 uStack_33f;
  undefined8 uStack_330;
  ulonglong uStack_328;
  undefined1 uStack_320;
  undefined7 uStack_31f;
  undefined8 uStack_310;
  ulonglong uStack_308;
  undefined8 *puStack_300;
  undefined4 uStack_2f8;
  undefined1 auStack_2f4 [12];
  ulonglong uStack_2e8;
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
  undefined8 uStack_270;
  undefined8 uStack_268;
  undefined8 uStack_260;
  undefined2 uStack_258;
  char cStack_256;
  undefined1 uStack_250;
  undefined7 uStack_24f;
  undefined8 uStack_240;
  ulonglong uStack_238;
  undefined8 *puStack_228;
  undefined4 uStack_220;
  undefined8 uStack_1f8;
  undefined4 uStack_1f0;
  undefined8 *puStack_1c8;
  undefined4 uStack_1c0;
  undefined1 *puStack_198;
  undefined4 uStack_190;
  undefined8 uStack_168;
  undefined4 uStack_160;
  undefined8 uStack_138;
  undefined4 uStack_130;
  undefined8 *puStack_108;
  undefined4 uStack_100;
  undefined8 *puStack_d8;
  undefined4 uStack_d0;
  undefined8 *puStack_a8;
  undefined4 uStack_a0;
  undefined8 *puStack_78;
  undefined4 uStack_70;
  ulonglong uStack_48;
  
  uStack_388 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_3e8;
  uStack_308 = 0xf;
  lVar9 = 0;
  uStack_310 = 0;
  uStack_320 = 0;
  FUN_1806a81b0(&uStack_320,(longlong)(param_2 * 2));
  uStack_368 = 0xf;
  uStack_370 = 0;
  uStack_380 = 0;
  if ((*(int *)((longlong)param_1 + 0x3c) == 0xb) &&
     (*(char *)(*(longlong *)(param_1[0xd] + 0x20) + 0x4b) != '\0')) {
    puVar3 = (undefined8 *)FUN_1806d5050(*(longlong *)(param_1[0xd] + 0x30) + 0x90,&puStack_300);
    puStack_108 = puVar3;
    if (0xf < (ulonglong)puVar3[3]) {
      puStack_108 = (undefined8 *)*puVar3;
    }
    uStack_100 = (undefined4)puVar3[2];
    puVar3 = (undefined8 *)FUN_1806d5050(*(undefined8 *)(param_1[0xd] + 0x30),&uStack_340);
    puStack_a8 = puVar3;
    if (0xf < (ulonglong)puVar3[3]) {
      puStack_a8 = (undefined8 *)*puVar3;
    }
    uStack_a0 = (undefined4)puVar3[2];
    puStack_78 = (undefined8 *)0x0;
    uStack_70 = 0xffffffff;
    puStack_198 = (undefined1 *)0x0;
    uStack_190 = 0xffffffff;
    puStack_228 = (undefined8 *)0x0;
    uStack_220 = 0xffffffff;
    puStack_1c8 = (undefined8 *)0x0;
    uStack_1c0 = 0xffffffff;
    puStack_d8 = (undefined8 *)0x0;
    uStack_d0 = 0xffffffff;
    uStack_138 = 0;
    uStack_130 = 0xffffffff;
    uStack_1f8 = 0;
    uStack_1f0 = 0xffffffff;
    uStack_168 = 0;
    uStack_160 = 0xffffffff;
    ppuStack_390 = &puStack_78;
    ppuStack_398 = (undefined8 **)&puStack_198;
    ppuStack_3a0 = &puStack_228;
    ppuStack_3a8 = &puStack_1c8;
    ppuStack_3b0 = &puStack_d8;
    ppuStack_3b8 = (undefined8 **)&uStack_138;
    ppuStack_3c0 = (undefined8 **)&uStack_1f8;
    ppuStack_3c8 = (undefined8 **)&uStack_168;
    FUN_18072b800(&uStack_380,&UNK_1807658d0,&puStack_a8,&puStack_108);
    if (0xf < uStack_328) {
      func_0x000180745cac(CONCAT71(uStack_33f,uStack_340));
    }
    uStack_328 = 0xf;
    uStack_330 = 0;
    uStack_340 = 0;
  }
  else {
    puVar3 = (undefined8 *)FUN_1806d5050(param_1,&puStack_300);
    if ((undefined8 *)&uStack_380 != puVar3) {
      if (0xf < uStack_368) {
        func_0x000180745cac(CONCAT71(uStack_37f,uStack_380));
      }
      uStack_368 = 0xf;
      uStack_370 = 0;
      uStack_380 = 0;
      FUN_180581c90(&uStack_380,puVar3);
    }
  }
  if (0xf < uStack_2e8) {
    func_0x000180745cac(puStack_300);
  }
  uStack_348 = 0xf;
  lStack_350 = 0;
  auStack_360[0]._0_1_ = 0;
  if ((param_3 == 0) &&
     ((*(int *)((longlong)param_1 + 0x3c) != 0xb ||
      (*(char *)(*(longlong *)(param_1[0xd] + 0x20) + 0x4b) == '\0')))) {
    pcVar7 = *(char **)(&UNK_180762e38 + (longlong)*(int *)(param_1 + 8) * 8);
    lVar5 = lVar9;
    if (*pcVar7 != '\0') {
      lVar5 = -1;
      do {
        lVar5 = lVar5 + 1;
      } while (pcVar7[lVar5] != '\0');
    }
    FUN_180577de0(auStack_360,pcVar7,lVar5);
    puVar6 = (undefined1 *)auStack_360;
    if (0xf < uStack_348) {
      puVar6 = (undefined1 *)CONCAT71(auStack_360[0]._1_7_,(undefined1)auStack_360[0]);
    }
    puVar4 = (undefined1 *)auStack_360;
    if (0xf < uStack_348) {
      puVar4 = (undefined1 *)CONCAT71(auStack_360[0]._1_7_,(undefined1)auStack_360[0]);
    }
    lVar5 = lVar9;
    if (puVar6 + lStack_350 != (undefined1 *)0x0) {
      lVar5 = (longlong)(puVar6 + lStack_350) - (longlong)puVar4;
    }
    FUN_1806526f0(auStack_360,lVar5,1,0x20);
  }
  uStack_298 = 0xf;
  uStack_2a0 = 0;
  uStack_2b0 = 0;
  uStack_278 = 0xf;
  lStack_280 = 0;
  uStack_290 = 0;
  uStack_270 = 0;
  uStack_268 = 0;
  uStack_260 = 0;
  uStack_258 = *(undefined2 *)param_5;
  cStack_256 = param_5[2];
  uStack_238 = 0xf;
  uStack_240 = 0;
  uStack_250 = 0;
  FUN_180577f30(&uStack_250,&uStack_320,0,0xffffffffffffffff);
  if (*param_5 == '\0') {
code_r0x0001806d339e:
    acStack_2c8[0] = '\0';
  }
  else {
    cVar2 = FUN_1806d7020(param_1,auStack_2c0);
    acStack_2c8[0] = '\x01';
    if (cVar2 == '\0') goto code_r0x0001806d339e;
  }
  FUN_1806c9480(acStack_2c8,param_4);
  puStack_300 = (undefined8 *)func_0x000180700ef0(*(undefined4 *)(param_1 + 7),auStack_2f4);
  lVar5 = -1;
  do {
    lVar5 = lVar5 + 1;
  } while (*(char *)((longlong)puStack_300 + lVar5) != '\0');
  uStack_2f8 = (undefined4)lVar5;
  if (*(int *)((longlong)param_1 + 0x3c) == 10) {
    puVar3 = *(undefined8 **)param_1[0xd];
  }
  else {
    puVar3 = (undefined8 *)*param_1;
  }
  puStack_d8 = puVar3;
  if (0xf < (ulonglong)puVar3[3]) {
    puStack_d8 = (undefined8 *)*puVar3;
  }
  uStack_d0 = (undefined4)puVar3[2];
  puStack_1c8 = (undefined8 *)&uStack_380;
  if (0xf < uStack_368) {
    puStack_1c8 = (undefined8 *)CONCAT71(uStack_37f,uStack_380);
  }
  uStack_1c0 = (undefined4)uStack_370;
  puStack_228 = auStack_360;
  if (0xf < uStack_348) {
    puStack_228 = (undefined8 *)CONCAT71(auStack_360[0]._1_7_,(undefined1)auStack_360[0]);
  }
  uStack_220 = (undefined4)lStack_350;
  puStack_198 = &uStack_320;
  if (0xf < uStack_308) {
    puStack_198 = (undefined1 *)CONCAT71(uStack_31f,uStack_320);
  }
  uStack_190 = (undefined4)uStack_310;
  puStack_a8 = (undefined8 *)0x0;
  uStack_a0 = 0xffffffff;
  puStack_108 = (undefined8 *)0x0;
  uStack_100 = 0xffffffff;
  uStack_168 = 0;
  uStack_160 = 0xffffffff;
  uStack_1f8 = 0;
  uStack_1f0 = 0xffffffff;
  uStack_138 = 0;
  uStack_130 = 0xffffffff;
  ppuStack_390 = &puStack_a8;
  ppuStack_398 = &puStack_108;
  ppuStack_3a0 = (undefined8 **)&uStack_168;
  ppuStack_3a8 = (undefined8 **)&uStack_1f8;
  ppuStack_3b0 = (undefined8 **)&uStack_138;
  ppuStack_3b8 = &puStack_300;
  ppuStack_3c0 = &puStack_d8;
  ppuStack_3c8 = &puStack_1c8;
  FUN_18072b800(param_4,&UNK_1807658e0,&puStack_198,&puStack_228);
  bVar1 = false;
  if (*(char *)(param_1 + 0x10) != '\0') {
    bVar1 = true;
    puVar3 = (undefined8 *)FUN_1806d3fb0(param_1,&puStack_300,1);
    puStack_78 = puVar3;
    if (0xf < (ulonglong)puVar3[3]) {
      puStack_78 = (undefined8 *)*puVar3;
    }
    uStack_70 = (undefined4)puVar3[2];
    puStack_a8 = (undefined8 *)0x0;
    uStack_a0 = 0xffffffff;
    puStack_108 = (undefined8 *)0x0;
    uStack_100 = 0xffffffff;
    uStack_168 = 0;
    uStack_160 = 0xffffffff;
    uStack_1f8 = 0;
    uStack_1f0 = 0xffffffff;
    uStack_138 = 0;
    uStack_130 = 0xffffffff;
    puStack_d8 = (undefined8 *)0x0;
    uStack_d0 = 0xffffffff;
    puStack_1c8 = (undefined8 *)0x0;
    uStack_1c0 = 0xffffffff;
    puStack_228 = (undefined8 *)0x0;
    uStack_220 = 0xffffffff;
    puStack_198 = (undefined1 *)0x0;
    uStack_190 = 0xffffffff;
    ppuStack_390 = &puStack_a8;
    ppuStack_398 = &puStack_108;
    ppuStack_3a0 = (undefined8 **)&uStack_168;
    ppuStack_3a8 = (undefined8 **)&uStack_1f8;
    ppuStack_3b0 = (undefined8 **)&uStack_138;
    ppuStack_3b8 = &puStack_d8;
    ppuStack_3c0 = &puStack_1c8;
    ppuStack_3c8 = &puStack_228;
    FUN_18072b800(param_4,&UNK_1807658f0,&puStack_78,&puStack_198);
    if (0xf < uStack_2e8) {
      func_0x000180745cac(puStack_300);
    }
  }
  uStack_328 = 0xf;
  uStack_330 = 0;
  uStack_340 = 0;
  cVar2 = FUN_1806d6240(param_2,param_1[0xf]);
  if (cVar2 == '\0') {
    if (bVar1) goto code_r0x0001806d370c;
  }
  else {
    pcVar7 = " [";
    if (bVar1) {
      pcVar7 = ", ";
    }
    if (*pcVar7 != '\0') {
      lVar9 = -1;
      do {
        lVar9 = lVar9 + 1;
      } while (pcVar7[lVar9] != '\0');
    }
    FUN_180581e20(param_4,pcVar7,lVar9);
    FUN_180581d00(param_4,&uStack_340,0,0xffffffffffffffff);
code_r0x0001806d370c:
    FUN_180581e20(param_4,&UNK_180765904,1);
  }
  if (*(int *)((longlong)param_1 + 0x3c) == 10) {
    if (param_5[1] == '\0') {
      ppuStack_3c8 = (undefined8 **)((ulonglong)ppuStack_3c8 & 0xffffffffffffff00);
      FUN_1806d1280(param_1[0xd],param_2,param_4,param_5);
      goto code_r0x0001806d376b;
    }
    uVar10 = 10;
    puVar8 = &UNK_180765908;
  }
  else {
    uVar10 = 2;
    puVar8 = &UNK_1807658b4;
  }
  FUN_180581e20(param_4,puVar8,uVar10);
code_r0x0001806d376b:
  if ((acStack_2c8[0] != '\0') && (lStack_280 != 0)) {
    uVar10 = FUN_1806d6330(acStack_2c8,&puStack_300,&uStack_290);
    FUN_180581d00(param_4,uVar10,0,0xffffffffffffffff);
    if (0xf < uStack_2e8) {
      func_0x000180745cac(puStack_300);
    }
  }
  if (0xf < uStack_328) {
    func_0x000180745cac(CONCAT71(uStack_33f,uStack_340));
  }
  if (0xf < uStack_238) {
    func_0x000180745cac(CONCAT71(uStack_24f,uStack_250));
  }
  uStack_238 = 0xf;
  uStack_240 = 0;
  uStack_250 = 0;
  FUN_18059f930(&uStack_270);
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
  if (0xf < uStack_348) {
    func_0x000180745cac(CONCAT71(auStack_360[0]._1_7_,(undefined1)auStack_360[0]));
  }
  uStack_348 = 0xf;
  lStack_350 = 0;
  auStack_360[0]._0_1_ = 0;
  if (0xf < uStack_368) {
    func_0x000180745cac(CONCAT71(uStack_37f,uStack_380));
  }
  uStack_368 = 0xf;
  uStack_370 = 0;
  uStack_380 = 0;
  if (0xf < uStack_308) {
    func_0x000180745cac(CONCAT71(uStack_31f,uStack_320));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_3e8);
  return;
}

