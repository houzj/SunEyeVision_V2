
void FUN_18018d400(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  
  cVar1 = *(char *)((longlong)param_2 + 0x19);
  while (cVar1 == '\0') {
    FUN_18018d400(param_1,param_2[2]);
    plVar2 = (longlong *)*param_2;
    if (0xf < (ulonglong)param_2[8]) {
      operator_delete((void *)param_2[5]);
    }
    param_2[8] = 0xf;
    param_2[7] = 0;
    *(undefined1 *)(param_2 + 5) = 0;
    operator_delete(param_2);
    param_2 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  return;
}

