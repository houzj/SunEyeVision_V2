
undefined8 * FUN_180076940(undefined8 *param_1,undefined8 *param_2)

{
  *param_1 = *param_2;
  *(undefined4 *)(param_1 + 1) = *(undefined4 *)(param_2 + 1);
  *(undefined4 *)((longlong)param_1 + 0xc) = *(undefined4 *)((longlong)param_2 + 0xc);
  param_1[5] = 0xf;
  param_1[4] = 0;
  *(undefined1 *)(param_1 + 2) = 0;
  FUN_180006470(param_1 + 2,param_2 + 2,0,0xffffffffffffffff,0xfffffffffffffffe);
  FUN_18006e540(param_1 + 6,param_2 + 6);
  return param_1;
}

