
void FUN_180010410(undefined8 *param_1)

{
  *param_1 = CAbstractIOObject::vftable;
  if (0xf < (ulonglong)param_1[5]) {
    operator_delete((void *)param_1[2]);
  }
  param_1[5] = 0xf;
  param_1[4] = 0;
  *(undefined1 *)(param_1 + 2) = 0;
  return;
}

