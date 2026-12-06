
longlong FUN_180029620(longlong *param_1)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  
  lVar1 = param_1[0xc];
  lVar2 = param_1[0xb];
  lVar3 = (**(code **)(*param_1 + 0x18))();
  lVar3 = ((int)(((lVar1 - lVar2 >> 2) * 8 + 2U) / 0x2020) << 2) + lVar3;
  param_1[6] = lVar3;
  return lVar3 + 4;
}

