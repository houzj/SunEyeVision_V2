
void FUN_1801522b0(longlong *param_1)

{
  code *pcVar1;
  ulonglong uVar2;
  longlong lVar3;
  ulonglong uVar4;
  
  if (param_1[2] - param_1[1] >> 4 != 0) {
    return;
  }
  lVar3 = param_1[1] - *param_1 >> 4;
  if (lVar3 == 0xfffffffffffffff) {
    std::_Xlength_error("vector<T> too long");
    pcVar1 = (code *)swi(3);
    (*pcVar1)();
    return;
  }
  uVar4 = lVar3 + 1;
  uVar2 = param_1[2] - *param_1 >> 4;
  if (0xfffffffffffffff - (uVar2 >> 1) < uVar2) {
    uVar2 = 0;
    if (uVar4 != 0) {
      uVar2 = uVar4;
    }
    FUN_1801521e0(param_1,uVar2);
    return;
  }
  uVar2 = uVar2 + (uVar2 >> 1);
  if (uVar2 < uVar4) {
    uVar2 = uVar4;
  }
  FUN_1801521e0(param_1,uVar2);
  return;
}

