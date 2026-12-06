
void FUN_1800c2390(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  
  cVar1 = *(char *)((longlong)param_2 + 0x19);
  while (cVar1 == '\0') {
    FUN_1800c2390(param_1,param_2[2]);
    plVar2 = (longlong *)param_2[8];
    plVar3 = (longlong *)*param_2;
    plVar4 = (longlong *)*plVar2;
    *plVar2 = (longlong)plVar2;
    *(longlong *)(param_2[8] + 8) = param_2[8];
    param_2[9] = 0;
    if (plVar4 != (longlong *)param_2[8]) {
      do {
        plVar2 = (longlong *)*plVar4;
        operator_delete(plVar4);
        plVar4 = plVar2;
      } while (plVar2 != (longlong *)param_2[8]);
    }
    operator_delete((void *)param_2[8]);
    if (0xf < (ulonglong)param_2[7]) {
      operator_delete((void *)param_2[4]);
    }
    param_2[7] = 0xf;
    param_2[6] = 0;
    *(undefined1 *)(param_2 + 4) = 0;
    operator_delete(param_2);
    param_2 = plVar3;
    cVar1 = *(char *)((longlong)plVar3 + 0x19);
  }
  return;
}

