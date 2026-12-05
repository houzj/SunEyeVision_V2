
undefined8 * FUN_1800808f0(undefined8 *param_1,undefined8 *param_2)

{
  longlong *plVar1;
  undefined8 uVar2;
  longlong *plVar3;
  
  plVar3 = param_1 + 2;
  *param_1 = *param_2;
  param_1[1] = param_2[1];
  if (plVar3 != param_2 + 2) {
    plVar1 = (longlong *)param_1[5];
    if (plVar1 != (longlong *)0x0) {
      (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != plVar3);
      param_1[5] = 0;
    }
    plVar1 = (longlong *)param_2[5];
    if (plVar1 == (longlong *)0x0) {
      param_1[5] = 0;
      return param_1;
    }
    if (plVar1 != param_2 + 2) {
      plVar3 = (longlong *)0x0;
    }
    uVar2 = (**(code **)*plVar1)(plVar1,plVar3);
    param_1[5] = uVar2;
  }
  return param_1;
}

