
void FUN_18018fb50(longlong *param_1,ulonglong param_2)

{
  code *pcVar1;
  ulonglong uVar2;
  longlong lVar3;
  
  if (param_2 <= (ulonglong)(param_1[2] - param_1[1] >> 3)) {
    return;
  }
  lVar3 = param_1[1] - *param_1 >> 3;
  if (0x1fffffffffffffffU - lVar3 < param_2) {
    std::_Xlength_error("vector<T> too long");
    pcVar1 = (code *)swi(3);
    (*pcVar1)();
    return;
  }
  param_2 = lVar3 + param_2;
  uVar2 = param_1[2] - *param_1 >> 3;
  if (0x1fffffffffffffff - (uVar2 >> 1) < uVar2) {
    uVar2 = 0;
    if (param_2 != 0) {
      uVar2 = param_2;
    }
    FUN_18018f1e0(param_1,uVar2);
    return;
  }
  uVar2 = uVar2 + (uVar2 >> 1);
  if (uVar2 < param_2) {
    uVar2 = param_2;
  }
  FUN_18018f1e0(param_1,uVar2);
  return;
}

