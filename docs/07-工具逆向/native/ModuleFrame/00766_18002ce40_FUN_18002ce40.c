
longlong FUN_18002ce40(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  
  lVar4 = 0;
  lVar2 = (param_1[1] - *param_1) / 6 + (param_1[1] - *param_1 >> 0x3f);
  lVar5 = lVar4;
  lVar3 = lVar4;
  for (lVar2 = (lVar2 >> 4) - (lVar2 >> 0x3f); lVar2 != 0; lVar2 = lVar2 + -1) {
    lVar1 = (**(code **)(*(longlong *)(*param_1 + lVar5) + 0x10))
                      ((longlong *)(*param_1 + lVar5),lVar3 + param_2);
    lVar5 = lVar5 + 0x60;
    lVar3 = lVar3 + lVar1;
  }
  for (lVar2 = (param_1[4] - param_1[3]) / 0x578; lVar2 != 0; lVar2 = lVar2 + -1) {
    lVar5 = FUN_18002c960(param_1[3] + lVar4,lVar3 + param_2);
    lVar4 = lVar4 + 0x578;
    lVar3 = lVar3 + lVar5;
  }
  lVar2 = (**(code **)(param_1[6] + 0x10))(param_1 + 6,lVar3 + param_2);
  return lVar2 + lVar3;
}

