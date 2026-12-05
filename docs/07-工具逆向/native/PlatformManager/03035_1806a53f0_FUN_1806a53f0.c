
void FUN_1806a53f0(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  
  cVar1 = *(char *)((longlong)param_2 + 0x19);
  while (cVar1 == '\0') {
    FUN_1806a53f0(param_1,param_2[2]);
    plVar2 = (longlong *)*param_2;
    if (0xf < (ulonglong)param_2[0xb]) {
      __3_YAXPEAX_Z(param_2[8]);
    }
    param_2[0xb] = 0xf;
    param_2[10] = 0;
    *(undefined1 *)(param_2 + 8) = 0;
    if (0xf < (ulonglong)param_2[7]) {
      __3_YAXPEAX_Z(param_2[4]);
    }
    param_2[7] = 0xf;
    param_2[6] = 0;
    *(undefined1 *)(param_2 + 4) = 0;
    __3_YAXPEAX_Z(param_2);
    param_2 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  return;
}

