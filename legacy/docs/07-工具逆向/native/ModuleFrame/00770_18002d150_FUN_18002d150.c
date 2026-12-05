
longlong FUN_18002d150(longlong *param_1)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  
  lVar4 = 0;
  lVar2 = lVar4;
  for (lVar3 = (param_1[1] - *param_1) / 0xa0; lVar3 != 0; lVar3 = lVar3 + -1) {
    lVar1 = FUN_18002cf30(*param_1 + lVar4);
    lVar4 = lVar4 + 0xa0;
    lVar2 = lVar2 + lVar1;
  }
  return lVar2;
}

