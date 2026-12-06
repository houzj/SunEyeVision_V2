
undefined8 *
FUN_180081b40(longlong *param_1,undefined8 *param_2,longlong *param_3,longlong *param_4)

{
  longlong *plVar1;
  longlong lVar2;
  longlong lVar3;
  
  if ((param_3 == *(longlong **)*param_1) && (param_4 == (longlong *)*param_1)) {
    FUN_180081800();
    *param_2 = *(undefined8 *)*param_1;
    return param_2;
  }
  while (param_3 != param_4) {
    plVar1 = (longlong *)*param_3;
    lVar3 = FUN_180081c40(param_1,param_3 + 2);
    lVar2 = param_1[2];
    if (*(longlong **)(lVar2 + 8 + lVar3 * 0x10) == param_3) {
      if (*(longlong **)(lVar2 + lVar3 * 0x10) == param_3) {
        *(longlong *)(lVar2 + lVar3 * 0x10) = *param_1;
        *(longlong *)(param_1[2] + 8 + lVar3 * 0x10) = *param_1;
      }
      else {
        *(longlong *)(lVar2 + 8 + lVar3 * 0x10) = param_3[1];
      }
    }
    else if (*(longlong **)(lVar2 + lVar3 * 0x10) == param_3) {
      *(longlong *)(lVar2 + lVar3 * 0x10) = *param_3;
    }
    *(longlong *)param_3[1] = *param_3;
    *(longlong *)(*param_3 + 8) = param_3[1];
    param_1[1] = param_1[1] + -1;
    operator_delete(param_3);
    param_3 = plVar1;
  }
  *param_2 = param_3;
  return param_2;
}

