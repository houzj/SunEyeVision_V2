
undefined4 * FUN_1800bd180(undefined4 *param_1,undefined4 *param_2,undefined8 *param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  
  *param_1 = *param_2;
  *(undefined8 *)(param_1 + 2) = 0;
  *(undefined8 *)(param_1 + 4) = 0;
  lVar1 = param_3[1];
  uVar2 = *param_3;
  if (lVar1 != 0) {
    LOCK();
    *(int *)(lVar1 + 8) = *(int *)(lVar1 + 8) + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 2,uVar2,lVar1);
  return param_1;
}

