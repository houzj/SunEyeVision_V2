
void FUN_180091850(longlong *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  
  plVar1 = (longlong *)*param_1;
  plVar3 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*param_1 + 8) = *param_1;
  param_1[1] = 0;
  if (plVar3 != (longlong *)*param_1) {
    do {
      plVar1 = (longlong *)plVar3[4];
      plVar2 = (longlong *)*plVar3;
      plVar4 = (longlong *)*plVar1;
      *plVar1 = (longlong)plVar1;
      *(longlong *)(plVar3[4] + 8) = plVar3[4];
      plVar3[5] = 0;
      if (plVar4 != (longlong *)plVar3[4]) {
        do {
          plVar1 = (longlong *)*plVar4;
          FUN_18001ee90(plVar4 + 2);
          operator_delete((void *)plVar4[2]);
          operator_delete(plVar4);
          plVar4 = plVar1;
        } while (plVar1 != (longlong *)plVar3[4]);
      }
      operator_delete((void *)plVar3[4]);
      operator_delete(plVar3);
      plVar3 = plVar2;
    } while (plVar2 != (longlong *)*param_1);
  }
  return;
}

