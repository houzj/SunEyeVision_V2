
void FUN_1800dbcc0(longlong *param_1)

{
  ulonglong uVar1;
  code *pcVar2;
  longlong lVar3;
  longlong lVar4;
  ulonglong uVar5;
  
  lVar4 = param_1[2] - param_1[1];
  lVar3 = lVar4 >> 0x3f;
  if (lVar4 / 0x28 + lVar3 != lVar3) {
    return;
  }
  lVar3 = (param_1[1] - *param_1) / 0x28;
  if (lVar3 == 0x666666666666666) {
    std::_Xlength_error("vector<T> too long");
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  uVar1 = lVar3 + 1;
  uVar5 = (param_1[2] - *param_1) / 0x28;
  if (0x666666666666666 - (uVar5 >> 1) < uVar5) {
    uVar5 = 0;
    if (uVar1 != 0) {
      uVar5 = uVar1;
    }
    FUN_1800dbeb0(param_1,uVar5);
    return;
  }
  uVar5 = uVar5 + (uVar5 >> 1);
  if (uVar5 < uVar1) {
    uVar5 = uVar1;
  }
  FUN_1800dbeb0(param_1,uVar5);
  return;
}

