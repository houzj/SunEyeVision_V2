
longlong FUN_18008d520(longlong *param_1)

{
  code *pcVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  lVar3 = param_1[2] - param_1[1];
  if (lVar3 / 0x28 + (lVar3 >> 0x3f) != lVar3 >> 0x3f) {
    return lVar3 * 0x6666666666666667;
  }
  lVar3 = (param_1[1] - *param_1) / 0x28;
  if (lVar3 == 0x666666666666666) {
    std::_Xlength_error("vector<T> too long");
    pcVar1 = (code *)swi(3);
    lVar3 = (*pcVar1)();
    return lVar3;
  }
  uVar2 = FUN_18008d820(param_1,lVar3 + 1);
  lVar3 = FUN_18008d880(param_1,uVar2);
  return lVar3;
}

