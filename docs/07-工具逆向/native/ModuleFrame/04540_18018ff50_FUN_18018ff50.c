
longlong FUN_18018ff50(longlong *param_1,ulonglong param_2)

{
  code *pcVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  lVar3 = param_1[2] - param_1[1];
  if (param_2 <= (ulonglong)(lVar3 / 0x50)) {
    return lVar3 * 0x6666666666666667;
  }
  lVar3 = (param_1[1] - *param_1) / 0x50;
  if (0x333333333333333U - lVar3 < param_2) {
    std::_Xlength_error("vector<T> too long");
    pcVar1 = (code *)swi(3);
    lVar3 = (*pcVar1)();
    return lVar3;
  }
  uVar2 = FUN_18018d5d0(param_1,lVar3 + param_2);
  lVar3 = FUN_18018f790(param_1,uVar2);
  return lVar3;
}

