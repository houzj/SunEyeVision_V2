
void FUN_1800d09d0(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  
  cVar1 = *(char *)((longlong)param_2 + 0x19);
  while (cVar1 == '\0') {
    FUN_1800d09d0(param_1,param_2[2]);
    plVar2 = (longlong *)*param_2;
    FUN_1800cfd50(param_2 + 5);
    operator_delete((void *)param_2[5]);
    operator_delete(param_2);
    param_2 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  return;
}

