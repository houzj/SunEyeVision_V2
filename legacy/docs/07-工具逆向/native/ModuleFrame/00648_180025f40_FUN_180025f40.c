
undefined8 * FUN_180025f40(undefined8 *param_1,uint param_2)

{
  *param_1 = YExcel::Record::vftable;
  if ((void *)param_1[7] != (void *)0x0) {
    operator_delete((void *)param_1[7]);
    param_1[7] = 0;
    param_1[8] = 0;
    param_1[9] = 0;
  }
  if ((void *)param_1[2] != (void *)0x0) {
    operator_delete((void *)param_1[2]);
    param_1[2] = 0;
    param_1[3] = 0;
    param_1[4] = 0;
  }
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

