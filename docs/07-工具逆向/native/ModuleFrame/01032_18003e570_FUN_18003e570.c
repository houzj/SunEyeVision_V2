
void FUN_18003e570(longlong *param_1)

{
  code *pcVar1;
  ulonglong uVar2;
  longlong lVar3;
  ulonglong uVar4;
  
  if (param_1[2] - param_1[1] >> 5 != 0) {
    return;
  }
  lVar3 = param_1[1] - *param_1 >> 5;
  if (lVar3 == 0x7ffffffffffffff) {
    std::_Xlength_error("vector<T> too long");
    pcVar1 = (code *)swi(3);
    (*pcVar1)();
    return;
  }
  uVar4 = lVar3 + 1;
  uVar2 = param_1[2] - *param_1 >> 5;
  if (0x7ffffffffffffff - (uVar2 >> 1) < uVar2) {
    uVar2 = 0;
    if (uVar4 != 0) {
      uVar2 = uVar4;
    }
    FUN_18003e600(param_1,uVar2);
    return;
  }
  uVar2 = uVar2 + (uVar2 >> 1);
  if (uVar2 < uVar4) {
    uVar2 = uVar4;
  }
  FUN_18003e600(param_1,uVar2);
  return;
}

