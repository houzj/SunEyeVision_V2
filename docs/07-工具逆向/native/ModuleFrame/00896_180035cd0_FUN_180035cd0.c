
void FUN_180035cd0(longlong *param_1)

{
  ulonglong uVar1;
  code *pcVar2;
  longlong lVar3;
  longlong lVar4;
  ulonglong uVar5;
  
  lVar4 = param_1[2] - param_1[1];
  lVar3 = lVar4 >> 0x3f;
  if (lVar4 / 0x60 + lVar3 != lVar3) {
    return;
  }
  lVar3 = (param_1[1] - *param_1) / 0x60;
  if (lVar3 == 0x2aaaaaaaaaaaaaa) {
    std::_Xlength_error("vector<T> too long");
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  uVar1 = lVar3 + 1;
  uVar5 = (param_1[2] - *param_1) / 0x60;
  if (0x2aaaaaaaaaaaaaa - (uVar5 >> 1) < uVar5) {
    uVar5 = 0;
    if (uVar1 != 0) {
      uVar5 = uVar1;
    }
    FUN_180036cb0(param_1,uVar5);
    return;
  }
  uVar5 = uVar5 + (uVar5 >> 1);
  if (uVar5 < uVar1) {
    uVar5 = uVar1;
  }
  FUN_180036cb0(param_1,uVar5);
  return;
}

