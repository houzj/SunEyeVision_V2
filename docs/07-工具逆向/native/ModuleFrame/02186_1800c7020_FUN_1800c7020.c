
void FUN_1800c7020(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  
  cVar1 = *(char *)((longlong)param_2 + 0x19);
  while (cVar1 == '\0') {
    FUN_1800c7020(param_1,param_2[2]);
    plVar2 = (longlong *)*param_2;
    if (0xf < (ulonglong)param_2[0xf]) {
      operator_delete((void *)param_2[0xc]);
    }
    param_2[0xf] = 0xf;
    param_2[0xe] = 0;
    *(undefined1 *)(param_2 + 0xc) = 0;
    if (0xf < (ulonglong)param_2[0xb]) {
      operator_delete((void *)param_2[8]);
    }
    param_2[0xb] = 0xf;
    param_2[10] = 0;
    *(undefined1 *)(param_2 + 8) = 0;
    if (7 < (ulonglong)param_2[7]) {
      operator_delete((void *)param_2[4]);
    }
    param_2[7] = 7;
    param_2[6] = 0;
    *(undefined2 *)(param_2 + 4) = 0;
    operator_delete(param_2);
    param_2 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  return;
}

