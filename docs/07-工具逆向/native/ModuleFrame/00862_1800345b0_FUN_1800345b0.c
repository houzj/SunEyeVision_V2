
void FUN_1800345b0(ulonglong *param_1,ulonglong param_2,ulonglong param_3)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  longlong lVar4;
  
  uVar1 = param_1[1];
  uVar2 = *param_1;
  lVar4 = (longlong)(uVar1 - uVar2) / 6 + ((longlong)(uVar1 - uVar2) >> 0x3f);
  uVar3 = (lVar4 >> 2) - (lVar4 >> 0x3f);
  if (param_2 < uVar3) {
    uVar2 = uVar1 + (param_2 - uVar3) * 0x18;
    FUN_180038f10(uVar2,uVar1);
    param_1[1] = uVar2;
  }
  else if (uVar3 < param_2) {
    if ((param_3 < uVar1) && (uVar2 <= param_3)) {
      lVar4 = (longlong)(param_3 - uVar2) / 6 + ((longlong)(param_3 - uVar2) >> 0x3f);
      FUN_1800363e0(param_1,param_2 - uVar3);
      param_3 = *param_1 + ((lVar4 >> 2) - (lVar4 >> 0x3f)) * 0x18;
    }
    else {
      FUN_1800363e0(param_1,param_2 - uVar3);
    }
    lVar4 = param_1[1] - *param_1;
    lVar4 = lVar4 / 6 + (lVar4 >> 0x3f);
    FUN_180038eb0(param_1[1],param_2 - ((lVar4 >> 2) - (lVar4 >> 0x3f)),param_3);
    param_1[1] = param_1[1] + (param_2 - (longlong)(param_1[1] - *param_1) / 0x18) * 0x18;
  }
  return;
}

