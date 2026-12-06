
undefined2 * FUN_180581740(undefined2 *param_1,undefined8 param_2)

{
  *(undefined8 *)(param_1 + 0xc) = 7;
  *(undefined8 *)(param_1 + 8) = 0;
  *param_1 = 0;
  FUN_180582500(param_1,param_2,0,0xffffffffffffffff);
  return param_1;
}

