
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a9000(undefined8 param_1,undefined8 param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined8 ****ppppuVar4;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  undefined8 *puStack_60;
  undefined8 uStack_58;
  undefined8 ***apppuStack_50 [3];
  ulonglong uStack_38;
  undefined8 ***apppuStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  FUN_1806a8de0(param_1,apppuStack_50);
  ppppuVar4 = apppuStack_50;
  if (7 < uStack_38) {
    ppppuVar4 = (undefined8 ****)apppuStack_50[0];
  }
  FUN_18058d1f0(apppuStack_30,ppppuVar4);
  ppppuVar4 = apppuStack_30;
  if (7 < uStack_18) {
    ppppuVar4 = (undefined8 ****)apppuStack_30[0];
  }
  iVar2 = _waccess(ppppuVar4,0);
  if (iVar2 == -1) {
    if (7 < uStack_18) {
      __3_YAXPEAX_Z(apppuStack_30[0]);
    }
    cVar1 = FUN_18057a5b0(3);
    if (cVar1 != '\0') {
      ppppuVar4 = apppuStack_50;
      if (7 < uStack_38) {
        ppppuVar4 = (undefined8 ****)apppuStack_50[0];
      }
      puStack_60 = (undefined8 *)FUN_1806ab720(apppuStack_30,ppppuVar4);
      if (0xf < (ulonglong)puStack_60[3]) {
        puStack_60 = (undefined8 *)*puStack_60;
      }
      uVar3 = FUN_18057a310();
      uStack_68 = 0xf4;
      FUN_18057a4b0(uVar3,3,&UNK_1807ec038,&UNK_1807ec018);
      if (0xf < uStack_18) {
        __3_YAXPEAX_Z(apppuStack_30[0]);
      }
    }
  }
  else {
    if (7 < uStack_18) {
      __3_YAXPEAX_Z(apppuStack_30[0]);
    }
    ppppuVar4 = apppuStack_50;
    if (7 < uStack_38) {
      ppppuVar4 = (undefined8 ****)apppuStack_50[0];
    }
    cVar1 = FUN_18058e460(ppppuVar4,param_2);
    if ((cVar1 == '\0') && (cVar1 = FUN_18057a5b0(4), cVar1 != '\0')) {
      uVar3 = FUN_18057a310();
      uStack_68 = 0xfb;
      FUN_18057a4b0(uVar3,4,&UNK_1807ebfd0,&UNK_1807ec018);
    }
  }
  if (7 < uStack_38) {
    __3_YAXPEAX_Z(apppuStack_50[0]);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_88);
  return;
}

