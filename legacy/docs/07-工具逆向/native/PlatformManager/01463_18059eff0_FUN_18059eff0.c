
void FUN_18059eff0(longlong *param_1)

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
      plVar2 = (longlong *)*plVar2;
      __3_YAXPEAX_Z();
    } while (plVar2 != (longlong *)*param_1);
  }
  return;
}

