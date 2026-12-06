
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806dd440(undefined8 param_1,longlong param_2,longlong param_3)

{
  longlong lVar1;
  longlong lVar2;
  int iVar3;
  longlong lVar4;
  undefined1 auStack_2b8 [32];
  undefined8 *puStack_298;
  undefined8 *puStack_290;
  undefined8 *puStack_288;
  undefined8 *puStack_280;
  undefined8 *puStack_278;
  undefined8 *puStack_270;
  undefined8 *puStack_268;
  undefined8 *puStack_260;
  longlong lStack_258;
  int iStack_250;
  longlong lStack_248;
  longlong lStack_240;
  longlong lStack_238;
  undefined8 uStack_230;
  undefined8 auStack_228 [3];
  ulonglong uStack_210;
  longlong lStack_208;
  undefined4 uStack_200;
  undefined1 auStack_1fc [36];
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
  undefined8 uStack_b8;
  undefined4 uStack_b0;
  undefined8 uStack_88;
  undefined4 uStack_80;
  undefined8 uStack_58;
  undefined4 uStack_50;
  ulonglong uStack_28;
  
  uStack_230 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_2b8;
  iStack_250 = 0;
  iVar3 = 0;
  lStack_248 = param_3;
  if (0 < *(int *)(param_2 + 0x2c)) {
    lStack_258 = 0;
    do {
      FUN_1806dcca0(param_1,(longlong)iVar3 * 0x90 + *(longlong *)(param_2 + 0x30),
                    *(undefined8 *)(*(longlong *)(lStack_248 + 0x30) + 8 + lStack_258));
      iVar3 = iVar3 + 1;
      lStack_258 = lStack_258 + 8;
    } while (iVar3 < *(int *)(param_2 + 0x2c));
  }
  iVar3 = 0;
  if (0 < *(int *)(param_2 + 0x48)) {
    lStack_258 = 0;
    do {
      FUN_1806dd440(param_1,(longlong)iVar3 * 0xa8 + *(longlong *)(param_2 + 0x50),
                    *(undefined8 *)(*(longlong *)(lStack_248 + 0x60) + 8 + lStack_258));
      iVar3 = iVar3 + 1;
      lStack_258 = lStack_258 + 8;
    } while (iVar3 < *(int *)(param_2 + 0x48));
  }
  iVar3 = 0;
  if (0 < *(int *)(param_2 + 0x58)) {
    lStack_258 = 0;
    do {
      FUN_1806dc890(param_1,(longlong)iVar3 * 0x38 + *(longlong *)(param_2 + 0x60),
                    *(undefined8 *)(*(longlong *)(lStack_248 + 0x78) + 8 + lStack_258));
      iVar3 = iVar3 + 1;
      lStack_258 = lStack_258 + 8;
    } while (iVar3 < *(int *)(param_2 + 0x58));
  }
  iVar3 = 0;
  if (0 < *(int *)(param_2 + 0x78)) {
    lStack_258 = 0;
    do {
      FUN_1806dcca0(param_1,(longlong)iVar3 * 0x90 + *(longlong *)(param_2 + 0x80),
                    *(undefined8 *)(*(longlong *)(lStack_248 + 0x48) + 8 + lStack_258));
      iVar3 = iVar3 + 1;
      lStack_258 = lStack_258 + 8;
    } while (iVar3 < *(int *)(param_2 + 0x78));
  }
  lVar1 = lStack_248;
  lVar4 = 0x1fffffff;
  if (*(char *)(*(longlong *)(param_2 + 0x20) + 0x48) != '\0') {
    lVar4 = 0x7fffffff;
  }
  iStack_250 = 0;
  lStack_240 = lVar4;
  if (0 < *(int *)(param_2 + 0x68)) {
    lVar2 = lVar4 + 1;
    lStack_258 = 0;
    lStack_238 = lVar2;
    do {
      if (lVar2 < *(int *)(*(longlong *)(param_2 + 0x70) + 4 + lStack_258)) {
        lStack_208 = func_0x000180701000(lVar4,auStack_1fc);
        lVar4 = -1;
        do {
          lVar4 = lVar4 + 1;
        } while (*(char *)(lStack_208 + lVar4) != '\0');
        uStack_200 = (undefined4)lVar4;
        uStack_1d8 = 0;
        uStack_1d0 = 0xffffffff;
        uStack_e8 = 0;
        uStack_e0 = 0xffffffff;
        uStack_148 = 0;
        uStack_140 = 0xffffffff;
        uStack_88 = 0;
        uStack_80 = 0xffffffff;
        uStack_1a8 = 0;
        uStack_1a0 = 0xffffffff;
        uStack_178 = 0;
        uStack_170 = 0xffffffff;
        uStack_118 = 0;
        uStack_110 = 0xffffffff;
        uStack_b8 = 0;
        uStack_b0 = 0xffffffff;
        uStack_58 = 0;
        uStack_50 = 0xffffffff;
        puStack_260 = &uStack_1d8;
        puStack_268 = &uStack_e8;
        puStack_270 = &uStack_148;
        puStack_278 = &uStack_88;
        puStack_280 = &uStack_1a8;
        puStack_288 = &uStack_178;
        puStack_290 = &uStack_118;
        puStack_298 = &uStack_b8;
        puStack_298 = (undefined8 *)FUN_18072b750(auStack_228,&UNK_1807669c8,&lStack_208,&uStack_58)
        ;
        FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 8),
                      *(undefined8 *)(*(longlong *)(lVar1 + 0x90) + 8 + lStack_258),1);
        lVar2 = lStack_238;
        lVar4 = lStack_240;
        if (0xf < uStack_210) {
          func_0x000180745cac(auStack_228[0]);
          lVar2 = lStack_238;
          lVar4 = lStack_240;
        }
      }
      iStack_250 = iStack_250 + 1;
      lStack_258 = lStack_258 + 8;
    } while (iStack_250 < *(int *)(param_2 + 0x68));
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_2b8);
  return;
}

