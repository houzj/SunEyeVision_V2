
longlong FUN_1801031e0(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  undefined8 uVar2;
  
  if (param_2 == 0) {
    param_2 = param_1[1];
  }
  lVar1 = (**(code **)(*param_1 + 0x30))();
  if (lVar1 == 0) {
    uVar2 = FUN_1801022b0(param_1 + 3);
  }
  else {
    uVar2 = 0;
  }
  lVar1 = FUN_180106460(param_2,param_2 + 0x208);
  FUN_180101fb0(lVar1 + 0x18,uVar2);
  *(char *)(lVar1 + 0x68) = (char)param_1[0xd];
  return lVar1;
}

