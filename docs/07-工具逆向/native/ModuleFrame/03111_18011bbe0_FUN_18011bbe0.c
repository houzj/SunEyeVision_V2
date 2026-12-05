
undefined8 *
FUN_18011bbe0(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,undefined8 *param_4,
             undefined4 *param_5)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  *param_1 = FUN_180114650;
  *(undefined4 *)(param_1 + 1) = *param_5;
  puVar1 = param_1 + 2;
  *puVar1 = 0;
  param_1[3] = 0;
  if (puVar1 != param_4) {
    param_1[3] = param_4[1];
    param_4[1] = 0;
    uVar2 = *puVar1;
    *puVar1 = *param_4;
    *param_4 = uVar2;
  }
  param_1[4] = *param_3;
  return param_1;
}

