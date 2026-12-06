
void FUN_18006d3c0(undefined8 param_1,void *param_2)

{
  if (*(void **)((longlong)param_2 + 0x10) != (void *)0x0) {
    operator_delete__(*(void **)((longlong)param_2 + 0x10));
    *(undefined8 *)((longlong)param_2 + 0x10) = 0;
  }
  memset(param_2,0,0x108);
  return;
}

