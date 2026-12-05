
void FUN_1800f3f70(longlong param_1,longlong *param_2)

{
  longlong *plVar1;
  undefined8 uVar2;
  
  plVar1 = (longlong *)param_2[3];
  if (plVar1 == (longlong *)0x0) {
    *(undefined8 *)(param_1 + 0x18) = 0;
    return;
  }
  if (plVar1 == param_2) {
    uVar2 = (**(code **)(*plVar1 + 8))(plVar1,param_1);
    *(undefined8 *)(param_1 + 0x18) = uVar2;
    plVar1 = (longlong *)param_2[3];
    if (plVar1 != (longlong *)0x0) {
      (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != param_2);
      param_2[3] = 0;
      return;
    }
  }
  else {
    *(longlong **)(param_1 + 0x18) = plVar1;
    param_2[3] = 0;
  }
  return;
}

