
undefined8 *
FUN_18009f280(undefined8 *param_1,undefined4 *param_2,undefined8 param_3,undefined4 *param_4,
             undefined8 *param_5)

{
  longlong lVar1;
  undefined8 uVar2;
  
  *param_1 = 0;
  param_1[1] = 0;
  lVar1 = param_5[1];
  uVar2 = *param_5;
  if (lVar1 != 0) {
    LOCK();
    *(int *)(lVar1 + 8) = *(int *)(lVar1 + 8) + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1,uVar2,lVar1,param_4,0,0xfffffffffffffffe);
  *(undefined4 *)(param_1 + 2) = *param_4;
  param_1[6] = 0xf;
  param_1[5] = 0;
  *(undefined1 *)(param_1 + 3) = 0;
  FUN_180006470(param_1 + 3,param_3,0,0xffffffffffffffff);
  *(undefined4 *)(param_1 + 7) = *param_2;
  return param_1;
}

