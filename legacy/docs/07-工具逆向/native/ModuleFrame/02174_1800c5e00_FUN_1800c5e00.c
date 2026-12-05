
void FUN_1800c5e00(longlong *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  
  plVar1 = (longlong *)*param_1;
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*param_1 + 8) = *param_1;
  param_1[1] = 0;
  if (plVar2 != (longlong *)*param_1) {
    do {
      plVar1 = (longlong *)*plVar2;
      if (7 < (ulonglong)plVar2[9]) {
        operator_delete((void *)plVar2[6]);
      }
      plVar2[9] = 7;
      plVar2[8] = 0;
      *(undefined2 *)(plVar2 + 6) = 0;
      if (7 < (ulonglong)plVar2[5]) {
        operator_delete((void *)plVar2[2]);
      }
      plVar2[5] = 7;
      plVar2[4] = 0;
      *(undefined2 *)(plVar2 + 2) = 0;
      operator_delete(plVar2);
      plVar2 = plVar1;
    } while (plVar1 != (longlong *)*param_1);
  }
  return;
}

