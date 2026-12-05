
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057b070(undefined8 param_1,undefined8 *param_2,undefined8 param_3)

{
  char cVar1;
  undefined4 uVar2;
  int iVar3;
  undefined8 uVar4;
  undefined2 *puVar5;
  longlong lVar6;
  undefined1 auStack_328 [32];
  undefined4 uStack_308;
  undefined4 uStack_300;
  longlong lStack_2f8;
  undefined8 uStack_2f0;
  undefined8 uStack_2e8;
  undefined8 *puStack_2e0;
  undefined2 uStack_2d8;
  undefined6 uStack_2d6;
  undefined8 uStack_2c8;
  ulonglong uStack_2c0;
  undefined2 uStack_2b8;
  undefined6 uStack_2b6;
  undefined8 uStack_2a8;
  ulonglong uStack_2a0;
  undefined2 uStack_298;
  undefined6 uStack_296;
  undefined8 uStack_288;
  ulonglong uStack_280;
  undefined8 auStack_278 [3];
  ulonglong uStack_260;
  byte abStack_258 [36];
  short asStack_234 [262];
  ulonglong uStack_28;
  
  uStack_2e8 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_328;
  uStack_2f0 = param_1;
  puStack_2e0 = param_2;
  FUN_180583420(&uStack_2d8);
  puVar5 = &uStack_2d8;
  if (7 < uStack_2c0) {
    puVar5 = (undefined2 *)CONCAT62(uStack_2d6,uStack_2d8);
  }
  lStack_2f8 = _wfindfirst64i32(puVar5,abStack_258);
  if (lStack_2f8 == -1) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = GetLastError();
      uVar4 = FUN_18057a310();
      uStack_308 = 0xfc;
      uStack_300 = uVar2;
      FUN_18057a4b0(uVar4,4,&UNK_1807c9320,&UNK_1807c9300);
    }
    if (7 < uStack_2c0) {
      __3_YAXPEAX_Z(CONCAT62(uStack_2d6,uStack_2d8));
    }
    uStack_2c0 = 7;
    uStack_2c8 = 0;
    uStack_2d8 = 0;
    if (7 < (ulonglong)param_2[3]) {
      __3_YAXPEAX_Z(*param_2);
    }
    param_2[3] = 7;
    param_2[2] = 0;
    *(undefined2 *)param_2 = 0;
  }
  else {
    do {
      if ((abStack_258[0] & 0x10) == 0) {
        uStack_2a0 = 7;
        uStack_2a8 = 0;
        uStack_2b8 = 0;
        lVar6 = 0;
        if (asStack_234[0] != 0) {
          lVar6 = -1;
          do {
            lVar6 = lVar6 + 1;
          } while (asStack_234[lVar6] != 0);
        }
        FUN_180582c10(&uStack_2b8,asStack_234,lVar6);
        uVar4 = FUN_180583420(&uStack_298,param_2,&UNK_1807c92bc);
        FUN_180583580(auStack_278,uVar4);
        if (7 < uStack_280) {
          __3_YAXPEAX_Z(CONCAT62(uStack_296,uStack_298));
        }
        uStack_280 = 7;
        uStack_288 = 0;
        uStack_298 = 0;
        if (7 < uStack_2a0) {
          __3_YAXPEAX_Z(CONCAT62(uStack_2b6,uStack_2b8));
        }
        uStack_2a0 = 7;
        uStack_2a8 = 0;
        uStack_2b8 = 0;
        FUN_180581a40(param_3,auStack_278);
code_r0x00018057b381:
        if (7 < uStack_260) {
          __3_YAXPEAX_Z(auStack_278[0]);
        }
      }
      else if (((asStack_234[0] != _UNK_1807c9348) || (asStack_234[1] != _UNK_1807c934a)) &&
              ((asStack_234[0] != _UNK_1807c934c ||
               ((asStack_234[1] != _UNK_1807c934e || (asStack_234[2] != _UNK_1807c9350)))))) {
        uVar4 = FUN_180583420(&uStack_2b8,param_2,&UNK_1807c92bc);
        FUN_180583510(auStack_278,uVar4,asStack_234);
        if (7 < uStack_2a0) {
          __3_YAXPEAX_Z(CONCAT62(uStack_2b6,uStack_2b8));
        }
        uStack_2a0 = 7;
        uStack_2a8 = 0;
        uStack_2b8 = 0;
        uStack_280 = 7;
        uStack_288 = 0;
        uStack_298 = 0;
        FUN_180582500(&uStack_298,auStack_278,0,0xffffffffffffffff);
        FUN_18057b070(uStack_2f0,&uStack_298);
        goto code_r0x00018057b381;
      }
      iVar3 = _wfindnext64i32(lStack_2f8,abStack_258);
    } while (iVar3 == 0);
    _findclose(lStack_2f8);
    if (7 < uStack_2c0) {
      __3_YAXPEAX_Z(CONCAT62(uStack_2d6,uStack_2d8));
    }
    uStack_2c0 = 7;
    uStack_2c8 = 0;
    uStack_2d8 = 0;
    if (7 < (ulonglong)param_2[3]) {
      __3_YAXPEAX_Z(*param_2);
    }
    param_2[3] = 7;
    param_2[2] = 0;
    *(undefined2 *)param_2 = 0;
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_328);
  return;
}

