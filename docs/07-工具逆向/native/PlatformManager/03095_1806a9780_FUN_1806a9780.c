
void FUN_1806a9780(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  
  cVar1 = *(char *)((longlong)param_2 + 0x19);
  while (cVar1 == '\0') {
    FUN_1806a9780(param_1,param_2[2]);
    plVar2 = (longlong *)*param_2;
    if (0xf < (ulonglong)param_2[10]) {
      __3_YAXPEAX_Z(param_2[7]);
    }
    param_2[10] = 0xf;
    param_2[9] = 0;
    *(undefined1 *)(param_2 + 7) = 0;
    __3_YAXPEAX_Z(param_2);
    param_2 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  return;
}

