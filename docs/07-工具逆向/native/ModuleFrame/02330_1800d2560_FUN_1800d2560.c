
void FUN_1800d2560(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  
  cVar1 = *(char *)((longlong)param_2 + 0x19);
  while (cVar1 == '\0') {
    FUN_1800d2560(param_1,param_2[2]);
    plVar2 = (longlong *)*param_2;
    FUN_18001ee90(param_2 + 8);
    operator_delete((void *)param_2[8]);
    if (0xf < (ulonglong)param_2[7]) {
      operator_delete((void *)param_2[4]);
    }
    param_2[7] = 0xf;
    param_2[6] = 0;
    *(undefined1 *)(param_2 + 4) = 0;
    operator_delete(param_2);
    param_2 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  return;
}

