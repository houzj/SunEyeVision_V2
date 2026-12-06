
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d65e0(int param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  char cVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  int iVar6;
  undefined1 auStack_2c8 [32];
  undefined8 *puStack_2a8;
  undefined8 *puStack_2a0;
  undefined8 *puStack_298;
  undefined8 *puStack_290;
  undefined8 *puStack_288;
  undefined8 *puStack_280;
  undefined8 *puStack_278;
  undefined8 *puStack_270;
  undefined8 *puStack_268;
  undefined8 *puStack_260;
  undefined8 uStack_258;
  undefined8 uStack_250;
  undefined1 uStack_248;
  undefined7 uStack_247;
  undefined8 uStack_238;
  ulonglong uStack_230;
  undefined8 uStack_228;
  undefined4 uStack_220;
  undefined8 uStack_1f8;
  undefined4 uStack_1f0;
  undefined8 uStack_1c8;
  undefined4 uStack_1c0;
  undefined8 uStack_198;
  undefined4 uStack_190;
  undefined8 uStack_168;
  undefined4 uStack_160;
  undefined8 uStack_138;
  undefined4 uStack_130;
  undefined8 uStack_108;
  undefined4 uStack_100;
  undefined8 *puStack_d8;
  undefined4 uStack_d0;
  undefined8 uStack_a8;
  undefined4 uStack_a0;
  undefined1 *puStack_78;
  undefined4 uStack_70;
  ulonglong uStack_48;
  
  uStack_250 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_2c8;
  uStack_230 = 0xf;
  iVar6 = 0;
  uStack_238 = 0;
  uStack_248 = 0;
  FUN_1806a81b0(&uStack_248,(longlong)(param_1 * 2),0x20);
  puStack_268 = (undefined8 *)0x0;
  puStack_260 = (undefined8 *)0x0;
  uStack_258 = 0;
  cVar3 = FUN_1806d9f90(param_1,param_2,&puStack_268);
  puVar2 = puStack_260;
  puVar1 = puStack_268;
  if ((cVar3 != '\0') &&
     (uVar5 = (longlong)puStack_260 - (longlong)puStack_268 >> 5, puVar4 = puStack_268, uVar5 != 0))
  {
    do {
      puStack_d8 = puVar4;
      if (0xf < (ulonglong)puVar4[3]) {
        puStack_d8 = (undefined8 *)*puVar4;
      }
      uStack_d0 = (undefined4)puVar4[2];
      puStack_78 = &uStack_248;
      if (0xf < uStack_230) {
        puStack_78 = (undefined1 *)CONCAT71(uStack_247,uStack_248);
      }
      uStack_70 = (undefined4)uStack_238;
      uStack_168 = 0;
      uStack_160 = 0xffffffff;
      uStack_1c8 = 0;
      uStack_1c0 = 0xffffffff;
      uStack_108 = 0;
      uStack_100 = 0xffffffff;
      uStack_228 = 0;
      uStack_220 = 0xffffffff;
      uStack_a8 = 0;
      uStack_a0 = 0xffffffff;
      uStack_1f8 = 0;
      uStack_1f0 = 0xffffffff;
      uStack_198 = 0;
      uStack_190 = 0xffffffff;
      uStack_138 = 0;
      uStack_130 = 0xffffffff;
      puStack_270 = &uStack_168;
      puStack_280 = &uStack_108;
      puStack_288 = &uStack_228;
      puStack_290 = &uStack_a8;
      puStack_298 = &uStack_1f8;
      puStack_2a0 = &uStack_198;
      puStack_2a8 = &uStack_138;
      puStack_278 = &uStack_1c8;
      FUN_18072b800(param_3,&UNK_180765808,&puStack_78,&puStack_d8);
      iVar6 = iVar6 + 1;
      puVar4 = puVar4 + 4;
    } while ((ulonglong)(longlong)iVar6 < uVar5);
  }
  puVar4 = puVar1;
  if (puVar1 != (undefined8 *)0x0) {
    for (; puVar4 != puVar2; puVar4 = puVar4 + 4) {
      if (0xf < (ulonglong)puVar4[3]) {
        func_0x000180745cac(*puVar4);
      }
      puVar4[3] = 0xf;
      puVar4[2] = 0;
      *(undefined1 *)puVar4 = 0;
    }
    func_0x000180745cac(puVar1);
  }
  if (0xf < uStack_230) {
    func_0x000180745cac(CONCAT71(uStack_247,uStack_248));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_2c8);
  return;
}

