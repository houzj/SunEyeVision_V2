
undefined8 FUN_180644fc0(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  
  puVar1 = param_3;
  if (7 < (ulonglong)param_3[3]) {
    puVar1 = (undefined8 *)*param_3;
  }
  FUN_180645dd0(param_1,param_2,puVar1,(longlong)puVar1 + param_3[2] * 2,0);
  return param_2;
}

