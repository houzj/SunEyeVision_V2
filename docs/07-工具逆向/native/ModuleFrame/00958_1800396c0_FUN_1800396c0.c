
undefined8 * FUN_1800396c0(undefined8 *param_1,longlong *param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  cVar1 = FUN_1800398c0(param_1,(param_2[1] - *param_2) / 0x578);
  if (cVar1 != '\0') {
    uVar2 = FUN_18003add0(*param_2,param_2[1],*param_1);
    param_1[1] = uVar2;
  }
  return param_1;
}

