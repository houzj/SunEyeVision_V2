
undefined8 *
FUN_1805b3390(undefined8 *param_1,undefined8 *param_2,longlong param_3,undefined8 param_4,
             undefined8 param_5)

{
  undefined8 *puVar1;
  
  if (param_3 == *(longlong *)*param_1) {
    FUN_1805b3610(param_1,param_3,param_4,param_5);
    *param_2 = *(undefined8 *)*param_1;
    return param_2;
  }
  puVar1 = *(undefined8 **)(param_3 + 8);
  FUN_1805b3610(param_1,param_3,param_4,param_5);
  *param_2 = *puVar1;
  return param_2;
}

