
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180644a50(void)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 ****ppppuVar6;
  undefined8 uVar7;
  undefined *puVar8;
  undefined1 auStack_348 [32];
  undefined4 uStack_328;
  undefined4 uStack_320;
  undefined8 *puStack_318;
  undefined8 uStack_308;
  undefined8 ***apppuStack_300 [3];
  ulonglong uStack_2e8;
  undefined8 ***apppuStack_2e0 [2];
  longlong lStack_2d0;
  ulonglong uStack_2c8;
  undefined1 uStack_2c0;
  undefined7 uStack_2bf;
  undefined8 uStack_2b0;
  ulonglong uStack_2a8;
  undefined2 uStack_2a0;
  undefined6 uStack_29e;
  undefined8 uStack_290;
  ulonglong uStack_288;
  undefined2 uStack_280;
  undefined6 uStack_27e;
  undefined8 uStack_270;
  ulonglong uStack_268;
  undefined8 auStack_260 [3];
  ulonglong uStack_248;
  char cStack_238;
  char cStack_237;
  char cStack_236;
  int iStack_38;
  ulonglong uStack_28;
  
  uStack_308 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_348;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = GetCurrentProcessId();
    uVar3 = FUN_18057a310();
    uStack_328 = 0x1b1;
    uStack_320 = uVar2;
    FUN_18057a4b0(uVar3,2,&UNK_1807e42b0,&UNK_1807e4150);
  }
  FUN_180644780();
  if (lStack_2d0 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') goto code_r0x000180644deb;
    uVar3 = FUN_18057a310();
    uStack_328 = 0x1b5;
    puVar8 = &UNK_1807e42f8;
    uVar7 = 4;
  }
  else {
    cStack_238 = '\0';
    func_0x000180746610(&cStack_237,0,0x1ff);
    iStack_38 = 0;
    ppppuVar6 = apppuStack_2e0;
    if (7 < uStack_2c8) {
      ppppuVar6 = (undefined8 ****)apppuStack_2e0[0];
    }
    FUN_1806ab720(&uStack_2c0,ppppuVar6);
    puVar4 = (undefined8 *)FUN_1806443f0();
    if (0xf < uStack_2a8) {
      __3_YAXPEAX_Z(CONCAT71(uStack_2bf,uStack_2c0));
    }
    uStack_2a8 = 0xf;
    uStack_2b0 = 0;
    uStack_2c0 = 0;
    if (puVar4 == (undefined8 *)0x0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 == '\0') goto code_r0x000180644deb;
      uVar3 = FUN_18057a310();
      uStack_328 = 0x1bc;
      puVar8 = &UNK_1807e4320;
      uVar7 = 4;
    }
    else {
      do {
        if ((((cStack_238 != UNK_1807cfcb0) || (cStack_237 != UNK_1807cfcb1)) &&
            ((cStack_238 != UNK_1807e4348 ||
             ((cStack_237 != UNK_1807e4349 || (cStack_236 != UNK_1807e434a)))))) && (iStack_38 == 2)
           ) {
          uVar2 = atoi(&cStack_238);
          cVar1 = cStack_238;
          uVar3 = FUN_1806ab460(&uStack_2a0,&cStack_238);
          uVar7 = FUN_180583420(&uStack_280,apppuStack_2e0,&UNK_1807c92bc);
          FUN_180583580(apppuStack_300,uVar7,uVar3);
          if (7 < uStack_268) {
            __3_YAXPEAX_Z(CONCAT62(uStack_27e,uStack_280));
          }
          uStack_268 = 7;
          uStack_270 = 0;
          uStack_280 = 0;
          if (7 < uStack_288) {
            __3_YAXPEAX_Z(CONCAT62(uStack_29e,uStack_2a0));
          }
          uStack_288 = 7;
          uStack_290 = 0;
          uStack_2a0 = 0;
          if (((byte)(cVar1 - 0x30U) < 10) && (cVar1 = FUN_18058ee70(uVar2), cVar1 != '\0')) {
            cVar1 = FUN_18057a5b0(2);
            if (cVar1 != '\0') {
              uVar3 = FUN_18057a310();
              uStack_328 = 0x1d6;
              uStack_320 = uVar2;
              FUN_18057a4b0(uVar3,2,&UNK_1807e4250,&UNK_1807e4150);
            }
          }
          else {
            cVar1 = FUN_18057a5b0(2);
            if (cVar1 != '\0') {
              ppppuVar6 = apppuStack_300;
              if (7 < uStack_2e8) {
                ppppuVar6 = (undefined8 ****)apppuStack_300[0];
              }
              puVar5 = (undefined8 *)FUN_1806ab720(auStack_260,ppppuVar6);
              if (0xf < (ulonglong)puVar5[3]) {
                puVar5 = (undefined8 *)*puVar5;
              }
              uVar3 = FUN_18057a310();
              uStack_328 = 0x1d1;
              uStack_320 = uVar2;
              puStack_318 = puVar5;
              FUN_18057a4b0(uVar3,2,&UNK_1807e4210,&UNK_1807e4150);
              if (0xf < uStack_248) {
                __3_YAXPEAX_Z(auStack_260[0]);
              }
            }
            ppppuVar6 = apppuStack_300;
            if (7 < uStack_2e8) {
              ppppuVar6 = (undefined8 ****)apppuStack_300[0];
            }
            FUN_18058ded0(ppppuVar6);
          }
          if (7 < uStack_2e8) {
            __3_YAXPEAX_Z(apppuStack_300[0]);
          }
        }
        cVar1 = FUN_180644650(puVar4,&cStack_238);
      } while (cVar1 != '\0');
      FindClose(*puVar4);
      __3_YAXPEAX_Z(puVar4);
      cVar1 = FUN_18057a5b0(2);
      if (cVar1 == '\0') goto code_r0x000180644deb;
      uVar3 = FUN_18057a310();
      uStack_328 = 0x1de;
      puVar8 = &UNK_1807e4278;
      uVar7 = 2;
    }
  }
  FUN_18057a4b0(uVar3,uVar7,puVar8,&UNK_1807e4150);
code_r0x000180644deb:
  if (7 < uStack_2c8) {
    __3_YAXPEAX_Z(apppuStack_2e0[0]);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_348);
  return;
}

