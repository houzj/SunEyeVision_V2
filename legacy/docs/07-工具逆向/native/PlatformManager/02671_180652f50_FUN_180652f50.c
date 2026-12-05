
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180652f50(undefined8 *param_1,undefined4 param_2,undefined4 param_3,undefined8 param_4,
                  undefined8 param_5,undefined8 param_6,undefined8 param_7,undefined8 param_8)

{
  longlong lVar1;
  undefined8 *puVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined1 auStack_2e8 [32];
  undefined4 uStack_2c8;
  undefined4 uStack_2c0;
  undefined8 uStack_2b8;
  undefined8 uStack_2b0;
  undefined8 uStack_2a8;
  undefined8 uStack_2a0;
  undefined8 uStack_298;
  undefined8 *puStack_288;
  undefined8 *puStack_280;
  undefined4 uStack_278;
  undefined8 uStack_270;
  undefined1 uStack_268;
  undefined7 uStack_267;
  longlong lStack_258;
  ulonglong uStack_250;
  char acStack_248 [512];
  ulonglong uStack_48;
  longlong lVar7;
  
  uStack_270 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_2e8;
  uStack_278 = 0;
  acStack_248[0] = '\0';
  puStack_288 = param_1;
  puStack_280 = param_1;
  func_0x000180746610(acStack_248 + 1,0,0x1ff);
  uStack_298 = param_8;
  uStack_2a0 = param_7;
  uStack_2b0 = param_6;
  uStack_2b8 = param_5;
  uStack_2c8 = param_2;
  uStack_2c0 = param_3;
  uStack_2a8 = param_4;
  iVar4 = _snprintf(acStack_248,0x1ff,&UNK_1807e59d0,0x7d2);
  uStack_250 = 0xf;
  lVar6 = 0;
  lStack_258 = 0;
  uStack_268 = 0;
  FUN_180577de0(&uStack_268,&UNK_1807c90ad);
  if (iVar4 < 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_2c8 = 0x92;
      FUN_18057a4b0(uVar5,4,&UNK_1807e5a10,&UNK_1807e59e8);
    }
  }
  else {
    if (acStack_248[0] != '\0') {
      lVar7 = -1;
      do {
        lVar6 = lVar7 + 1;
        lVar1 = lVar7 + 1;
        lVar7 = lVar6;
      } while (acStack_248[lVar1] != '\0');
    }
    FUN_180577de0(&uStack_268,acStack_248,lVar6);
  }
  puVar2 = puStack_280;
  puStack_280[3] = 0xf;
  puStack_280[2] = 0;
  *(undefined1 *)puStack_280 = 0;
  if (uStack_250 < 0x10) {
    if (lStack_258 != -1) {
      memmove(puStack_280,&uStack_268);
    }
  }
  else {
    *puStack_280 = CONCAT71(uStack_267,uStack_268);
  }
  puVar2[2] = lStack_258;
  puVar2[3] = uStack_250;
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_2e8);
  return;
}

