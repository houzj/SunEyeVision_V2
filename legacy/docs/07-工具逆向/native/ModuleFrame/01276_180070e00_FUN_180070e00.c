
undefined8 *
FUN_180070e00(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,undefined8 *param_4,
             undefined8 param_5,undefined8 *param_6,undefined8 *param_7,undefined8 *param_8,
             undefined4 *param_9,undefined4 *param_10,undefined4 *param_11)

{
  int *piVar1;
  undefined8 uVar2;
  
  *param_1 = FUN_18004bf50;
  *(undefined4 *)(param_1 + 1) = *param_11;
  *(undefined4 *)((longlong)param_1 + 0xc) = *param_10;
  *(undefined4 *)(param_1 + 2) = *param_9;
  param_1[3] = *param_8;
  param_1[4] = *param_7;
  param_1[5] = *param_6;
  param_1[9] = 7;
  param_1[8] = 0;
  *(undefined2 *)(param_1 + 6) = 0;
  FUN_18003efa0(param_1 + 6,param_5,0,0xffffffffffffffff,0,0xfffffffffffffffe);
  param_1[10] = 0;
  param_1[0xb] = 0;
  uVar2 = *param_4;
  if (param_4[1] != 0) {
    LOCK();
    piVar1 = (int *)(param_4[1] + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 10,uVar2);
  param_1[0xc] = *param_3;
  return param_1;
}

