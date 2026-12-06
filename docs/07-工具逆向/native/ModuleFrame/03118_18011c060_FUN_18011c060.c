
longlong * FUN_18011c060(longlong *param_1,longlong *param_2,byte *param_3,longlong *param_4)

{
  longlong lVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong lVar6;
  ulonglong uVar7;
  
  uVar7 = (((((ulonglong)*param_3 ^ 0xcbf29ce484222325) * 0x100000001b3 ^ (ulonglong)param_3[1]) *
            0x100000001b3 ^ (ulonglong)param_3[2]) * 0x100000001b3 ^ (ulonglong)param_3[3]) *
          0x100000001b3;
  uVar7 = (uVar7 >> 0x20 ^ uVar7) & param_1[5];
  if ((ulonglong)param_1[6] <= uVar7) {
    uVar7 = uVar7 + (-1 - ((ulonglong)param_1[5] >> 1));
  }
  lVar5 = *param_1;
  lVar6 = uVar7 * 0x10;
  lVar1 = *(longlong *)(param_1[2] + lVar6);
  if ((lVar5 != lVar1) && (lVar5 = **(longlong **)(param_1[2] + 8 + lVar6), lVar5 != lVar1)) {
    do {
      lVar5 = *(longlong *)(lVar5 + 8);
      if (*(int *)(lVar5 + 0x10) == *(int *)param_3) {
        *(longlong *)param_4[1] = *param_4;
        *(longlong *)(*param_4 + 8) = param_4[1];
        param_1[1] = param_1[1] + -1;
        FUN_1800816d0(param_4 + 3);
        operator_delete(param_4);
        *param_2 = lVar5;
        *(undefined1 *)(param_2 + 1) = 0;
        return param_2;
      }
    } while (lVar5 != lVar1);
  }
  lVar1 = *param_4;
  if (lVar5 != lVar1) {
    *(longlong *)param_4[1] = lVar1;
    **(longlong **)(lVar1 + 8) = lVar5;
    **(undefined8 **)(lVar5 + 8) = param_4;
    lVar2 = *(longlong *)(lVar5 + 8);
    *(undefined8 *)(lVar5 + 8) = *(undefined8 *)(lVar1 + 8);
    *(longlong *)(lVar1 + 8) = param_4[1];
    param_4[1] = lVar2;
  }
  plVar4 = (longlong *)(param_1[2] + lVar6);
  if (*plVar4 == *param_1) {
    *plVar4 = (longlong)param_4;
    *(longlong **)(param_1[2] + 8 + lVar6) = param_4;
  }
  else if (*plVar4 == lVar5) {
    *plVar4 = (longlong)param_4;
  }
  else {
    plVar3 = *(longlong **)plVar4[1];
    plVar4[1] = (longlong)plVar3;
    if (plVar3 != param_4) {
      *(undefined8 *)(param_1[2] + 8 + lVar6) =
           *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar6) + 8);
    }
  }
  FUN_18011c1f0(param_1);
  *param_2 = (longlong)param_4;
  *(undefined1 *)(param_2 + 1) = 1;
  return param_2;
}

