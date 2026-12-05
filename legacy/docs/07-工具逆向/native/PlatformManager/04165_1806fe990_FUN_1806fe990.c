
void FUN_1806fe990(longlong param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  
  cVar1 = *(char *)((longlong)param_2 + 0x19);
  while (cVar1 == '\0') {
    FUN_1806fe990(param_1,param_2[2]);
    plVar2 = (longlong *)*param_2;
    if (*(longlong *)(param_1 + 0x10) == 0) {
      free(param_2);
    }
    param_2 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  return;
}

