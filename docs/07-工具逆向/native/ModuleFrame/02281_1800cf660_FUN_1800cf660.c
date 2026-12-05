
void FUN_1800cf660(ulonglong *param_1,ulonglong param_2,ulonglong param_3)

{
  ulonglong uVar1;
  ulonglong uVar2;
  longlong lVar3;
  ulonglong uVar4;
  
  uVar1 = param_1[1];
  uVar4 = *param_1;
  lVar3 = (longlong)(uVar1 - uVar4) / 6 + ((longlong)(uVar1 - uVar4) >> 0x3f);
  uVar2 = (lVar3 >> 3) - (lVar3 >> 0x3f);
  if (param_2 < uVar2) {
    uVar4 = (param_2 - uVar2) * 0x30 + uVar1;
    FUN_1800d0630(uVar2,uVar4,uVar1);
    param_1[1] = uVar4;
  }
  else if (uVar2 < param_2) {
    if ((param_3 < uVar1) && (uVar4 <= param_3)) {
      FUN_1800cff30(param_1,param_2 - uVar2);
      param_3 = ((longlong)(param_3 - uVar4) / 0x30) * 0x30 + *param_1;
    }
    else {
      FUN_1800cff30(param_1,param_2 - uVar2);
    }
    lVar3 = param_1[1] - *param_1;
    lVar3 = lVar3 / 6 + (lVar3 >> 0x3f);
    FUN_1800d19b0(param_1[1],param_2 - ((lVar3 >> 3) - (lVar3 >> 0x3f)),param_3);
    param_1[1] = param_1[1] + (param_2 - (longlong)(param_1[1] - *param_1) / 0x30) * 0x30;
  }
  return;
}

