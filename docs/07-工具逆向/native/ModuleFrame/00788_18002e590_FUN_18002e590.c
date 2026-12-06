
longlong FUN_18002e590(longlong param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  
  lVar1 = FUN_180027610(param_1 + 1000);
  lVar3 = (*(longlong *)(param_1 + 0x678) - *(longlong *)(param_1 + 0x670)) / 0x220;
  if (lVar3 != 0) {
    lVar4 = 0;
    do {
      lVar2 = FUN_180029960(*(longlong *)(param_1 + 0x670) + lVar4,lVar1 + param_2);
      lVar4 = lVar4 + 0x220;
      lVar1 = lVar1 + lVar2;
      lVar3 = lVar3 + -1;
    } while (lVar3 != 0);
  }
  return lVar1;
}

