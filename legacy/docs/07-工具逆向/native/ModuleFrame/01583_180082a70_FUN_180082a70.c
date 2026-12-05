
undefined8 * FUN_180082a70(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  for (; param_1 != param_2; param_1 = param_1 + 6) {
    if (param_3 != (undefined8 *)0x0) {
      *param_3 = *param_1;
      param_3[1] = param_1[1];
      param_3[5] = 0;
      puVar1 = (undefined8 *)param_1[5];
      if (puVar1 == (undefined8 *)0x0) {
        param_3[5] = 0;
      }
      else {
        if (puVar1 == param_1 + 2) {
          uVar2 = (**(code **)*puVar1)();
        }
        else {
          uVar2 = (**(code **)*puVar1)(puVar1,0);
        }
        param_3[5] = uVar2;
      }
    }
    param_3 = param_3 + 6;
  }
  return param_3;
}

