
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a91a0(undefined8 param_1,undefined8 *param_2)

{
  ulonglong *puVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 ****ppppuVar4;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  undefined8 *puStack_60;
  undefined8 uStack_58;
  undefined8 ***apppuStack_50 [3];
  ulonglong uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  FUN_1806a8de0(param_1,apppuStack_50);
  puVar1 = param_2 + 2;
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  ppppuVar4 = apppuStack_50;
  if (7 < uStack_38) {
    ppppuVar4 = (undefined8 ****)apppuStack_50[0];
  }
  cVar2 = FUN_18058e250(ppppuVar4,param_2,*puVar1 & 0xffffffff);
  if ((cVar2 == '\0') && (cVar2 = FUN_18057a5b0(4), cVar2 != '\0')) {
    ppppuVar4 = apppuStack_50;
    if (7 < uStack_38) {
      ppppuVar4 = (undefined8 ****)apppuStack_50[0];
    }
    puStack_60 = (undefined8 *)FUN_1806ab720(auStack_30,ppppuVar4);
    if (0xf < (ulonglong)puStack_60[3]) {
      puStack_60 = (undefined8 *)*puStack_60;
    }
    uVar3 = FUN_18057a310();
    uStack_68 = 0x107;
    FUN_18057a4b0(uVar3,4,&UNK_1807ebfb0,&UNK_1807ebff8);
    if (0xf < uStack_18) {
      __3_YAXPEAX_Z(auStack_30[0]);
    }
  }
  if (7 < uStack_38) {
    __3_YAXPEAX_Z(apppuStack_50[0]);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_88);
  return;
}

