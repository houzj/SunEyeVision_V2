
undefined8 *
FUN_180082ed0(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  
  *param_1 = *param_2;
  param_1[1] = param_2[1];
  puVar3 = param_1 + 2;
  param_1[5] = 0;
  puVar1 = (undefined8 *)param_2[5];
  if (puVar1 == (undefined8 *)0x0) {
    param_1[5] = 0;
  }
  else {
    if (puVar1 != param_2 + 2) {
      puVar3 = (undefined8 *)0x0;
    }
    uVar2 = (**(code **)*puVar1)(puVar1,puVar3,param_3,param_4,0xfffffffffffffffe);
    param_1[5] = uVar2;
  }
  param_1[6] = param_2[6];
  return param_1;
}

