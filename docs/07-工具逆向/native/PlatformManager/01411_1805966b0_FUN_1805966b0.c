
void FUN_1805966b0(longlong *param_1)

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
      if (0xf < (ulonglong)plVar2[6]) {
        __3_YAXPEAX_Z(plVar2[3]);
      }
      plVar2[6] = 0xf;
      plVar2[5] = 0;
      *(undefined1 *)(plVar2 + 3) = 0;
      __3_YAXPEAX_Z(plVar2);
      plVar2 = plVar1;
    } while (plVar1 != (longlong *)*param_1);
  }
  return;
}

