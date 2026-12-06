
void FUN_180035860(longlong *param_1,ulonglong param_2)

{
  code *pcVar1;
  ulonglong uVar2;
  longlong lVar3;
  longlong lVar4;
  
  lVar3 = param_1[2] - param_1[1];
  lVar3 = SUB168(SEXT816(-0x7777777777777777) * SEXT816(lVar3),8) + lVar3;
  if (param_2 <= (ulonglong)((lVar3 >> 6) - (lVar3 >> 0x3f))) {
    return;
  }
  lVar3 = param_1[1] - *param_1;
  lVar3 = SUB168(SEXT816(-0x7777777777777777) * SEXT816(lVar3),8) + lVar3;
  lVar3 = (lVar3 >> 6) - (lVar3 >> 0x3f);
  if (0x222222222222222U - lVar3 < param_2) {
    std::_Xlength_error("vector<T> too long");
    pcVar1 = (code *)swi(3);
    (*pcVar1)();
    return;
  }
  lVar4 = param_1[2] - *param_1;
  param_2 = lVar3 + param_2;
  lVar4 = SUB168(SEXT816(-0x7777777777777777) * SEXT816(lVar4),8) + lVar4;
  uVar2 = (lVar4 >> 6) - (lVar4 >> 0x3f);
  if (0x222222222222222 - (uVar2 >> 1) < uVar2) {
    uVar2 = 0;
    if (param_2 != 0) {
      uVar2 = param_2;
    }
    FUN_180036800(param_1,uVar2);
    return;
  }
  uVar2 = uVar2 + (uVar2 >> 1);
  if (uVar2 < param_2) {
    uVar2 = param_2;
  }
  FUN_180036800(param_1,uVar2);
  return;
}

