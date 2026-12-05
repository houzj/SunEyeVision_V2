
undefined8 *
FUN_1801016d0(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,undefined8 *param_4,
             undefined8 *param_5)

{
  int *piVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  
  *param_1 = FUN_180101190;
  puVar4 = param_1 + 1;
  param_1[4] = 0;
  puVar2 = (undefined8 *)param_5[3];
  if (puVar2 == (undefined8 *)0x0) {
    param_1[4] = 0;
  }
  else {
    if (puVar2 != param_5) {
      puVar4 = (undefined8 *)0x0;
    }
    uVar3 = (**(code **)*puVar2)(puVar2,puVar4,param_3,param_4,0,0xfffffffffffffffe);
    param_1[4] = uVar3;
  }
  param_1[5] = 0;
  param_1[6] = 0;
  uVar3 = *param_4;
  if (param_4[1] != 0) {
    LOCK();
    piVar1 = (int *)(param_4[1] + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 5,uVar3);
  param_1[7] = *param_3;
  return param_1;
}

