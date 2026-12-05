
void FUN_18011b9a0(longlong *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  
  plVar1 = (longlong *)*param_1;
  plVar4 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*param_1 + 8) = *param_1;
  param_1[1] = 0;
  if (plVar4 != (longlong *)*param_1) {
    do {
      plVar1 = (longlong *)*plVar4;
      if ((void *)plVar4[5] != (void *)0x0) {
        operator_delete((void *)plVar4[5]);
        plVar4[5] = 0;
        plVar4[6] = 0;
        plVar4[7] = 0;
      }
      plVar2 = (longlong *)plVar4[3];
      plVar3 = (longlong *)*plVar2;
      *plVar2 = (longlong)plVar2;
      *(longlong *)(plVar4[3] + 8) = plVar4[3];
      plVar4[4] = 0;
      if (plVar3 != (longlong *)plVar4[3]) {
        do {
          plVar2 = (longlong *)*plVar3;
          operator_delete(plVar3);
          plVar3 = plVar2;
        } while (plVar2 != (longlong *)plVar4[3]);
      }
      operator_delete((void *)plVar4[3]);
      operator_delete(plVar4);
      plVar4 = plVar1;
    } while (plVar1 != (longlong *)*param_1);
  }
  return;
}

