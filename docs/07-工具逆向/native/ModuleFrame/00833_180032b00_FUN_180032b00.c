
void FUN_180032b00(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  longlong lVar3;
  
  lVar1 = param_1[1];
  uVar2 = (lVar1 - *param_1) / 0x38;
  if (param_2 < uVar2) {
    lVar3 = (param_2 - uVar2) * 0x38 + lVar1;
    FUN_180035690(lVar1,lVar3,lVar1);
    param_1[1] = lVar3;
    return;
  }
  if (uVar2 < param_2) {
    FUN_180035710(param_1,param_2 - uVar2);
    FUN_180037db0(param_1[1],param_2 - (param_1[1] - *param_1) / 0x38);
    param_1[1] = param_1[1] + (param_2 - (param_1[1] - *param_1) / 0x38) * 0x38;
  }
  return;
}

