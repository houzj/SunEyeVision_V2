
void FUN_1800815a0(longlong *param_1)

{
  longlong lVar1;
  longlong *plVar2;
  
  if (1 < (param_1[1] - *param_1) / 0x30) {
    FUN_180082970(*param_1,param_1[1],(char)param_1[3]);
  }
  lVar1 = param_1[1];
  plVar2 = *(longlong **)(lVar1 + -8);
  if (plVar2 != (longlong *)0x0) {
    (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != (longlong *)(lVar1 + -0x20));
    *(undefined8 *)(lVar1 + -8) = 0;
  }
  plVar2 = *(longlong **)(lVar1 + -8);
  if (plVar2 != (longlong *)0x0) {
    (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != (longlong *)(lVar1 + -0x20));
    *(undefined8 *)(lVar1 + -8) = 0;
  }
  param_1[1] = param_1[1] + -0x30;
  return;
}

