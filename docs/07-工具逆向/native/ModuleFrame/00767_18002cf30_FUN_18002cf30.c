
longlong FUN_18002cf30(longlong *param_1)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  
  lVar5 = 0;
  lVar2 = (param_1[1] - *param_1) / 6 + (param_1[1] - *param_1 >> 0x3f);
  lVar3 = (lVar2 >> 4) - (lVar2 >> 0x3f);
  lVar4 = lVar5;
  lVar2 = lVar5;
  for (; lVar3 != 0; lVar3 = lVar3 + -1) {
    lVar1 = (**(code **)(*(longlong *)(*param_1 + lVar4) + 0x20))();
    lVar4 = lVar4 + 0x60;
    lVar2 = lVar2 + lVar1;
  }
  for (lVar3 = (param_1[4] - param_1[3]) / 0x578; lVar3 != 0; lVar3 = lVar3 + -1) {
    lVar4 = FUN_18002ca60(param_1[3] + lVar5);
    lVar5 = lVar5 + 0x578;
    lVar2 = lVar2 + lVar4;
  }
  lVar5 = (**(code **)(param_1[6] + 0x20))(param_1 + 6);
  return lVar5 + lVar2;
}

