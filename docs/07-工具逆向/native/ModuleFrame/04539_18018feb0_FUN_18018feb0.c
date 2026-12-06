
longlong FUN_18018feb0(longlong *param_1,ulonglong param_2)

{
  code *pcVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  lVar3 = param_1[2] - param_1[1];
  if (param_2 <= (ulonglong)(lVar3 / 0x1c)) {
    return lVar3 * 0x4924924924924925;
  }
  lVar3 = (param_1[1] - *param_1) / 0x1c;
  if (0x924924924924924U - lVar3 < param_2) {
    std::_Xlength_error("vector<T> too long");
    pcVar1 = (code *)swi(3);
    lVar3 = (*pcVar1)();
    return lVar3;
  }
  uVar2 = FUN_18018d570(param_1,lVar3 + param_2);
  lVar3 = FUN_18018f6b0(param_1,uVar2);
  return lVar3;
}

