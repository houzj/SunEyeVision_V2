
void FUN_1800e2440(longlong param_1,longlong *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  undefined8 uVar2;
  longlong *plVar3;
  
  plVar3 = (longlong *)(param_1 + 0x1b0);
  if (plVar3 != param_2) {
    plVar1 = *(longlong **)(param_1 + 0x1c8);
    if (plVar1 != (longlong *)0x0) {
      (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != plVar3,param_3,param_4,0xfffffffffffffffe);
      *(undefined8 *)(param_1 + 0x1c8) = 0;
    }
    plVar1 = (longlong *)param_2[3];
    if (plVar1 == (longlong *)0x0) {
      *(undefined8 *)(param_1 + 0x1c8) = 0;
    }
    else {
      if (plVar1 != param_2) {
        plVar3 = (longlong *)0x0;
      }
      uVar2 = (**(code **)*plVar1)(plVar1,plVar3);
      *(undefined8 *)(param_1 + 0x1c8) = uVar2;
    }
  }
  plVar3 = (longlong *)param_2[3];
  if (plVar3 != (longlong *)0x0) {
    (**(code **)(*plVar3 + 0x20))(plVar3,plVar3 != param_2);
    param_2[3] = 0;
  }
  plVar3 = (longlong *)param_2[3];
  if (plVar3 != (longlong *)0x0) {
    (**(code **)(*plVar3 + 0x20))(plVar3,plVar3 != param_2);
    param_2[3] = 0;
  }
  return;
}

