
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806aca10(longlong param_1,undefined8 param_2,undefined4 param_3)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 auStack_78 [32];
  char acStack_58 [64];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  lVar2 = FUN_1806adcb0(param_1 + 0x50);
  if (lVar2 != 0) {
    FUN_1806ae680(acStack_58,0x40,&UNK_1807c90b0,param_3);
    lVar3 = -1;
    do {
      lVar1 = lVar3 + 1;
      lVar3 = lVar3 + 1;
    } while (acStack_58[lVar1] != '\0');
    FUN_1806aba90(lVar2 + 0x28,acStack_58);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_78);
  return;
}

