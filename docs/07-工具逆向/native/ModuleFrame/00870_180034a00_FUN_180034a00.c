
void FUN_180034a00(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  ulonglong uVar4;
  
  lVar1 = param_1[1];
  if (param_2 <= (ulonglong)(param_1[2] - lVar1)) {
    return;
  }
  lVar2 = *param_1;
  if ((lVar2 - lVar1) - 1U < param_2) {
    std::_Xlength_error("vector<T> too long");
    pcVar3 = (code *)swi(3);
    (*pcVar3)();
    return;
  }
  uVar4 = param_1[2] - lVar2;
  param_2 = (lVar1 - lVar2) + param_2;
  if (-(uVar4 >> 1) - 1 < uVar4) {
    uVar4 = 0;
    if (param_2 != 0) {
      uVar4 = param_2;
    }
    FUN_180036530(param_1,uVar4);
    return;
  }
  uVar4 = uVar4 + (uVar4 >> 1);
  if (uVar4 < param_2) {
    uVar4 = param_2;
  }
  FUN_180036530(param_1,uVar4);
  return;
}

