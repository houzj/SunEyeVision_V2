
void FUN_180647f00(undefined8 *param_1,longlong param_2,longlong param_3)

{
  ulonglong uVar1;
  
  uVar1 = (param_3 - param_2) + param_1[2];
  if ((ulonglong)param_1[3] < uVar1) {
    (**(code **)*param_1)(param_1,uVar1);
  }
  memmove(param_1[1] + param_1[2],param_2,param_3 - param_2);
  param_1[2] = uVar1;
  return;
}

