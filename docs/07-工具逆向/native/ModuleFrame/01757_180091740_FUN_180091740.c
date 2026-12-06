
void FUN_180091740(longlong *param_1)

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
      FUN_18001ee90(plVar2 + 3);
      operator_delete((void *)plVar2[3]);
      operator_delete(plVar2);
      plVar2 = plVar1;
    } while (plVar1 != (longlong *)*param_1);
  }
  return;
}

