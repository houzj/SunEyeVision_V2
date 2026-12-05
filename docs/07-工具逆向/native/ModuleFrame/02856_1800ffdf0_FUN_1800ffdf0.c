
undefined8 * FUN_1800ffdf0(undefined8 *param_1,undefined8 *param_2)

{
  int *piVar1;
  undefined8 uVar2;
  
  *param_2 = 0;
  param_2[1] = 0;
  uVar2 = *param_1;
  if (param_1[1] != 0) {
    LOCK();
    piVar1 = (int *)(param_1[1] + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_2,uVar2);
  return param_2;
}

