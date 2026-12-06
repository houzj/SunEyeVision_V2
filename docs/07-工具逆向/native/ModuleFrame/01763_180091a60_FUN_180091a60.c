
undefined4 * FUN_180091a60(undefined4 *param_1,undefined4 *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  puVar1 = (undefined8 *)(param_1 + 2);
  *param_1 = *param_2;
  *puVar1 = 0;
  *(undefined8 *)(param_1 + 4) = 0;
  if (puVar1 != param_3) {
    *(undefined8 *)(param_1 + 4) = param_3[1];
    param_3[1] = 0;
    uVar2 = *puVar1;
    *puVar1 = *param_3;
    *param_3 = uVar2;
  }
  return param_1;
}

