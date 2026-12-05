
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805eb2b0(undefined8 param_1,longlong param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined1 auStack_78 [32];
  undefined1 *puStack_58;
  undefined *puStack_50;
  undefined8 uStack_38;
  undefined1 uStack_30;
  undefined7 uStack_2f;
  undefined8 uStack_20;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if (param_2 != 0) {
    uStack_18 = 0xf;
    uStack_20 = 0;
    uStack_30 = 0;
    FUN_180577de0(&uStack_30,&UNK_1807c90ad);
    lVar4 = -1;
    do {
      lVar4 = lVar4 + 1;
    } while (*(char *)(param_2 + lVar4) != '\0');
    puStack_50 = (undefined *)((ulonglong)puStack_50 & 0xffffffffffffff00);
    puStack_58 = &uStack_30;
    iVar2 = FUN_1805de710(param_1,param_2,lVar4,0x3e);
    if ((iVar2 != 0) && (cVar1 = FUN_18057a5b0(4), cVar1 != '\0')) {
      uVar3 = FUN_18057a310();
      puStack_50 = &UNK_1807d59d8;
      puStack_58 = (undefined1 *)CONCAT44(puStack_58._4_4_,0x1bba);
      FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807da078);
    }
    if (0xf < uStack_18) {
      __3_YAXPEAX_Z(CONCAT71(uStack_2f,uStack_30));
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

