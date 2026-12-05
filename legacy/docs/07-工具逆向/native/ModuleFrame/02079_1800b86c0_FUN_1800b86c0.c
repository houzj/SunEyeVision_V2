
undefined8 * FUN_1800b86c0(undefined8 *param_1,undefined8 *param_2)

{
  int *piVar1;
  undefined8 uVar2;
  
  *param_1 = *param_2;
  param_1[1] = param_2[1];
  param_1[2] = param_2[2];
  param_1[3] = param_2[3];
  param_1[4] = 0;
  param_1[5] = 0;
  uVar2 = param_2[4];
  if (param_2[5] != 0) {
    LOCK();
    piVar1 = (int *)(param_2[5] + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 4,uVar2);
  param_1[6] = param_2[6];
  return param_1;
}

