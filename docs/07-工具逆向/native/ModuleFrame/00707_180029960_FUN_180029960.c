
longlong FUN_180029960(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  
  lVar1 = (**(code **)(*param_1 + 0x10))();
  lVar2 = (**(code **)(param_1[0xc] + 0x10))(param_1 + 0xc,lVar1 + param_2);
  lVar3 = (**(code **)(param_1[0x1d] + 0x10))(param_1 + 0x1d,lVar1 + lVar2 + param_2);
  lVar3 = lVar1 + lVar2 + lVar3;
  lVar1 = FUN_18002d0c0(param_1 + 0x2a,lVar3 + param_2);
  lVar3 = lVar3 + lVar1;
  lVar1 = (**(code **)(param_1[0x2d] + 0x10))(param_1 + 0x2d,lVar3 + param_2);
  lVar3 = lVar3 + lVar1;
  lVar1 = (**(code **)(param_1[0x3a] + 0x10))(param_1 + 0x3a,lVar3 + param_2);
  return lVar1 + lVar3;
}

