
void FUN_180036160(longlong *param_1,ulonglong param_2)

{
  code *pcVar1;
  longlong lVar2;
  ulonglong uVar3;
  
  if (param_2 <= (ulonglong)((param_1[2] - param_1[1]) / 0x220)) {
    return;
  }
  lVar2 = (param_1[1] - *param_1) / 0x220;
  if (0x78787878787878U - lVar2 < param_2) {
    std::_Xlength_error("vector<T> too long");
    pcVar1 = (code *)swi(3);
    (*pcVar1)();
    return;
  }
  param_2 = lVar2 + param_2;
  uVar3 = (param_1[2] - *param_1) / 0x220;
  if (0x78787878787878 - (uVar3 >> 1) < uVar3) {
    uVar3 = 0;
    if (param_2 != 0) {
      uVar3 = param_2;
    }
    FUN_180036dc0(param_1,uVar3);
    return;
  }
  uVar3 = uVar3 + (uVar3 >> 1);
  if (uVar3 < param_2) {
    uVar3 = param_2;
  }
  FUN_180036dc0(param_1,uVar3);
  return;
}

