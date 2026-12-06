
void FUN_1806e2840(longlong *param_1)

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
      if (0xf < (ulonglong)plVar2[5]) {
        func_0x000180745cac(plVar2[2]);
      }
      plVar2[5] = 0xf;
      plVar2[4] = 0;
      *(undefined1 *)(plVar2 + 2) = 0;
      func_0x000180745cac(plVar2);
      plVar2 = plVar1;
    } while (plVar1 != (longlong *)*param_1);
  }
  return;
}

