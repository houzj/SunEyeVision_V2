
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805832b0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 *param_4,
                  undefined8 *param_5)

{
  undefined8 uVar1;
  undefined1 auStack_2d8 [32];
  undefined8 uStack_2b8;
  undefined8 uStack_2a8;
  undefined4 *puStack_2a0;
  undefined8 uStack_298;
  undefined8 uStack_290;
  undefined4 uStack_288;
  undefined4 uStack_284;
  undefined4 *puStack_280;
  undefined8 uStack_278;
  undefined4 uStack_270;
  undefined4 uStack_26c;
  undefined4 uStack_268;
  undefined4 uStack_264;
  undefined8 *puStack_260;
  undefined8 uStack_258;
  undefined8 *puStack_250;
  undefined8 uStack_248;
  undefined *puStack_238;
  undefined1 *puStack_230;
  undefined8 uStack_228;
  undefined8 uStack_220;
  undefined1 auStack_218 [512];
  ulonglong uStack_18;
  
  uStack_278 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_2d8;
  uStack_298._0_4_ = (undefined4)param_3;
  uStack_298._4_4_ = (undefined4)((ulonglong)param_3 >> 0x20);
  puStack_260 = param_4;
  if (0xf < (ulonglong)param_4[3]) {
    puStack_260 = (undefined8 *)*param_4;
  }
  uStack_258 = param_4[2];
  puStack_250 = param_5;
  if (0xf < (ulonglong)param_5[3]) {
    puStack_250 = (undefined8 *)*param_5;
  }
  uStack_248 = param_5[2];
  uStack_270 = (undefined4)uStack_298;
  uStack_26c = uStack_298._4_4_;
  uStack_268 = (undefined4)uStack_290;
  uStack_264 = uStack_290._4_4_;
  uStack_2a8 = uRam0000000180858d60;
  uVar1 = uStack_2a8;
  puStack_2a0 = &uStack_270;
  uStack_228 = 0;
  puStack_238 = &UNK_1807c9060;
  puStack_230 = auStack_218;
  uStack_220 = 500;
  uStack_2a8._0_4_ = (undefined4)uRam0000000180858d60;
  uStack_2a8._4_4_ = (undefined4)((ulonglong)uRam0000000180858d60 >> 0x20);
  uStack_288 = (undefined4)uStack_2a8;
  uStack_284 = uStack_2a8._4_4_;
  uStack_298 = &UNK_1807c9298;
  uStack_290 = 0x21;
  uStack_2b8 = 0;
  uStack_2a8 = uVar1;
  puStack_280 = puStack_2a0;
  FUN_1805843b0(&uStack_2a8,&puStack_238,&uStack_298,&uStack_288);
  fwrite(puStack_230,1,uStack_228,param_1);
  puStack_238 = &UNK_1807c9060;
  if (puStack_230 != auStack_218) {
    __3_YAXPEAX_Z();
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_2d8);
  return;
}

