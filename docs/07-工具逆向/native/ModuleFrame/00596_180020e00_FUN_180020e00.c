
void FUN_180020e00(longlong *param_1,undefined8 *param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong lVar7;
  longlong extraout_RAX;
  longlong lVar8;
  longlong *plVar9;
  undefined8 *local_res10;
  
  plVar9 = *(longlong **)*param_1;
  for (; param_2 != param_3; param_2 = (undefined8 *)*param_2) {
    local_res10 = param_2;
    if (plVar9 == (longlong *)*param_1) goto LAB_180020e70;
    FUN_180021030();
    plVar9 = (longlong *)*plVar9;
  }
LAB_180020ece:
  plVar4 = (longlong *)*param_1;
  if (plVar9 == (longlong *)*plVar4) {
    FUN_18001ee90(param_1);
  }
  else {
    while (plVar9 != plVar4) {
      plVar5 = (longlong *)*plVar9;
      *(longlong **)plVar9[1] = plVar5;
      *(longlong *)(*plVar9 + 8) = plVar9[1];
      param_1[1] = param_1[1] + -1;
      plVar6 = (longlong *)plVar9[3];
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar6 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
          }
        }
      }
      operator_delete(plVar9);
      plVar9 = plVar5;
    }
  }
  return;
LAB_180020e70:
  for (; local_res10 != param_3; local_res10 = (undefined8 *)*local_res10) {
    lVar3 = *param_1;
    lVar7 = FUN_18001f260();
    lVar8 = param_1[1];
    if (lVar8 == 0x7fffffffffffffe) {
      std::_Xlength_error("list<T> too long");
      lVar8 = extraout_RAX;
    }
    param_1[1] = lVar8 + 1;
    *(longlong *)(lVar3 + 8) = lVar7;
    **(longlong **)(lVar7 + 8) = lVar7;
  }
  goto LAB_180020ece;
}

