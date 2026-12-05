
void FUN_180034790(longlong *param_1,ulonglong param_2)

{
  code *pcVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  longlong lVar4;
  ulonglong uVar5;
  
  lVar4 = param_1[1];
  uVar5 = lVar4 - *param_1 >> 6;
  if (param_2 < uVar5) {
    lVar4 = (param_2 - uVar5) * 0x40 + lVar4;
    FUN_1800370c0(param_1,lVar4);
    param_1[1] = lVar4;
    return;
  }
  if (uVar5 < param_2) {
    uVar2 = param_2 - uVar5;
    if ((ulonglong)(param_1[2] - lVar4 >> 6) < uVar2) {
      if (0x3ffffffffffffff - uVar5 < uVar2) {
        std::_Xlength_error("vector<T> too long");
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      uVar3 = param_1[2] - *param_1 >> 6;
      if (0x3ffffffffffffff - (uVar3 >> 1) < uVar3) {
        uVar3 = 0;
      }
      else {
        uVar3 = uVar3 + (uVar3 >> 1);
      }
      if (uVar3 < uVar5 + uVar2) {
        uVar3 = uVar5 + uVar2;
      }
      FUN_180037140(param_1,uVar3);
    }
    FUN_180038d50(param_1[1],param_2 - (param_1[1] - *param_1 >> 6));
    param_1[1] = param_1[1] + (param_2 - (param_1[1] - *param_1 >> 6)) * 0x40;
  }
  return;
}

