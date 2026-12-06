
void FUN_180032e80(longlong *param_1,ulonglong param_2)

{
  code *pcVar1;
  ulonglong uVar2;
  longlong lVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  undefined2 *puVar7;
  
  lVar3 = param_1[1];
  uVar6 = lVar3 - *param_1 >> 1;
  if (param_2 < uVar6) {
    param_1[1] = lVar3 + (param_2 - uVar6) * 2;
    return;
  }
  if (uVar6 < param_2) {
    uVar2 = param_2 - uVar6;
    uVar5 = 0;
    if ((ulonglong)(param_1[2] - lVar3 >> 1) < uVar2) {
      if (0x7fffffffffffffff - uVar6 < uVar2) {
        std::_Xlength_error("vector<T> too long");
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      uVar4 = param_1[2] - *param_1 >> 1;
      if (uVar4 <= 0x7fffffffffffffff - (uVar4 >> 1)) {
        uVar5 = uVar4 + (uVar4 >> 1);
      }
      if (uVar5 < uVar2 + uVar6) {
        uVar5 = uVar2 + uVar6;
      }
      FUN_180036670(param_1,uVar5);
    }
    puVar7 = (undefined2 *)param_1[1];
    lVar3 = param_2 - ((longlong)puVar7 - *param_1 >> 1);
    if (lVar3 != 0) {
      for (; lVar3 != 0; lVar3 = lVar3 + -1) {
        *puVar7 = 0;
        puVar7 = puVar7 + 1;
      }
    }
    param_1[1] = param_1[1] + (param_2 - (param_1[1] - *param_1 >> 1)) * 2;
  }
  return;
}

