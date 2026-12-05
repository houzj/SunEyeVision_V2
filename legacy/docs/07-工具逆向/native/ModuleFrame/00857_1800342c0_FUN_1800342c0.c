
void FUN_1800342c0(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  longlong lVar3;
  longlong lVar4;
  
  lVar1 = param_1[1];
  uVar2 = (lVar1 - *param_1) / 0x220;
  if (param_2 < uVar2) {
    lVar4 = (param_2 - uVar2) * 0x220 + lVar1;
    for (lVar3 = lVar4; lVar3 != lVar1; lVar3 = lVar3 + 0x220) {
      FUN_18002e220(lVar3);
    }
    param_1[1] = lVar4;
  }
  else if (uVar2 < param_2) {
    FUN_180036160(param_1,param_2 - uVar2);
    FUN_180038400(param_1[1],param_2 - (param_1[1] - *param_1) / 0x220);
    param_1[1] = param_1[1] + (param_2 - (param_1[1] - *param_1) / 0x220) * 0x220;
  }
  return;
}

