
undefined8 *
FUN_1800d0f30(undefined8 *param_1,undefined8 *param_2,undefined4 *param_3,undefined4 *param_4,
             undefined8 *param_5)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  *param_1 = *param_5;
  *(undefined4 *)(param_1 + 1) = *param_4;
  puVar1 = param_1 + 3;
  *(undefined4 *)(param_1 + 2) = *param_3;
  *puVar1 = 0;
  param_1[4] = 0;
  if (puVar1 != param_2) {
    param_1[4] = param_2[1];
    param_2[1] = 0;
    uVar2 = *puVar1;
    *puVar1 = *param_2;
    *param_2 = uVar2;
  }
  return param_1;
}

