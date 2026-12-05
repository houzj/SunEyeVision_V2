
void FUN_1800375b0(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  
  cVar1 = *(char *)((longlong)param_2 + 0x19);
  while (cVar1 == '\0') {
    FUN_1800375b0(param_1,param_2[2]);
    plVar2 = (longlong *)*param_2;
    if ((void *)param_2[4] != (void *)0x0) {
      operator_delete((void *)param_2[4]);
      param_2[4] = 0;
      param_2[5] = 0;
      param_2[6] = 0;
    }
    operator_delete(param_2);
    param_2 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  return;
}

