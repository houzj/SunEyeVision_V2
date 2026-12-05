
void FUN_1800a8dc0(longlong *param_1,undefined8 *param_2,undefined8 *param_3)

{
  longlong lVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong extraout_RAX;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  undefined8 *local_res10;
  
  plVar5 = *(longlong **)*param_1;
  for (; param_2 != param_3; param_2 = (undefined8 *)*param_2) {
    local_res10 = param_2;
    if (plVar5 == (longlong *)*param_1) goto LAB_1800a8e30;
    FUN_1800a8f50(param_1,plVar5,param_2 + 2);
    plVar5 = (longlong *)*plVar5;
  }
LAB_1800a8e8e:
  plVar2 = (longlong *)*param_1;
  plVar6 = (longlong *)*plVar2;
  if (plVar5 == plVar6) {
    *plVar2 = (longlong)plVar2;
    *(longlong *)(*param_1 + 8) = *param_1;
    param_1[1] = 0;
    if (plVar6 != (longlong *)*param_1) {
      do {
        plVar5 = (longlong *)*plVar6;
        if (0xf < (ulonglong)plVar6[6]) {
          operator_delete((void *)plVar6[3]);
        }
        plVar6[6] = 0xf;
        plVar6[5] = 0;
        *(undefined1 *)(plVar6 + 3) = 0;
        operator_delete(plVar6);
        plVar6 = plVar5;
      } while (plVar5 != (longlong *)*param_1);
    }
  }
  else {
    while (plVar5 != plVar2) {
      plVar6 = (longlong *)*plVar5;
      *(longlong **)plVar5[1] = plVar6;
      *(longlong *)(*plVar5 + 8) = plVar5[1];
      param_1[1] = param_1[1] + -1;
      if (0xf < (ulonglong)plVar5[6]) {
        operator_delete((void *)plVar5[3]);
      }
      plVar5[6] = 0xf;
      plVar5[5] = 0;
      *(undefined1 *)(plVar5 + 3) = 0;
      operator_delete(plVar5);
      plVar5 = plVar6;
    }
  }
  return;
LAB_1800a8e30:
  for (; local_res10 != param_3; local_res10 = (undefined8 *)*local_res10) {
    lVar1 = *param_1;
    lVar3 = FUN_180072e60();
    lVar4 = param_1[1];
    if (lVar4 == 0x492492492492491) {
      std::_Xlength_error("list<T> too long");
      lVar4 = extraout_RAX;
    }
    param_1[1] = lVar4 + 1;
    *(longlong *)(lVar1 + 8) = lVar3;
    **(longlong **)(lVar3 + 8) = lVar3;
  }
  goto LAB_1800a8e8e;
}

