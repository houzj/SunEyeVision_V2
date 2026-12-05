
void FUN_18059f090(longlong *param_1)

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
      plVar1 = (longlong *)plVar4[6];
      plVar2 = (longlong *)*plVar4;
      plVar3 = (longlong *)*plVar1;
      *plVar1 = (longlong)plVar1;
      *(longlong *)(plVar4[6] + 8) = plVar4[6];
      plVar4[7] = 0;
      if (plVar3 != (longlong *)plVar4[6]) {
        do {
          plVar1 = (longlong *)*plVar3;
          if (0xf < (ulonglong)plVar3[6]) {
            __3_YAXPEAX_Z(plVar3[3]);
          }
          plVar3[6] = 0xf;
          plVar3[5] = 0;
          *(undefined1 *)(plVar3 + 3) = 0;
          __3_YAXPEAX_Z(plVar3);
          plVar3 = plVar1;
        } while (plVar1 != (longlong *)plVar4[6]);
      }
      __3_YAXPEAX_Z(plVar4[6]);
      if (0xf < (ulonglong)plVar4[5]) {
        __3_YAXPEAX_Z(plVar4[2]);
      }
      plVar4[5] = 0xf;
      plVar4[4] = 0;
      *(undefined1 *)(plVar4 + 2) = 0;
      __3_YAXPEAX_Z(plVar4);
      plVar4 = plVar2;
    } while (plVar2 != (longlong *)*param_1);
  }
  return;
}

