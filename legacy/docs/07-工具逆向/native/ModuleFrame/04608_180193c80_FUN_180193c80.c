
void FUN_180193c80(undefined8 *param_1)

{
  DeleteCriticalSection((LPCRITICAL_SECTION)*param_1);
  operator_delete((void *)*param_1);
  return;
}

