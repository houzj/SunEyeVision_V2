
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18063ca70(undefined8 *param_1,undefined8 *param_2,undefined4 param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined1 auStack_298 [32];
  undefined8 *puStack_278;
  undefined8 uStack_270;
  undefined8 *puStack_268;
  undefined8 uStack_260;
  ulonglong uStack_250;
  undefined *puStack_248;
  undefined1 *puStack_240;
  undefined8 uStack_238;
  undefined8 uStack_230;
  undefined1 auStack_228 [512];
  ulonglong uStack_28;
  
  uStack_270 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_298;
  puStack_278 = param_1;
  __0exception_std__QEAA_XZ();
  *param_1 = &UNK_1807e4a18;
  puVar1 = param_1 + 3;
  param_1[6] = 0xf;
  param_1[5] = 0;
  *(undefined1 *)puVar1 = 0;
  uStack_238 = 0;
  puStack_248 = &UNK_1807c9060;
  puStack_240 = auStack_228;
  uStack_230 = 500;
  puStack_268 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    puStack_268 = (undefined8 *)*param_2;
  }
  uStack_260 = param_2[2];
  FUN_18063c7a0(&puStack_248,param_3,&puStack_268);
  puVar2 = (undefined8 *)FUN_180646680(&puStack_268,&puStack_248);
  if (puVar1 != puVar2) {
    if (0xf < (ulonglong)param_1[6]) {
      __3_YAXPEAX_Z(*puVar1);
    }
    param_1[6] = 0xf;
    param_1[5] = 0;
    *(undefined1 *)puVar1 = 0;
    FUN_180581c90(puVar1,puVar2);
  }
  if (0xf < uStack_250) {
    __3_YAXPEAX_Z(puStack_268);
  }
  puStack_248 = &UNK_1807c9060;
  if (puStack_240 != auStack_228) {
    __3_YAXPEAX_Z();
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_298);
  return;
}

