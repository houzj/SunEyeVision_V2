
void FUN_1800916b0(longlong *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  undefined1 local_res8 [8];
  
  plVar1 = (longlong *)*param_1;
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*param_1 + 8) = *param_1;
  param_1[1] = 0;
  if (plVar2 != (longlong *)*param_1) {
    do {
      plVar1 = (longlong *)*plVar2;
      FUN_180092790(plVar2 + 3,local_res8,*(undefined8 *)plVar2[3],(undefined8 *)plVar2[3]);
      operator_delete((void *)plVar2[3]);
      operator_delete(plVar2);
      plVar2 = plVar1;
    } while (plVar1 != (longlong *)*param_1);
  }
  return;
}

