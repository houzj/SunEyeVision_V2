
longlong * FUN_1805a2950(longlong *param_1,longlong *param_2,longlong *param_3,longlong *param_4)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong *plVar3;
  
  if ((param_3 == *(longlong **)*param_1) && (param_4 == (longlong *)*param_1)) {
    FUN_18059f090();
    *param_2 = *param_1;
    return param_2;
  }
  while (param_3 != param_4) {
    plVar1 = (longlong *)*param_3;
    *(longlong **)param_3[1] = plVar1;
    *(longlong *)(*param_3 + 8) = param_3[1];
    param_1[1] = param_1[1] + -1;
    plVar2 = (longlong *)param_3[6];
    plVar3 = (longlong *)*plVar2;
    *plVar2 = (longlong)plVar2;
    *(longlong *)(param_3[6] + 8) = param_3[6];
    param_3[7] = 0;
    if (plVar3 != (longlong *)param_3[6]) {
      do {
        plVar2 = (longlong *)*plVar3;
        if (0xf < (ulonglong)plVar3[6]) {
          __3_YAXPEAX_Z(plVar3[3]);
        }
        plVar3[6] = 0xf;
        plVar3[5] = 0;
        *(undefined1 *)(plVar3 + 3) = 0;
        __3_YAXPEAX_Z(plVar3);
        plVar3 = plVar2;
      } while (plVar2 != (longlong *)param_3[6]);
    }
    __3_YAXPEAX_Z(param_3[6]);
    if (0xf < (ulonglong)param_3[5]) {
      __3_YAXPEAX_Z(param_3[2]);
    }
    param_3[5] = 0xf;
    param_3[4] = 0;
    *(undefined1 *)(param_3 + 2) = 0;
    __3_YAXPEAX_Z(param_3);
    param_3 = plVar1;
  }
  *param_2 = (longlong)param_4;
  return param_2;
}

