
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058ded0(undefined8 param_1)

{
  char cVar1;
  int iVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined1 auStack_2f8 [32];
  undefined8 uStack_2d8;
  undefined2 uStack_2d0;
  undefined6 uStack_2ce;
  undefined8 uStack_2c0;
  ulonglong uStack_2b8;
  undefined2 uStack_2b0;
  undefined6 uStack_2ae;
  undefined8 uStack_2a0;
  ulonglong uStack_298;
  undefined8 auStack_290 [3];
  ulonglong uStack_278;
  undefined8 auStack_270 [3];
  ulonglong uStack_258;
  byte abStack_248 [40];
  short sStack_220;
  short sStack_21e;
  short sStack_21c;
  ulonglong uStack_18;
  
  uStack_2d8 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_2f8;
  cVar1 = FUN_18058db50();
  if (cVar1 != '\0') {
    FUN_18058d1f0(auStack_290,param_1);
    puVar3 = (undefined8 *)FUN_180583420(&uStack_2d0,auStack_290,&UNK_1807ca910);
    if (7 < (ulonglong)puVar3[3]) {
      puVar3 = (undefined8 *)*puVar3;
    }
    lVar4 = _wfindfirst64(puVar3,abStack_248);
    if (7 < uStack_2b8) {
      __3_YAXPEAX_Z(CONCAT62(uStack_2ce,uStack_2d0));
    }
    if (lVar4 != -1) {
      do {
        if ((((abStack_248[0] & 0x10) != 0) &&
            ((sStack_220 != _UNK_1807c9348 || (sStack_21e != _UNK_1807c934a)))) &&
           ((sStack_220 != _UNK_1807c934c ||
            ((sStack_21e != _UNK_1807c934e || (sStack_21c != _UNK_1807c9350)))))) {
          uVar5 = FUN_180583420(auStack_270,auStack_290,&UNK_1807c92f0);
          uVar5 = FUN_180583510(&uStack_2d0,uVar5,&sStack_220);
          puVar3 = (undefined8 *)FUN_180583510(&uStack_2b0,uVar5,&UNK_1807c92f0);
          if (7 < (ulonglong)puVar3[3]) {
            puVar3 = (undefined8 *)*puVar3;
          }
          FUN_18058ded0(puVar3);
          if (7 < uStack_298) {
            __3_YAXPEAX_Z(CONCAT62(uStack_2ae,uStack_2b0));
          }
          uStack_298 = 7;
          uStack_2a0 = 0;
          uStack_2b0 = 0;
          if (7 < uStack_2b8) {
            __3_YAXPEAX_Z(CONCAT62(uStack_2ce,uStack_2d0));
          }
          uStack_2b8 = 7;
          uStack_2c0 = 0;
          uStack_2d0 = 0;
          if (7 < uStack_258) {
            __3_YAXPEAX_Z(auStack_270[0]);
          }
        }
        iVar2 = _wfindnext64(lVar4,abStack_248);
      } while (iVar2 == 0);
      _findclose(lVar4);
    }
    RemoveDirectoryW(param_1);
    if (7 < uStack_278) {
      __3_YAXPEAX_Z(auStack_290[0]);
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_2f8);
  return;
}

