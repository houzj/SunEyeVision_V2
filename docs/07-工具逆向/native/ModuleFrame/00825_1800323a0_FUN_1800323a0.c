
void FUN_1800323a0(longlong *param_1,ulonglong param_2)

{
  code *pcVar1;
  ulonglong uVar2;
  longlong lVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  undefined8 *puVar6;
  
  lVar3 = param_1[1];
  uVar2 = lVar3 - *param_1 >> 3;
  if (param_2 < uVar2) {
    param_1[1] = lVar3 + (param_2 - uVar2) * 8;
    return;
  }
  if (uVar2 < param_2) {
    uVar5 = param_2 - uVar2;
    if ((ulonglong)(param_1[2] - lVar3 >> 3) < uVar5) {
      if (0x1fffffffffffffff - uVar2 < uVar5) {
        std::_Xlength_error("vector<T> too long");
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      uVar4 = param_1[2] - *param_1 >> 3;
      if (0x1fffffffffffffff - (uVar4 >> 1) < uVar4) {
        uVar4 = 0;
      }
      else {
        uVar4 = uVar4 + (uVar4 >> 1);
      }
      if (uVar4 < uVar2 + uVar5) {
        uVar4 = uVar2 + uVar5;
      }
      FUN_1800365c0(param_1,uVar4);
    }
    puVar6 = (undefined8 *)param_1[1];
    lVar3 = param_2 - ((longlong)puVar6 - *param_1 >> 3);
    if (lVar3 != 0) {
      for (; lVar3 != 0; lVar3 = lVar3 + -1) {
        *puVar6 = 0;
        puVar6 = puVar6 + 1;
      }
    }
    param_1[1] = param_1[1] + (param_2 - (param_1[1] - *param_1 >> 3)) * 8;
  }
  return;
}

