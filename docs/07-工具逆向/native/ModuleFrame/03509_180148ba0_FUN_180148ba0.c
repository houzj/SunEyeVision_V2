
void * FUN_180148ba0(void *param_1,ulonglong param_2)

{
  undefined8 *puVar1;
  
  _Mtx_destroy((longlong)param_1 + 0x18);
  puVar1 = *(undefined8 **)((longlong)param_1 + 0x10);
  if (puVar1 != (undefined8 *)0x0) {
    (**(code **)*puVar1)(puVar1,1);
  }
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

