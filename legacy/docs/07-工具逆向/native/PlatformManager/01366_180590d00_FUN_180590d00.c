
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180590d00(undefined8 param_1,undefined8 param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined2 *puVar4;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  undefined8 uStack_38;
  undefined2 uStack_30;
  undefined6 uStack_2e;
  undefined8 uStack_20;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  uStack_18 = 7;
  uStack_20 = 0;
  uStack_30 = 0;
  iVar2 = FUN_180590bf0(param_1,&uStack_30);
  if (iVar2 == 0) {
    puVar4 = &uStack_30;
    if (7 < uStack_18) {
      puVar4 = (undefined2 *)CONCAT62(uStack_2e,uStack_30);
    }
    iVar2 = FUN_1806a64f0(param_2,puVar4);
    if ((iVar2 != 0) && (cVar1 = FUN_18057a5b0(3), cVar1 != '\0')) {
      uVar3 = FUN_18057a310();
      uStack_48 = 0x3a;
      FUN_18057a4b0(uVar3,3,&UNK_1807cb490,&UNK_1807cb440);
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_48 = 0x33;
      FUN_18057a4b0(uVar3,4,&UNK_1807cb4b8,&UNK_1807cb440);
    }
  }
  if (7 < uStack_18) {
    __3_YAXPEAX_Z(CONCAT62(uStack_2e,uStack_30));
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

