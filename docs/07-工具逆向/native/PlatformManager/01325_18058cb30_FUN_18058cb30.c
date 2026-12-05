
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058cb30(undefined8 *param_1)

{
  char cVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  undefined1 auStack_298 [32];
  undefined4 uStack_278;
  undefined8 *puStack_270;
  undefined4 uStack_268;
  undefined8 uStack_260;
  undefined8 uStack_258;
  undefined8 *puStack_250;
  undefined8 auStack_248 [3];
  ulonglong uStack_230;
  short sStack_228;
  undefined1 auStack_226 [526];
  ulonglong uStack_18;
  
  uStack_258 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_298;
  lVar2 = 0;
  uStack_268 = 0;
  sStack_228 = 0;
  puStack_250 = param_1;
  func_0x000180746610(auStack_226,0,0x206);
  uStack_260 = 0;
  GetModuleHandleExW(6,FUN_18058cb30,&uStack_260);
  GetModuleFileNameW(uStack_260,&sStack_228);
  param_1[3] = 7;
  param_1[2] = 0;
  *(undefined2 *)param_1 = 0;
  if (sStack_228 != 0) {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (*(short *)(auStack_226 + lVar2 * 2 + -2) != 0);
  }
  FUN_180582c10(param_1,&sStack_228,lVar2);
  uStack_268 = 1;
  lVar2 = FUN_18058fe50(param_1,&UNK_1807c92bc);
  if (lVar2 != -1) {
    puVar3 = (undefined8 *)FUN_1805818d0(param_1,auStack_248,0,lVar2);
    if (param_1 != puVar3) {
      if (7 < (ulonglong)param_1[3]) {
        __3_YAXPEAX_Z(*param_1);
      }
      param_1[3] = 7;
      param_1[2] = 0;
      *(undefined2 *)param_1 = 0;
      FUN_180582320(param_1,puVar3);
    }
    if (7 < uStack_230) {
      __3_YAXPEAX_Z(auStack_248[0]);
    }
  }
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    if (7 < (ulonglong)param_1[3]) {
      param_1 = (undefined8 *)*param_1;
    }
    puStack_270 = (undefined8 *)FUN_1806ab720(auStack_248,param_1);
    if (0xf < (ulonglong)puStack_270[3]) {
      puStack_270 = (undefined8 *)*puStack_270;
    }
    uVar4 = FUN_18057a310();
    uStack_278 = 0x106;
    FUN_18057a4b0(uVar4,2,&UNK_1807ca7b0,&UNK_1807ca7a0);
    if (0xf < uStack_230) {
      __3_YAXPEAX_Z(auStack_248[0]);
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_298);
  return;
}

