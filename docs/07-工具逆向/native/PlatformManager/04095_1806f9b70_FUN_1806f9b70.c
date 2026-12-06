
undefined8 *
FUN_1806f9b70(undefined8 *param_1,ulonglong param_2,undefined8 param_3,longlong param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  
  *param_1 = 0;
  param_1[4] = 0;
  param_1[2] = param_1;
  param_1[5] = param_4;
  if (param_2 < 8) {
    param_2 = 8;
  }
  lVar1 = param_2 * 8;
  if (param_4 == 0) {
    uVar2 = malloc(lVar1);
  }
  else {
    uVar2 = FUN_1806f8e70(param_4,lVar1,param_3,param_4,0);
  }
  func_0x000180746610(uVar2,0,lVar1);
  param_1[4] = uVar2;
  param_1[3] = param_2;
  param_1[1] = param_2;
  return param_1;
}

