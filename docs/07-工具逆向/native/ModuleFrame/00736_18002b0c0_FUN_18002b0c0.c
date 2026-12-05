
void FUN_18002b0c0(undefined8 *param_1)

{
  if ((void *)param_1[10] != (void *)0x0) {
    operator_delete((void *)param_1[10]);
    param_1[10] = 0;
    param_1[0xb] = 0;
    param_1[0xc] = 0;
  }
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
  return;
}

