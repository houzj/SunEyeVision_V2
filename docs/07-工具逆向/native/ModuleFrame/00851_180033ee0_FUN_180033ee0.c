
void FUN_180033ee0(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  code *pcVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  
  lVar1 = param_1[1];
  uVar3 = lVar1 - *param_1 >> 3;
  if (param_2 < uVar3) {
    param_1[1] = lVar1 + (param_2 - uVar3) * 8;
    return;
  }
  if (uVar3 < param_2) {
    uVar5 = param_2 - uVar3;
    if ((ulonglong)(param_1[2] - lVar1 >> 3) < uVar5) {
      if (0x1fffffffffffffff - uVar3 < uVar5) {
        std::_Xlength_error("vector<T> too long");
        pcVar2 = (code *)swi(3);
        (*pcVar2)();
        return;
      }
      uVar4 = param_1[2] - *param_1 >> 3;
      if (0x1fffffffffffffff - (uVar4 >> 1) < uVar4) {
        uVar4 = 0;
      }
      else {
        uVar4 = uVar4 + (uVar4 >> 1);
      }
      if (uVar4 < uVar3 + uVar5) {
        uVar4 = uVar3 + uVar5;
      }
      FUN_180036c10(param_1,uVar4);
    }
    FUN_180038350(param_1[1],param_2 - (param_1[1] - *param_1 >> 3));
    param_1[1] = param_1[1] + (param_2 - (param_1[1] - *param_1 >> 3)) * 8;
  }
  return;
}

