
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d6330(longlong param_1,undefined1 *param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  uint uVar2;
  ulonglong uVar4;
  undefined1 auStack_2d8 [32];
  undefined8 *puStack_2b8;
  undefined8 *puStack_2b0;
  undefined8 *puStack_2a8;
  undefined8 *puStack_2a0;
  undefined8 *puStack_298;
  undefined8 *puStack_290;
  undefined8 *puStack_288;
  undefined8 *puStack_280;
  undefined4 uStack_278;
  undefined8 *puStack_270;
  undefined8 *puStack_268;
  undefined8 uStack_260;
  undefined1 *puStack_258;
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
  longlong lStack_78;
  undefined4 uStack_70;
  ulonglong uStack_48;
  ulonglong uVar3;
  
  uStack_250 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_2d8;
  uVar3 = 0;
  uStack_278 = 0;
  uStack_230 = 0xf;
  uStack_238 = 0;
  uStack_248 = 0;
  puStack_258 = param_2;
  FUN_180577f30(&uStack_248,param_3,0,0xffffffffffffffff);
  FUN_180701a20(&uStack_248);
  FUN_1806dc0f0(&puStack_270,&uStack_248,&UNK_1807d1954,1);
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  uStack_278 = 1;
  uVar4 = uVar3;
  if ((longlong)puStack_268 - (longlong)puStack_270 >> 5 != 0) {
    do {
      puVar1 = (undefined8 *)(uVar4 + (longlong)puStack_270);
      puStack_d8 = puVar1;
      if (0xf < (ulonglong)puVar1[3]) {
        puStack_d8 = (undefined8 *)*puVar1;
      }
      uStack_d0 = (undefined4)puVar1[2];
      if (*(ulonglong *)(param_1 + 0x90) < 0x10) {
        lStack_78 = param_1 + 0x78;
      }
      else {
        lStack_78 = *(longlong *)(param_1 + 0x78);
      }
      uStack_70 = (undefined4)*(undefined8 *)(param_1 + 0x88);
      uStack_108 = 0;
      uStack_100 = 0xffffffff;
      uStack_1c8 = 0;
      uStack_1c0 = 0xffffffff;
      uStack_228 = 0;
      uStack_220 = 0xffffffff;
      uStack_168 = 0;
      uStack_160 = 0xffffffff;
      uStack_a8 = 0;
      uStack_a0 = 0xffffffff;
      uStack_1f8 = 0;
      uStack_1f0 = 0xffffffff;
      uStack_198 = 0;
      uStack_190 = 0xffffffff;
      uStack_138 = 0;
      uStack_130 = 0xffffffff;
      puStack_280 = &uStack_108;
      puStack_288 = &uStack_1c8;
      puStack_290 = &uStack_228;
      puStack_298 = &uStack_168;
      puStack_2a0 = &uStack_a8;
      puStack_2a8 = &uStack_1f8;
      puStack_2b0 = &uStack_198;
      puStack_2b8 = &uStack_138;
      FUN_18072b800(param_2,&UNK_180765818,&lStack_78,&puStack_d8);
      uVar2 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar2;
      uVar4 = uVar4 + 0x20;
    } while ((ulonglong)(longlong)(int)uVar2 <
             (ulonglong)((longlong)puStack_268 - (longlong)puStack_270 >> 5));
  }
  puVar1 = puStack_270;
  if (puStack_270 != (undefined8 *)0x0) {
    for (; puVar1 != puStack_268; puVar1 = puVar1 + 4) {
      if (0xf < (ulonglong)puVar1[3]) {
        func_0x000180745cac(*puVar1);
      }
      puVar1[3] = 0xf;
      puVar1[2] = 0;
      *(undefined1 *)puVar1 = 0;
    }
    func_0x000180745cac(puStack_270);
    puStack_270 = (undefined8 *)0x0;
    puStack_268 = (undefined8 *)0x0;
    uStack_260 = 0;
  }
  if (0xf < uStack_230) {
    func_0x000180745cac(CONCAT71(uStack_247,uStack_248));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_2d8);
  return;
}

