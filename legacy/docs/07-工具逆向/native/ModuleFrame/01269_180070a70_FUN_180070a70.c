
undefined8 *
FUN_180070a70(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,undefined8 *param_4,
             undefined8 *param_5,undefined8 *param_6)

{
  int *piVar1;
  undefined8 uVar2;
  
  *param_1 = FUN_1800449e0;
  param_1[1] = 0;
  param_1[2] = 0;
  uVar2 = *param_6;
  if (param_6[1] != 0) {
    LOCK();
    piVar1 = (int *)(param_6[1] + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 1,uVar2);
  param_1[3] = 0;
  param_1[4] = 0;
  uVar2 = *param_5;
  if (param_5[1] != 0) {
    LOCK();
    piVar1 = (int *)(param_5[1] + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 3,uVar2);
  param_1[5] = 0;
  param_1[6] = 0;
  uVar2 = *param_4;
  if (param_4[1] != 0) {
    LOCK();
    piVar1 = (int *)(param_4[1] + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 5,uVar2);
  param_1[7] = *param_3;
  return param_1;
}

