
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180591f10(undefined8 param_1)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined8 ***pppuVar4;
  undefined2 *puVar5;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  undefined8 *puStack_60;
  undefined8 uStack_58;
  undefined2 uStack_50;
  undefined6 uStack_4e;
  undefined8 uStack_40;
  ulonglong uStack_38;
  undefined8 **appuStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_38 = 7;
  uStack_40 = 0;
  uStack_50 = 0;
  FUN_180591770(param_1,&uStack_50);
  puVar5 = &uStack_50;
  if (7 < uStack_38) {
    puVar5 = (undefined2 *)CONCAT62(uStack_4e,uStack_50);
  }
  FUN_18058d1f0(appuStack_30,puVar5);
  pppuVar4 = appuStack_30;
  if (7 < uStack_18) {
    pppuVar4 = (undefined8 ***)appuStack_30[0];
  }
  iVar2 = _waccess(pppuVar4,0);
  if (iVar2 == -1) {
    if (7 < uStack_18) {
      __3_YAXPEAX_Z(appuStack_30[0]);
    }
  }
  else {
    if (7 < uStack_18) {
      __3_YAXPEAX_Z(appuStack_30[0]);
    }
    puVar5 = &uStack_50;
    if (7 < uStack_38) {
      puVar5 = (undefined2 *)CONCAT62(uStack_4e,uStack_50);
    }
    cVar1 = FUN_18058ded0(puVar5);
    if (cVar1 == '\0') {
      cVar1 = FUN_18057a5b0(3);
      if (cVar1 != '\0') {
        puVar5 = &uStack_50;
        if (7 < uStack_38) {
          puVar5 = (undefined2 *)CONCAT62(uStack_4e,uStack_50);
        }
        puStack_60 = (undefined8 *)FUN_1806ab720(appuStack_30,puVar5);
        if (0xf < (ulonglong)puStack_60[3]) {
          puStack_60 = (undefined8 *)*puStack_60;
        }
        uVar3 = FUN_18057a310();
        uStack_68 = 0x9c;
        FUN_18057a4b0(uVar3,3,&UNK_1807cb840,&UNK_1807cb7c8);
        if (0xf < uStack_18) {
          __3_YAXPEAX_Z(appuStack_30[0]);
        }
      }
    }
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_68 = 0x9e;
      FUN_18057a4b0(uVar3,2,&UNK_1807cb818,&UNK_1807cb7c8);
    }
  }
  if (7 < uStack_38) {
    __3_YAXPEAX_Z(CONCAT62(uStack_4e,uStack_50));
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_88);
  return;
}

