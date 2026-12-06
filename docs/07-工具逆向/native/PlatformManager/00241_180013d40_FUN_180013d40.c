
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180013d40(longlong param_1,undefined4 param_2,undefined4 *param_3)

{
  int iVar1;
  longlong lVar2;
  undefined1 auStack_2e8 [32];
  undefined8 *puStack_2c8;
  undefined8 *puStack_2c0;
  undefined8 *puStack_2b8;
  undefined8 *puStack_2b0;
  undefined8 uStack_2a8;
  undefined8 uStack_2a0;
  undefined8 uStack_298;
  undefined4 uStack_290;
  undefined4 uStack_288;
  undefined8 uStack_280;
  undefined4 uStack_278;
  undefined4 uStack_270;
  undefined8 uStack_268;
  undefined4 uStack_260;
  undefined4 uStack_258;
  undefined8 uStack_250;
  undefined4 uStack_248;
  undefined4 uStack_240;
  undefined8 uStack_238;
  undefined4 uStack_230;
  undefined4 uStack_228;
  undefined8 uStack_220;
  undefined4 uStack_218;
  undefined4 uStack_210;
  undefined8 uStack_208;
  undefined8 uStack_200;
  undefined8 uStack_1f8;
  undefined8 uStack_1f0;
  undefined8 *puStack_1e8;
  undefined8 *puStack_1e0;
  undefined8 *puStack_1d8;
  undefined8 *puStack_1d0;
  undefined8 *puStack_1c8;
  undefined8 *puStack_1c0;
  undefined8 *puStack_1b8;
  undefined4 auStack_1a8 [2];
  undefined1 *puStack_1a0;
  undefined8 uStack_198;
  undefined4 uStack_170;
  undefined8 uStack_168;
  undefined8 uStack_160;
  undefined4 auStack_138 [2];
  undefined8 *puStack_130;
  undefined4 uStack_128;
  undefined4 uStack_124;
  undefined4 uStack_100;
  undefined4 *puStack_f8;
  undefined8 uStack_f0;
  undefined4 uStack_c8;
  longlong lStack_c0;
  undefined8 uStack_b8;
  undefined1 auStack_88 [64];
  ulonglong uStack_48;
  
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_2e8;
  puStack_2b0 = (undefined8 *)(param_3 + 10);
  puStack_2b8 = (undefined8 *)(param_3 + 8);
  puStack_2c0 = (undefined8 *)(param_3 + 0xc);
  puStack_2c8 = (undefined8 *)(param_3 + 0xe);
  puStack_1d0 = (undefined8 *)(param_3 + 4);
  puStack_1d8 = (undefined8 *)(param_3 + 0x10);
  uStack_2a8 = 0;
  puStack_1e0 = puStack_2c8;
  puStack_1c8 = puStack_2c0;
  puStack_1c0 = puStack_2b0;
  puStack_1b8 = puStack_2b8;
  iVar1 = FUN_180012f40(param_3 + 2,puStack_1d0,param_3 + 6);
  if (iVar1 != 0) goto code_r0x0001800140d2;
  lVar2 = func_0x0001807466ac(1,0x8000);
  if (lVar2 != 0) {
    puStack_2b0 = (undefined8 *)0x0;
    puStack_1a0 = auStack_88;
    puStack_2c8 = *(undefined8 **)(param_3 + 6);
    puStack_2b8 = (undefined8 *)0x0;
    puStack_2c0 = (undefined8 *)0x0;
    auStack_1a8[0] = 7;
    uStack_198 = 0x10;
    uStack_170 = 6;
    uStack_168 = 0;
    uStack_160 = 0;
    iVar1 = FUN_1800048f8(param_1,param_2,2);
    if (iVar1 == 0) {
      iVar1 = (*pcRam00000001808535f0)(*(undefined8 *)(param_3 + 6),0);
      if (iVar1 == 0) {
        iVar1 = (*pcRam00000001808535a0)(&puStack_1e8);
        if (iVar1 == 0) {
          uStack_124 = 0;
          uStack_f0 = 2;
          puStack_130 = puStack_1e8;
          auStack_138[0] = 2;
          puStack_f8 = auStack_1a8;
          uStack_100 = 0xd;
          uStack_128 = 1;
          uStack_c8 = 5;
          uStack_b8 = 0x8000;
          puStack_2c8 = (undefined8 *)CONCAT44(puStack_2c8._4_4_,1);
          lStack_c0 = lVar2;
          iVar1 = FUN_1800043f0(param_1,param_2,auStack_138,3);
          if (iVar1 == 0) {
            param_1 = lStack_c0;
            param_2 = (undefined4)uStack_b8;
          }
          uStack_208 = *(undefined8 *)(param_3 + 0xc);
          uStack_1f0 = 0;
          uStack_1f8 = 0;
          uStack_200 = 0;
          uStack_220 = *(undefined8 *)(param_3 + 0x10);
          uStack_210 = 1;
          uStack_218 = 2;
          uStack_238 = *(undefined8 *)(param_3 + 0xe);
          uStack_228 = 1;
          uStack_230 = 2;
          uStack_250 = *(undefined8 *)(param_3 + 10);
          uStack_240 = 1;
          uStack_248 = 2;
          uStack_268 = *(undefined8 *)(param_3 + 8);
          uStack_258 = 1;
          uStack_260 = 2;
          uStack_280 = *(undefined8 *)(param_3 + 4);
          uStack_270 = 1;
          uStack_278 = 2;
          uStack_298 = *(undefined8 *)(param_3 + 2);
          uStack_288 = 1;
          uStack_290 = 2;
          puStack_2b0 = *(undefined8 **)(param_3 + 6);
          uStack_2a0 = CONCAT44(uStack_2a0._4_4_,1);
          uStack_2a8 = CONCAT44(uStack_2a8._4_4_,2);
          puStack_2b8 = (undefined8 *)CONCAT44(puStack_2b8._4_4_,1);
          puStack_2c0 = (undefined8 *)CONCAT44(puStack_2c0._4_4_,2);
          puStack_2c8 = puStack_1e8;
          iVar1 = FUN_1800048f8(param_1,param_2,2,1);
          if (iVar1 == 0) {
            (*pcRam00000001808535b0)(puStack_1e8);
            *param_3 = 1;
code_r0x0001800140c8:
            func_0x00018074608e(lVar2);
            goto code_r0x0001800140d2;
          }
          (*pcRam00000001808535b0)();
        }
      }
      else {
        iVar1 = (*pcRam00000001808535f0)(*(undefined8 *)(param_3 + 6),1);
        if (iVar1 != 0) {
          puStack_2b0 = *(undefined8 **)(param_3 + 2);
          uStack_298 = 0;
          uStack_2a0 = 0;
          uStack_2a8 = 0;
          puStack_2c8 = *(undefined8 **)(param_3 + 6);
          puStack_2b8 = (undefined8 *)CONCAT44(puStack_2b8._4_4_,1);
          puStack_2c0 = (undefined8 *)CONCAT44(puStack_2c0._4_4_,2);
          iVar1 = FUN_1800048f8(param_1,param_2,2,1);
          if (iVar1 == 0) {
            *param_3 = 0;
            goto code_r0x0001800140c8;
          }
        }
      }
    }
    func_0x00018074608e(lVar2);
  }
  uStack_2a8 = 0;
  puStack_2b0 = (undefined8 *)*puStack_1c0;
  puStack_2b8 = (undefined8 *)*puStack_1b8;
  puStack_2c0 = (undefined8 *)*puStack_1c8;
  puStack_2c8 = (undefined8 *)*puStack_1e0;
  FUN_180012fb4(*puStack_1d0,*(undefined8 *)(param_3 + 2),*(undefined8 *)(param_3 + 6),*puStack_1d8)
  ;
code_r0x0001800140d2:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_2e8);
  return;
}

