
void FUN_18059ffc0(longlong *param_1)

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
      if (0xf < (ulonglong)plVar2[0xf]) {
        __3_YAXPEAX_Z(plVar2[0xc]);
      }
      plVar2[0xf] = 0xf;
      plVar2[0xe] = 0;
      *(undefined1 *)(plVar2 + 0xc) = 0;
      if (0xf < (ulonglong)plVar2[0xb]) {
        __3_YAXPEAX_Z(plVar2[8]);
      }
      plVar2[0xb] = 0xf;
      plVar2[10] = 0;
      *(undefined1 *)(plVar2 + 8) = 0;
      if (0xf < (ulonglong)plVar2[7]) {
        __3_YAXPEAX_Z(plVar2[4]);
      }
      plVar2[7] = 0xf;
      plVar2[6] = 0;
      *(undefined1 *)(plVar2 + 4) = 0;
      __3_YAXPEAX_Z(plVar2);
      plVar2 = plVar1;
    } while (plVar1 != (longlong *)*param_1);
  }
  return;
}

