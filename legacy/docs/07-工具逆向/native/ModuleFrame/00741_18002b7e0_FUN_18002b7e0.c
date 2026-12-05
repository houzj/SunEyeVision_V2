
longlong FUN_18002b7e0(longlong *param_1)

{
  short sVar1;
  ulonglong uVar2;
  longlong lVar3;
  longlong *plVar4;
  
  uVar2 = (**(code **)(*param_1 + 0x18))();
  param_1[6] = uVar2 + 4 + (uVar2 / 0x2020) * 4;
  sVar1 = (short)param_1[0x10];
  if (sVar1 == 0x36) {
    plVar4 = param_1 + 0x3c;
  }
  else if (sVar1 == 0xbc) {
    plVar4 = param_1 + 0x20;
  }
  else if (sVar1 == 0x221) {
    plVar4 = param_1 + 0x11;
  }
  else {
    if (sVar1 != 0x4bc) goto LAB_18002b860;
    plVar4 = param_1 + 0x2e;
  }
  lVar3 = (**(code **)(*plVar4 + 0x20))();
  param_1[6] = param_1[6] + lVar3;
LAB_18002b860:
  lVar3 = (**(code **)(param_1[0x48] + 0x18))(param_1 + 0x48);
  if (lVar3 != 0) {
    lVar3 = (**(code **)(param_1[0x48] + 0x20))(param_1 + 0x48);
    param_1[6] = param_1[6] + lVar3;
  }
  return param_1[6];
}

