
longlong * FUN_180082600(longlong *param_1,longlong *param_2,longlong *param_3,longlong *param_4)

{
  longlong lVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong lVar6;
  
  lVar4 = FUN_180081c40(param_1,param_3);
  lVar6 = *param_1;
  lVar4 = lVar4 * 0x10;
  lVar1 = *(longlong *)(param_1[2] + lVar4);
  if ((lVar6 != lVar1) && (lVar6 = **(longlong **)(param_1[2] + 8 + lVar4), lVar6 != lVar1)) {
    do {
      lVar6 = *(longlong *)(lVar6 + 8);
      if (*(longlong *)(lVar6 + 0x10) == *param_3) {
        *(longlong *)param_4[1] = *param_4;
        *(longlong *)(*param_4 + 8) = param_4[1];
        param_1[1] = param_1[1] + -1;
        operator_delete(param_4);
        *param_2 = lVar6;
        *(undefined1 *)(param_2 + 1) = 0;
        return param_2;
      }
    } while (lVar6 != lVar1);
  }
  lVar1 = *param_4;
  if (lVar6 != lVar1) {
    *(longlong *)param_4[1] = lVar1;
    **(longlong **)(lVar1 + 8) = lVar6;
    **(undefined8 **)(lVar6 + 8) = param_4;
    lVar2 = *(longlong *)(lVar6 + 8);
    *(undefined8 *)(lVar6 + 8) = *(undefined8 *)(lVar1 + 8);
    *(longlong *)(lVar1 + 8) = param_4[1];
    param_4[1] = lVar2;
  }
  plVar5 = (longlong *)(param_1[2] + lVar4);
  if (*plVar5 == *param_1) {
    *plVar5 = (longlong)param_4;
    *(longlong **)(param_1[2] + 8 + lVar4) = param_4;
  }
  else if (*plVar5 == lVar6) {
    *plVar5 = (longlong)param_4;
  }
  else {
    plVar3 = *(longlong **)plVar5[1];
    plVar5[1] = (longlong)plVar3;
    if (plVar3 != param_4) {
      *(undefined8 *)(param_1[2] + 8 + lVar4) =
           *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar4) + 8);
    }
  }
  FUN_180082430(param_1);
  *param_2 = (longlong)param_4;
  *(undefined1 *)(param_2 + 1) = 1;
  return param_2;
}

